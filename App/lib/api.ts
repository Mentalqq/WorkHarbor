import { apiUrl, ConfigError } from "./config";
import type { Language } from "./i18n";
import { tokenStorage, type Tokens } from "./token-storage";

export type AuthProvider = "phone" | "google" | "apple";
export type ExternalProviderName = Exclude<AuthProvider, "phone">;
export type Role = "client" | "specialist";

export type LocationResponse = {
  countryCode: string;
  city: string;
  region: string | null;
  address: string;
  latitude: number;
  longitude: number;
  postalCode: string | null;
  isAddressPrivate: boolean;
};

export type CurrentUserResponse = {
  id: string;
  provider: AuthProvider;
  fullName: string | null;
  phone: string | null;
  email: string | null;
  role: Role | null;
  location: LocationResponse | null;
  language: string | null;
  photoFileId: string | null;
  externalPhotoUrl: string | null;
  isRegistrationComplete: boolean;
};

export type SessionResponse = {
  accessToken: string;
  refreshToken: string;
  user: CurrentUserResponse;
};

export type UpdateLocationRequest = LocationResponse;

export type CountryResponse = {
  id: string;
  isoCode: string;
  name: string;
  dialCode: string;
  latitude: number;
  longitude: number;
  defaultZoom: number;
};

export type ReverseGeocodeResponse = {
  countryCode: string;
  isSupportedCountry: boolean;
  cityId: string | null;
  cityName: string | null;
  regionName: string | null;
  isCityMatched: boolean;
  matchDistanceKm: number | null;
  address: string | null;
  postalCode: string | null;
};

export type AddressSearchResult = { label: string; latitude: number; longitude: number };

export type CitySuggestionRequest = { countryCode: string; name: string; latitude: number; longitude: number };

const REQUEST_TIMEOUT_MS = 15_000;
const UPLOAD_TIMEOUT_MS = 60_000;

export class ApiError extends Error {
  status: number;
  errors: Record<string, string[]>;
  retryAfterSeconds: number | null;

  constructor(
    status: number,
    title: string | null,
    errors: Record<string, string[]>,
    retryAfterSeconds: number | null = null,
  ) {
    super(title ?? `HTTP ${status}`);
    this.status = status;
    this.errors = errors;
    this.retryAfterSeconds = retryAfterSeconds;
  }

  get isNetwork(): boolean {
    return this.status === 0;
  }
}

function parseRetryAfterSeconds(header: string | null): number | null {
  if (!header) return null;
  const seconds = Number(header);
  return Number.isFinite(seconds) && seconds >= 0 ? seconds : null;
}

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === "object" && value !== null;
}

function parseProblem(body: unknown): { title: string | null; errors: Record<string, string[]> } {
  if (!isRecord(body)) return { title: null, errors: {} };

  const errors: Record<string, string[]> = {};
  if (isRecord(body.errors)) {
    for (const [field, messages] of Object.entries(body.errors)) {
      if (Array.isArray(messages)) errors[field] = messages.filter((m): m is string => typeof m === "string");
    }
  }

  return { title: typeof body.title === "string" ? body.title : null, errors };
}

let tokens: Tokens | null = null;
let refreshInFlight: Promise<boolean> | null = null;
let sessionLostListener: (() => void) | null = null;

export function onSessionLost(listener: () => void): () => void {
  sessionLostListener = listener;
  return () => {
    if (sessionLostListener === listener) sessionLostListener = null;
  };
}

export async function loadStoredTokens(): Promise<boolean> {
  tokens = await tokenStorage.load();
  return tokens !== null;
}

export async function storeSession(session: SessionResponse): Promise<void> {
  tokens = { accessToken: session.accessToken, refreshToken: session.refreshToken };
  await tokenStorage.save(tokens);
}

async function clearSession(): Promise<void> {
  tokens = null;
  await tokenStorage.clear();
}

export async function endSession(): Promise<void> {
  const ended = tokens;
  await clearSession();
  if (ended) void revokeSession(ended);
}

async function send<T>(method: string, path: string, body: unknown, accessToken: string | null): Promise<T> {
  if (!apiUrl) throw new ConfigError("EXPO_PUBLIC_API_URL is not set. Copy .env.example to .env and set it.");

  // fetch must write the multipart Content-Type itself: only it knows the boundary.
  const multipart = body instanceof FormData;
  const controller = new AbortController();
  const timer = setTimeout(() => controller.abort(), multipart ? UPLOAD_TIMEOUT_MS : REQUEST_TIMEOUT_MS);

  let response: Response;
  try {
    response = await fetch(`${apiUrl}${path}`, {
      method,
      signal: controller.signal,
      headers: {
        Accept: "application/json",
        ...(body === undefined || multipart ? {} : { "Content-Type": "application/json" }),
        ...(accessToken ? { Authorization: `Bearer ${accessToken}` } : {}),
      },
      body: body === undefined ? undefined : multipart ? body : JSON.stringify(body),
    });
  } catch {
    throw new ApiError(0, "Network request failed", {});
  } finally {
    clearTimeout(timer);
  }

  if (response.status === 204) return undefined as T;

  const payload: unknown = await response.json().catch(() => null);

  if (!response.ok) {
    const problem = parseProblem(payload);
    const retryAfterSeconds =
      response.status === 429 ? parseRetryAfterSeconds(response.headers.get("Retry-After")) : null;
    throw new ApiError(response.status, problem.title, problem.errors, retryAfterSeconds);
  }

  return payload as T;
}

