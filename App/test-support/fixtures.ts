import type { Booking } from "../lib/bookings-api";
import type { PublicProfile, SpecialistSummary } from "../lib/search-api";
import type { Trade } from "../lib/specialist-api";
import type { CountryResponse, LocationResponse, ReverseGeocodeResponse } from "../lib/location-types";
import type { CurrentUserResponse, SessionResponse } from "../lib/account-types";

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

export const location: LocationResponse = {
  countryCode: "EG",
  city: "Cairo",
  region: null,
  address: "12 Tahrir Street",
  latitude: 30,
  longitude: 31,
  postalCode: null,
  isAddressPrivate: true,
};

export const client: CurrentUserResponse = { ...user, location, isRegistrationComplete: true };
export const specialist: CurrentUserResponse = { ...client, role: "specialist" };

export function booking(changes: Partial<Booking> = {}): Booking {
  return {
    id: "booking-1",
    status: "held",
    myRole: "client",
    specialistId: "specialist-1",
    otherParty: { userId: "user-2", fullName: "Mona Adel", photoFileId: null, externalPhotoUrl: null },
    service: { catalogServiceId: "catalog-1", key: "plumbing.toilet-repair", name: "Toilet repair" },
    price: 250,
    currencyCode: "EGP",
    startsAt: "2030-06-02T09:00:00Z",
    endsAt: "2030-06-02T10:00:00Z",
    expiresAt: "2030-06-01T09:00:00Z",
    timeZoneId: "Africa/Cairo",
    city: "Cairo",
    address: null,
    note: null,
    canMessage: true,
    canStart: false,
    ...changes,
  };
}

export const trades: Trade[] = [
  {
    id: "trade-1",
    key: "plumbing",
    name: "Plumbing",
    services: [
      { id: "catalog-1", key: "plumbing.toilet-repair", name: "Toilet repair" },
      { id: "catalog-2", key: "plumbing.drain-cleaning", name: "Drain cleaning" },
    ],
  },
  { id: "trade-2", key: "painting", name: "Painting", services: [] },
];

export const summary: SpecialistSummary = {
  id: "specialist-1",
  fullName: "Mona Adel",
  photoFileId: null,
  externalPhotoUrl: null,
  bioSnippet: "Leaks and pipes",
  tradeIds: ["trade-1"],
  fromPrice: 150,
  currencyCode: "EGP",
  isSaved: false,
};

export const publicProfile: PublicProfile = {
  ...summary,
  bio: "Fifteen years of plumbing",
  cityName: "Cairo",
  timeZoneId: "Africa/Cairo",
  photos: [{ fileId: "photo-1", position: 0 }],
  services: [
    {
      id: "service-1",
      catalogServiceId: "catalog-1",
      tradeId: "trade-1",
      price: 150,
      key: "plumbing.toilet-repair",
      name: "Toilet repair",
    },
  ],
  availability: [{ dayOfWeek: "monday", start: "22:00", end: "06:00" }],
  paymentMethods: ["cash", "inapp"],
};
