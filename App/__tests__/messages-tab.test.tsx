import { fireEvent, screen } from "@testing-library/react-native";
import MessagesTab from "../app/(tabs)/messages";
import type { Conversation } from "../lib/conversations-api";
import { booking, client } from "../test-support/fixtures";
import { renderApp, serveAs } from "../test-support/render";
import { router } from "../test-support/router";
import { fail, page } from "../test-support/server";

const conversation: Conversation = {
  bookingId: "booking-1",
  otherParty: booking().otherParty,
  lastMessage: { body: "On my way", sentAt: "2026-06-02T09:00:00Z", isMine: false },
  unreadCount: 2,
};

it("marks unread conversations and my own last message, and opens a chat", async () => {
  serveAs(client, {
    "GET /api/conversations": page([
      conversation,
      { ...conversation, bookingId: "booking-2", unreadCount: 0, lastMessage: { ...conversation.lastMessage, isMine: true } },
    ]),
  });
  await renderApp(<MessagesTab />);

  expect(await screen.findByText("On my way")).toBeOnTheScreen();
  expect(screen.getByText("You: On my way")).toBeOnTheScreen();
  expect(screen.getAllByLabelText("Unread")).toHaveLength(1);

  await fireEvent.press(screen.getByRole("button", { name: /You: On my way/ }));
  expect(router.push).toHaveBeenCalledWith("/chat/booking-2");
});

it("tells no messages apart from a failed load", async () => {
  const server = serveAs(client, { "GET /api/conversations": fail(500) });
  await renderApp(<MessagesTab />);

  expect(await screen.findByRole("alert")).toBeOnTheScreen();
  server.routes["GET /api/conversations"] = page([]);
  await fireEvent.press(screen.getByRole("button", { name: "Try again" }));

  expect(await screen.findByText("No messages yet")).toBeOnTheScreen();
});
