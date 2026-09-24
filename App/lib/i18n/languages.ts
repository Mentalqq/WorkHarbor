export const languages = [
  { code: "en", nativeName: "English", englishName: "English", isRtl: false },
  { code: "ar", nativeName: "العربية", englishName: "Arabic", isRtl: true },
] as const;

export type Language = (typeof languages)[number]["code"];

export const DEFAULT_LANGUAGE: Language = "en";

export function isLanguage(value: string | null | undefined): value is Language {
  return languages.some((language) => language.code === value);
}

export function isRtlLanguage(code: Language): boolean {
  return languages.some((language) => language.code === code && language.isRtl);
}
