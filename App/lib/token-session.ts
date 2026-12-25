import type { SessionResponse } from "./account-types";
import { apiUrl } from "./config";
import { ApiError, send } from "./http";
import { tokenStorage, type Tokens } from "./token-storage";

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
