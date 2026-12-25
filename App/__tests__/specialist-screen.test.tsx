import { fireEvent, screen } from "@testing-library/react-native";
import SpecialistRoute from "../app/specialist/[id]/index";
import { client, publicProfile, specialist, trades } from "../test-support/fixtures";
import { renderApp, serveAs } from "../test-support/render";
import { router, setParams } from "../test-support/router";
import { fail, noContent, ok, type Route } from "../test-support/server";

async function open(route: Route, user = client) {
  setParams({ id: "specialist-1" });
  const server = serveAs(user, {
    "GET /api/specialists/specialist-1": route,
    "GET /api/specialists/me": fail(404),
    "GET /api/trades": ok(trades),
    "PUT /api/specialists/specialist-1/saved": noContent,
  });
  await renderApp(<SpecialistRoute />);
  return server;
}

it("shows the public profile, with a night shift and its payment methods", async () => {
  await open(ok(publicProfile));

  expect(await screen.findByText("Fifteen years of plumbing")).toBeOnTheScreen();
  expect(screen.getByText(/22:00 - 06:00 \+1/)).toBeOnTheScreen();
  expect(screen.getByText(/150.EGP/)).toBeOnTheScreen();
  expect(screen.getByText("Cash")).toBeOnTheScreen();
  expect(screen.getByText("In-app")).toBeOnTheScreen();
  expect(await screen.findByText("Plumbing")).toBeOnTheScreen();
  expect(screen.getByLabelText("Photo of Mona Adel")).toBeOnTheScreen();

  await fireEvent.press(screen.getByRole("button", { name: "Book" }));
  expect(router.push).toHaveBeenCalledWith("/specialist/specialist-1/book");
  await fireEvent.press(screen.getByRole("button", { name: "Save Mona Adel" }));
  expect(await screen.findByRole("button", { name: "Remove Mona Adel from saved" })).toBeOnTheScreen();
});

it("cannot be booked without weekly hours", async () => {
  await open(ok({ ...publicProfile, availability: [], bio: null, photos: [] }));

  expect(await screen.findByText("No weekly hours yet, so a time can't be booked.")).toBeOnTheScreen();
  expect(screen.getByRole("button", { name: "Book" })).toBeDisabled();
});

it("offers no booking to a specialist", async () => {
  await open(ok(publicProfile), specialist);

  await screen.findByText("Fifteen years of plumbing");

  expect(screen.queryByRole("button", { name: "Book" })).not.toBeOnTheScreen();
});

it("says a hidden profile is not available, and retries", async () => {
  const server = await open(fail(404));

  expect(await screen.findByRole("alert")).toHaveTextContent("This profile isn't available.");
  server.routes["GET /api/specialists/specialist-1"] = ok(publicProfile);
  await fireEvent.press(screen.getByRole("button", { name: "Try again" }));

  expect(await screen.findByText("Fifteen years of plumbing")).toBeOnTheScreen();
});
