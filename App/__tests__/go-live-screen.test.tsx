import { fireEvent, render, screen } from "@testing-library/react-native";
import { router } from "expo-router";
import { GoLive } from "../components/setup/GoLive";
import { LanguageProvider } from "../lib/language";
import { specialistApi } from "../lib/specialist-api";
import { user as mockUser } from "../test-support/fixtures";
import { profile } from "../test-support/specialist-fixtures";

const mockSetProfile = jest.fn();

jest.mock("expo-router", () => ({
  router: { push: jest.fn(), back: jest.fn(), replace: jest.fn(), canGoBack: jest.fn(), dismissTo: jest.fn() },
  useLocalSearchParams: () => ({}),
}));
jest.mock("react-native-safe-area-context", () => ({ useSafeAreaInsets: () => ({ top: 0, bottom: 0, left: 0, right: 0 }) }));
jest.mock("../lib/session", () => ({ ...jest.requireActual("../lib/session"), useSession: () => ({ user: mockUser }) }));
jest.mock("../lib/specialist", () => ({ useSpecialist: () => ({ setProfile: mockSetProfile, refresh: jest.fn() }) }));
jest.mock("../lib/language-storage", () => ({
  languageStorage: { load: () => Promise.resolve("en"), save: () => Promise.resolve() },
}));

const complete = { name: true, description: true, services: true, availability: true, payMethods: true };

it("lists what is missing and opens its step", async () => {
  await render(<GoLive profile={profile({ steps: { ...complete, services: false } })} />, {
    wrapper: LanguageProvider,
  });

  expect(screen.getByRole("button", { name: "Go live" })).toBeDisabled();
  expect(screen.queryByText("Payment methods")).not.toBeOnTheScreen();
  await fireEvent.press(screen.getByRole("button", { name: "Trades and services" }));

  expect(router.push).toHaveBeenCalledWith("/setup/services?mode=edit");
});

it("publishes a complete profile once", async () => {
  const published = profile({ status: "live", steps: complete });
  const publish = jest.spyOn(specialistApi, "publish").mockReturnValue(new Promise(() => undefined));
  publish.mockResolvedValueOnce(published);
  await render(<GoLive profile={profile({ steps: complete })} />, { wrapper: LanguageProvider });

  await fireEvent.press(screen.getByRole("button", { name: "Go live" }));

  expect(publish).toHaveBeenCalledTimes(1);
  expect(mockSetProfile).toHaveBeenCalledWith(published);
});
