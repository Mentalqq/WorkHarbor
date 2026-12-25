import { authorized } from "./token-session";
import { PAGE_SIZE, type Page } from "./paging";

export type BookingStatus =
  | "held"
  | "confirmed"
  | "inprogress"
  | "done"
  | "declined"
  | "cancelledbyclient"
  | "cancelledbyspecialist"
  | "expired"
  | "notstarted";

export type BookingRole = "client" | "specialist";
export type BookingGroup = "requests" | "upcoming" | "past";

export type OtherParty = {
  userId: string;
  fullName: string | null;
  photoFileId: string | null;
  externalPhotoUrl: string | null;
};

export type Booking = {
  id: string;
  status: BookingStatus;
  myRole: BookingRole;
  specialistId: string;
  otherParty: OtherParty;
  service: { catalogServiceId: string; key: string; name: string };
  price: number;
  currencyCode: string;
  startsAt: string;
  endsAt: string;
  expiresAt: string | null;
  timeZoneId: string;
  city: string;
  address: string | null;
  note: string | null;
  canMessage: boolean;
  canStart: boolean;
};

export type TimeInterval = { start: string; end: string };
export type FreeTimes = { timeZoneId: string; days: { date: string; intervals: TimeInterval[] }[] };
export type NewBooking = { specialistId: string; serviceId: string; startsAt: string; note: string | null };

const root = "/api/bookings";
const act = (id: string, action: string, body?: unknown) => authorized<unknown>("POST", `${root}/${id}/${action}`, body);

export const bookingsApi = {
  freeTimes: (specialistId: string, from: string, days: number) =>
    authorized<FreeTimes>("GET", `${root}/free-times?specialistId=${specialistId}&from=${from}&days=${days}`),
  create: (booking: NewBooking) => authorized<Booking>("POST", root, booking),
  list: (as: BookingRole, group: BookingGroup, page: number) =>
    authorized<Page<Booking>>("GET", `${root}?as=${as}&group=${group}&page=${page}&pageSize=${PAGE_SIZE}`),
  get: (id: string) => authorized<Booking>("GET", `${root}/${id}`),
  accept: (id: string, durationMinutes: number, price: number) => act(id, "accept", { durationMinutes, price }),
  decline: (id: string) => act(id, "decline"),
  cancel: (id: string) => act(id, "cancel"),
  start: (id: string) => act(id, "start"),
  complete: (id: string) => act(id, "complete"),
};
