import type { SpecialistProfile } from "../lib/specialist-api";

export function profile(changes: Partial<SpecialistProfile> = {}): SpecialistProfile {
  return {
    id: "specialist-1",
    fullName: "Test User",
    cityId: "city-cairo",
    cityName: "Cairo",
    currencyCode: "EGP",
    timeZoneId: "Africa/Cairo",
    status: "draft",
    isHidden: false,
    bio: null,
    photos: [],
    trades: [],
    services: [],
    availability: [],
    paymentMethods: [],
    steps: { name: true, description: false, services: false, availability: false, payMethods: false },
    ...changes,
  };
}
