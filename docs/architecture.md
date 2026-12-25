# Architecture

WorkHarbor is one deployable API made of seven modules. Each module owns its data and exposes only a small contract, so it
could later become its own service.

```mermaid
flowchart TB
    App["Expo app (iOS, Android)"] -->|HTTP + JWT| Host["WorkHarbor.Host"]
    Host --> Identity & Specialists & Locations & Files & Notifications & Bookings & Messages
    Bookings -.->|Contracts| Identity
    Bookings -.->|Contracts| Specialists
    Messages -.->|Contracts| Identity
    Messages -.->|Contracts| Bookings
    Specialists -.->|Contracts| Identity
    Specialists -.->|Contracts| Locations
    Specialists -.->|Contracts| Files
    Identity -.->|Contracts| Files
    Identity --> DB1[(identity)]
    Specialists --> DB2[(specialists)]
    Locations --> DB3[(locations)]
    Files --> DB4[(files)]
    Notifications --> DB5[(notifications)]
    Bookings --> DB6[(bookings)]
    Messages --> DB7[(messages)]
    Locations --> Nominatim["Nominatim geocoding"]
```

## Modules

| Module | Owns |
|---|---|
| Identity | Phone, Google and Apple sign-in, accounts, sessions, profile, address |
| Specialists | Profile, trades, services and prices, weekly availability, payment methods, publishing, search, saved specialists |
| Locations | Countries, regions, cities, address lookup |
| Files | Photo upload, re-encoding, thumbnails, serving |
| Notifications | Notification preferences (sending is not built) |
| Bookings | Free start times, booking requests and their statuses, hold expiry |
| Messages | One chat per booking, read marks, unread counts |

`Common/` holds code shared by several modules, split by layer: `SharedKernel` has no EF Core or ASP.NET dependency,
`.Persistence` holds the EF Core parts and `.AspNetCore` the web parts.

## Layers inside a module

```
Api  →  Application  →  Domain  ←  Infrastructure
```

- **Domain:** entities and rules, no framework.
- **Application:** use cases and the interfaces they need.
- **Infrastructure:** EF Core and outside services, implementing those interfaces.
- **Api:** thin controllers. Only the host references Infrastructure.

## Enforced by tests

`Common/Test/Unit/WorkHarbor.Architecture.Tests` fails when:

- a module references another module except through its `.Contracts` project (all seven modules);
- a layer depends on an outer layer, or an inner layer uses EF Core or ASP.NET Core (all seven modules);
- a project references MediatR, AutoMapper or FluentAssertions;
- a new module is missing from the list these tests check.
