import { fireEvent, render, screen, waitFor } from "@testing-library/react-native";
import RootLayout from "../app/_layout";
import Index from "../app/index";
import { client } from "../test-support/fixtures";
import { serveAs, renderApp, storeTokens, storeLanguage } from "../test-support/render";
import { secureStore } from "../test-support/secure-store";
import { fail, noContent, offline, ok, serve } from "../test-support/server";

jest.mock("@expo-google-fonts/manrope", () => ({ useFonts: () => [true, null] }));

it("shows retry instead of the sign-in screen when the server is unreachable", async () => {
  const server = serveAs(client, { "GET /api/users/me": offline });
  await render(<RootLayout />);

  expect(await screen.findByText(/Can't reach the server/)).toBeOnTheScreen();
  expect(screen.queryByText("navigator")).not.toBeOnTheScreen();

  server.routes["GET /api/users/me"] = ok(client);
  await fireEvent.press(screen.getByRole("button", { name: "Try again" }));

  expect(await screen.findByText("navigator")).toBeOnTheScreen();
  expect(screen.queryByText(/Can't reach the server/)).not.toBeOnTheScreen();
});

it("can sign out from the unreachable screen", async () => {
  serveAs(client, { "GET /api/users/me": fail(503), "POST /api/auth/logout": noContent });
  await render(<RootLayout />);

  await fireEvent.press(await screen.findByRole("button", { name: "Sign out" }));

  expect(await screen.findByText("navigator")).toBeOnTheScreen();
  expect(secureStore.has("workharbor.refreshToken")).toBe(false);
});

it("says it in Arabic too", async () => {
  storeTokens();
  storeLanguage("ar");
  serve({ "GET /api/users/me": offline });
  await render(<RootLayout />);

  expect(await screen.findByRole("button", { name: "تسجيل الخروج" })).toBeOnTheScreen();
});

it.each([
  ["a signed-in client", ok(client), "redirect:/search"],
  ["nobody", fail(401), "redirect:/(auth)/sign-in"],
])("sends %s on from the start route", async (_name, me, target) => {
  serveAs(client, { "GET /api/users/me": me, "POST /api/auth/refresh": fail(401) });
  await renderApp(<Index />);

  await waitFor(() => expect(screen.getByText(target)).toBeOnTheScreen());
});

it("does not redirect to sign-in from the start route while unreachable", async () => {
  const server = serveAs(client, { "GET /api/users/me": offline });
  await renderApp(<Index />);
  await waitFor(() => expect(server.calls).toHaveLength(1));

  expect(screen.queryByText(/^redirect:/)).not.toBeOnTheScreen();
});
