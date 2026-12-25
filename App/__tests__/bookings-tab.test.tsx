import { fireEvent, screen } from "@testing-library/react-native";
import BookingsTab from "../app/(tabs)/bookings";
import { booking, client, specialist } from "../test-support/fixtures";
import { renderApp, serveAs } from "../test-support/render";
import { router } from "../test-support/router";
import { fail, ok, page } from "../test-support/server";
import { profile } from "../test-support/specialist-fixtures";

it("lists a client's requests and past bookings, and opens one", async () => {
  const server = serveAs(client, { "GET /api/bookings": page([booking()]) });
  await renderApp(<BookingsTab />);

  expect(await screen.findByText("Waiting for confirmation")).toBeOnTheScreen();
  expect(server.to("GET /api/bookings")[0]?.query).toBe("as=client&group=requests&page=1&pageSize=20");
  await fireEvent.press(screen.getByRole("button", { name: /Mona Adel/ }));
  expect(router.push).toHaveBeenCalledWith("/booking/booking-1");

  server.routes["GET /api/bookings"] = page([booking({ status: "notstarted" })]);
  await fireEvent.press(screen.getByRole("tab", { name: "Past" }));

  expect(await screen.findByText("Not started")).toBeOnTheScreen();
  expect(server.to("GET /api/bookings").at(-1)?.query).toContain("group=past");
});

it("asks as the specialist and shows that setup is unfinished", async () => {
  const server = serveAs(specialist, {
    "GET /api/bookings": page([]),
    "GET /api/specialists/me": ok(profile()),
  });
  await renderApp(<BookingsTab />);

  expect(await screen.findByText("No bookings yet")).toBeOnTheScreen();
  expect(server.to("GET /api/bookings")[0]?.query).toContain("as=specialist");
  await fireEvent.press(await screen.findByRole("button", { name: "Continue setup" }));
  expect(router.push).toHaveBeenCalledWith("/setup");
});

it("hides the setup card for a live profile", async () => {
  serveAs(specialist, {
    "GET /api/bookings": page([]),
    "GET /api/specialists/me": ok(profile({ status: "live" })),
  });
  await renderApp(<BookingsTab />);

  await screen.findByText("No bookings yet");

  expect(screen.queryByText("Finish setup")).not.toBeOnTheScreen();
});

it("shows an error instead of an empty list, and recovers on retry", async () => {
  const server = serveAs(client, { "GET /api/bookings": fail(500) });
  await renderApp(<BookingsTab />);

  expect(await screen.findByRole("alert")).toBeOnTheScreen();
  expect(screen.queryByText("No bookings yet")).not.toBeOnTheScreen();

  server.routes["GET /api/bookings"] = page([]);
  await fireEvent.press(screen.getByRole("button", { name: "Try again" }));

  expect(await screen.findByText("No bookings yet")).toBeOnTheScreen();
});
