import { send } from "./http";
import type { Language } from "./i18n";
import type {
  AddressSearchResult,
  CitySuggestionRequest,
  CountryResponse,
  ReverseGeocodeResponse,
} from "./location-types";
import { authorized } from "./token-session";

export type NamedPlace = { id: string; name: string };

export const locationsApi = {
  getCountries: () => send<CountryResponse[]>("GET", "/api/locations/countries", undefined, null),
  reverseGeocode: (latitude: number, longitude: number, language: Language) =>
    authorized<ReverseGeocodeResponse>(
      "GET",
      `/api/locations/reverse?latitude=${latitude}&longitude=${longitude}&language=${language}`,
    ),
  searchAddress: (query: string, language: Language, countryCode: string | null) => {
    const country = countryCode ? `&countryCode=${encodeURIComponent(countryCode)}` : "";
    return authorized<AddressSearchResult[]>(
      "GET",
      `/api/locations/search?q=${encodeURIComponent(query)}&language=${language}${country}`,
    );
  },
  suggestCity: (suggestion: CitySuggestionRequest) =>
    authorized<void>("POST", "/api/locations/city-suggestions", suggestion),
  searchRegions: (countryCode: string, query: string) =>
    authorized<NamedPlace[]>(
      "GET",
      `/api/locations/regions?countryCode=${encodeURIComponent(countryCode)}&q=${encodeURIComponent(query)}`,
    ),
  searchCities: (regionId: string, query: string) =>
    authorized<NamedPlace[]>("GET", `/api/locations/cities?regionId=${regionId}&q=${encodeURIComponent(query)}`),
};
