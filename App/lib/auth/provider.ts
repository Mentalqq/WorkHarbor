import type { ExternalProviderName } from "../account-types";

export interface ExternalAuthProvider {
  provider: ExternalProviderName;
  getIdToken(): Promise<string>;
}
