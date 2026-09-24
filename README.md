# WorkHarbor

.NET modular monolith backend (module: Identity) plus the Expo client in `App/`.

## Run the API

Needs SQL Server on `localhost:1433` (sa / `Your_strong_Passw0rd`), e.g. the Docker container from AiRoot.

```
dotnet run --project Host/WorkHarbor.Host
```

- Listens on `http://0.0.0.0:5213` (reachable from a phone on the LAN); environment `Development`.
- Swagger UI: `http://localhost:5213/swagger` (Development only). Health: `/health`.
- The database `WorkHarbor_Identity` is created and migrated on startup (Development only); a model change without a new migration fails startup with the `dotnet ef migrations add` command to run.

## Development sign-in

- Phone OTP: any E.164 number; the code is always `123456` (`Otp:FixedCode`), and is also written to the host log.
- Google / Apple: id token `mock:<subject>:<email>:<fullName>`, e.g. `mock:g-1:ann@example.com:Ann Lee`.
- The LocalTest providers (`Auth/LocalTest/`) are registered only in Development; elsewhere the host refuses to start until real providers are registered (`RealProvidersGuardHostedService`).

## Build and test

```
dotnet build WorkHarbor.slnx
dotnet test WorkHarbor.slnx
```

Unit tests only: no integration tests, no test databases. Infrastructure and the API are verified by running the host and calling it.

## Migrations

```
dotnet tool restore
dotnet ef migrations add <Name> --context IdentityModuleDbContext --project Identity/WorkHarbor.Identity.Infrastructure --startup-project Host/WorkHarbor.Host --output-dir Persistence/Migrations
```
