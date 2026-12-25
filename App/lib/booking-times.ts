import type { TimeInterval } from "./bookings-api";
import { minutesInZone, parseDate } from "./dates";

const STEP_MINUTES = 30;
const MINUTE = 60_000;

export const MAX_DAYS_AHEAD = 60;
export const STRIP_DAYS = 7;

// Start times on local half hours, plus each interval's own start. The end is taken as exclusive.
export function startTimes(intervals: readonly TimeInterval[], timeZone: string): string[] {
  const starts = new Set<number>();
  for (const interval of intervals) {
    const end = parseDate(interval.end).getTime();
    let time = parseDate(interval.start).getTime();
    while (time < end) {
      starts.add(time);
      const past = minutesInZone(new Date(time), timeZone) % STEP_MINUTES;
      time += (STEP_MINUTES - past) * MINUTE;
    }
  }
  return [...starts].sort((a, b) => a - b).map((time) => new Date(time).toISOString());
}
