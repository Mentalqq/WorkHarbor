import { authorized } from "./token-session";

export type Weekday = "monday" | "tuesday" | "wednesday" | "thursday" | "friday" | "saturday" | "sunday";
export type PaymentMethod = "cash" | "directtransfer" | "inapp";

// Times are the specialist's local wall-clock "HH:mm"; an end earlier than the start is a night shift.
export type AvailabilityWindow = { dayOfWeek: Weekday; start: string; end: string };

export type ProfileSteps = {
  description: boolean;
  services: boolean;
  availability: boolean;
  payMethods: boolean;
  name: boolean;
};

export type ProfileService = { id: string; catalogServiceId: string; tradeId: string; price: number };
export type ProfilePhoto = { fileId: string; position: number };

export type SpecialistProfile = {
  id: string;
  fullName: string | null;
  cityId: string;
  cityName: string;
  currencyCode: string;
  timeZoneId: string;
  status: "draft" | "live";
  isHidden: boolean;
  bio: string | null;
  photos: ProfilePhoto[];
  trades: string[];
  services: ProfileService[];
  availability: AvailabilityWindow[];
  paymentMethods: PaymentMethod[];
  steps: ProfileSteps;
};

export type CatalogService = { id: string; key: string; name: string };
export type Trade = { id: string; key: string; name: string; services: CatalogService[] };

const me = "/api/specialists/me";
const put = (path: string, body: unknown) => authorized<SpecialistProfile>("PUT", `${me}${path}`, body);
const post = (path: string, body?: unknown) => authorized<SpecialistProfile>("POST", `${me}${path}`, body);

export const specialistApi = {
  getTrades: () => authorized<Trade[]>("GET", "/api/trades"),
  getProfile: () => authorized<SpecialistProfile>("GET", me),
  createProfile: (cityId: string) => post("", { cityId }),
  publish: () => post("/publish"),
  setDescription: (bio: string) => put("/description", { bio }),
  addPhoto: (fileId: string) => post("/photos", { fileId }),
  removePhoto: (fileId: string) => authorized<void>("DELETE", `${me}/photos/${fileId}`),
  setTrades: (tradeIds: string[]) => put("/trades", { tradeIds }),
  addService: (catalogServiceId: string, price: number) => post("/services", { catalogServiceId, price }),
  changeServicePrice: (serviceId: string, price: number) => put(`/services/${serviceId}`, { price }),
  removeService: (serviceId: string) => authorized<void>("DELETE", `${me}/services/${serviceId}`),
  setPaymentMethods: (methods: PaymentMethod[]) => put("/payment-methods", { methods }),
  setAvailability: (windows: AvailabilityWindow[]) => put("/availability", { windows }),
  setVisibility: (isHidden: boolean) => put("/visibility", { isHidden }),
};
