# Running WorkHarbor locally

Two pieces run together: the .NET backend (`WorkHarbor.Host`) and the Expo app (`App/`).

## 1. Database

Docker must be running. From the solution root, start PostgreSQL 17 on port 5434:

```
docker compose up -d
```

The password in `docker-compose.yml` and `appsettings.Development.json` is for local development only.

The backend creates its own databases automatically on first run (see "First run" below).

## 2. Backend

From the solution root (`WorkHarbor/`):

```
dotnet run --project Host/WorkHarbor.Host --launch-profile http
```

This binds `0.0.0.0:5213` (not just `localhost`), so a phone on the same Wi-Fi can reach it.

Verify it's up:

```
curl http://localhost:5213/openapi/v1.json
```

Swagger UI: `http://localhost:5213/swagger`.

To stop it: close the terminal, or find and kill the process listening on port 5213.

### First run / after a schema change

In Development, the host applies any pending EF Core migration automatically on startup and creates each module's database if it doesn't exist yet (`workharbor_identity`, `workharbor_locations`, `workharbor_specialists`, `workharbor_files`, `workharbor_notifications`, `workharbor_bookings`, `workharbor_messages`), with one schema and one `__ef_migrations_history` table per module. If the model and the latest migration don't match, startup fails on purpose with a message telling you to add a migration — that's a safety check, not a bug.

A normal pull needs nothing more. While the product is pre-launch an `Initial<Module>` migration may still be regenerated (see `regenerate` below); after that, a database created from the earlier version must be dropped before the next run:

```
docker exec workharbor-postgres psql -U postgres -c "DROP DATABASE workharbor_identity" -c "DROP DATABASE workharbor_locations" -c "DROP DATABASE workharbor_specialists" -c "DROP DATABASE workharbor_files" -c "DROP DATABASE workharbor_notifications" -c "DROP DATABASE workharbor_bookings" -c "DROP DATABASE workharbor_messages"
```

Address lookup calls Nominatim through the backend (`Locations:Geocoding` in `appsettings.json`), so the host needs internet access.

On the first start the host downloads region and city data for Egypt and Ukraine from GeoNames, which needs internet access. The import is all or nothing: if a download fails, the start fails and the next start tries again. It is skipped once the database has any countries.

### Dev databases and test data (Scripts/)

`Scripts/dev-db.ps1` recreates the local databases and keeps test data as SQL files in `Scripts/Data/<module>.sql`. It reads the databases from `appsettings.Development.json`, refuses non-localhost hosts, and works from any directory. `-Modules` is optional (default: all), e.g. `-Modules identity,specialists`.

| Action | What it does | Example |
|---|---|---|
| `regenerate` | Moves the module's `Persistence/Migrations` to `%TEMP%\workharbor-old-migrations\<timestamp>\`, then generates one fresh `Initial<Module>` migration | `.\Scripts\dev-db.ps1 regenerate -Modules notifications` |
| `reset` | Drops each database, recreates it from the migration, then applies the data files | `.\Scripts\dev-db.ps1 reset` |
| `apply` | Loads `Scripts/Data/<module>.sql` into the existing database (safe to re-run) | `.\Scripts\dev-db.ps1 apply -Modules specialists` |
| `export` | Dumps the module's current rows to `Scripts/Data/<module>.sql` (skips `otp_codes` and `refresh_sessions`) | `.\Scripts\dev-db.ps1 export` |

- Model changed: add a migration (see "Adding a migration"), or `regenerate` and then `reset` to start clean. `regenerate` replaces all of the module's migrations with one.
- Bookings: `regenerate` drops the hand-written overlap constraint. Add `migrationBuilder.Sql(BookingOverlapConstraint.CreateSql);` at the end of `Up` in the new `InitialBookings`; a test fails until you do.
- Add test data by creating it through the app or with SQL, then `export`.
- `Data/locations.sql` freezes the city list (the GeoNames import is skipped once countries exist). To re-import from GeoNames, delete `Scripts/Data/locations.sql` and run `reset -Modules locations`, or run `export` again after changing the data.

## 3. Expo app

```
cd App
npm ci
npx expo start
```

### Connect from your phone

- Phone and computer must be on the **same Wi-Fi**.
- Open Expo Go — it usually finds the dev server automatically (local network discovery).
- If it doesn't, in Expo Go tap **"Enter URL manually"** and type `exp://<your-computer's-LAN-IP>:8081`.

### Configuration

Copy `App/.env.example` to `App/.env`. It must point at the backend's LAN address:

```
EXPO_PUBLIC_API_URL=http://<your-computer's-LAN-IP>:5213
EXPO_PUBLIC_AUTH_MODE=mock
```

Your LAN IP can change when you reconnect to Wi-Fi — check it (`ipconfig`, look for the IPv4 address on your active adapter) if the app suddenly can't reach the server.

## Testing sign-in without real Google/Apple/SMS

Development mocks everything:

- **Phone OTP**: any phone number works, verification code is always `123456`.
- **Google/Apple**: `EXPO_PUBLIC_AUTH_MODE=mock` makes the app generate a fake external login itself — tapping "Continue with Google/Apple" signs in without a real account.

## Known port numbers

| Thing | Port |
|---|---|
| Backend (`WorkHarbor.Host`) | 5213 |
| PostgreSQL (`workharbor-postgres`) | 5434 |
| Expo/Metro dev server | 8081 |

## Checking the real API

```
node Scripts/api-check/run.mjs
```

It builds the host, starts it on its own port with temporary databases, runs the tests in `Scripts/api-check` over HTTP and
drops the databases. It needs Node and the PostgreSQL container from step 1, and does not touch the `workharbor_*` databases.

## Docker image

```
docker build -f Host/WorkHarbor.Host/Dockerfile -t workharbor .
```

The image listens on port 8080 and needs the settings from "Outside Development".

## Outside Development

The host does not start until real SMS and Google/Apple providers are registered. It also needs these settings, shown as environment variables:

| Setting | Purpose |
|---|---|
| `ConnectionStrings__Identity`, `__Locations`, `__Specialists`, `__Files`, `__Notifications`, `__Bookings`, `__Messages` | One database per module. Migrations are not applied automatically |
| `Jwt__SigningKey` | Signs access tokens, at least 32 bytes |
| `Otp__HashKey` | Keys the stored SMS code hashes, at least 32 bytes |
| `ForwardedHeaders__KnownProxies__0` or `ForwardedHeaders__KnownNetworks__0` | The reverse proxy's IP address or CIDR range. Without it every client seems to come from the proxy and shares one rate limit |
| `ASPNETCORE_HTTPS_PORT` | The public HTTPS port. Without it HTTP requests are not redirected |

Health checks: `/health/live` says the process is up, `/health` also checks all seven databases and returns 503 if one is unreachable. A probe over plain HTTP gets a redirect once the HTTPS port is set.

## Adding a migration

```
dotnet tool restore
dotnet ef migrations add <Name> --context IdentityModuleDbContext --project Identity/WorkHarbor.Identity.Infrastructure --startup-project Host/WorkHarbor.Host --output-dir Persistence/Migrations
```

The other modules work the same way with their own `<Module>ModuleDbContext`. Table, column and index names are lowercase snake_case.
