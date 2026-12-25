# WorkHarbor

A marketplace app where people find local tradespeople, such as plumbers, electricians and cleaners, book a time and chat
about the job. Specialists publish a profile with services, prices and working hours.

The project has a .NET 10 API and a React Native app, and it is built with AI agents under written rules:
[how that works](docs/ai-workflow.md).

<p>
  <img src="docs/images/sign-in.jpg" width="230" alt="Sign-in screen with Google, Apple and phone options">
  <img src="docs/images/location.jpg" width="230" alt="Choosing an address on a map of Cairo">
  <img src="docs/images/confirm-address.jpg" width="230" alt="Confirming the address, with a privacy switch">
</p>
<p>
  <img src="docs/images/search.jpg" width="230" alt="Search results: three plumbers with their prices">
  <img src="docs/images/book.jpg" width="230" alt="Booking a specialist: service, day and free start times">
  <img src="docs/images/chat.jpg" width="230" alt="Chat between a client and a specialist about a job">
</p>

## Status

In development, not released.

| Area | API | App |
|---|---|---|
| Sign-in by phone code, Google or Apple (mocked in Development) | Done | Done |
| Role, map-based address, English and Arabic | Done | Done |
| Specialist setup: trades, services, prices, hours, photos, publishing | Done | Done |
| Search with filters, public profiles, saved specialists | Done | Done |
| Booking: free times, requests, accepting, job statuses | Done | Done |
| Chat for each booking | Done | Done |
| Notification preferences (sending is not built) | Done | Done |
| Payments, reviews, push notifications | Not started | Not started |

## Worth a look

- **Module boundaries are tested.** Seven modules, each with its own database, talk only through small contract projects.
  [Architecture tests](Common/Test/Unit/WorkHarbor.Architecture.Tests) fail if that is broken.
- **Sessions can be revoked.** Refresh tokens are stored as hashes and rotated on every use. Replaying an old one ends the
  whole session family.
- **A slot cannot be booked twice.** PostgreSQL itself rejects overlapping bookings, so parallel requests are safe.
- **Chat messages are not lost or doubled.** They are numbered in order, and a retry returns the message already stored.
- **Working hours survive clock changes.** They are stored as local time with a time zone, including night shifts.
- **Abuse is limited.** Sign-in, refresh and address search are rate-limited, and SMS codes are stored only as keyed hashes.
- **Uploads are not trusted.** Photos are checked by signature, limited by size and pixel count, then re-encoded.

More: [architecture](docs/architecture.md) and [decisions with their costs](docs/decisions.md).

## Stack

| Part | Uses |
|---|---|
| API | .NET 10, ASP.NET Core, EF Core, PostgreSQL 17, FluentValidation, Serilog |
| App | React Native, Expo 57, TypeScript, MapLibre |
| Tests | xUnit, NSubstitute, NetArchTest, Jest, React Native Testing Library |

## Run it

You need the .NET 10 SDK and Docker. The first start downloads city data, so it also needs internet access.

```
docker compose up -d
dotnet run --project Host/WorkHarbor.Host
```

Open `http://localhost:5213/swagger`. Databases are created and migrated automatically. To sign in, request a code for any
phone number and enter `123456`.

To run the mobile app, manage test data or add a migration, see [RUNNING.md](RUNNING.md).

## Test it

```
dotnet test WorkHarbor.slnx
cd App && npm ci && npm run lint && npm run typecheck && npm run test:coverage
node Scripts/api-check/run.mjs
```

There are 1,024 backend tests (unit and architecture) and 358 app tests, which cover about 95% of the app's lines. The last
command starts the real API on temporary databases and checks it with 33 tests over HTTP; it needs `docker compose up -d`.
CI runs all of this on every pull request.

## Licence

Published for viewing and evaluation only: see [LICENSE](LICENSE).
