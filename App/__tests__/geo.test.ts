import { getLocales, type Locale } from "expo-localization";
import { pickStartCountry } from "../lib/geo";
import { egypt, ukraine } from "../test-support/fixtures";

jest.mock("expo-localization", () => ({ getLocales: jest.fn() }));

function deviceRegion(regionCode: string | null) {
  jest.mocked(getLocales).mockReturnValue([{ regionCode } as Locale]);
}

describe("pickStartCountry", () => {
  it("prefers the dial code of the phone over the device region", () => {
    deviceRegion("EG");

    expect(pickStartCountry([egypt, ukraine], "+380501234567")).toBe(ukraine);
  });

  it("takes the longest matching dial code", () => {
    deviceRegion(null);
    const shorter = { ...egypt, dialCode: "+3" };

    expect(pickStartCountry([shorter, ukraine], "+380501234567")).toBe(ukraine);
  });

  it("falls back to the device region", () => {
    deviceRegion("ua");

    expect(pickStartCountry([egypt, ukraine], "+15551234567")).toBe(ukraine);
  });

  it("falls back to the first country, or none", () => {
    deviceRegion("US");

    expect(pickStartCountry([egypt, ukraine], null)).toBe(egypt);
    expect(pickStartCountry([], null)).toBeNull();
  });
});
