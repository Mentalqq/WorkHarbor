# WorkHarbor

.NET modular monolith backend (module: Identity) plus the Expo client in `App/`.

## Run the API

Needs PostgreSQL on `localhost:5432` (user `postgres`, dev-only password in `Host/WorkHarbor.Host/appsettings.Development.json`), e.g. the `airoot-postgres` Docker container: `docker start airoot-postgres`.

```
dotnet run --project Host/WorkHarbor.Host
```

- Listens on `http://0.0.0.0:5213` (reachable from a phone on the LAN); environment `Development`.
- Swagger UI: `http://localhost:5213/swagger` (Development only). Health: `/health`.
- One database per module (`workharbor_identity`, `workharbor_locations`, `workharbor_specialists`, `workharbor_files`, `workharbor_notifications`) is created and migrated on startup (Development only), each with its own schema and `__ef_migrations_history` table; a model change without a new migration fails startup with the `dotnet ef migrations add` command to run.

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
dotnet ef migrations script --context IdentityModuleDbContext --project Identity/WorkHarbor.Identity.Infrastructure --startup-project Host/WorkHarbor.Host
```

The same pair works for `LocationsModuleDbContext`, `SpecialistsModuleDbContext`, `FilesModuleDbContext` and `NotificationsModuleDbContext` in their own modules. `script` prints the SQL a migration would run without connecting to a database. Tables, columns, keys and indexes are lowercase snake_case (`identity.auth_credentials`, `created_at`, `ux_auth_credentials_provider_external_subject`) via `UseModuleNpgsql`; give an index its name with a lowercase `ux_`/`ix_` `HasDatabaseName`.
