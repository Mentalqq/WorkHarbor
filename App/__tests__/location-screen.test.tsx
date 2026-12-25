import { act, fireEvent, render, screen } from "@testing-library/react-native";
import { router } from "expo-router";
import type { ComponentProps } from "react";
import LocationStep from "../app/(onboarding)/location";
import type MapDom from "../components/MapDom";
import { locationsApi } from "../lib/locations-api";
import { LanguageProvider } from "../lib/language";
import { decodeDraft } from "../lib/location-draft";
import { egypt, resolvedAddress, user as mockUser } from "../test-support/fixtures";

let mockMap: ComponentProps<typeof MapDom> | null = null;

jest.mock("../components/MapDom", () => (props: ComponentProps<typeof MapDom>) => {
  mockMap = props;
  return null;
});
jest.mock("expo-router", () => ({ router: { push: jest.fn(), back: jest.fn(), replace: jest.fn(), canGoBack: jest.fn() } }));
jest.mock("react-native-safe-area-context", () => ({ useSafeAreaInsets: () => ({ top: 0, bottom: 0, left: 0, right: 0 }) }));
jest.mock("../lib/session", () => ({ ...jest.requireActual("../lib/session"), useSession: () => ({ user: mockUser }) }));
jest.mock("../lib/language-storage", () => ({
  languageStorage: { load: () => Promise.resolve("en"), save: () => Promise.resolve() },
}));

beforeEach(() => jest.useFakeTimers());
afterEach(() => jest.useRealTimers());

it("shows the address under the pin and passes it on", async () => {
  jest.spyOn(locationsApi, "getCountries").mockResolvedValue([egypt]);
  jest.spyOn(locationsApi, "reverseGeocode").mockResolvedValue(resolvedAddress);
  await render(<LocationStep />, { wrapper: LanguageProvider });
  await act(() => jest.advanceTimersByTimeAsync(0));

  expect(screen.getByText("Search or move the map to set your address")).toBeOnTheScreen();
  expect(screen.getByRole("button", { name: "Continue" })).toBeDisabled();

  await act(async () => mockMap?.onMoveEnd(30.0444, 31.2357, true));
  expect(screen.getByText("Finding the address...")).toBeOnTheScreen();
  await act(() => jest.advanceTimersByTimeAsync(500));

  expect(screen.getByText("12 Tahrir Street, Cairo, Cairo Governorate")).toBeOnTheScreen();
  expect(screen.getByRole("button", { name: "Continue" })).toBeEnabled();

  await fireEvent.press(screen.getByRole("button", { name: "Continue" }));
  expect(router.push).toHaveBeenCalledWith({
    pathname: "/(onboarding)/location-confirm",
    params: { draft: expect.any(String) },
  });
  const [target] = jest.mocked(router.push).mock.calls[0] ?? [];
  const draft = typeof target === "object" ? target.params?.draft : undefined;
  expect(decodeDraft(typeof draft === "string" ? draft : undefined)).toMatchObject({
    address: "12 Tahrir Street",
    latitude: 30.0444,
  });
});
