import { act, renderHook } from "@testing-library/react-native";
import { useAddressSearch } from "../hooks/use-address-search";
import { useCountries } from "../hooks/use-countries";
import { useMapPin } from "../hooks/use-map-pin";
import { useReverseGeocode } from "../hooks/use-reverse-geocode";
import { locationsApi } from "../lib/locations-api";
import { ApiError } from "../lib/http";
import type { AddressSearchResult, ReverseGeocodeResponse } from "../lib/location-types";
import type { Language } from "../lib/i18n";
import type { Pin } from "../lib/location-draft";
import { deferred } from "../test-support/deferred";
import { egypt, resolvedAddress } from "../test-support/fixtures";

const first: Pin = { latitude: 30, longitude: 31 };
const second: Pin = { latitude: 30.5, longitude: 31.5 };

const advance = (ms: number) => act(() => jest.advanceTimersByTimeAsync(ms));

beforeEach(() => jest.useFakeTimers());
afterEach(() => jest.useRealTimers());

function renderReverse() {
  return renderHook(({ pin, language }: { pin: Pin | null; language: Language }) => useReverseGeocode(pin, language), {
    initialProps: { pin: first, language: "en" },
  });
}

describe("useReverseGeocode", () => {
  it("looks up only the pin that stayed still for 500 ms", async () => {
    const lookup = jest.spyOn(locationsApi, "reverseGeocode").mockResolvedValue(resolvedAddress);
    const { result, rerender } = await renderReverse();

    await advance(499);
    await rerender({ pin: second, language: "en" });
    await advance(499);
    expect(lookup).not.toHaveBeenCalled();
    expect(result.current).toEqual({ kind: "loading" });

    await advance(1);
    expect(lookup.mock.calls).toEqual([[30.5, 31.5, "en"]]);
    expect(result.current).toEqual({ kind: "ok", data: resolvedAddress });
  });

  it("ignores a response for a pin that has since moved", async () => {
    const slow = deferred<ReverseGeocodeResponse>();
    const current = { ...resolvedAddress, address: "Current" };
    jest.spyOn(locationsApi, "reverseGeocode").mockReturnValueOnce(slow.promise).mockResolvedValueOnce(current);
    const { result, rerender } = await renderReverse();

    await advance(500);
    await rerender({ pin: second, language: "en" });
    await advance(500);
    await act(async () => slow.resolve(resolvedAddress));

    expect(result.current).toEqual({ kind: "ok", data: current });
  });

  it("looks the pin up again when the language changes", async () => {
    const lookup = jest.spyOn(locationsApi, "reverseGeocode").mockResolvedValue(resolvedAddress);
    const { result, rerender } = await renderReverse();
    await advance(500);

    await rerender({ pin: first, language: "ar" });
    expect(result.current).toEqual({ kind: "loading" });

    await advance(500);
    expect(lookup).toHaveBeenLastCalledWith(30, 31, "ar");
  });

  it.each([
    [new ApiError(404, null, {}), "notFound"],
    [new ApiError(500, null, {}), "failed"],
    [new Error("boom"), "failed"],
  ])("reports %s as %s", async (error, kind) => {
    jest.spyOn(locationsApi, "reverseGeocode").mockRejectedValue(error);
    const { result } = await renderReverse();

    await advance(500);

    expect(result.current).toEqual({ kind });
  });
});

describe("useAddressSearch", () => {
  const match: AddressSearchResult = { label: "Tahrir Square", latitude: 30, longitude: 31 };

  async function search(text: string, hook: { current: ReturnType<typeof useAddressSearch> }) {
    await act(async () => hook.current.changeQuery(text));
    await act(async () => {
      void hook.current.submit();
    });
  }

  it("does not search for fewer than three characters, and clears the hint on typing", async () => {
    const searchAddress = jest.spyOn(locationsApi, "searchAddress");
    const { result } = await renderHook(() => useAddressSearch("en"));

    await search("  ab  ", result);
    expect(result.current.tooShort).toBe(true);
    expect(searchAddress).not.toHaveBeenCalled();

    await act(async () => result.current.changeQuery("abc"));
    expect(result.current.tooShort).toBe(false);
  });

  it("opens the sheet with results for the trimmed text", async () => {
    const searchAddress = jest.spyOn(locationsApi, "searchAddress").mockResolvedValue([match]);
    const { result } = await renderHook(() => useAddressSearch("ar"));

    await search(" abc ", result);

    expect(searchAddress).toHaveBeenCalledWith("abc", "ar", null);
    expect(result.current).toMatchObject({ results: [match], failed: false, searching: false, sheetOpen: true });
  });

  it("opens the sheet in the failed state", async () => {
    jest.spyOn(locationsApi, "searchAddress").mockRejectedValue(new ApiError(0, null, {}));
    const { result } = await renderHook(() => useAddressSearch("en"));

    await search("abc", result);

    expect(result.current).toMatchObject({ results: [], failed: true, searching: false, sheetOpen: true });
  });

  it("ignores an older search that answers last", async () => {
    const slow = deferred<AddressSearchResult[]>();
    jest.spyOn(locationsApi, "searchAddress").mockReturnValueOnce(slow.promise).mockResolvedValueOnce([match]);
    const { result } = await renderHook(() => useAddressSearch("en"));

    await search("old text", result);
    await search("new text", result);
    await act(async () => slow.resolve([]));

    expect(result.current.results).toEqual([match]);
  });
});

describe("useCountries", () => {
  it.each([
    ["the request fails", () => Promise.reject(new Error("offline"))],
    ["the list is empty", () => Promise.resolve([])],
  ])("fails when %s and recovers on retry", async (_name, firstAttempt) => {
    const retried = deferred<(typeof egypt)[]>();
    jest.spyOn(locationsApi, "getCountries").mockImplementationOnce(firstAttempt).mockReturnValueOnce(retried.promise);
    const { result } = await renderHook(() => useCountries());
    await advance(0);
    expect(result.current).toMatchObject({ countries: null, failed: true });

    await act(async () => result.current.retry());
    expect(result.current).toMatchObject({ countries: null, failed: false });

    await act(async () => retried.resolve([egypt]));
    expect(result.current).toMatchObject({ countries: [egypt], failed: false });
  });
});

describe("useMapPin", () => {
  it("places no pin while the map settles on its own", async () => {
    const { result } = await renderHook(() => useMapPin());

    await act(() => result.current.handleMoveEnd(30, 31, false));
    expect(result.current.pin).toBeNull();

    await act(() => result.current.handleMoveEnd(30, 31, true));
    expect(result.current.pin).toEqual({ latitude: 30, longitude: 31 });
  });

  it("flies again to a place that was chosen twice", async () => {
    const { result } = await renderHook(() => useMapPin());

    await act(async () => result.current.placePin(30, 31, 17));
    const firstFlight = result.current.flyTo;
    const firstPin = result.current.pin;
    await act(async () => result.current.placePin(30, 31, 17));

    expect(result.current.pin).toBe(firstPin);
    expect(result.current.flyTo?.nonce).not.toBe(firstFlight?.nonce);
  });
});
