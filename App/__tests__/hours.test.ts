import { applyToDays, fromWindows, hoursProblems, toWindows, workingWeek, type DayHours } from "../lib/hours";
import type { AvailabilityWindow, Weekday } from "../lib/specialist-api";

const windows: AvailabilityWindow[] = [
  { dayOfWeek: "monday", start: "09:00:00", end: "17:30:00" },
  { dayOfWeek: "sunday", start: "22:00:00", end: "06:00:00" },
];

function week(...changes: (Partial<DayHours> & { day: Weekday })[]): DayHours[] {
  return fromWindows([]).map((day) => ({ ...day, ...changes.find((change) => change.day === day.day) }));
}

it("turns API windows into days and back, night work included", () => {
  const days = fromWindows(windows);

  expect(days.filter((day) => day.enabled)).toEqual([
    { day: "monday", enabled: true, start: 540, end: 1050, night: false },
    { day: "sunday", enabled: true, start: 1320, end: 360, night: true },
  ]);
  expect(toWindows(days)).toEqual(windows);
});

it.each([
  ["end at the start", week({ day: "monday", enabled: true, start: 540, end: 540 }), { monday: "endBeforeStart" }],
  ["night end later than start", week({ day: "monday", enabled: true, night: true }), { monday: "nightEnd" }],
  [
    "Sunday night running into Monday morning",
    week({ day: "sunday", enabled: true, night: true, start: 1320, end: 600 }, { day: "monday", enabled: true }),
    { monday: "overlap" },
  ],
])("finds %s", (_name, days, problems) => {
  expect(hoursProblems(days)).toEqual(problems);
});

it("copies a day onto the working week of the country", () => {
  const source: DayHours = { day: "monday", enabled: true, start: 600, end: 720, night: false };

  const enabled = applyToDays(week(source), source, workingWeek("EG")).filter((day) => day.enabled);

  expect(enabled.map((day) => [day.day, day.start])).toEqual(
    ["monday", "tuesday", "wednesday", "thursday", "sunday"].map((day) => [day, 600]),
  );
});
