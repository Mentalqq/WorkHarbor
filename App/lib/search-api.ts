import { authorized } from "./token-session";
import { PAGE_SIZE, type Page } from "./paging";
import type { AvailabilityWindow, PaymentMethod, ProfilePhoto, ProfileService } from "./specialist-api";

export type SpecialistSort = "recommended" | "pricelow" | "pricehigh";

export type SearchFilters = {
  tradeId: string | null;
  maxPrice: number | null;
  paymentMethod: PaymentMethod | null;
  availableNow: boolean;
  sort: SpecialistSort;
};

export const noFilters: SearchFilters = {
  tradeId: null,
  maxPrice: null,
  paymentMethod: null,
  availableNow: false,
  sort: "recommended",
};

export type SpecialistSummary = {
  id: string;
  fullName: string | null;
  photoFileId: string | null;
  externalPhotoUrl: string | null;
  bioSnippet: string | null;
  tradeIds: string[];
  fromPrice: number | null;
  currencyCode: string;
  isSaved: boolean;
};

export type PublicService = ProfileService & { key: string; name: string };

export type PublicProfile = SpecialistSummary & {
  bio: string | null;
  cityName: string;
  timeZoneId: string;
  photos: ProfilePhoto[];
  services: PublicService[];
  availability: AvailabilityWindow[];
  paymentMethods: PaymentMethod[];
};

const root = "/api/specialists";

export function searchPath(cityId: string, filters: SearchFilters, page: number): string {
  const query = [`cityId=${cityId}`];
  if (filters.tradeId) query.push(`tradeId=${filters.tradeId}`);
  if (filters.maxPrice !== null) query.push(`maxPrice=${filters.maxPrice}`);
  if (filters.paymentMethod) query.push(`paymentMethod=${filters.paymentMethod}`);
  if (filters.availableNow) query.push("availableNow=true");
  query.push(`sort=${filters.sort}`, `page=${page}`, `pageSize=${PAGE_SIZE}`);
  return `${root}?${query.join("&")}`;
}

export const searchApi = {
  search: (cityId: string, filters: SearchFilters, page: number) =>
    authorized<Page<SpecialistSummary>>("GET", searchPath(cityId, filters, page)),
  saved: (page: number) =>
    authorized<Page<SpecialistSummary>>("GET", `${root}/saved?page=${page}&pageSize=${PAGE_SIZE}`),
  getProfile: (id: string) => authorized<PublicProfile>("GET", `${root}/${id}`),
  setSaved: (id: string, saved: boolean) => authorized<void>(saved ? "PUT" : "DELETE", `${root}/${id}/saved`),
};
