import { randomUUID } from "expo-crypto";
import { useCallback, useRef, useState } from "react";
import { ApiError } from "../lib/http";
import { highestSequence, mergeMessages, stillOutgoing, type Outgoing } from "../lib/chat";
import { conversationsApi, MESSAGE_LIMIT, type Message } from "../lib/conversations-api";
import { usePolling } from "./use-polling";

const POLL_MS = 4_000;

type Thread = { messages: Message[]; otherReadSequence: number; canSend: boolean; hasOlder: boolean };

export function useChat(bookingId: string) {
  const [thread, setThread] = useState<Thread | null>(null);
  const [outgoing, setOutgoing] = useState<Outgoing[]>([]);
  const [loadError, setLoadError] = useState<unknown>(null);
  const [olderError, setOlderError] = useState<unknown>(null);
  // Only fetched messages move the cursor: a sent one may be numbered past messages not fetched yet.
  const cursor = useRef<number | undefined>(undefined);
  const readSent = useRef(0);
  const polling = useRef(false);
  const loadingOlder = useRef(false);

  const poll = useCallback(async () => {
    if (polling.current) return;
    polling.current = true;
    try {
      const after = cursor.current;
      const page = await conversationsApi.messages(bookingId, { after });
      cursor.current = highestSequence(page.items) ?? after;
      setThread((current) => ({
        messages: mergeMessages(current?.messages ?? [], page.items),
        otherReadSequence: page.otherReadSequence,
        canSend: page.canSend,
        // Only the first page, newest first, says whether anything older exists.
        hasOlder: current && after !== undefined ? current.hasOlder : page.items.length === MESSAGE_LIMIT,
      }));
      setLoadError(null);

      const seen = highestSequence(page.items.filter((message) => !message.isMine)) ?? 0;
      if (seen > readSent.current) {
        await conversationsApi.markRead(bookingId, seen);
        readSent.current = seen;
      }
    } catch (error) {
      setLoadError(error);
    } finally {
      polling.current = false;
    }
  }, [bookingId]);

  usePolling(poll, POLL_MS);

  async function loadOlder() {
    const oldest = thread?.messages[0]?.sequence;
    if (!thread?.hasOlder || oldest === undefined || loadingOlder.current) return;
    loadingOlder.current = true;
    setOlderError(null);
    try {
      const page = await conversationsApi.messages(bookingId, { before: oldest });
      setThread((current) =>
        current
          ? {
              ...current,
              messages: mergeMessages(current.messages, page.items),
              hasOlder: page.items.length === MESSAGE_LIMIT,
            }
          : current,
      );
    } catch (error) {
      setOlderError(error);
    } finally {
      loadingOlder.current = false;
    }
  }

  async function deliver(clientMessageId: string, body: string) {
    try {
      const message = await conversationsApi.send(bookingId, clientMessageId, body);
      setThread((current) =>
        current ? { ...current, messages: mergeMessages(current.messages, [message]) } : current,
      );
      setOutgoing((items) => items.filter((item) => item.clientMessageId !== clientMessageId));
    } catch (error) {
      setOutgoing((items) =>
        items.map((item) => (item.clientMessageId === clientMessageId ? { ...item, failed: true } : item)),
      );
      if (error instanceof ApiError && error.status === 409) void poll();
    }
  }

  function send(body: string) {
    const clientMessageId = randomUUID();
    setOutgoing((items) => [...items, { clientMessageId, body, failed: false }]);
    void deliver(clientMessageId, body);
  }

  function retry(clientMessageId: string) {
    const item = outgoing.find((candidate) => candidate.clientMessageId === clientMessageId);
    if (!item?.failed) return;
    setOutgoing((items) => items.map((other) => (other === item ? { ...item, failed: false } : other)));
    void deliver(item.clientMessageId, item.body);
  }

  return {
    thread,
    outgoing: stillOutgoing(outgoing, thread?.messages ?? []),
    loadError,
    olderError,
    loadOlder,
    send,
    retry,
    reload: () => void poll(),
  };
}
