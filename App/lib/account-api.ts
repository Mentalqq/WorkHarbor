import type { CurrentUserResponse, ExternalProviderName, Role, SessionResponse } from "./account-types";
import { send } from "./http";
import type { Language } from "./i18n";
import type { UpdateLocationRequest } from "./location-types";
import { authorized } from "./token-session";

let accountWrites: Promise<unknown> = Promise.resolve();

// The server answers 409 to concurrent writes of one account (sign-up saves name and language together).
function writeAccount<T>(path: string, body: unknown): Promise<T> {
  const write = () => authorized<T>("PUT", path, body);
  const result = accountWrites.then(write, write);
  accountWrites = result;
  return result;
}

export const accountApi = {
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
};
