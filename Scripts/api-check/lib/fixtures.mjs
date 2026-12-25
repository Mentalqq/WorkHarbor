import assert from 'node:assert/strict';
import { setTimeout as sleep } from 'node:timers/promises';
import { api, expect, signIn } from './client.mjs';
import { png } from './png.mjs';

export const address = 'Volodymyrska 10, flat 7';

export const weekdays = ['monday', 'tuesday', 'wednesday', 'thursday', 'friday', 'saturday', 'sunday'];

export async function findCity(token, name) {
  const regions = await expect(200, 'GET', '/api/locations/regions?countryCode=UA', { token });
  for (const region of regions) {
    const cities = await expect(200, 'GET', `/api/locations/cities?regionId=${region.id}&q=${name}`, { token });
    const city = cities.find((item) => item.name === name);
    if (city) return city;
  }
  assert.fail(`City ${name} is not in the loaded locations`);
}

export async function firstTrade(token) {
  const trades = await expect(200, 'GET', '/api/trades', { token });
  return trades.find((trade) => trade.services.length >= 2);
}

export async function upload(token, purpose, bytes = png(), type = 'image/png') {
  for (;;) {
    const form = new FormData();
    form.set('purpose', purpose);
    form.set('file', new Blob([bytes], { type }), 'photo.png');
    const response = await api('POST', '/api/files/photos', { token, form });
    // Uploads are capped globally at 4 at once, and test files run in parallel.
    if (response.status !== 429) return response;
    await sleep(100);
  }
}

export async function setPhoto(token) {
  const uploaded = await upload(token, 'profilePhoto');
  assert.equal(uploaded.status, 201, uploaded.text);
  await expect(200, 'PUT', '/api/users/me/photo', { token, body: { fileId: uploaded.body.fileId } });
}

export async function setAccount(token, role, fullName) {
  await expect(200, 'PUT', '/api/users/me/profile', { token, body: { fullName } });
  await expect(200, 'PUT', '/api/users/me/role', { token, body: { role } });
}

export async function setLocation(token) {
  await expect(200, 'PUT', '/api/users/me/location', {
    token,
    body: {
      countryCode: 'UA',
      city: 'Kyiv',
      region: 'Kyiv City',
      address,
      latitude: 50.4488,
      longitude: 30.5139,
      postalCode: null,
      isAddressPrivate: true,
    },
  });
}

export async function client() {
  const session = await signIn();
  await setAccount(session.token, 'client', 'Test Client');
  await setLocation(session.token);
  return session;
}

export async function specialist({ city = 'Kyiv', price = 500, publish = true } = {}) {
  const session = await signIn();
  const { token } = session;
  await setAccount(token, 'specialist', 'Test Specialist');
  await setPhoto(token);
  const { id: cityId } = await findCity(token, city);
  const me = await expect(201, 'POST', '/api/specialists/me', { token, body: { cityId } });
  const trade = await firstTrade(token);

  await expect(200, 'PUT', '/api/specialists/me/description', { token, body: { bio: 'Careful and punctual work.' } });
  await expect(200, 'PUT', '/api/specialists/me/trades', { token, body: { tradeIds: [trade.id] } });
  const withService = await expect(200, 'POST', '/api/specialists/me/services', {
    token,
    body: { catalogServiceId: trade.services[0].id, price },
  });
  await expect(200, 'PUT', '/api/specialists/me/payment-methods', { token, body: { methods: ['cash'] } });
  await expect(200, 'PUT', '/api/specialists/me/availability', {
    token,
    body: { windows: weekdays.map((dayOfWeek) => ({ dayOfWeek, start: '00:00', end: '23:59' })) },
  });
  if (publish) await expect(200, 'POST', '/api/specialists/me/publish', { token });

  return { ...session, id: me.id, cityId, tradeId: trade.id, serviceId: withService.services[0].id };
}

export function at(daysAhead, hourUtc = 10, minute = 0) {
  const date = new Date();
  date.setUTCDate(date.getUTCDate() + daysAhead);
  date.setUTCHours(hourUtc, minute, 0, 0);
  return date.toISOString();
}

export const bookingBody = (provider, startsAt, note) => ({
  specialistId: provider.id,
  serviceId: provider.serviceId,
  startsAt,
  note,
});

export const book = (customer, provider, startsAt, note) =>
  expect(201, 'POST', '/api/bookings', { token: customer.token, body: bookingBody(provider, startsAt, note) });

export const act = (status, who, bookingId, action, body) =>
  expect(status, 'POST', `/api/bookings/${bookingId}/${action}`, { token: who.token, body });
