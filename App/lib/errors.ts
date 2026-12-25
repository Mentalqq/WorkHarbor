import { ApiError } from "./http";
import { ConfigError } from "./config";
import type { Translate } from "./i18n";

export type FormError = { fields: Record<string, string>; banner: string | null };

export function errorMessage(error: unknown, t: Translate): string | null {
  return resolveFormError(error, [], t).banner;
}

// Server validation keys may be PascalCase or camelCase, so field lookup is case-insensitive.
export function resolveFormError(error: unknown, fieldNames: readonly string[], t: Translate): FormError {
  if (error === null || error === undefined) return { fields: {}, banner: null };

  const fields: Record<string, string> = {};
  if (error instanceof ApiError) {
    for (const [key, messages] of Object.entries(error.errors)) {
      const field = fieldNames.find((name) => name.toLowerCase() === key.toLowerCase());
      if (field && messages[0]) fields[field] = messages[0];
    }
    if (Object.keys(fields).length > 0) return { fields, banner: null };
    if (error.isNetwork) return { fields, banner: t("error.network") };
    if (error.status === 429) {
      const banner =
        error.retryAfterSeconds && error.retryAfterSeconds > 0
          ? t("error.tooManyRequests", { seconds: error.retryAfterSeconds })
          : t("error.tooManyRequestsGeneric");
      return { fields, banner };
    }
  }

  if (error instanceof ConfigError) return { fields, banner: error.message };
  return { fields, banner: t("error.generic") };
}
