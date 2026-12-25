import { spawn, spawnSync } from 'node:child_process';
import { randomBytes } from 'node:crypto';
import { existsSync, readdirSync, readFileSync } from 'node:fs';
import { createServer } from 'node:net';
import path from 'node:path';
import { setTimeout as sleep } from 'node:timers/promises';

const here = import.meta.dirname;
const root = path.resolve(here, '../..');
const configuration = process.env.CONFIGURATION ?? 'Release';
const hostProject = path.join(root, 'Host', 'WorkHarbor.Host');
const hostDirectory = path.join(hostProject, 'bin', configuration, 'net10.0');
const hostDll = path.join(hostDirectory, 'WorkHarbor.Host.dll');

const pg = {
  host: process.env.PGHOST ?? '127.0.0.1',
  port: process.env.PGPORT ?? '5434',
  user: process.env.PGUSER ?? 'postgres',
  password: process.env.PGPASSWORD ?? 'Dev_postgres_Passw0rd',
  container: process.env.PGCONTAINER ?? 'workharbor-postgres',
};

const modules = ['identity', 'locations', 'specialists', 'files', 'notifications', 'bookings', 'messages'];
const prefix = `whci_${randomBytes(4).toString('hex')}`;
const database = (module) => `${prefix}_${module}`;
const reuseGraceSeconds = 1;

const hasPsql = spawnSync('psql', ['--version']).status === 0;
let hostProcess;
let testProcess;
let hostLog = '';
let cleanup;
let interrupted = false;

function psql(db, sql) {
  const args = ['-U', pg.user, '-d', db, '-v', 'ON_ERROR_STOP=1', '-q'];
  const [command, commandArgs] = hasPsql
    ? ['psql', ['-h', pg.host, '-p', pg.port, ...args]]
    : ['docker', ['exec', '-i', pg.container, 'psql', ...args]];
  const result = spawnSync(command, commandArgs, {
    input: sql,
    encoding: 'utf8',
    env: { ...process.env, PGPASSWORD: pg.password },
  });
  if (result.status !== 0) throw new Error(`psql failed on ${db}: ${result.stderr || result.error}`);
}

const freePort = () =>
  new Promise((resolve, reject) => {
    const server = createServer().on('error', reject);
    server.listen(0, '127.0.0.1', () => {
      const { port } = server.address();
      server.close(() => resolve(port));
    });
  });

const exited = (child) =>
  child.exitCode !== null || child.signalCode !== null
    ? Promise.resolve()
    : new Promise((resolve) => child.once('exit', resolve));

function hostEnvironment(url) {
  const environment = {
    ...process.env,
    ASPNETCORE_ENVIRONMENT: 'Development',
    ASPNETCORE_URLS: url,
    Otp__FixedCode: '123456',
    Session__RotationReuseGraceSeconds: String(reuseGraceSeconds),
    RateLimiting__OtpRequestPerIpLimit: '100000',
    RateLimiting__OtpVerifyPerIpLimit: '100000',
    RateLimiting__RefreshPerIpLimit: '100000',
    RateLimiting__OtpRequestPerPhoneIntervalSeconds: '0',
    RateLimiting__OtpRequestPerPhonePerHour: '1000',
    RateLimiting__OtpRequestMaxSendsPerPhone: '1000',
    // Nothing may reach GeoNames or Nominatim: every outbound HTTP call is sent to a closed port.
    Locations__Geocoding__BaseUrl: 'http://127.0.0.1:1',
    HTTP_PROXY: 'http://127.0.0.1:1',
    HTTPS_PROXY: 'http://127.0.0.1:1',
    NO_PROXY: '127.0.0.1,localhost',
  };
  for (const module of modules) {
    const name = module[0].toUpperCase() + module.slice(1);
    environment[`ConnectionStrings__${name}`] =
      `Host=${pg.host};Port=${pg.port};Database=${database(module)};Username=${pg.user};Password=${pg.password}`;
  }
  return environment;
}

