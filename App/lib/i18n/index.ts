import { ar } from "./ar";
import { en, type StringKey, type Translations } from "./en";
import type { Language } from "./languages";

export { DEFAULT_LANGUAGE, isLanguage, isRtlLanguage, languages, type Language } from "./languages";
export type { StringKey };

const tables: Record<Language, Translations> = { en, ar };

export type TranslateParams = Record<string, string | number>;
export type Translate = (key: StringKey, params?: TranslateParams) => string;

export function translate(language: Language, key: StringKey, params?: TranslateParams): string {
  const template = tables[language][key] || en[key];
  if (!params) return template;
  return template.replace(/\{(\w+)\}/g, (placeholder, name: string) =>
    name in params ? String(params[name]) : placeholder,
  );
}
