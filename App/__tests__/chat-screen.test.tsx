import { fireEvent, screen, waitFor } from "@testing-library/react-native";
import ChatRoute from "../app/chat/[bookingId]";
import type { Message } from "../lib/conversations-api";
import { booking, client } from "../test-support/fixtures";
import { renderApp, serveAs } from "../test-support/render";
import { router, setParams } from "../test-support/router";
import { fail, noContent, offline, ok, type Routes } from "../test-support/server";

const messages = "GET /api/conversations/booking-1/messages";
const send = "POST /api/conversations/booking-1/messages";

function message(sequence: number, changes: Partial<Message> = {}): Message {
  return {
    id: `message-${sequence}`,
    clientMessageId: `other-${sequence}`,
    sequence,
    body: `body ${sequence}`,
    sentAt: "2026-06-02T09:00:00Z",
    isMine: false,
    ...changes,
  };
}

const thread = (items: Message[], canSend = true, otherReadSequence = 0) => ok({ items, canSend, otherReadSequence });

async function open(routes: Routes) {
  setParams({ bookingId: "booking-1" });
  const server = serveAs(client, {
    "GET /api/bookings/booking-1": ok(booking()),
    "PUT /api/conversations/booking-1/read": noContent,
    [messages]: thread([]),
    ...routes,
  });
  await renderApp(<ChatRoute />);
  return server;
}

async function write(text: string) {
  await fireEvent.changeText(await screen.findByLabelText("Write a message"), text);
  await fireEvent.press(screen.getByRole("button", { name: "Send" }));
}

it("names the other side, marks what was read and links to the booking", async () => {
  const server = await open({ [messages]: thread([message(1), message(2, { isMine: true })], true, 2) });

  expect(await screen.findByRole("header", { name: "Mona Adel" })).toBeOnTheScreen();
  expect(screen.getByText(/· Read/)).toBeOnTheScreen();
  await waitFor(() => expect(server.to("PUT /api/conversations/booking-1/read")[0]?.body).toEqual({ sequence: 1 }));

  await fireEvent.press(screen.getByRole("link", { name: "View booking" }));
  expect(router.push).toHaveBeenCalledWith("/booking/booking-1");
  await fireEvent.press(screen.getByRole("button", { name: "Back" }));
  expect(router.replace).toHaveBeenCalledWith("/search");
});

it("sends a message once, without blank text", async () => {
  const server = await open({
    [send]: (call) => ok(message(1, { isMine: true, body: "hello", clientMessageId: (call.body as Message).clientMessageId })),
  });

  await fireEvent.changeText(await screen.findByLabelText("Write a message"), "   ");
  expect(screen.getByRole("button", { name: "Send" })).toBeDisabled();
  await write(" hello ");

  expect(await screen.findByText(/· Sent/)).toBeOnTheScreen();
  expect(server.to(send)).toHaveLength(1);
  expect(server.to(send)[0]?.body).toMatchObject({ body: "hello" });
});

it("keeps a failed message and retries it with the same id", async () => {
  const server = await open({ [send]: offline });

  await write("hello");
  expect(await screen.findByText("Not delivered")).toBeOnTheScreen();

  server.routes[send] = (call) =>
    ok(message(1, { isMine: true, body: "hello", clientMessageId: (call.body as Message).clientMessageId }));
  await fireEvent.press(screen.getByRole("button", { name: "Retry" }));

  await waitFor(() => expect(screen.queryByText("Not delivered")).not.toBeOnTheScreen());
  const [first, second] = server.to(send);
  expect(second?.body).toEqual(first?.body);
});

it("closes the composer when the server says the booking is closed", async () => {
  const server = await open({ [send]: fail(409) });
  await screen.findByLabelText("Write a message");

  server.routes[messages] = thread([], false);
  await write("hello");

  expect(await screen.findByText(/This booking is closed/)).toBeOnTheScreen();
  expect(screen.queryByLabelText("Write a message")).not.toBeOnTheScreen();
});

it("loads older messages at the top, offering retry when that fails", async () => {
  const newest = Array.from({ length: 50 }, (_, index) => message(index + 11));
  const server = await open({ [messages]: thread(newest) });
  await screen.findByText("body 60");

  server.routes[messages] = fail(500);
  await fireEvent(screen.getByText("body 60"), "endReached");
  const retry = await screen.findByRole("button", { name: "Try again" });
  server.routes[messages] = thread([message(10)]);
  await fireEvent.press(retry);

  await waitFor(() => expect(screen.queryByRole("button", { name: "Try again" })).not.toBeOnTheScreen());
  expect(server.to(messages).at(-1)?.query).toBe("before=11&limit=50");
});

it("says an unknown booking is not available, and retries", async () => {
  const server = await open({ [messages]: fail(404), "GET /api/bookings/booking-1": fail(404) });

  expect(await screen.findByRole("alert")).toHaveTextContent("This booking isn't available.");
  expect(screen.getByRole("header", { name: "Messages" })).toBeOnTheScreen();
  server.routes[messages] = thread([]);
  await fireEvent.press(screen.getByRole("button", { name: "Try again" }));

  expect(await screen.findByText("No messages yet. Say hello.")).toBeOnTheScreen();
});
