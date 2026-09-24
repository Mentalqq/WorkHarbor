# Running WorkHarbor locally

Two pieces run together: the .NET backend (`WorkHarbor.Host`) and the Expo app (`App/`).

## 1. Database

Docker Desktop must be running. Start the shared SQL Server container:

```
docker start airoot-mssql
```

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

In Development, the host applies any pending EF Core migration automatically on startup and creates the database if it doesn't exist yet (`WorkHarbor_Identity`, `WorkHarbor_Locations`). If the model and the latest migration don't match, startup fails on purpose with a message telling you to add a migration — that's a safety check, not a bug.

`InitialIdentity` and `InitialLocations` were regenerated in place (Block B: coordinates, address, language), so a database created from the earlier versions must be dropped before the next run. Address lookup calls Nominatim through the backend (`Locations:Geocoding` in `appsettings.json`), so the host needs internet access.

The `Locations` module's region/city data (Egypt, Ukraine) is seeded separately from a GeoNames import — an empty freshly-migrated database has the tables but no rows until that import runs.

## 3. Expo app

```
cd App
npx expo start
```

### Connect from your phone

- Phone and computer must be on the **same Wi-Fi**.
- Open Expo Go — it usually finds the dev server automatically (local network discovery).
- If it doesn't, in Expo Go tap **"Enter URL manually"** and type `exp://<your-computer's-LAN-IP>:8081`.

### Configuration

`App/.env` must point at the backend's LAN address:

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
| Expo/Metro dev server | 8081 |
