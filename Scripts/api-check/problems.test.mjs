import { test } from 'node:test';
import { api, assertProblem, signIn } from './lib/client.mjs';

test('errors are problem details without a stack trace', async () => {
  const { token } = await signIn();
  const missing = '01900000-0000-7000-8000-000000000000';

  assertProblem(await api('POST', '/api/auth/phone/otp', { body: { phone: '12' } }), 400);
  assertProblem(await api('POST', '/api/auth/phone/otp', { body: '{"phone":' }), 400);
  assertProblem(await api('GET', '/api/specialists', { token }), 400);
  assertProblem(await api('GET', `/api/specialists/${missing}`, { token }), 404);
  assertProblem(await api('GET', `/api/bookings/${missing}`, { token }), 404);
  assertProblem(await api('GET', `/api/conversations/${missing}/messages`, { token }), 404);
});
