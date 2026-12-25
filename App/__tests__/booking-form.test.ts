import { act, renderHook } from "@testing-library/react-native";
import { router } from "expo-router";
import { useBookingForm } from "../hooks/use-booking-form";
import { ApiError } from "../lib/http";
import { bookingsApi, type FreeTimes } from "../lib/bookings-api";
import { addDays, dayKeyInZone } from "../lib/dates";
import type { PublicProfile } from "../lib/search-api";

jest.mock("expo-router", () => ({ router: { replace: jest.fn() } }));

const day = addDays(dayKeyInZone(new Date(), "UTC"), 1);
const at = (clock: string) => `${day}T${clock}:00.000Z`;

const free = (start: string, end: string): FreeTimes => ({
  timeZoneId: "UTC",
  days: [{ date: day, intervals: [{ start: at(start), end: at(end) }] }],
});

const profile = {
  id: "specialist-1",
  timeZoneId: "UTC",
  services: [{ id: "service-1" }, { id: "service-2" }],
} as PublicProfile;

async function request(afterRefusal: FreeTimes) {
  jest.spyOn(bookingsApi, "freeTimes").mockResolvedValueOnce(free("09:00", "11:00")).mockResolvedValue(afterRefusal);
  jest.spyOn(bookingsApi, "create").mockRejectedValue(new ApiError(409, "Conflict.", {}));
  const hook = await renderHook(() => useBookingForm(profile));
  const form = () => hook.result.current;
  await act(async () => form().setServiceId("service-2"));
  await act(async () => form().selectStart(at("09:30")));
  await act(async () => form().setNote("Leaking tap"));
  await act(async () => form().submit());
  return form();
}

it("keeps the service and note when the time was just taken", async () => {
  const form = await request(free("10:00", "11:00"));

  expect(form.problem).toBe("taken");
  expect(form.startsAt).toBeNull();
  expect(form.serviceId).toBe("service-2");
  expect(form.note).toBe("Leaking tap");
  expect(form.day?.slots).toEqual([at("10:00"), at("10:30")]);
  expect(router.replace).not.toHaveBeenCalled();
});

it("does not blame the time when it is still free", async () => {
  const form = await request(free("09:00", "11:00"));

  expect(form.problem).toBe("refused");
  expect(form.startsAt).toBe(at("09:30"));
});

it("stops the day strip at today and at 60 days ahead", async () => {
  const freeTimes = jest.spyOn(bookingsApi, "freeTimes").mockResolvedValue({ timeZoneId: "UTC", days: [] });
  const { result } = await renderHook(() => useBookingForm(profile));
  expect(result.current.earlier).toBeNull();

  for (let week = 0; week < 8; week += 1) await act(async () => result.current.later?.());

  const today = dayKeyInZone(new Date(), "UTC");
  expect(result.current.later).toBeNull();
  expect(result.current.earlier).not.toBeNull();
  expect(freeTimes).toHaveBeenLastCalledWith("specialist-1", addDays(today, 56), 5);
  expect(result.current.days.at(-1)?.key).toBe(addDays(today, 60));
});
