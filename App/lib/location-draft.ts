import type { CountryResponse, ReverseGeocodeResponse } from "./location-types";

export type Pin = { latitude: number; longitude: number };

export type LocationDraft = {
  countryCode: string;
  countryId: string;
  countryName: string;
  cityId: string | null;
  cityName: string;
  regionName: string | null;
  isCityMatched: boolean;
  address: string;
  postalCode: string | null;
  latitude: number;
  longitude: number;
};

export function pinKeyOf(pin: Pin): string {
  return `${pin.latitude.toFixed(5)},${pin.longitude.toFixed(5)}`;
}

export function buildDraft(
  data: ReverseGeocodeResponse,
  countries: readonly CountryResponse[],
  pin: Pin,
): LocationDraft | null {
  const country = countries.find((candidate) => candidate.isoCode.toUpperCase() === data.countryCode.toUpperCase());
  if (!data.isSupportedCountry || !country || !data.address || !data.cityName) return null;
  return {
    countryCode: country.isoCode,
    countryId: country.id,
    countryName: country.name,
    cityId: data.cityId,
    cityName: data.cityName,
    regionName: data.regionName,
    isCityMatched: data.isCityMatched,
    address: data.address,
    postalCode: data.postalCode,
    latitude: pin.latitude,
    longitude: pin.longitude,
  };
}

export function addressLine(draft: LocationDraft): string {
  return [draft.address, draft.cityName, draft.regionName].filter(Boolean).join(", ");
}

function isNullableString(value: unknown): value is string | null {
  return value === null || typeof value === "string";
}

function isDraft(value: unknown): value is LocationDraft {
  if (typeof value !== "object" || value === null) return false;
  const draft = value as Record<string, unknown>;
  return (
    typeof draft.countryCode === "string" &&
    typeof draft.countryId === "string" &&
    typeof draft.countryName === "string" &&
    isNullableString(draft.cityId) &&
    typeof draft.cityName === "string" &&
    isNullableString(draft.regionName) &&
    isNullableString(draft.postalCode) &&
    typeof draft.isCityMatched === "boolean" &&
    typeof draft.address === "string" &&
    typeof draft.latitude === "number" &&
    typeof draft.longitude === "number"
  );
}

export function encodeDraft(draft: LocationDraft): string {
  return JSON.stringify(draft);
}

export function decodeDraft(raw: string | string[] | undefined): LocationDraft | null {
  if (typeof raw !== "string") return null;
  try {
    const parsed: unknown = JSON.parse(raw);
    return isDraft(parsed) ? parsed : null;
  } catch {
    return null;
  }
}
