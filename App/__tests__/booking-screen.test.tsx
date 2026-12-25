import { act, fireEvent, screen, waitFor } from "@testing-library/react-native";
import BookingRoute from "../app/booking/[id]";
import type { Booking } from "../lib/bookings-api";
import { booking, client, specialist } from "../test-support/fixtures";
import { renderApp, serveAs } from "../test-support/render";
import { router, setParams } from "../test-support/router";
import { fail, noContent, ok, type Routes } from "../test-support/server";
import { profile } from "../test-support/specialist-fixtures";

const get = "GET /api/bookings/booking-1";
const post = (action: string) => `POST /api/bookings/booking-1/${action}`;
const mine = (changes: Partial<Booking> = {}) => booking({ myRole: "specialist", ...changes });

async function open(current: Booking, routes: Routes = {}) {
  setParams({ id: "booking-1" });
  const server = serveAs(current.myRole === "client" ? client : specialist, {
    "GET /api/specialists/me": ok(profile({ status: "live" })),
    [get]: ok(current),
    ...routes,
  });
  await renderApp(<BookingRoute />);
  await screen.findByRole("header", { name: "Booking" });
  return server;
}

const press = (name: string) => fireEvent.press(screen.getByRole("button", { name }));
// The sheet's confirm button carries the same label as the button that opened it.
function confirm(name: string) {
  const button = screen.getAllByRole("button", { name }).at(-1);
  if (!button) throw new Error(`No button: ${name}`);
  return fireEvent.press(button);
}

it("shows a held booking and hides the address from the specialist until accepted", async () => {
  await open(mine({ note: "Second floor" }));

  expect(screen.getByText("The address is shown after you accept.")).toBeOnTheScreen();
  expect(screen.getByText("Second floor")).toBeOnTheScreen();
  expect(screen.getByText(/Expires at/)).toBeOnTheScreen();
  await press("Messages");
  expect(router.push).toHaveBeenCalledWith("/chat/booking-1");
  await press("Back");
  expect(router.replace).toHaveBeenCalledWith("/bookings");
});

it("accepts only a sensible duration and price", async () => {
  const server = await open(mine(), { [post("accept")]: noContent });

  await press("Accept");
  await fireEvent.changeText(screen.getByLabelText("Hours"), "0");
  await fireEvent.changeText(screen.getByLabelText("Minutes"), "10");
  expect(screen.getByText("The job must last from 15 minutes to 24 hours.")).toBeOnTheScreen();
  await fireEvent.changeText(screen.getByLabelText("Hours"), "1.5");
  expect(screen.getByText("The job must last from 15 minutes to 24 hours.")).toBeOnTheScreen();
  await fireEvent.changeText(screen.getByLabelText("Hours"), "2");
  await fireEvent.changeText(screen.getByLabelText("Price (EGP)"), "0");
  expect(screen.getByText("Enter a price above 0, with up to 2 decimals.")).toBeOnTheScreen();
  expect(screen.getAllByRole("button", { name: "Accept" }).at(-1)).toBeDisabled();
  await fireEvent.changeText(screen.getByLabelText("Price (EGP)"), "300.5");

  server.routes[get] = ok(mine({ status: "confirmed", canStart: true, address: "12 Tahrir Street" }));
  await confirm("Accept");

  expect(await screen.findByText("12 Tahrir Street")).toBeOnTheScreen();
  expect(server.to(post("accept"))[0]?.body).toEqual({ durationMinutes: 130, price: 300.5 });
  expect(screen.queryByLabelText("Hours")).not.toBeOnTheScreen();
});

it("declines after confirmation, and can keep the request instead", async () => {
  const server = await open(mine(), { [post("decline")]: noContent });

  await press("Decline");
  await press("Keep request");
  expect(screen.queryByText("Decline this request?")).not.toBeOnTheScreen();
  expect(server.to(post("decline"))).toEqual([]);

  await press("Decline");
  server.routes[get] = ok(mine({ status: "declined" }));
  await confirm("Decline");

  expect(await screen.findByText("Declined")).toBeOnTheScreen();
  expect(server.to(post("decline"))).toHaveLength(1);
});

