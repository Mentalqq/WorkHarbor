import type { ExternalProviderName } from "../api";
import { authMode, ConfigError } from "../config";
import { createMockProvider } from "./mock-provider";
import type { ExternalAuthProvider } from "./provider";

export type { ExternalAuthProvider } from "./provider";

export function getExternalProvider(provider: ExternalProviderName): ExternalAuthProvider {
  if (authMode === "mock") return createMockProvider(provider);
  throw new ConfigError(
    `EXPO_PUBLIC_AUTH_MODE is "${authMode ?? ""}". Only "mock" is supported until real Google/Apple sign-in exists.`,
  );
}
