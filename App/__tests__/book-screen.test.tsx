import { fireEvent, screen, waitFor } from "@testing-library/react-native";
import BookRoute from "../app/specialist/[id]/book";
import { addDays, dayKeyInZone } from "../lib/dates";
import { booking, client, publicProfile } from "../test-support/fixtures";
import { renderApp, serveAs } from "../test-support/render";
import { router, setParams } from "../test-support/router";
import { fail, ok, type Routes } from "../test-support/server";

const day = addDays(dayKeyInZone(new Date(), "UTC"), 1);
const freeTimes = ok({
  timeZoneId: "UTC",
  days: [{ date: day, intervals: [{ start: `${day}T09:00:00Z`, end: `${day}T10:00:00Z` }] }],
});

async function open(routes: Routes = {}) {
  setParams({ id: "specialist-1" });
  const server = serveAs(client, {
    "GET /api/specialists/specialist-1": ok({ ...publicProfile, timeZoneId: "UTC" }),
    "GET /api/bookings/free-times": freeTimes,
    ...routes,
  });
  await renderApp(<BookRoute />);
  return server;
}

it("sends the chosen service, time and note, then opens the booking", async () => {
  const server = await open({ "POST /api/bookings": ok(booking({ id: "booking-9" })) });

  expect(await screen.findByRole("button", { name: "Send request" })).toBeDisabled();
  await fireEvent.press(await screen.findByRole("button", { name: "09:30" }));
  await fireEvent.changeText(screen.getByLabelText("Note (optional)"), "  Leaking tap ");
  await fireEvent.press(screen.getByRole("button", { name: "Send request" }));

  await waitFor(() => expect(router.replace).toHaveBeenCalledWith("/booking/booking-9"));
  expect(server.to("POST /api/bookings")[0]?.body).toEqual({
    specialistId: "specialist-1",
    serviceId: "service-1",
    startsAt: `${day}T09:30:00.000Z`,
    note: "Leaking tap",
  });
});

it("says a time was taken and shows what is left", async () => {
  const server = await open({ "POST /api/bookings": fail(409) });

  await fireEvent.press(await screen.findByRole("button", { name: "09:30" }));
  server.routes["GET /api/bookings/free-times"] = ok({ timeZoneId: "UTC", days: [] });
  await fireEvent.press(screen.getByRole("button", { name: "Send request" }));

  expect(await screen.findByRole("alert")).toHaveTextContent("That time was just taken. Pick another one.");
  expect(screen.getByText("No free times on this day.")).toBeOnTheScreen();
});

it("keeps the form when the free times fail, and retries them", async () => {
  const server = await open({ "GET /api/bookings/free-times": fail(500) });

  expect(await screen.findByRole("alert")).toBeOnTheScreen();
  server.routes["GET /api/bookings/free-times"] = freeTimes;
  await fireEvent.press(screen.getByRole("button", { name: "Try again" }));

  expect(await screen.findByRole("button", { name: "09:00" })).toBeOnTheScreen();
});

it("moves between weeks", async () => {
  const server = await open();
  await screen.findByRole("button", { name: "09:00" });

  await fireEvent.press(screen.getByRole("button", { name: "Later" }));

  await waitFor(() => expect(server.to("GET /api/bookings/free-times").at(-1)?.query).toContain(addDays(day, 6)));
});

it("retries a profile that did not load", async () => {
  const server = await open({ "GET /api/specialists/specialist-1": fail(500) });

  const retry = await screen.findByRole("button", { name: "Try again" });
  server.routes["GET /api/specialists/specialist-1"] = ok(publicProfile);
  await fireEvent.press(retry);

  expect(await screen.findByRole("button", { name: "Send request" })).toBeOnTheScreen();
});
