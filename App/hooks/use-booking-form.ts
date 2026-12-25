import { router } from "expo-router";
import { useCallback, useState } from "react";
import { ApiError } from "../lib/http";
import { bookingsApi } from "../lib/bookings-api";
import { MAX_DAYS_AHEAD, startTimes, STRIP_DAYS } from "../lib/booking-times";
import { addDays, dayKeyInZone } from "../lib/dates";
import type { PublicProfile } from "../lib/search-api";
import { useAction } from "./use-action";
import { useResource } from "./use-resource";

const LAST_WEEK = Math.floor(MAX_DAYS_AHEAD / STRIP_DAYS);

export function useBookingForm(profile: PublicProfile) {
  const { id, timeZoneId } = profile;
  const [today] = useState(() => dayKeyInZone(new Date(), timeZoneId));
  const [week, setWeek] = useState(0);
  const [serviceId, setServiceId] = useState(() =>
    profile.services.length === 1 ? (profile.services[0]?.id ?? null) : null,
  );
  const [chosenDay, setChosenDay] = useState<string | null>(null);
  const [chosenStart, setChosenStart] = useState<string | null>(null);
  const [note, setNote] = useState("");
  const [conflict, setConflict] = useState<string | null>(null);
  const { busy, error, run } = useAction();

  const from = addDays(today, week * STRIP_DAYS);
  const count = Math.min(STRIP_DAYS, MAX_DAYS_AHEAD + 1 - week * STRIP_DAYS);
  const load = useCallback(() => bookingsApi.freeTimes(id, from, count), [id, from, count]);
  const times = useResource(load);

  const data = times.state.status === "ready" ? times.state.data : null;
  const days = Array.from({ length: count }, (_, index) => {
    const key = addDays(from, index);
    const intervals = data?.days.find((day) => day.date === key)?.intervals ?? [];
    return { key, slots: startTimes(intervals, timeZoneId) };
  });
  const day = days.find((item) => item.key === chosenDay) ?? days.find((item) => item.slots.length > 0) ?? days[0];
  // A reload can take the chosen time away; then nothing is chosen.
  const startsAt = chosenStart && day?.slots.includes(chosenStart) ? chosenStart : null;

  function submit() {
    if (!serviceId || !startsAt) return;
    setConflict(null);
    void run(async () => {
      try {
        const booking = await bookingsApi.create({
          specialistId: id,
          serviceId,
          startsAt,
          note: note.trim() || null,
        });
        router.replace(`/booking/${booking.id}`);
      } catch (failure) {
        if (!(failure instanceof ApiError) || failure.status !== 409) throw failure;
        setChosenDay(day?.key ?? null);
        await times.refresh();
        setConflict(startsAt);
      }
    });
  }

  return {
    serviceId,
    setServiceId,
    days,
    day,
    selectDay: setChosenDay,
    startsAt,
    selectStart: (next: string) => {
      setChosenStart(next);
      setChosenDay(day?.key ?? null);
      setConflict(null);
    },
    note,
    setNote,
    times,
    // A 409 also means the open-request limit and the like; only a vanished time was "taken".
    problem: conflict === null ? null : day?.slots.includes(conflict) ? ("refused" as const) : ("taken" as const),
    busy,
    error,
    submit,
    canSubmit: serviceId !== null && startsAt !== null,
    earlier: week > 0 ? () => setWeek(week - 1) : null,
    later: week < LAST_WEEK ? () => setWeek(week + 1) : null,
  };
}
