import type { LocationResponse } from "./location-types";

export type AuthProvider = "phone" | "google" | "apple";
export type ExternalProviderName = Exclude<AuthProvider, "phone">;
export type Role = "client" | "specialist";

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
