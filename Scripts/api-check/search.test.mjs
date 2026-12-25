import assert from 'node:assert/strict';
import { before, test } from 'node:test';
import { api, assertProblem, expect } from './lib/client.mjs';
import { address, client, setLocation, specialist } from './lib/fixtures.mjs';

let customer;
let cheap;
let dear;
let draft;
let hidden;

before(async () => {
  [customer, cheap, dear, draft, hidden] = await Promise.all([
    client(),
    specialist({ city: 'Lviv', price: 100 }),
    specialist({ city: 'Lviv', price: 900 }),
    specialist({ city: 'Lviv', price: 300, publish: false }),
    specialist({ city: 'Lviv', price: 300 }),
  ]);
  await setLocation(cheap.token);
  await expect(200, 'PUT', '/api/specialists/me/visibility', { token: hidden.token, body: { isHidden: true } });
});

const search = (query = '') =>
  expect(200, 'GET', `/api/specialists?cityId=${cheap.cityId}${query}`, { token: customer.token });
const ids = (page) => page.items.map((item) => item.id);

test('only published, visible profiles of the city are returned', async () => {
  const page = await search();
  assert.equal(page.total, 2);
  assert.deepEqual(new Set(ids(page)), new Set([cheap.id, dear.id]));
  for (const profile of [draft, hidden]) {
    assertProblem(await api('GET', `/api/specialists/${profile.id}`, { token: customer.token }), 404);
  }
});

test('trade and price range filter the results', async () => {
  assert.equal((await search(`&tradeId=${cheap.tradeId}`)).total, 2);
  assert.equal((await search('&tradeId=00000000-0000-0000-0000-000000000001')).total, 0);
  assert.deepEqual(ids(await search('&minPrice=50&maxPrice=200')), [cheap.id]);
  assert.deepEqual(ids(await search('&minPrice=200')), [dear.id]);
  assert.equal((await search('&minPrice=200&maxPrice=500')).total, 0);
});

test('results sort by price both ways', async () => {
  assert.deepEqual(ids(await search('&sort=pricelow')), [cheap.id, dear.id]);
  assert.deepEqual(ids(await search('&sort=pricehigh')), [dear.id, cheap.id]);
});

test('saved on and off', async () => {
  const { token } = customer;
  const path = `/api/specialists/${cheap.id}/saved`;
  await expect(204, 'PUT', path, { token });
  await expect(204, 'PUT', path, { token });
  const saved = await expect(200, 'GET', '/api/specialists/saved', { token });
  assert.deepEqual(ids(saved), [cheap.id]);
  assert.equal(saved.items[0].isSaved, true);
  assert.equal((await search()).items.find((item) => item.id === cheap.id).isSaved, true);

  await expect(204, 'DELETE', path, { token });
  await expect(204, 'DELETE', path, { token });
  assert.equal((await expect(200, 'GET', '/api/specialists/saved', { token })).total, 0);
  assert.equal((await search()).items.find((item) => item.id === cheap.id).isSaved, false);
});

test('no phone, e-mail or address leaves search or the public profile', async () => {
  const card = await search();
  const profile = await expect(200, 'GET', `/api/specialists/${cheap.id}`, { token: customer.token });
  assert.equal(profile.cityName, 'Lviv');
  assert.equal(profile.services[0].price, 100);
  for (const payload of [card, profile]) {
    const text = JSON.stringify(payload);
    assert.doesNotMatch(text, /"(phone|email|address|location)"/i);
    assert.ok(!text.includes(cheap.phone.slice(1)));
    assert.ok(!text.includes(address));
  }
});

test('page size is capped at 50', async () => {
  const one = await search('&pageSize=1&sort=pricelow&page=2');
  assert.equal(one.total, 2);
  assert.deepEqual(ids(one), [dear.id]);
  assert.equal((await search('&pageSize=50')).pageSize, 50);
  assert.equal((await search()).pageSize, 20);
  assertProblem(
    await api('GET', `/api/specialists?cityId=${cheap.cityId}&pageSize=51`, { token: customer.token }),
    400,
  );
});
