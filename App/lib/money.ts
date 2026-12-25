import type { Language } from "./i18n";

const locales: Record<Language, string> = { en: "en-GB", ar: "ar-u-nu-latn" };

// The only place money is formatted; isolated so amount and code keep their order in right-to-left text.
export function formatMoney(amount: number, currencyCode: string, language: Language): string {
  const digits = Number.isInteger(amount) ? 0 : 2;
  const value = new Intl.NumberFormat(locales[language], {
    minimumFractionDigits: digits,
    maximumFractionDigits: digits,
  }).format(amount);
  return `\u2066${value}\u00a0${currencyCode}\u2069`;
}
