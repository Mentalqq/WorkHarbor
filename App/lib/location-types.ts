export type LocationResponse = {
  countryCode: string;
  city: string;
  region: string | null;
  address: string;
  latitude: number;
  longitude: number;
  postalCode: string | null;
  isAddressPrivate: boolean;
};

export type UpdateLocationRequest = LocationResponse;

export type CountryResponse = {
  id: string;
  isoCode: string;
  name: string;
  dialCode: string;
  latitude: number;
  longitude: number;
  defaultZoom: number;
};

export type ReverseGeocodeResponse = {
  countryCode: string;
  isSupportedCountry: boolean;
  cityId: string | null;
  cityName: string | null;
  regionName: string | null;
  isCityMatched: boolean;
  matchDistanceKm: number | null;
  address: string | null;
  postalCode: string | null;
};

export type AddressSearchResult = { label: string; latitude: number; longitude: number };

export type CitySuggestionRequest = { countryCode: string; name: string; latitude: number; longitude: number };