function startHost(url) {
  // A new host would recreate the databases the cleanup is dropping.
  if (interrupted) throw new Error('Interrupted.');
  hostLog = '';
  hostProcess = spawn('dotnet', [hostDll], { cwd: hostDirectory, env: hostEnvironment(url) });
  for (const stream of [hostProcess.stdout, hostProcess.stderr]) {
    stream.setEncoding('utf8').on('data', (text) => (hostLog += text));
  }
  hostProcess.on('error', (error) => (hostLog += error.message));
}

// The GeoNames import runs right after the Locations migration, so the first start is left to fail on it
// (no network), and the frozen city list is loaded before the second one.
async function loadLocations(url) {
  startHost(url);
  const timedOut = await Promise.race([exited(hostProcess).then(() => false), sleep(60_000, true, { ref: false })]);
  if (timedOut || !hostLog.includes('Seeding Locations reference data')) {
    throw new Error('The first start did not stop at the GeoNames import.');
  }
  const sql = readFileSync(path.join(root, 'Scripts', 'Data', 'locations.sql'), 'utf8')
    .split(/\r?\n/)
    .filter((line) => !line.startsWith('\\'))
    .join('\n');
  psql(database('locations'), sql);
}

async function waitForHealth(url) {
  const deadline = Date.now() + 60_000;
  while (Date.now() < deadline) {
    if (hostProcess.exitCode !== null) throw new Error('The host stopped while starting.');
    try {
      if ((await fetch(`${url}/health`)).ok) return;
    } catch {
      // not listening yet
    }
    await sleep(250);
  }
  throw new Error('The host did not become healthy in 60 seconds.');
}

function runTests(url) {
  const files = readdirSync(here)
    .filter((file) => file.endsWith('.test.mjs'))
    .map((file) => path.join(here, file));
  testProcess = spawn(
    process.execPath,
    ['--test', '--test-reporter=spec', `--test-concurrency=${files.length}`, '--test-timeout=60000', ...files],
    {
      stdio: 'inherit',
      env: { ...process.env, API_URL: url, API_REUSE_GRACE_SECONDS: String(reuseGraceSeconds) },
    },
  );
  return new Promise((resolve) => testProcess.once('exit', (code) => resolve(code ?? 1)));
}

const cleanUp = () => (cleanup ??= stopAndDrop());

async function stopAndDrop() {
  for (const child of [testProcess, hostProcess]) {
    if (child?.pid) {
      child.kill();
      await exited(child);
    }
  }
  for (const module of modules) {
    try {
      psql('postgres', `DROP DATABASE IF EXISTS ${database(module)} WITH (FORCE);`);
    } catch (error) {
      console.error(error.message);
      process.exitCode = 1;
    }
  }
}

for (const signal of ['SIGINT', 'SIGTERM', 'SIGHUP', 'SIGBREAK']) {
  process.on(signal, async () => {
    if (interrupted) return;
    interrupted = true;
    await cleanUp();
    process.exit(130);
  });
}

const started = Date.now();
try {
  if (!existsSync(hostDll)) {
    const build = spawnSync('dotnet', ['build', hostProject, '--configuration', configuration, '-m:4'], {
      stdio: 'inherit',
    });
    if (build.status !== 0) throw new Error('The host did not build.');
  }
  // Fails early, before any host starts, when Postgres is unreachable.
  psql('postgres', 'SELECT 1;');

  const url = `http://127.0.0.1:${await freePort()}`;
  await loadLocations(url);
  startHost(url);
  await waitForHealth(url);
  process.exitCode = await runTests(url);
  if (process.exitCode !== 0) console.error(`\n--- host log ---\n${hostLog}`);
} catch (error) {
  if (!interrupted) console.error(`${error.message}\n\n--- host log ---\n${hostLog}`);
  process.exitCode = 1;
} finally {
  await cleanUp();
  console.log(`api-check finished in ${Math.round((Date.now() - started) / 1000)} s, databases ${prefix}_* dropped`);
}
