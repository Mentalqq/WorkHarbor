import { fireEvent, screen, waitFor } from "@testing-library/react-native";
import OnboardingLayout from "../app/(onboarding)/_layout";
import AuthLayout from "../app/(auth)/_layout";
import TabsLayout from "../app/(tabs)/_layout";
import BookingLayout from "../app/booking/_layout";
import NotificationSettings from "../app/notifications";
import SetupLayout from "../app/setup/_layout";
import type { CurrentUserResponse } from "../lib/account-types";
import { client, specialist, user } from "../test-support/fixtures";
import { renderApp, serveAs, storeLanguage } from "../test-support/render";
import { ok, serve } from "../test-support/server";

const layouts = { onboarding: OnboardingLayout, tabs: TabsLayout, booking: BookingLayout, setup: SetupLayout };

it.each(["onboarding", "tabs", "booking", "setup", "notifications"] as const)(
  "keeps a signed-out visitor out of %s",
  async (name) => {
    const Layout = name === "notifications" ? NotificationSettings : layouts[name];
    storeLanguage("en");
    serve({});
    await renderApp(<Layout />);

    expect(await screen.findByText("redirect:/(auth)/sign-in")).toBeOnTheScreen();
  },
);

it.each<[keyof typeof layouts, CurrentUserResponse, string]>([
  ["tabs", user, "redirect:/(onboarding)/location"],
  ["booking", user, "redirect:/(onboarding)/location"],
  ["setup", user, "redirect:/(onboarding)/location"],
  ["setup", client, "redirect:/search"],
  ["setup", specialist, "navigator"],
  ["booking", client, "navigator"],
  ["onboarding", user, "navigator"],
])("%s shows %s what fits their registration", async (name, current, expected) => {
  const Layout = layouts[name];
  serveAs(current);
  await renderApp(<Layout />);

  expect(await screen.findByText(expected)).toBeOnTheScreen();
});

it("has no guard of its own for the sign-in screens", async () => {
  storeLanguage("en");
  serve({});
  await renderApp(<AuthLayout />);

  expect(await screen.findByText("navigator")).toBeOnTheScreen();
});

it("gives a client search, and shows the unread count", async () => {
  const server = serveAs(client, { "GET /api/conversations/unread-count": ok({ count: 2 }) });
  await renderApp(<TabsLayout />);

  expect(await screen.findByText("Messages (2)")).toBeOnTheScreen();
  expect(screen.getByText("Search")).toBeOnTheScreen();
  await fireEvent.press(screen.getByRole("button", { name: "focus a tab" }));
  await waitFor(() => expect(server.to("GET /api/conversations/unread-count").length).toBeGreaterThan(1));
});

it("gives a specialist no search tab", async () => {
  serveAs(specialist, { "GET /api/conversations/unread-count": ok({ count: 0 }) });
  await renderApp(<TabsLayout />);

  expect(await screen.findByText("Messages")).toBeOnTheScreen();
  expect(screen.queryByText("Search")).not.toBeOnTheScreen();
});
