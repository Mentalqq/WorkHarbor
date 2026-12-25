import type { BookingRole, BookingStatus } from "./bookings-api";

// "withdraw" is the client cancelling a hold: the same endpoint as "cancel", worded differently.
export type BookingAction = "accept" | "decline" | "withdraw" | "cancel" | "start" | "complete";

const table: Record<BookingRole, Partial<Record<BookingStatus, readonly BookingAction[]>>> = {
  client: { held: ["withdraw"], confirmed: ["cancel"] },
  specialist: { held: ["accept", "decline"], confirmed: ["start", "cancel"], inprogress: ["complete"] },
};

export function actionsFor(role: BookingRole, status: BookingStatus): readonly BookingAction[] {
  return table[role][status] ?? [];
}
