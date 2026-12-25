import { authorized } from "./api";

export type NamedPlace = { id: string; name: string };

export const locationsApi = {
  searchRegions: (countryCode: string, query: string) =>
    authorized<NamedPlace[]>(
      "GET",
      `/api/locations/regions?countryCode=${encodeURIComponent(countryCode)}&q=${encodeURIComponent(query)}`,
    ),
  searchCities: (regionId: string, query: string) =>
    authorized<NamedPlace[]>("GET", `/api/locations/cities?regionId=${regionId}&q=${encodeURIComponent(query)}`),
};
