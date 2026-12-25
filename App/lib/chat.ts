import type { Message } from "./conversations-api";

export type Outgoing = { clientMessageId: string; body: string; failed: boolean };

export function mergeMessages(current: readonly Message[], incoming: readonly Message[]): Message[] {
  const bySequence = new Map(current.map((message) => [message.sequence, message]));
  for (const message of incoming) bySequence.set(message.sequence, message);
  return [...bySequence.values()].sort((a, b) => a.sequence - b.sequence);
}

// A send whose answer was lost shows up in a poll; its outgoing copy must then disappear.
export function stillOutgoing(outgoing: readonly Outgoing[], messages: readonly Message[]): Outgoing[] {
  const arrived = new Set(messages.map((message) => message.clientMessageId));
  return outgoing.filter((item) => !arrived.has(item.clientMessageId));
}

export function highestSequence(messages: readonly Message[]): number | undefined {
  return messages.length ? Math.max(...messages.map((message) => message.sequence)) : undefined;
}
