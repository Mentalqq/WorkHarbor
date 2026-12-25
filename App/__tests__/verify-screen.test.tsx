import { fireEvent, screen, waitFor } from "@testing-library/react-native";
import VerifyStep from "../app/(auth)/verify";
import { session, user } from "../test-support/fixtures";
import { renderApp, storeLanguage } from "../test-support/render";
import { router, setParams } from "../test-support/router";
import { fail, ok, serve, type Routes } from "../test-support/server";

const fresh = { ...user, provider: "phone" as const, fullName: null, role: null };

async function open(routes: Routes) {
  storeLanguage("en");
  setParams({ fullName: "Mona Adel", dial: "+20", national: "01001234567" });
  const server = serve(routes);
  await renderApp(<VerifyStep />);
  await screen.findByLabelText("Enter the code");
  return server;
}

const enter = (code: string) => fireEvent.changeText(screen.getByLabelText("Enter the code"), code);

it("goes back to the phone step without a number to verify", async () => {
  storeLanguage("en");
  serve({});
  await renderApp(<VerifyStep />);

  expect(await screen.findByText("redirect:/(auth)/phone")).toBeOnTheScreen();
});

it("clears a wrong code and says so", async () => {
  const server = await open({ "POST /api/auth/phone/verify": fail(400) });

  await enter("12345");
  expect(server.calls).toEqual([]);
  await enter("111111");

  expect(await screen.findByText("That code didn't work. Try again.")).toBeOnTheScreen();
  expect(screen.getByLabelText("Enter the code")).toHaveDisplayValue("");
  expect(screen.queryByRole("alert")).not.toBeOnTheScreen();
});

it("shows other failures in the banner", async () => {
  await open({ "POST /api/auth/phone/verify": fail(500) });

  await enter("111111");

  expect(await screen.findByRole("alert")).toHaveTextContent("Something went wrong. Please try again.");
});

it("verifies on the sixth digit, saves the name, and after a role moves to the address", async () => {
  const server = await open({
    "POST /api/auth/phone/verify": ok({ ...session("new"), user: fresh }),
    "PUT /api/users/me/profile": ok({ ...fresh, fullName: "Mona Adel" }),
    "PUT /api/users/me/role": ok({ ...fresh, fullName: "Mona Adel", role: "specialist" }),
  });

  await enter("123456");
  expect(await screen.findByText("Code verified")).toBeOnTheScreen();
  expect(server.to("POST /api/auth/phone/verify")[0]?.body).toEqual({ phone: "+201001234567", code: "123456" });
  await waitFor(() => expect(server.to("PUT /api/users/me/profile")).toHaveLength(1));
  await fireEvent.press(screen.getByRole("radio", { name: /I'm a specialist/ }));
  await fireEvent.press(screen.getByRole("button", { name: "Continue" }));

  await waitFor(() => expect(router.push).toHaveBeenCalledWith("/(onboarding)/location"));
  expect(server.to("PUT /api/users/me/role")[0]?.body).toEqual({ role: "specialist" });
  expect(server.to("PUT /api/users/me/profile")).toHaveLength(1);
});

it("saves the name again on continue when the first save failed", async () => {
  const server = await open({
    "POST /api/auth/phone/verify": ok({ ...session("new"), user: fresh }),
    "PUT /api/users/me/profile": fail(500),
    "PUT /api/users/me/role": ok({ ...fresh, role: "client" }),
  });

  await enter("123456");
  expect(await screen.findByRole("alert")).toHaveTextContent("Something went wrong. Please try again.");
  server.routes["PUT /api/users/me/profile"] = ok({ ...fresh, fullName: "Mona Adel" });
  await fireEvent.press(screen.getByRole("radio", { name: /I need help/ }));
  await fireEvent.press(screen.getByRole("button", { name: "Continue" }));

  await waitFor(() => expect(router.push).toHaveBeenCalled());
  expect(server.to("PUT /api/users/me/profile").map((call) => call.body)).toEqual([
    { fullName: "Mona Adel" },
    { fullName: "Mona Adel" },
  ]);
});
