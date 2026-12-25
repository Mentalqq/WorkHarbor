import assert from 'node:assert/strict';
import { test } from 'node:test';
import { api, assertProblem, expect, signIn } from './lib/client.mjs';
import { findCity, firstTrade, setPhoto, upload, weekdays } from './lib/fixtures.mjs';

test('a specialist goes from nothing to published', async () => {
  const { token } = await signIn();
  const call = (status, method, path, body) => expect(status, method, `/api/specialists/me${path}`, { token, body });
  const refused = async (missing) => {
    const response = await api('POST', '/api/specialists/me/publish', { token });
    assertProblem(response, 409);
    assert.deepEqual(response.body.missingSteps, missing);
  };

  await expect(200, 'PUT', '/api/users/me/role', { token, body: { role: 'specialist' } });
  const city = await findCity(token, 'Kyiv');
  const created = await call(201, 'POST', '', { cityId: city.id });
  assert.equal(created.status, 'draft');
  assert.equal(created.cityId, city.id);
  assert.equal(created.currencyCode, 'UAH');
  assert.equal(created.timeZoneId, 'Europe/Kyiv');
  await refused(['name', 'description', 'services', 'payMethods']);

  await expect(200, 'PUT', '/api/users/me/profile', { token, body: { fullName: 'Olena Specialist' } });
  await call(200, 'PUT', '/description', { bio: 'Plumbing and small repairs.' });
  await refused(['description', 'services', 'payMethods']);

  await setPhoto(token);
  const trade = await firstTrade(token);
  await call(200, 'PUT', '/trades', { tradeIds: [trade.id] });
  await call(200, 'POST', '/services', { catalogServiceId: trade.services[0].id, price: 400 });
  const priced = await call(200, 'POST', '/services', { catalogServiceId: trade.services[1].id, price: 650.5 });
  assert.deepEqual(priced.services.map((service) => service.price).sort((a, b) => a - b), [400, 650.5]);
  await refused(['payMethods']);

  await call(200, 'PUT', '/payment-methods', { methods: ['cash', 'directtransfer'] });
  assertProblem(
    await api('PUT', '/api/specialists/me/availability', {
      token,
      body: { windows: [{ dayOfWeek: 'monday', start: '09:00:00', end: '18:00:00' }] },
    }),
    400,
  );
  const hours = await call(200, 'PUT', '/availability', {
    windows: weekdays.slice(0, 5).map((dayOfWeek) => ({ dayOfWeek, start: '09:00', end: '18:30' })),
  });
  assert.equal(hours.availability.length, 5);
  assert.deepEqual(hours.availability[0], { dayOfWeek: 'monday', start: '09:00', end: '18:30' });

  const work = await upload(token, 'workPhoto');
  assert.equal(work.status, 201, work.text);
  const photos = await call(200, 'POST', '/photos', { fileId: work.body.fileId });
  assert.deepEqual(photos.photos.map((photo) => photo.fileId), [work.body.fileId]);

  const published = await call(200, 'POST', '/publish');
  assert.equal(published.status, 'live');
  assert.equal(published.isHidden, false);
  assert.deepEqual(published.steps, { name: true, description: true, services: true, availability: true, payMethods: true });
});

test('an upload that is not an image is refused', async () => {
  const { token } = await signIn();
  assertProblem(await upload(token, 'profilePhoto', Buffer.from('just text, not a picture')), 400);
  const truncated = Buffer.from([0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a, 1, 2, 3]);
  assertProblem(await upload(token, 'profilePhoto', truncated), 400);
});

test('an unknown upload purpose is refused', async () => {
  const { token } = await signIn();
  assertProblem(await upload(token, 'avatar'), 400);
});