it.each([
  ["client", "held", "Withdraw request", "Keep request"],
  ["client", "confirmed", "Cancel job", "Keep job"],
] as const)("lets the %s of a %s booking cancel or keep it", async (myRole, status, action, keep) => {
  const server = await open(booking({ myRole, status }), { [post("cancel")]: noContent });

  await press(action);
  await press(keep);
  expect(server.to(post("cancel"))).toEqual([]);

  await press(action);
  server.routes[get] = ok(booking({ status: "cancelledbyclient" }));
  await confirm(action);

  expect(await screen.findByText("Cancelled by the client")).toBeOnTheScreen();
  expect(server.to(post("cancel"))).toHaveLength(1);
});

it("says the booking changed after a 409 that changed it", async () => {
  const server = await open(mine(), { [post("decline")]: fail(409) });

  await press("Decline");
  server.routes[get] = ok(mine({ status: "cancelledbyclient" }));
  await confirm("Decline");

  expect(await screen.findByText("That couldn't be done because the booking changed. Here is the latest.")).toBeOnTheScreen();
});

it("says the action is not possible after a 409 that changed nothing", async () => {
  await open(mine({ status: "confirmed", canStart: true }), { [post("start")]: fail(409) });

  await press("Start job");

  expect(await screen.findByText(/That isn't possible now/)).toBeOnTheScreen();
});

it("keeps the sheet and shows other failures in it", async () => {
  await open(mine(), { [post("decline")]: fail(500) });

  await press("Decline");
  await confirm("Decline");

  expect(await screen.findByRole("alert")).toHaveTextContent("Something went wrong. Please try again.");
  expect(screen.getByText("Decline this request?")).toBeOnTheScreen();
});

it("completes a job in progress", async () => {
  const server = await open(mine({ status: "inprogress" }), { [post("complete")]: noContent });

  server.routes[get] = ok(mine({ status: "done" }));
  await press("Complete job");

  expect(await screen.findByText("Done")).toBeOnTheScreen();
  expect(screen.queryByRole("button", { name: "Complete job" })).not.toBeOnTheScreen();
});

it("offers nothing on a job nobody started", async () => {
  await open(mine({ status: "notstarted", canMessage: false }));

  expect(screen.getByText("Not started")).toBeOnTheScreen();
  expect(screen.queryByRole("button", { name: /job|Accept|Decline/ })).not.toBeOnTheScreen();
});

describe("starting a confirmed job", () => {
  beforeEach(() => jest.useFakeTimers());
  afterEach(() => jest.useRealTimers());

  const minute = () => act(() => jest.advanceTimersByTimeAsync(60_000));

  it("waits, checking every minute, until the job can be started", async () => {
    const server = await open(mine({ status: "confirmed" }), { [post("start")]: noContent });

    expect(screen.getByRole("button", { name: "Start job" })).toBeDisabled();
    expect(screen.getByText("You can start from 2 hours before the job, when no other job is in progress.")).toBeOnTheScreen();
    expect(server.to(get)).toHaveLength(1);

    server.routes[get] = ok(mine({ status: "confirmed", canStart: true }));
    await minute();

    expect(screen.getByRole("button", { name: "Start job" })).toBeEnabled();
    expect(screen.queryByText(/from 2 hours before/)).not.toBeOnTheScreen();
    await minute();
    expect(server.to(get)).toHaveLength(2);

    await press("Start job");
    await waitFor(() => expect(server.to(post("start"))).toHaveLength(1));
  });

  it("does not check for the client", async () => {
    const server = await open(booking({ status: "confirmed" }));

    await minute();

    expect(server.to(get)).toHaveLength(1);
  });
});

it("says a booking of someone else is not available, and retries", async () => {
  setParams({ id: "booking-1" });
  const server = serveAs(client, { [get]: fail(404) });
  await renderApp(<BookingRoute />);

  expect(await screen.findByRole("alert")).toHaveTextContent("This booking isn't available.");
  server.routes[get] = ok(booking());
  await press("Try again");

  expect(await screen.findByText("Waiting for confirmation")).toBeOnTheScreen();
});
