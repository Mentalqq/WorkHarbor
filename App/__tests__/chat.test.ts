import { act, renderHook } from "@testing-library/react-native";
import { useChat } from "../hooks/use-chat";
import { ApiError } from "../lib/http";
import { conversationsApi, type Message } from "../lib/conversations-api";

let mockFocused = true;
let mockIds = 0;

jest.mock("expo-router", () => ({
  useFocusEffect: (effect: () => void) => {
    const { useEffect } = jest.requireActual<typeof import("react")>("react");
    useEffect(() => (mockFocused ? effect() : undefined), [effect]);
  },
}));
jest.mock("expo-crypto", () => ({ randomUUID: () => `id-${++mockIds}` }));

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

const page = (items: Message[]) => ({ items, otherReadSequence: 0, canSend: true });
const wait = (ms: number) => act(() => jest.advanceTimersByTimeAsync(ms));

beforeEach(() => {
  jest.useFakeTimers();
  mockFocused = true;
  mockIds = 0;
  jest.spyOn(conversationsApi, "markRead").mockResolvedValue(undefined);
});

afterEach(() => jest.useRealTimers());

it("polls after the newest fetched message and keeps one copy of a sent one", async () => {
  const mine = message(3, { isMine: true, clientMessageId: "id-1" });
  const fetch = jest
    .spyOn(conversationsApi, "messages")
    .mockResolvedValueOnce(page([message(1)]))
    .mockResolvedValueOnce(page([message(2), mine]))
    .mockResolvedValue(page([]));
  jest.spyOn(conversationsApi, "send").mockResolvedValue(mine);
  const { result } = await renderHook(() => useChat("booking-1"));
  await wait(0);

  await act(async () => result.current.send("body 3"));
  await wait(4_000);
  await wait(4_000);

  expect(result.current.thread?.messages.map((item) => item.sequence)).toEqual([1, 2, 3]);
  expect(result.current.outgoing).toEqual([]);
  // The sent message (3) must not have moved the cursor past message 2.
  expect(fetch.mock.calls.map(([, cursor]) => cursor.after)).toEqual([undefined, 1, 3]);
  expect(conversationsApi.markRead).toHaveBeenNthCalledWith(1, "booking-1", 1);
  expect(conversationsApi.markRead).toHaveBeenNthCalledWith(2, "booking-1", 2);
});

it("keeps a failed message and retries it under the same id", async () => {
  jest.spyOn(conversationsApi, "messages").mockResolvedValue(page([]));
  const send = jest
    .spyOn(conversationsApi, "send")
    .mockRejectedValueOnce(new ApiError(0, "offline", {}))
    .mockResolvedValue(message(1, { isMine: true, clientMessageId: "id-1" }));
  const { result } = await renderHook(() => useChat("booking-1"));
  await wait(0);

  await act(async () => result.current.send("hello"));
  expect(result.current.outgoing).toEqual([{ clientMessageId: "id-1", body: "hello", failed: true }]);

  await act(async () => result.current.retry("id-1"));

  expect(send.mock.calls).toEqual([
    ["booking-1", "id-1", "hello"],
    ["booking-1", "id-1", "hello"],
  ]);
  expect(result.current.outgoing).toEqual([]);
});

it("never overlaps requests", async () => {
  const fetch = jest.spyOn(conversationsApi, "messages").mockReturnValue(new Promise(() => undefined));
  await renderHook(() => useChat("booking-1"));

  await wait(20_000);

  expect(fetch).toHaveBeenCalledTimes(1);
});

it("does not poll a screen that isn't focused", async () => {
  mockFocused = false;
  const fetch = jest.spyOn(conversationsApi, "messages").mockResolvedValue(page([]));
  await renderHook(() => useChat("booking-1"));

  await wait(20_000);

  expect(fetch).not.toHaveBeenCalled();
});
