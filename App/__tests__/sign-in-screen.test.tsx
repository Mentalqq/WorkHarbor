import { act, fireEvent, screen } from "@testing-library/react-native";
import SignIn from "../app/(auth)/sign-in";
import { client, session } from "../test-support/fixtures";
import { renderApp, storeLanguage } from "../test-support/render";
import { router } from "../test-support/router";
import { fail, ok, serve } from "../test-support/server";

it("signs in with Google and moves on after showing the confirmation", async () => {
  storeLanguage("en");
  const server = serve({ "POST /api/auth/external": ok({ ...session("new"), user: client }) });
  await renderApp(<SignIn />);

  await fireEvent.press(await screen.findByRole("button", { name: "Continue with Google" }));

  expect(server.to("POST /api/auth/external")[0]?.body).toMatchObject({ provider: "google" });
  expect(screen.getByRole("button", { name: "Continue with Apple" })).toBeDisabled();
  await act(() => new Promise((resolve) => setTimeout(resolve, 700)));
  expect(router.replace).toHaveBeenCalledWith("/search");
});

it("shows the failure and lets the user try again", async () => {
  storeLanguage("en");
  serve({ "POST /api/auth/external": fail(500) });
  await renderApp(<SignIn />);

  await fireEvent.press(await screen.findByRole("button", { name: "Continue with Apple" }));

  expect(await screen.findByRole("alert")).toHaveTextContent("Something went wrong. Please try again.");
  expect(screen.getByRole("button", { name: "Continue with Apple" })).toBeEnabled();
  expect(router.replace).not.toHaveBeenCalled();
});

it("opens the phone step, and changes language from the pill", async () => {
  storeLanguage("en");
  serve({});
  await renderApp(<SignIn />);

  await fireEvent.press(await screen.findByRole("button", { name: "Continue with phone number" }));
  expect(router.push).toHaveBeenCalledWith("/(auth)/phone");

  await fireEvent.press(screen.getByRole("button", { name: "Language" }));
  await fireEvent.press(screen.getByRole("button", { name: /العربية/ }));

  expect(screen.getByRole("button", { name: "المتابعة برقم الهاتف" })).toBeOnTheScreen();
});
