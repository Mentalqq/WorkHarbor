import { actionsFor } from "../lib/booking-actions";
import type { BookingRole, BookingStatus } from "../lib/bookings-api";

it.each<[BookingRole, BookingStatus, string[]]>([
  ["client", "held", ["withdraw"]],
  ["client", "confirmed", ["cancel"]],
  ["client", "inprogress", []],
  ["client", "done", []],
  ["client", "declined", []],
  ["client", "cancelledbyclient", []],
  ["client", "cancelledbyspecialist", []],
  ["client", "expired", []],
  ["client", "notstarted", []],
  ["specialist", "held", ["accept", "decline"]],
  ["specialist", "confirmed", ["start", "cancel"]],
  ["specialist", "inprogress", ["complete"]],
  ["specialist", "done", []],
  ["specialist", "declined", []],
  ["specialist", "cancelledbyclient", []],
  ["specialist", "cancelledbyspecialist", []],
  ["specialist", "expired", []],
  ["specialist", "notstarted", []],
])("lets the %s of a %s booking do %j", (role, status, actions) => {
  expect(actionsFor(role, status)).toEqual(actions);
});
