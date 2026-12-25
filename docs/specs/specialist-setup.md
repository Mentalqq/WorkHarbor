# Specialist setup: the planning spec

> This is a planning spec kept as it was used to brief the AI agents, not user documentation. The owner decided
> each item before anything was built. Commercial terms and links to private notes were removed. S1–S9 are built.
> Bookings and holds in T5 were built later, from [find, book and chat](find-book-chat.md).

## Decided

### T1 — Availability is local time + zone id, never a frozen UTC pair
Working hours (e.g. Mon 9:00–18:00) are wall-clock local time, stored with the specialist's IANA zone id (from
their profile city, T2). Converting once to UTC and storing that would drift every DST transition. Convert to
UTC only when computing a concrete instant for a concrete date — the conversion, not the storage, is where DST
gets handled. Library: built-in `TimeZoneInfo` (free, reads the OS's IANA tzdata); NodaTime is not needed — DST
gaps/overlaps fall at night and touch almost no schedule. No special logic: an ambiguous time takes the default
(standard time); the one failure case, a skipped spring-forward time, gets a single guard (`IsInvalidTime` →
add one hour).

### T2 — Time zone comes from the city, not the country
A country can span zones, so `Location` carries the city's IANA zone id, not a per-country default.

### T3 — Display
API always sends UTC. A time tied to a place (booking, working hours) displays in that place's zone; a time tied
to the viewer (message timestamp) displays in the device zone. Never the reverse.

### T4 — `Locations` module (built)
Own module, own schema/DbContext, `.Contracts` from day one (Identity needs it immediately, not deferred).

- `CountryEntity` (IsoCode, EnglishName, DialCode, TimeFormat, IsEnabled) — one source of truth for both the phone
  step's dial codes and the location step's country list. `IsEnabled` hides a country without deleting its
  region/city data. `TimeFormat` is an enum (`TwelveHour`/`TwentyFourHour`), e.g. Ukraine 24h, Egypt 12h.
- `RegionEntity` (CountryId, EnglishName), `CityEntity` (RegionId, EnglishName, TimeZoneId) — down to village
  level. `TimeZoneId` satisfies T2, sourced from the same import.
- Data source: GeoNames (CC BY 4.0 — credited on the confirm-address screen).
- Launch scope: Egypt + Ukraine only; Russia/USA deferred — add rows + import + flip
  `IsEnabled` later, not a redesign.
- Endpoints: `GET /api/locations/countries` (`[AllowAnonymous]` — needed before login), `GET
  /api/locations/regions`, `GET /api/locations/cities` (both authorized, typeahead, capped).
- Identity's `Location` stores `RegionId`/`CityId` plus a name snapshot — not a live cross-module lookup on
  every read.
- Translation: backend stays English-only. App translates by **id**, never by name string (names can mismatch,
  e.g. "Kyiv"/"Kiev"); missing entries fall back to English. Independent of which countries are enabled.

### T5 — Availability model and booking UX (from the WorkHarbor design canvas)
- Weekly availability = per-day on/off + local start/end time. "Apply to all weekdays" is a UI bulk-fill
  convenience, not a separate model concept.
- Two booking paths need different data:
  - **Direct booking** (pick a specialist, pick a minute on their timeline) is a **hold on a start time**, not a
    booking with a known end — the specialist sets duration later, via chat.
  - **Open request** (no specialist chosen yet) takes a date + a time **range** at the job location; specialists
    propose an exact time inside it, client confirms one.
- Consequence: needs a free/busy **interval** read (weekly hours minus that day's holds/bookings), not a
  precomputed slot list.
- Both paths follow T3 (place-time): specialist's zone for direct booking, job location's zone for open
  requests — never the viewing client's device zone.
- **Overnight windows:** an end earlier than the start (e.g. Mon 22:00–06:00) means the window runs into the next
  morning and belongs to the day it starts on. Free/busy for a date = that day's window + the previous day's
  spill-over. No separate night-shift mode in the data. In the UI it is an explicit **"Night work" toggle inside the
  same time-wheel sheet** (on = the shift ends the next morning, shown as "+1"); with it off, an end at or before
  the start is invalid.
- A hold can be cancelled by the client any time before the specialist accepts, and by the specialist any time;
  the other side is notified.
- Time format (12h/24h): the default shown comes from the viewer's own country (`CountryEntity.TimeFormat`);
  the user can change it in settings later. Format is a reading preference, unlike the zone (T3), which is about
  the place.
- **Hold expiry:** each hold stores `ExpiresAt` = the earlier of (created + 24h, the held start time). Free/busy
  reads ignore expired holds, and a recurring `BackgroundService` sweep (every few minutes, one set-based
  `UPDATE` to `Expired`) marks them and triggers a push notification. No Quartz/Hangfire.
- **One `BookingEntity`** with a `Status`, no separate hold table. Statuses: `Held`, `Confirmed`, `InProgress`,
  `Done`, `Declined`, `CancelledByClient`, `CancelledBySpecialist`, `Expired`. Who cancelled is part of the status, not
  a separate field. The list may grow; one rule defines which statuses block the calendar (`Held`, `Confirmed`,
  `InProgress`), and one helper answers "is it cancelled".

## Build steps

One committable slice per step. Order of review: the owner reviews the **code** first; migrations are generated as
files, reviewed line by line afterwards (S10) and only then applied. Nothing is applied or committed without the
owner's approval, so S1–S9 are verified by build and unit tests only; the HTTP smoke test happens in S10.

### S1 — `Specialists` module
- New module (Domain, Application, Infrastructure, Api, own schema and DbContext, own `Test/Unit`), wired into the host.
- `SpecialistProfileEntity`: `UserId` (unique), `CityId`, `TimeZoneId` (T2), `Status` (`Draft`/`Live`), `Bio`.
- `POST /api/specialists/me` creates it (account role Specialist); `CityId` is validated through
  `Locations.Contracts` and its zone id snapshotted. The first city is the location from page 01 (the client's
  current or chosen location); after that the specialist owns it and can change it in the profile
  (`PUT /api/specialists/me/city` updates `CityId` and `TimeZoneId`; local availability times stay as they are).
- `GET /api/specialists/me` returns the profile and which steps are complete, so the app can resume.

### S2 — `Files` module
First storage is the database, as a binary column (`bytea` on PostgreSQL; never base64 text: +33%). Only uploads are stored: a Google
picture is kept as a URL, Apple sends none.
- New module `Files` (own schema and DbContext) with `.Contracts` holding `IFileStorage` (`Save`, `Delete`, `Open`);
  Identity and Specialists call it and store only the file id in their own rows, no cross-module foreign key.
- **One table per kind of file, not one shared table.** Now: `PublicPhotoEntity` (profile and work photos: id, owner
  user id, content type, size, thumbnail, content). Chat images get their own table when chat is built, so their
  volume never slows profile reads and they can move to the cloud store first. `Save` routes by `Purpose`.
- `Files` serves only public photos (any signed-in user). A private file such as a chat image is served by its own
  module after its own access check, then `IFileStorage.Open`. Files uploaded but never attached are swept after
  24 hours.
- Cost: the CPU is the re-encode on upload (roughly 50–150 ms per photo, once). Serving is a stream of 20–200 KB and
  cheap. Rules that keep it cheap: bytes live in their own table and are never loaded with other entities; a
  thumbnail is served in lists; responses carry `ETag` and `Cache-Control` so the app does not refetch.
- Every upload is re-encoded on the server (the app also shrinks it first) to WebP plus a 320 px thumbnail; the
  original is never kept. Size and quality are configured per `Purpose`: profile photo 512 px (about 30 KB), work
  photo 1280 px at quality 75–80 (about 200 KB), later chat image 1920 px at quality about 80 (250–450 KB). 1280 px
  checked in a browser; raise it after a test on a real phone if needed (config change only, old files keep their
  size). Library is chosen with a licence check at selection (ImageSharp's Split License is paid above a revenue
  threshold; SkiaSharp MIT and Magick.NET Apache-2.0 are candidates).
- Accepts jpeg/png/webp up to a size cap, checked by file signature.
- Cloud store (S3-compatible such as Cloudflare R2, or Azure Blob) is a separate task after 02: a new `IFileStorage`
  implementation plus a one-off copy of existing files; callers do not change. Required before chat ships, and when
  photos reach about 5–10 GB (backup size and serving cost; PostgreSQL has no small database cap).

### S3 — Step 1: Description and photos
- `PUT /api/specialists/me/description` (bio, max 1000). `SpecialistPhotoEntity`: file id, order, at most 5; add and
  remove endpoints.
- A photo is required to go live (S8): the uploaded profile photo, or the Google picture for Google accounts.
  Work photos stay optional.
- Profile photo lives on the account: `UserEntity` gets `PhotoFileId?` and `ExternalPhotoUrl?` (Google picture,
  saved at sign-in and refreshed on each Google sign-in; Apple sends none). `PUT /api/users/me/photo`. Shown photo =
  uploaded file, else Google URL, else initials.

### S4 — Step 2: Trades and services
Two catalogs in the database, each row with a stable `Key` (the app translates by key, since ids differ per
environment): `TradeEntity` (Plumbing, Electrical, Cleaning, Carpentry, Painting, Handyman, HVAC) and
`CatalogServiceEntity` (the services offered under a trade, e.g. "Kitchen sink installation"). A specialist picks
trades (`SpecialistTradeEntity`) and picks services from the catalog with their own price
(`SpecialistServiceEntity`: catalog service + price `decimal(18,2)`, one per catalog service). The mockup offers no
free-text services. Both catalogs are inserted by an idempotent seed on startup from a JSON file in the repo (upsert
by key), so adding a trade or service needs no migration; an admin screen comes later.
- Prices are always in the local currency of the specialist's country (EGP in Egypt, UAH in Ukraine): a foreign
  currency such as dollars or euros would add bank conversion fees. So `CountryEntity` in Locations gains
  `CurrencyCode`, and the app shows that code next to every price.
- `GET /api/trades` (trades with their catalog services), `PUT /api/specialists/me/trades`, service add / update
  price / delete. A service whose trade is not selected is refused, and so is removing a trade that still has services.

### S5 — Step 4: Availability
`AvailabilityWindowEntity`: weekday, local start and end (`TimeOnly`), several non-overlapping windows per day; end
earlier than start is night work, end equal to start is invalid (T5). One `TimeZoneInfo` converter from local windows
to UTC instants with the `IsInvalidTime` guard (T1). `PUT /api/specialists/me/availability` replaces the week.
Unit tests: night window, overlap, ambiguous and skipped DST time.
The same screen has a **"Hide my account"** switch (off by default; note: "You can hide your account any time to
stop receiving requests"). It sets `IsHidden` on the profile through `PUT /api/specialists/me/visibility`; a profile is
shown in search only when `Status = Live` and `IsHidden = false`. Existing bookings are not affected.

### S6 — Step 3: Payment methods
`SpecialistPaymentMethodEntity` (Cash, DirectTransfer, InApp), at least one.
`PUT /api/specialists/me/payment-methods`.

### S7 — Step 5: Notification preferences
New small module `Notifications` (own schema and DbContext; sending joins it later). Push and Sound per
category, stored per account (clients use the same Settings screen), storing only. `GET` / `PUT
/api/notification-preferences`. Everything is **off by default**; the specialist chooses in setup step 5, and while
notifications are off the Notifications screen (page 10) shows a locked state with a popup suggesting to turn them on.

### S8 — Step 6: Go live
`POST /api/specialists/me/publish` needs a bio of at least 5 characters, a photo (S3), at least one service and at
least one payment method, otherwise 409 naming the missing steps. Availability is not required to go live; without
windows the specialist just cannot be booked directly. The visibility endpoint from S5 backs both the Availability switch and the Settings switch "Visible to clients"
(the same flag, inverted).

### S9 — App
Wire the six screens to the endpoints; resume from the completed-steps list.

### S10 — Migrations and smoke test
Owner reviews line by line, then applies: `InitialIdentity`, `InitialLocations` (existing), and the new
`InitialSpecialists`, `InitialFiles`, `InitialNotifications`, plus changes to Identity (`UserEntity` photo
columns) and Locations (`CountryEntity.CurrencyCode`; `InitialLocations` is regenerated, it is still unapplied). Re-import GeoNames (EG + UA). Then an HTTP smoke test of every step.

