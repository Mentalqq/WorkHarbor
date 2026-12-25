import assert from 'node:assert/strict';
import { before, test } from 'node:test';
import { api, assertProblem, expect } from './lib/client.mjs';
import { act, address, at, book, bookingBody, client, setLocation, specialist } from './lib/fixtures.mjs';

let provider;
let customer;
let stranger;

before(async () => {
  [provider, customer, stranger] = await Promise.all([specialist(), client(), client()]);
});

const read = (who, id) => expect(200, 'GET', `/api/bookings/${id}`, { token: who.token });
const create = (who, startsAt) =>
  api('POST', '/api/bookings', { token: who.token, body: bookingBody(provider, startsAt) });

test('free times list the start that gets booked', async () => {
  const startsAt = at(3);
  const free = await expect(
    200,
    'GET',
    `/api/bookings/free-times?specialistId=${provider.id}&from=${startsAt.slice(0, 10)}&days=1`,
    { token: customer.token },
  );
  assert.equal(free.timeZoneId, 'Europe/Kyiv');
  const covers = free.days[0].intervals.some(
    (interval) => Date.parse(interval.start) <= Date.parse(startsAt) && Date.parse(startsAt) < Date.parse(interval.end),
  );
  assert.ok(covers, JSON.stringify(free));

  const booking = await book(customer, provider, startsAt, 'Sink is leaking');
  assert.equal(booking.status, 'held');
  assert.equal(booking.myRole, 'client');
  assert.equal(Date.parse(booking.startsAt), Date.parse(startsAt));
  assert.equal(Date.parse(booking.endsAt) - Date.parse(booking.startsAt), 3_600_000);
  assert.equal(booking.price, 500);
  assert.equal(booking.currencyCode, 'UAH');
  assert.equal(booking.note, 'Sink is leaking');
  assert.equal(booking.canMessage, true);
});

test('20 parallel requests for one slot give one 201 and nineteen 409', async () => {
  const clients = await Promise.all(Array.from({ length: 20 }, client));
  const startsAt = at(4);
  const responses = await Promise.all(clients.map((who) => create(who, startsAt)));
  const statuses = responses.map((response) => response.status).sort();
  assert.deepEqual(statuses, [201, ...Array(19).fill(409)]);
  for (const response of responses.filter((item) => item.status === 409)) assertProblem(response, 409);
});

test('the address stays hidden until accepted and is hidden again after a cancel', async () => {
  const booking = await book(customer, provider, at(5));
  assert.equal(booking.address, address);
  const seen = await read(provider, booking.id);
  assert.equal(seen.myRole, 'specialist');
  assert.equal(seen.city, 'Kyiv');
  assert.equal(seen.address ?? null, null);

  await act(403, customer, booking.id, 'accept', { durationMinutes: 60, price: 500 });
  const accepted = await act(200, provider, booking.id, 'accept', { durationMinutes: 90, price: 900 });
  assert.equal(accepted.status, 'confirmed');
  assert.equal(accepted.price, 900);
  assert.equal(accepted.address, address);
  assert.equal(Date.parse(accepted.endsAt) - Date.parse(accepted.startsAt), 90 * 60_000);

  const cancelled = await act(200, customer, booking.id, 'cancel');
  assert.equal(cancelled.status, 'cancelledbyclient');
  assert.equal((await read(provider, booking.id)).address ?? null, null);
});

test('accepting over another booking is 409', async () => {
  const [first, second] = await Promise.all([client(), client()]);
  const booking = await book(first, provider, at(6, 10));
  await book(second, provider, at(6, 11));
  await act(409, provider, booking.id, 'accept', { durationMinutes: 120, price: 500 });
  assert.equal((await read(provider, booking.id)).status, 'held');
});

test('a stranger gets 404', async () => {
  const booking = await book(customer, provider, at(7));
  const { token } = stranger;
  assertProblem(await api('GET', `/api/bookings/${booking.id}`, { token }), 404);
  for (const action of ['decline', 'cancel', 'start', 'complete']) {
    await act(404, stranger, booking.id, action);
  }
  await act(404, stranger, booking.id, 'accept', { durationMinutes: 60, price: 500 });
});

test('decline and cancel close the booking', async () => {
  const declined = await book(customer, provider, at(8, 8));
  assert.equal((await act(200, provider, declined.id, 'decline')).status, 'declined');
  await act(409, provider, declined.id, 'accept', { durationMinutes: 60, price: 500 });

  const cancelled = await book(customer, provider, at(8, 8));
  assert.equal((await act(200, customer, cancelled.id, 'cancel')).status, 'cancelledbyclient');
  await act(409, customer, cancelled.id, 'cancel');
});

test('booking yourself is refused', async () => {
  await setLocation(provider.token);
  assertProblem(await create(provider, at(9)), 400);
});

test('a client cannot hold more than five requests, even in parallel', async () => {
  const greedy = await client();
  const responses = await Promise.all(Array.from({ length: 8 }, (_, i) => create(greedy, at(10, 6 + i))));
  assert.deepEqual(responses.map((response) => response.status).sort(), [201, 201, 201, 201, 201, 409, 409, 409]);
  const held = await expect(200, 'GET', '/api/bookings?as=client&group=requests', { token: greedy.token });
  assert.equal(held.total, 5);
});
