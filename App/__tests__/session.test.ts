import type { CurrentUserResponse } from "../lib/account-types";
import type { LocationResponse } from "../lib/location-types";
import { destinationFor, registrationStep, routes } from "../lib/session";
import { user } from "../test-support/fixtures";

const location: LocationResponse = {
  countryCode: "EG",
  city: "Cairo",
  region: null,
  address: "12 Tahrir Street",
  latitude: 30,
  longitude: 31,
  postalCode: null,
  isAddressPrivate: true,
};

const cases: [string, CurrentUserResponse | null, string][] = [
  ["no user", null, routes.signIn],
  ["phone user without a name", { ...user, provider: "phone", fullName: null }, routes.phone],
  ["external user without a name", { ...user, fullName: null, role: null }, routes.role],
  ["no role", { ...user, role: null }, routes.role],
  ["no location", user, routes.location],
  ["complete client", { ...user, location, isRegistrationComplete: true }, routes.search],
  ["complete specialist", { ...user, role: "specialist", location, isRegistrationComplete: true }, routes.bookings],
  ["server disagrees", { ...user, location, isRegistrationComplete: false }, routes.role],
];

describe("destinationFor", () => {
  it.each(cases)("%s", (_name, candidate, destination) => {
    expect(destinationFor(candidate)).toBe(destination);
  });
});

describe("registrationStep", () => {
  it.each([
    ["phone", "role", { current: 2, total: 3 }],
    ["phone", "location", { current: 3, total: 3 }],
    ["google", "role", { current: 1, total: 2 }],
    ["apple", "location", { current: 2, total: 2 }],
  ] as const)("%s at %s", (provider, step, expected) => {
    expect(registrationStep(provider, step)).toEqual(expected);
  });
});
