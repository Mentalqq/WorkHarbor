import { fireEvent, screen, waitFor } from "@testing-library/react-native";
import SettingsTab from "../app/(tabs)/settings";
import { LanguageSync } from "../components/LanguageSync";
import { client } from "../test-support/fixtures";
import { renderApp, serveAs } from "../test-support/render";
import { ok } from "../test-support/server";

it("takes the account's language on sign-in, then sends later changes back", async () => {
  const server = serveAs(
    { ...client, language: "ar" },
    { "PUT /api/users/me/language": ok({ ...client, language: "en" }) },
  );
  await renderApp(
    <>
      <LanguageSync />
      <SettingsTab />
    </>,
  );

  expect(await screen.findByRole("header", { name: "الإعدادات" })).toBeOnTheScreen();
  expect(server.to("PUT /api/users/me/language")).toEqual([]);

  await fireEvent.press(screen.getByRole("button", { name: /اللغة/ }));
  await fireEvent.press(screen.getByRole("button", { name: /English/ }));

  await waitFor(() => expect(server.to("PUT /api/users/me/language")[0]?.body).toEqual({ language: "en" }));
  expect(screen.getByRole("header", { name: "Settings" })).toBeOnTheScreen();
});
