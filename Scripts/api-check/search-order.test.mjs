import assert from 'node:assert/strict';
import { test } from 'node:test';
import { expect } from './lib/client.mjs';
import { client, specialist } from './lib/fixtures.mjs';

test('recommended order is newest first', async () => {
  const older = await specialist({ city: 'Dnipro' });
  const newer = await specialist({ city: 'Dnipro' });
  const { token } = await client();

  for (const sort of ['', '&sort=recommended']) {
    const page = await expect(200, 'GET', `/api/specialists?cityId=${older.cityId}${sort}`, { token });
    assert.deepEqual(page.items.map((item) => item.id), [newer.id, older.id]);
  }
});
