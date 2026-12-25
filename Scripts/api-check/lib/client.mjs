import assert from 'node:assert/strict';
import { randomInt } from 'node:crypto';

const base = process.env.API_URL;
if (!base) throw new Error('API_URL is not set; run node Scripts/api-check/run.mjs');

export const code = '123456';

export async function api(method, path, { token, body, form, headers = {} } = {}) {
  const init = { method, headers: { ...headers } };
  if (token) init.headers.Authorization = `Bearer ${token}`;
  if (form) init.body = form;
  else if (body !== undefined) {
    init.headers['Content-Type'] = 'application/json';
    init.body = typeof body === 'string' ? body : JSON.stringify(body);
  }

  const response = await fetch(base + path, init);
  const text = await response.text();
  const type = response.headers.get('content-type') ?? '';
  return {
    status: response.status,
    type,
    text,
    body: text && type.includes('json') ? JSON.parse(text) : null,
  };
}

export async function expect(status, method, path, options) {
  const response = await api(method, path, options);
  assert.equal(response.status, status, `${method} ${path} -> ${response.status} ${response.text.slice(0, 600)}`);
  return response.body;
}

export function assertProblem(response, status) {
  assert.equal(response.status, status, response.text.slice(0, 600));
  assert.match(response.type, /^application\/problem\+json/);
  assert.equal(response.body.status, status);
  assert.ok(response.body.title);
  assert.doesNotMatch(response.text, /stackTrace|\n\s+at |\bat WorkHarbor\.|\.cs:line|System\.\w+Exception/);
}

export const newPhone = () => `+38067${String(randomInt(10_000_000)).padStart(7, '0')}`;

export async function signIn(phone = newPhone()) {
  await expect(204, 'POST', '/api/auth/phone/otp', { body: { phone } });
  const session = await expect(200, 'POST', '/api/auth/phone/verify', { body: { phone, code } });
  return { ...session, phone, token: session.accessToken };
}
