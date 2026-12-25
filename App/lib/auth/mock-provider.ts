import type { ExternalProviderName } from "../account-types";
import type { ExternalAuthProvider } from "./provider";

const DISPLAY_NAMES: Record<ExternalProviderName, string> = { google: "Dev Google", apple: "Dev Apple" };

function randomSubject(): string {
  return Math.random().toString(36).slice(2, 10);
}

// A fresh subject per tap makes every tap a new account, so onboarding can be re-tested.
export function createMockProvider(provider: ExternalProviderName): ExternalAuthProvider {
  return {
    provider,
    async getIdToken() {
      const subject = randomSubject();
      return `mock:${subject}:dev.${provider}.${subject}@example.test:${DISPLAY_NAMES[provider]}`;
    },
  };
}
