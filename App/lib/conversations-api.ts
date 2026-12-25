import { authorized } from "./token-session";
import type { OtherParty } from "./bookings-api";
import { PAGE_SIZE, type Page } from "./paging";

export type Conversation = {
  bookingId: string;
  otherParty: OtherParty;
  lastMessage: { body: string; sentAt: string; isMine: boolean };
  unreadCount: number;
};

export type Message = {
  id: string;
  clientMessageId: string;
  sequence: number;
  body: string;
  sentAt: string;
  isMine: boolean;
};

export type MessagePage = { items: Message[]; otherReadSequence: number; canSend: boolean };
export type MessageCursor = { after?: number; before?: number };

export const MESSAGE_LIMIT = 50;

const root = "/api/conversations";

export const conversationsApi = {
  list: (page: number) => authorized<Page<Conversation>>("GET", `${root}?page=${page}&pageSize=${PAGE_SIZE}`),
  messages: (bookingId: string, { after, before }: MessageCursor) => {
    const cursor = after !== undefined ? `after=${after}&` : before !== undefined ? `before=${before}&` : "";
    return authorized<MessagePage>("GET", `${root}/${bookingId}/messages?${cursor}limit=${MESSAGE_LIMIT}`);
  },
  send: (bookingId: string, clientMessageId: string, body: string) =>
    authorized<Message>("POST", `${root}/${bookingId}/messages`, { clientMessageId, body }),
  markRead: (bookingId: string, sequence: number) =>
    authorized<void>("PUT", `${root}/${bookingId}/read`, { sequence }),
  unreadCount: () => authorized<{ count: number }>("GET", `${root}/unread-count`),
};
