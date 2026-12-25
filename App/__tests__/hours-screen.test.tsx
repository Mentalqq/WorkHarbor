import { fireEvent, render, screen } from "@testing-library/react-native";
import { router } from "expo-router";
import { HoursForm } from "../components/setup/HoursForm";
import { ApiError } from "../lib/api";
import { LanguageProvider } from "../lib/language";
import { specialistApi } from "../lib/specialist-api";
import { user as mockUser } from "../test-support/fixtures";
import { profile } from "../test-support/specialist-fixtures";

const mockSetProfile = jest.fn();

jest.mock("expo-router", () => ({
  router: { push: jest.fn(), back: jest.fn(), replace: jest.fn(), canGoBack: jest.fn() },
  useLocalSearchParams: () => ({}),
}));
jest.mock("react-native-safe-area-context", () => ({ useSafeAreaInsets: () => ({ top: 0, bottom: 0, left: 0, right: 0 }) }));
jest.mock("../lib/session", () => ({ ...jest.requireActual("../lib/session"), useSession: () => ({ user: mockUser }) }));
jest.mock("../lib/specialist", () => ({ useSpecialist: () => ({ setProfile: mockSetProfile }) }));
jest.mock("../lib/language-storage", () => ({
  languageStorage: { load: () => Promise.resolve("en"), save: () => Promise.resolve() },
}));

it("saves a night shift, keeping the choice when saving fails", async () => {
  const save = jest
    .spyOn(specialistApi, "setAvailability")
    .mockRejectedValueOnce(new ApiError(0, "offline", {}))
    .mockResolvedValue(profile());
  await render(<HoursForm profile={profile()} />, { wrapper: LanguageProvider });

  await fireEvent(screen.getByRole("switch", { name: "Monday" }), "valueChange", true);
  await fireEvent.press(screen.getByRole("button", { name: "Set hours for Monday" }));
  await fireEvent.press(screen.getByRole("button", { name: "Start hour 22" }));
  await fireEvent.press(screen.getByRole("button", { name: "End hour 06" }));
  expect(screen.getByText("The end must be after the start, or turn on night work.")).toBeOnTheScreen();
  expect(screen.getByRole("button", { name: "Continue" })).toBeDisabled();

  await fireEvent(screen.getByRole("switch", { name: "Night work" }), "valueChange", true);
  await fireEvent.press(screen.getByRole("button", { name: "Done" }));
  await fireEvent.press(screen.getByRole("button", { name: "Continue" }));
  expect(screen.getByRole("alert")).toHaveTextContent("Can't reach the server.", { exact: false });
  expect(screen.getByText(/22:00 - 06:00 \+1/)).toBeOnTheScreen();

  await fireEvent.press(screen.getByRole("button", { name: "Continue" }));
  expect(save).toHaveBeenLastCalledWith([{ dayOfWeek: "monday", start: "22:00:00", end: "06:00:00" }]);
  expect(router.push).toHaveBeenCalledWith("/setup/notifications");
});
