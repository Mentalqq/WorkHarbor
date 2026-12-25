import type { AvailabilityWindow, Weekday } from "./specialist-api";

export const weekdays: readonly Weekday[] = [
  "monday",
  "tuesday",
  "wednesday",
  "thursday",
  "friday",
  "saturday",
  "sunday",
];

// Minutes after local midnight; `night` means the shift ends the next morning.
export type DayHours = { day: Weekday; enabled: boolean; start: number; end: number; night: boolean };

export type HoursProblem = "endBeforeStart" | "nightEnd" | "overlap";

const MINUTES_PER_DAY = 24 * 60;
const DEFAULT_START = 9 * 60;
const DEFAULT_END = 17 * 60;

export function toMinutes(time: string): number {
  const [hours, minutes] = time.split(":");
  return Number(hours) * 60 + Number(minutes);
}

export function formatTime(minutes: number): string {
  const pad = (value: number) => String(value).padStart(2, "0");
  return `${pad(Math.floor(minutes / 60))}:${pad(minutes % 60)}`;
}

// One window per day: the app does not edit split shifts.
export function fromWindows(windows: readonly AvailabilityWindow[]): DayHours[] {
  return weekdays.map((day) => {
    const window = windows.find((candidate) => candidate.dayOfWeek === day);
    if (!window) return { day, enabled: false, start: DEFAULT_START, end: DEFAULT_END, night: false };
    const start = toMinutes(window.start);
    const end = toMinutes(window.end);
    return { day, enabled: true, start, end, night: end < start };
  });
}

export function toWindows(days: readonly DayHours[]): AvailabilityWindow[] {
  return days
    .filter((day) => day.enabled)
    .map((day) => ({ dayOfWeek: day.day, start: `${formatTime(day.start)}:00`, end: `${formatTime(day.end)}:00` }));
}

// `days` is in `weekdays` order, so the last day's night shift runs into the first.
export function hoursProblems(days: readonly DayHours[]): Partial<Record<Weekday, HoursProblem>> {
  const problems: Partial<Record<Weekday, HoursProblem>> = {};
  days.forEach((day, index) => {
    if (!day.enabled) return;
    if (!day.night && day.end <= day.start) problems[day.day] = "endBeforeStart";
    if (day.night && day.end >= day.start) problems[day.day] = "nightEnd";
    const previous = days[(index + days.length - 1) % days.length];
    if (previous?.enabled && previous.night && previous.end < MINUTES_PER_DAY && previous.end > day.start) {
      problems[day.day] ??= "overlap";
    }
  });
  return problems;
}

// Egypt's working week is Sunday to Thursday.
export function workingWeek(countryCode: string | null): readonly Weekday[] {
  return countryCode?.toUpperCase() === "EG"
    ? ["sunday", "monday", "tuesday", "wednesday", "thursday"]
    : weekdays.slice(0, 5);
}

export function applyToDays(days: readonly DayHours[], source: DayHours, targets: readonly Weekday[]): DayHours[] {
  return days.map((day) => {
    if (day.day === source.day) return source;
    return targets.includes(day.day) ? { ...source, day: day.day, enabled: true } : day;
  });
}
