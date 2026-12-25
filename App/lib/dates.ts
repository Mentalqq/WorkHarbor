import { formatTime } from "./hours";
import type { Language } from "./i18n";

// The only place dates and times are formatted. Latin digits and a 24-hour clock in both languages.
const locales: Record<Language, string> = { en: "en-GB", ar: "ar-u-nu-latn" };

// The server writes seven fractional digits; Hermes is only trusted with milliseconds.
export function parseDate(iso: string): Date {
  return new Date(iso.replace(/(\.\d{3})\d+/, "$1"));
}

// Not formatToParts: Hermes on iOS has lacked it.
function numbers(instant: Date, timeZone: string, options: Intl.DateTimeFormatOptions): number[] {
  const text = new Intl.DateTimeFormat("en-US", { timeZone, ...options }).format(instant);
  return (text.match(/\d+/g) ?? []).map(Number);
}

export function deviceTimeZone(): string {
  return Intl.DateTimeFormat().resolvedOptions().timeZone;
}

export function minutesInZone(instant: Date, timeZone: string): number {
  const [hour = 0, minute = 0] = numbers(instant, timeZone, { hour: "2-digit", minute: "2-digit", hourCycle: "h23" });
  return (hour % 24) * 60 + minute;
}

// "yyyy-MM-dd" of the calendar day in that zone.
export function dayKeyInZone(instant: Date, timeZone: string): string {
  const [month = 1, day = 1, year = 1970] = numbers(instant, timeZone, {
    year: "numeric",
    month: "2-digit",
    day: "2-digit",
  });
  return `${year}-${String(month).padStart(2, "0")}-${String(day).padStart(2, "0")}`;
}

export function addDays(dayKey: string, days: number): string {
  const date = new Date(`${dayKey}T00:00:00Z`);
  date.setUTCDate(date.getUTCDate() + days);
  return date.toISOString().slice(0, 10);
}

export function formatDayKey(dayKey: string, language: Language): { weekday: string; date: string } {
  const noon = new Date(`${dayKey}T12:00:00Z`);
  const format = (options: Intl.DateTimeFormatOptions) =>
    new Intl.DateTimeFormat(locales[language], { timeZone: "UTC", ...options }).format(noon);
  return { weekday: format({ weekday: "short" }), date: format({ day: "numeric", month: "short" }) };
}

export function formatClock(iso: string, timeZone: string): string {
  return formatTime(minutesInZone(parseDate(iso), timeZone));
}

export function formatDateTime(iso: string, timeZone: string, language: Language): string {
  const date = new Intl.DateTimeFormat(locales[language], {
    timeZone,
    weekday: "short",
    day: "numeric",
    month: "short",
  }).format(parseDate(iso));
  return `${date}, \u2066${formatClock(iso, timeZone)}\u2069`;
}

// Message times belong to the reader: the clock alone today, otherwise with the date.
export function formatSentAt(iso: string, language: Language, timeZone = deviceTimeZone(), now = new Date()): string {
  const today = dayKeyInZone(parseDate(iso), timeZone) === dayKeyInZone(now, timeZone);
  return today ? formatClock(iso, timeZone) : formatDateTime(iso, timeZone, language);
}

// Compared by wall clock, not id: one place has several ids (Europe/Kiev, Europe/Kyiv).
export function differsFromDevice(timeZone: string, iso: string, device = deviceTimeZone()): boolean {
  const instant = parseDate(iso);
  return (
    dayKeyInZone(instant, timeZone) !== dayKeyInZone(instant, device) ||
    minutesInZone(instant, timeZone) !== minutesInZone(instant, device)
  );
}
