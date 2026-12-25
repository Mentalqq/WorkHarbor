import { addressLine, buildDraft, decodeDraft, encodeDraft, pinKeyOf } from "../lib/location-draft";
import { egypt, resolvedAddress, ukraine } from "../test-support/fixtures";

const pin = { latitude: 30.0444, longitude: 31.2357 };
const countries = [ukraine, egypt];

function draft() {
  const built = buildDraft(resolvedAddress, countries, pin);
  if (!built) throw new Error("fixture must build a draft");
  return built;
}

describe("buildDraft", () => {
  it("takes the country from our list and the position from the pin", () => {
    expect(draft()).toMatchObject({ countryCode: "EG", countryId: "country-eg", latitude: 30.0444, longitude: 31.2357 });
  });

  it.each([
    { isSupportedCountry: false },
    { countryCode: "FR" },
    { address: null },
    { cityName: null },
  ])("gives nothing for %o", (change) => {
    expect(buildDraft({ ...resolvedAddress, ...change }, countries, pin)).toBeNull();
  });
});

describe("pinKeyOf", () => {
  it("ignores movement below about a metre", () => {
    expect(pinKeyOf({ latitude: 30.000001, longitude: 31 })).toBe(pinKeyOf({ latitude: 30.000002, longitude: 31 }));
    expect(pinKeyOf({ latitude: 30.0001, longitude: 31 })).not.toBe(pinKeyOf({ latitude: 30, longitude: 31 }));
  });
});

describe("addressLine", () => {
  it("skips a missing region", () => {
    expect(addressLine({ ...draft(), regionName: null })).toBe("12 Tahrir Street, Cairo");
  });
});

describe("decodeDraft", () => {
  it("round-trips a draft, including absent optional values", () => {
    const original = { ...draft(), cityId: null, regionName: null };

    expect(decodeDraft(encodeDraft(original))).toEqual(original);
  });

  it.each([
    ["nothing", undefined],
    ["a repeated parameter", ["{}", "{}"]],
    ["broken JSON", "{"],
    ["null", "null"],
    ["a number", "7"],
    ["an empty object", "{}"],
  ])("rejects %s", (_name, raw) => {
    expect(decodeDraft(raw)).toBeNull();
  });

  it.each([
    { countryId: 1 },
    { latitude: "30" },
    { isCityMatched: "yes" },
    { cityId: 5 },
    { regionName: {} },
    { postalCode: undefined },
  ])("rejects a draft with %o", (change) => {
    expect(decodeDraft(JSON.stringify({ ...draft(), ...change }))).toBeNull();
  });
});
