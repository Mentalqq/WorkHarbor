import type { ExternalProviderName } from "../api";

export interface ExternalAuthProvider {
  provider: ExternalProviderName;
  getIdToken(): Promise<string>;
}
