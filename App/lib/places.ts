export type Country = { code: string; name: string; dial: string };

export const countries: readonly Country[] = [
  { code: "EG", name: "Egypt", dial: "+20" },
  { code: "UA", name: "Ukraine", dial: "+380" },
];

export const DEFAULT_COUNTRY_CODE = "EG";

export function findCountry(code: string): Country | null {
  return countries.find((country) => country.code === code) ?? null;
}

export function flagEmoji(countryCode: string): string {
  const REGIONAL_INDICATOR_A = 0x1f1e6;
  return String.fromCodePoint(
    ...[...countryCode.toUpperCase()].map((letter) => REGIONAL_INDICATOR_A + letter.charCodeAt(0) - 65),
  );
}
