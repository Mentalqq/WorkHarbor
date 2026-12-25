import type { CountryResponse, CurrentUserResponse, ReverseGeocodeResponse, SessionResponse } from "../lib/api";

export const egypt: CountryResponse = {
  id: "country-eg",
  isoCode: "EG",
  name: "Egypt",
  dialCode: "+20",
  latitude: 30.04,
  longitude: 31.24,
  defaultZoom: 10,
};

export const ukraine: CountryResponse = {
  id: "country-ua",
  isoCode: "UA",
  name: "Ukraine",
  dialCode: "+380",
  latitude: 50.45,
  longitude: 30.52,
  defaultZoom: 11,
};

export const resolvedAddress: ReverseGeocodeResponse = {
  countryCode: "eg",
  isSupportedCountry: true,
  cityId: "city-cairo",
  cityName: "Cairo",
  regionName: "Cairo Governorate",
  isCityMatched: true,
  matchDistanceKm: 1.2,
  address: "12 Tahrir Street",
  postalCode: null,
};

export const user: CurrentUserResponse = {
  id: "user-1",
  provider: "google",
  fullName: "Test User",
  phone: null,
  email: "test@example.test",
  role: "client",
  location: null,
  language: "en",
  photoFileId: null,
  externalPhotoUrl: null,
  isRegistrationComplete: false,
};

export function session(name: string): SessionResponse {
  return { accessToken: `access-${name}`, refreshToken: `refresh-${name}`, user };
}
