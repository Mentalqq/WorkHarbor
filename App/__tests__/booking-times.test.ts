import { startTimes } from "../lib/booking-times";
import { formatClock } from "../lib/dates";

const clocks = (start: string, end: string, timeZone: string) =>
  startTimes([{ start, end }], timeZone).map((slot) => formatClock(slot, timeZone));

it("offers an unaligned start, then local half hours, never the end", () => {
  expect(clocks("2026-06-02T09:10:00Z", "2026-06-02T10:30:00Z", "UTC")).toEqual(["09:10", "09:30", "10:00"]);
  expect(clocks("2026-06-02T09:00:00Z", "2026-06-02T09:31:00Z", "UTC")).toEqual(["09:00", "09:30"]);
});

it("keeps the only start of an interval shorter than a step", () => {
  expect(clocks("2026-06-02T09:10:00Z", "2026-06-02T09:20:00Z", "UTC")).toEqual(["09:10"]);
});

it("aligns to the clock of the booking's zone, not to UTC", () => {
  expect(clocks("2026-06-02T03:00:00Z", "2026-06-02T04:00:00Z", "Asia/Kolkata")).toEqual(["08:30", "09:00"]);
  expect(clocks("2026-06-02T03:00:00Z", "2026-06-02T04:00:00Z", "Asia/Kathmandu")).toEqual(["08:45", "09:00", "09:30"]);
});

it("steps over the hour that daylight saving skips", () => {
  // Cairo goes from 00:00 to 01:00 on 24 April 2026.
  expect(startTimes([{ start: "2026-04-23T21:30:00Z", end: "2026-04-23T22:31:00Z" }], "Africa/Cairo")).toEqual([
    "2026-04-23T21:30:00.000Z",
    "2026-04-23T22:00:00.000Z",
    "2026-04-23T22:30:00.000Z",
  ]);
  expect(clocks("2026-04-23T21:30:00Z", "2026-04-23T22:31:00Z", "Africa/Cairo")).toEqual(["23:30", "01:00", "01:30"]);
});

it("lists overlapping intervals once each, in order", () => {
  const slot = { start: "2026-06-02T09:00:00Z", end: "2026-06-02T09:30:00Z" };

  expect(startTimes([slot, slot], "UTC")).toEqual(["2026-06-02T09:00:00.000Z"]);
});
