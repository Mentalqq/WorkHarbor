import assert from 'node:assert/strict';
import { before, test } from 'node:test';
import { expect } from './lib/client.mjs';
import { act, at, book, client, specialist } from './lib/fixtures.mjs';

let provider;
let customer;

before(async () => {
  [provider, customer] = await Promise.all([specialist(), client()]);
});

async function confirmed(startsAt) {
  const booking = await book(customer, provider, startsAt);
  return act(200, provider, booking.id, 'accept', { durationMinutes: 15, price: 500 });
}

test('a job more than 2 hours away cannot be started', async () => {
  const booking = await confirmed(at(3));
  assert.equal(booking.canStart, false);
  await act(409, provider, booking.id, 'start');
});

test('a job within 2 hours can be started', async () => {
  const today = new Intl.DateTimeFormat('en-CA', { timeZone: 'Europe/Kyiv' }).format(new Date());
  const free = await expect(
    200,
    'GET',
    `/api/bookings/free-times?specialistId=${provider.id}&from=${today}&days=2`,
    { token: customer.token },
  );
  const soonest = Math.ceil((Date.now() + 5 * 60_000) / 60_000) * 60_000;
  const interval = free.days.flatMap((day) => day.intervals).find((item) => Date.parse(item.end) > soonest);
  const startsAt = new Date(Math.max(soonest, Date.parse(interval.start))).toISOString();

  const booking = await confirmed(startsAt);
  assert.equal(booking.canStart, true);
  assert.equal((await act(200, provider, booking.id, 'start')).status, 'inprogress');
  assert.equal((await act(200, provider, booking.id, 'complete')).status, 'done');
});