// Must not touch `tokens` or tokenStorage: by now they may belong to a newer session.
async function revokeSession({ accessToken, refreshToken }: Tokens): Promise<void> {
  const logout = (token: string) => send<void>("POST", "/api/auth/logout", undefined, token);

  try {
    try {
      await logout(accessToken);
    } catch (error) {
      if (!(error instanceof ApiError) || error.status !== 401) throw error;
      const session = await send<SessionResponse>("POST", "/api/auth/refresh", { refreshToken }, null);
      await logout(session.accessToken);
    }
  } catch {
    // Best effort: the local sign-out has already succeeded.
  }
}

async function refreshTokens(): Promise<boolean> {
  if (!tokens) return false;
  const { refreshToken } = tokens;

  refreshInFlight ??= (async () => {
    try {
      const session = await send<SessionResponse>("POST", "/api/auth/refresh", { refreshToken }, null);
      if (tokens?.refreshToken !== refreshToken) {
        // This rotation can make the sign-out's own refresh fail, leaving only this response able to revoke.
        void revokeSession(session);
        throw new ApiError(401, "Session ended", {});
      }
      await storeSession(session);
      return true;
    } catch (error) {
      // `false` makes the caller clear the session, which must not happen to a newer one.
      if (error instanceof ApiError && error.status === 401 && tokens?.refreshToken === refreshToken) return false;
      throw error;
    } finally {
      refreshInFlight = null;
    }
  })();

  return refreshInFlight;
}

async function loseSession(error: ApiError): Promise<never> {
  await clearSession();
  sessionLostListener?.();
  throw error;
}

export async function authorized<T>(method: string, path: string, body?: unknown): Promise<T> {
  try {
    return await send<T>(method, path, body, tokens?.accessToken ?? null);
  } catch (error) {
    if (!(error instanceof ApiError) || error.status !== 401) throw error;
    if (!(await refreshTokens())) return loseSession(error);

    try {
      return await send<T>(method, path, body, tokens?.accessToken ?? null);
    } catch (retryError) {
      if (retryError instanceof ApiError && retryError.status === 401) return loseSession(retryError);
      throw retryError;
    }
  }
}

// For <Image>, which cannot go through `authorized`; on a load error the caller renews the token and retries.
export function authorizedSource(path: string): { uri: string; headers: Record<string, string> } {
  return { uri: `${apiUrl}${path}`, headers: tokens ? { Authorization: `Bearer ${tokens.accessToken}` } : {} };
}

let accountWrites: Promise<unknown> = Promise.resolve();

// The server answers 409 to concurrent writes of one account (sign-up saves name and language together).
function writeAccount<T>(path: string, body: unknown): Promise<T> {
  const write = () => authorized<T>("PUT", path, body);
  const result = accountWrites.then(write, write);
  accountWrites = result;
  return result;
}

export const api = {
  requestOtp: (phone: string) => send<void>("POST", "/api/auth/phone/otp", { phone }, null),
  verifyOtp: (phone: string, code: string) =>
    send<SessionResponse>("POST", "/api/auth/phone/verify", { phone, code }, null),
  signInExternal: (provider: ExternalProviderName, idToken: string) =>
    send<SessionResponse>("POST", "/api/auth/external", { provider, idToken }, null),
  getMe: () => authorized<CurrentUserResponse>("GET", "/api/users/me"),
  updateProfile: (fullName: string) => writeAccount<CurrentUserResponse>("/api/users/me/profile", { fullName }),
  updateRole: (role: Role) => writeAccount<CurrentUserResponse>("/api/users/me/role", { role }),
  updateLanguage: (language: Language) => writeAccount<CurrentUserResponse>("/api/users/me/language", { language }),
  updateLocation: (location: UpdateLocationRequest) =>
    writeAccount<CurrentUserResponse>("/api/users/me/location", location),
  setPhoto: (fileId: string) => writeAccount<CurrentUserResponse>("/api/users/me/photo", { fileId }),
  getCountries: () => send<CountryResponse[]>("GET", "/api/locations/countries", undefined, null),
  reverseGeocode: (latitude: number, longitude: number, language: Language) =>
    authorized<ReverseGeocodeResponse>(
      "GET",
      `/api/locations/reverse?latitude=${latitude}&longitude=${longitude}&language=${language}`,
    ),
  searchAddress: (query: string, language: Language, countryCode: string | null) => {
    const country = countryCode ? `&countryCode=${encodeURIComponent(countryCode)}` : "";
    return authorized<AddressSearchResult[]>(
      "GET",
      `/api/locations/search?q=${encodeURIComponent(query)}&language=${language}${country}`,
    );
  },
  suggestCity: (suggestion: CitySuggestionRequest) =>
    authorized<void>("POST", "/api/locations/city-suggestions", suggestion),
};
