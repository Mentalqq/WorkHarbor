import assert from 'node:assert/strict';
import { randomUUID } from 'node:crypto';
import { before, test } from 'node:test';
import { api, assertProblem, expect } from './lib/client.mjs';
import { act, at, book, client, specialist } from './lib/fixtures.mjs';

let provider;
let customer;
let stranger;

before(async () => {
  [provider, customer, stranger] = await Promise.all([specialist(), client(), client()]);
});

const messages = (id) => `/api/conversations/${id}/messages`;
const send = (who, id, body, clientMessageId = randomUUID()) =>
  expect(201, 'POST', messages(id), { token: who.token, body: { clientMessageId, body } });
const thread = (who, id) => expect(200, 'GET', messages(id), { token: who.token });
const unread = async (who) =>
  (await expect(200, 'GET', '/api/conversations/unread-count', { token: who.token })).count;

test('parallel sends get consecutive sequence numbers', async () => {
  const { id } = await book(customer, provider, at(3));
  const sent = await Promise.all(
    Array.from({ length: 12 }, (_, i) => send(i % 2 ? provider : customer, id, `message ${i}`)),
  );
  const expected = Array.from({ length: 12 }, (_, i) => i + 1);
  assert.deepEqual(sent.map((message) => message.sequence).sort((a, b) => a - b), expected);
  assert.deepEqual((await thread(customer, id)).items.map((message) => message.sequence), expected);
});

test('a repeated clientMessageId stores one message', async () => {
  const { id } = await book(customer, provider, at(4));
  const clientMessageId = randomUUID();
  const sent = await Promise.all(Array.from({ length: 5 }, () => send(customer, id, 'Hello', clientMessageId)));
  sent.push(await send(customer, id, 'Hello', clientMessageId));
  assert.equal(new Set(sent.map((message) => message.id)).size, 1);
  assert.equal((await thread(customer, id)).items.length, 1);
});

test('unread count and read mark', async () => {
  const [buyer, seller] = await Promise.all([client(), specialist()]);
  const { id } = await book(buyer, seller, at(5));
  await send(buyer, id, 'one');
  await send(buyer, id, 'two');
  assert.equal(await unread(seller), 2);
  assert.equal(await unread(buyer), 0);

  const list = await expect(200, 'GET', '/api/conversations', { token: seller.token });
  assert.equal(list.total, 1);
  assert.equal(list.items[0].bookingId, id);
  assert.equal(list.items[0].unreadCount, 2);
  assert.equal(list.items[0].lastMessage.body, 'two');
  assert.equal(list.items[0].lastMessage.isMine, false);

  const mark = (sequence) =>
    expect(204, 'PUT', `/api/conversations/${id}/read`, { token: seller.token, body: { sequence } });
  await mark(2);
  assert.equal(await unread(seller), 0);
  await mark(1);
  assert.equal(await unread(seller), 0);
  assert.equal((await thread(buyer, id)).otherReadSequence, 2);
});

test('a stranger gets 404', async () => {
  const { id } = await book(customer, provider, at(6));
  await send(customer, id, 'private');
  const { token } = stranger;
  assertProblem(await api('GET', messages(id), { token }), 404);
  assertProblem(
    await api('POST', messages(id), { token, body: { clientMessageId: randomUUID(), body: 'let me in' } }),
    404,
  );
  assertProblem(await api('PUT', `/api/conversations/${id}/read`, { token, body: { sequence: 1 } }), 404);
});

test('writing after a decline is 409 and reading still works', async () => {
  const { id } = await book(customer, provider, at(7));
  await send(customer, id, 'before');
  await act(200, provider, id, 'decline');
  assertProblem(
    await api('POST', messages(id), {
      token: customer.token,
      body: { clientMessageId: randomUUID(), body: 'after' },
    }),
    409,
  );
  const closed = await thread(customer, id);
  assert.equal(closed.canSend, false);
  assert.deepEqual(closed.items.map((message) => message.body), ['before']);
});
