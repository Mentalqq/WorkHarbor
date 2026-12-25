import { fireEvent, screen } from "@testing-library/react-native";
import PhoneStep from "../app/(auth)/phone";
import { renderApp, storeLanguage } from "../test-support/render";
import { router } from "../test-support/router";
import { fail, noContent, serve, type Route } from "../test-support/server";

async function open(otp: Route) {
  storeLanguage("en");
  const server = serve({ "POST /api/auth/phone/otp": otp });
  await renderApp(<PhoneStep />);
  await screen.findByRole("button", { name: "Continue" });
  return server;
}

async function fill(name: string, number: string) {
  await fireEvent.changeText(screen.getByLabelText("Full name"), name);
  await fireEvent.changeText(screen.getByLabelText("Phone number"), number);
  await fireEvent.press(screen.getByRole("button", { name: "Continue" }));
}

it("asks for both fields before sending anything", async () => {
  const server = await open(noContent);

  await fill("   ", "");

  expect(screen.getByText("Enter your full name.")).toBeOnTheScreen();
  expect(screen.getByText("Enter a valid phone number.")).toBeOnTheScreen();
  expect(server.calls).toEqual([]);
});

it("sends the code to the number of the chosen country and goes to verify", async () => {
  const server = await open(noContent);

  await fireEvent.press(screen.getByRole("button", { name: "Country code" }));
  await fireEvent.changeText(screen.getByLabelText("Search"), "ukr");
  await fireEvent.press(screen.getByRole("button", { name: /Ukraine/ }));
  await fill(" Mona Adel ", "050 123 4567".replace(/ /g, ""));

  expect(server.to("POST /api/auth/phone/otp")[0]?.body).toEqual({ phone: "+380501234567" });
  expect(router.push).toHaveBeenCalledWith({
    pathname: "/(auth)/verify",
    params: { fullName: "Mona Adel", dial: "+380", national: "0501234567" },
  });
});

it("shows the server's message under the field it is about", async () => {
  await open(fail(400, "Invalid", { Phone: ["This number cannot get codes."] }));

  await fill("Mona", "1001234567");

  expect(await screen.findByText("This number cannot get codes.")).toBeOnTheScreen();
  expect(router.push).not.toHaveBeenCalled();
});
