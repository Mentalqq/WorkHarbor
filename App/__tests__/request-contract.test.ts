import { accountApi } from "../lib/account-api";
import { bookingsApi } from "../lib/bookings-api";
import { startTimes } from "../lib/booking-times";
import { conversationsApi } from "../lib/conversations-api";
import { fromWindows, toWindows } from "../lib/hours";
import { notificationsApi } from "../lib/notifications-api";
import { noFilters, searchApi } from "../lib/search-api";
import { specialistApi } from "../lib/specialist-api";

jest.mock("../lib/config", () => ({ ...jest.requireActual("../lib/config"), apiUrl: "http://accountApi.test" }));

let fetch: jest.SpyInstance<ReturnType<typeof globalThis.fetch>, Parameters<typeof globalThis.fetch>>;

beforeEach(() => {
  fetch = jest
    .spyOn(globalThis, "fetch")
    .mockResolvedValue({ status: 204, ok: true, headers: { get: () => null } } as unknown as Response);
});

const sent = () => {
  const [url, init] = fetch.mock.calls.at(-1) ?? [];
  return [init?.method, String(url).replace("http://accountApi.test", ""), init?.body];
};

it("writes weekly hours as HH:mm", async () => {
  const days = fromWindows([{ dayOfWeek: "monday", start: "09:00", end: "17:30" }]);

  await specialistApi.setAvailability(toWindows(days));

  expect(sent()).toEqual([
    "PUT",
    "/api/specialists/me/availability",
    '{"windows":[{"dayOfWeek":"monday","start":"09:00","end":"17:30"}]}',
  ]);
});

it("writes a booking's start in UTC, whatever the specialist's zone", async () => {
  const [startsAt = ""] = startTimes([{ start: "2026-06-02T06:00:00Z", end: "2026-06-02T07:00:00Z" }], "Africa/Cairo");

  await bookingsApi.create({ specialistId: "s1", serviceId: "v1", startsAt, note: null });

  expect(sent()).toEqual([
    "POST",
    "/api/bookings",
    '{"specialistId":"s1","serviceId":"v1","startsAt":"2026-06-02T06:00:00.000Z","note":null}',
  ]);
});

it.each([
  ["accept", () => bookingsApi.accept("b1", 90, 150.5), "POST", "/api/bookings/b1/accept", '{"durationMinutes":90,"price":150.5}'],
  ["send", () => conversationsApi.send("b1", "c1", "hi"), "POST", "/api/conversations/b1/messages", '{"clientMessageId":"c1","body":"hi"}'],
  ["read", () => conversationsApi.markRead("b1", 7), "PUT", "/api/conversations/b1/read", '{"sequence":7}'],
  ["payments", () => specialistApi.setPaymentMethods(["cash", "directtransfer"]), "PUT", "/api/specialists/me/payment-methods", '{"methods":["cash","directtransfer"]}'],
  ["role", () => accountApi.updateRole("client"), "PUT", "/api/users/me/role", '{"role":"client"}'],
  ["visibility", () => specialistApi.setVisibility(true), "PUT", "/api/specialists/me/visibility", '{"isHidden":true}'],
])("writes the %s request as the server reads it", async (_name, call, method, path, body) => {
  await call();

  expect(sent()).toEqual([method, path, body]);
});

it("spells notification categories as the server does", async () => {
  await notificationsApi.set([{ category: "newjobrequests", push: true, sound: false }]);

  expect(sent()[2]).toBe('{"categories":[{"category":"newjobrequests","push":true,"sound":false}]}');
});

it("spells search and list filters as the server does", async () => {
  await searchApi.search("c1", { ...noFilters, paymentMethod: "directtransfer", sort: "pricelow" }, 2);
  expect(sent()[1]).toBe("/api/specialists?cityId=c1&paymentMethod=directtransfer&sort=pricelow&page=2&pageSize=20");

  await bookingsApi.list("specialist", "upcoming", 1);
  expect(sent()[1]).toBe("/api/bookings?as=specialist&group=upcoming&page=1&pageSize=20");
});
