import { getLocales } from "expo-localization";
import * as Location from "expo-location";
import type { CountryResponse } from "./location-types";

export type DevicePositionResult =
  | { status: "ok"; latitude: number; longitude: number }
  | { status: "denied" }
  | { status: "unavailable" };

export async function getDevicePosition(): Promise<DevicePositionResult> {
  try {
    const permission = await Location.requestForegroundPermissionsAsync();
    if (!permission.granted) return { status: "denied" };

    const { coords } = await Location.getCurrentPositionAsync({ accuracy: Location.Accuracy.Balanced });
    return { status: "ok", latitude: coords.latitude, longitude: coords.longitude };
  } catch {
    return { status: "unavailable" };
  }
}

// Longest dial code wins so "+380..." is never read as a shorter code sharing its prefix.
function countryByDialCode(countries: readonly CountryResponse[], phone: string): CountryResponse | null {
  const matches = countries.filter((country) => phone.startsWith(country.dialCode));
  if (matches.length === 0) return null;
  return matches.reduce((best, country) => (country.dialCode.length > best.dialCode.length ? country : best));
}

export function pickStartCountry(countries: readonly CountryResponse[], phone: string | null): CountryResponse | null {
  const byPhone = phone ? countryByDialCode(countries, phone) : null;
  if (byPhone) return byPhone;

  const region = getLocales()[0]?.regionCode?.toUpperCase();
  const byRegion = region ? countries.find((country) => country.isoCode.toUpperCase() === region) : null;
  return byRegion ?? countries[0] ?? null;
}
