import assert from 'node:assert/strict';
import { test } from 'node:test';
import { setTimeout as sleep } from 'node:timers/promises';
import { api, assertProblem, code, expect, newPhone, signIn } from './lib/client.mjs';

const refresh = (refreshToken) => api('POST', '/api/auth/refresh', { body: { refreshToken } });
const me = (token) => api('GET', '/api/users/me', { token });
const graceMs = Number(process.env.API_REUSE_GRACE_SECONDS) * 1000;

test('phone sign-in returns a session for that phone', async () => {
  const session = await signIn();
  assert.ok(session.accessToken);
  assert.ok(session.refreshToken);
  assert.equal(session.user.phone, session.phone);
  assert.equal(session.user.provider, 'phone');
  assert.equal(session.user.isRegistrationComplete, false);
  const current = await me(session.token);
  assert.equal(current.status, 200);
  assert.equal(current.body.id, session.user.id);
});

test('a wrong code is 400', async () => {
  const phone = newPhone();
  await expect(204, 'POST', '/api/auth/phone/otp', { body: { phone } });
  const wrong = code === '000000' ? '111111' : '000000';
  assertProblem(await api('POST', '/api/auth/phone/verify', { body: { phone, code: wrong } }), 400);
});

test('refresh rotates the tokens', async () => {
  const session = await signIn();
  const next = await refresh(session.refreshToken);
  assert.equal(next.status, 200, next.text);
  assert.notEqual(next.body.refreshToken, session.refreshToken);
  assert.equal(next.body.user.id, session.user.id);
  assert.equal((await me(next.body.accessToken)).status, 200);
});

test('replaying a rotated token after the grace period revokes the family', async () => {
  const session = await signIn();
  const next = await refresh(session.refreshToken);
  assert.equal(next.status, 200, next.text);
  await sleep(graceMs + 500);

  assertProblem(await refresh(session.refreshToken), 401);
  assertProblem(await refresh(next.body.refreshToken), 401);
});

test('logout ends the refresh token', async () => {
  const session = await signIn();
  await expect(204, 'POST', '/api/auth/logout', { token: session.token });
  assertProblem(await refresh(session.refreshToken), 401);
});

test('no token is 401', async () => {
  assert.equal((await me()).status, 401);
  assert.equal((await api('GET', '/api/bookings?as=client&group=past')).status, 401);
});

test('a garbage token is 401', async () => {
  assert.equal((await me('not.a.token')).status, 401);
});
