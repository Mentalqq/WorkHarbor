import { dayKeyInZone, differsFromDevice, formatClock, formatDateTime, formatSentAt, parseDate } from "../lib/dates";

it.each([
  ["Africa/Cairo", "2026-01-15T22:30:00Z", "2026-01-16", "00:30"],
  ["Africa/Cairo", "2026-07-15T21:30:00Z", "2026-07-16", "00:30"],
  ["Europe/Kyiv", "2026-01-15T22:30:00Z", "2026-01-16", "00:30"],
  ["Europe/Kyiv", "2026-03-29T00:59:00Z", "2026-03-29", "02:59"],
  ["Europe/Kyiv", "2026-03-29T01:00:00Z", "2026-03-29", "04:00"],
])("shows %s at %s as its local day and time", (zone, iso, day, clock) => {
  expect(dayKeyInZone(new Date(iso), zone)).toBe(day);
  expect(formatClock(iso, zone)).toBe(clock);
});

it("names the day in the reader's language, with Latin digits", () => {
  const iso = "2026-07-15T21:30:00Z";

  expect(formatDateTime(iso, "Africa/Cairo", "en")).toMatch(/Thu.*16 Jul.*00:30/);
  expect(formatDateTime(iso, "Africa/Cairo", "ar")).toMatch(/16.*00:30/);
});

it("adds the date to a message from another day only", () => {
  const now = new Date("2026-06-02T12:00:00Z");

  expect(formatSentAt("2026-06-02T08:05:00Z", "en", "UTC", now)).toBe("08:05");
  expect(formatSentAt("2026-06-01T08:05:00Z", "en", "UTC", now)).toMatch(/1 Jun/);
});

it("compares zones by their clock, not their name", () => {
  const iso = "2026-06-02T12:00:00Z";

  expect(differsFromDevice("Europe/Kyiv", iso, "Europe/Kiev")).toBe(false);
  expect(differsFromDevice("Africa/Cairo", iso, "Europe/London")).toBe(true);
});

it.each([
  ["2026-06-02T09:00:00.1234567Z", "2026-06-02T09:00:00.123Z"],
  ["2026-06-02T12:00:00.9999999+03:00", "2026-06-02T09:00:00.999Z"],
  ["2026-06-02T09:00:00Z", "2026-06-02T09:00:00.000Z"],
])("reads the server timestamp %s", (text, instant) => {
  const realDate = Date;
  const seen: unknown[] = [];
  jest.spyOn(globalThis, "Date").mockImplementation(((value: string) => {
    seen.push(value);
    return new realDate(value);
  }) as never);

  const parsed = parseDate(text);

  expect(parsed.toISOString()).toBe(instant);
  expect(seen[0]).not.toMatch(/\.\d{4}/);
});
