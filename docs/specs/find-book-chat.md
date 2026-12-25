# Find, book and chat: the planning spec

> A planning spec used to brief the AI agents, not user documentation. It follows [specialist setup](specialist-setup.md)
> and keeps its rules T1–T5.

## Scope

A client finds a specialist, asks for a start time and agrees the details in a chat. A specialist finishes setup in the
app, answers requests and tracks jobs.

Left out on purpose:

| Not built | Why |
|---|---|
| Payments and commission | The payment provider's payout and split terms are not confirmed, and they decide the money flow |
| Open requests to all specialists | Who pays the posting fee is undecided |
| Reviews and ratings | Need finished jobs first. Until then the app shows "No reviews yet" |
| Push notifications | Need a real device build and push credentials |
| Online status, photos in chat | Not needed for a first booking. Chat photos also need cloud storage first |

## F1 — Contracts between modules

- `Identity.Contracts` `IAccountLookup`
  - `FindManyAsync(userIds)` returns name and photo for lists, in one query.
  - `FindAddressAsync(userId)` returns city and street address, used only when a booking is created.
- `Specialists.Contracts` `ISpecialistLookup`
  - `FindAsync(specialistId)` returns `SpecialistId`, `UserId`, `IsBookable` (live and not hidden), `TimeZoneId`,
    `CurrencyCode`.
  - `FindByUserIdAsync(userId)` returns the same.
  - `FindServiceAsync(specialistId, serviceId)` returns `ServiceId`, `CatalogServiceId`, `Key`, `Name`, `Price`.
  - `GetWorkingIntervalsAsync(specialistId, date)` returns UTC intervals clipped to that local day.
- `Bookings.Contracts` `IBookingLookup.FindAsync(bookingId)` returns both user ids and whether messages may be sent.

`specialistId` is always the profile id, never the user id.

## F2 — Search (in `Specialists`)

- `GET /api/specialists?cityId=&tradeId=&minPrice=&maxPrice=&paymentMethod=&availableNow=&sort=&page=&pageSize=`
  - `cityId` is required, so every result shares one time zone. Page size defaults to 20, at most 50.
  - Only live, visible profiles. The caller's own profile is left out.
  - Price filter: at least one service inside the range (of the chosen trade, when one is chosen).
  - `sort`: `recommended` (newest first), `pricelow`, `pricehigh`. Ties are broken by id, so pages are stable.
  - Returns `{ items, page, pageSize, total }`. Item: `id`, `fullName`, `photoFileId`, `externalPhotoUrl`,
    `bioSnippet` (at most 140 characters), `tradeIds`, `fromPrice`, `currencyCode`, `isSaved`.
- `GET /api/specialists/{id}`: the public profile. Adds full `bio`, `cityName`, `timeZoneId`, `photos`, `services`,
  `availability`, `paymentMethods`. 404 when draft or hidden, except for its owner.
- `PUT` and `DELETE /api/specialists/{id}/saved` (204, both safe to repeat) and `GET /api/specialists/saved` (paged, same
  item). A saved profile that is hidden later drops out of the list and returns when it is visible again.
- Never returned: phone, e-mail, address.
- "Available now" is a pure, tested domain function on local weekday and time, night shifts included.
- Publishing also requires a name, because Apple and Google accounts can have none. `missingSteps` gains `name`, and
  `steps` gains `name`.

## F3 — Bookings (new module)

One `BookingEntity`, statuses from T5: `Held`, `Confirmed`, `InProgress`, `Done`, `Declined`, `CancelledByClient`,
`CancelledBySpecialist`, `Expired`, `NotStarted`.

| Action | Who | From | To |
|---|---|---|---|
| create | client | | `Held` |
| accept (`durationMinutes` 15–1440, `price`) | specialist | `Held` | `Confirmed` |
| decline | specialist | `Held` | `Declined` |
| cancel | client | `Held`, `Confirmed` | `CancelledByClient` |
| cancel | specialist | `Confirmed` | `CancelledBySpecialist` |
| start (from 2 hours before the start time) | specialist | `Confirmed` | `InProgress` |
| complete | specialist | `InProgress` | `Done` |

- A hold has no real length yet, so it blocks 60 minutes until it is accepted with a duration.
- A hold expires at the earlier of 24 hours after creation and its start time. An expired hold counts as expired
  everywhere at once; a background sweep only stores the status.
- A confirmed job that nobody started counts as `NotStarted` 24 hours after its end, in the same way. It moves to `past`,
  and the specialist no longer sees the address.
- **Two bookings can never overlap.** The service checks, and a PostgreSQL exclusion constraint on the specialist and the
  time range decides races. Losing a race is a 409.
- Accepting may not overlap another blocking booking. Only one job can be in progress per specialist.
- A client can have at most 5 open holds, parallel requests included. Nobody can book themselves. Start: in the future,
  at most 60 days ahead, whole minutes (anything else is a 400).
- The service name, key, price, currency, time zone, city and address are copied into the booking, so later edits never
  change it.
- **Address privacy:** the specialist sees only the city until the booking is confirmed, and loses the address again if it
  is cancelled.

Endpoints:

- `GET /api/bookings/free-times?specialistId=&from=&days=` (days 1–14) returns `{ timeZoneId, days: [{ date, intervals:
  [{ start, end }] }] }`. `end` is exclusive: every whole minute from `start` up to, but not including, `end` is a valid
  start. A start whose hold ends exactly as the next booking begins is valid, and so is one exactly when the previous
  booking ends.
- `POST /api/bookings` `{ specialistId, serviceId, startsAt, note }` (note optional, at most 500) → 201.
- `GET /api/bookings?as=client|specialist&group=requests|upcoming|past&page=&pageSize=`. `requests` = held, `upcoming` =
  confirmed and in progress (both soonest first), `past` = the rest (newest first).
- `GET /api/bookings/{id}`, `POST /api/bookings/{id}/accept|decline|cancel|start|complete`. A booking the caller is not
  part of is 404. An action not allowed in the current status is 409.
- Booking: `id`, `status`, `myRole`, `specialistId`, `otherParty { userId, fullName, photoFileId, externalPhotoUrl }`,
  `service { catalogServiceId, key, name }`, `price`, `currencyCode`, `startsAt`, `endsAt`, `expiresAt`, `timeZoneId`,
  `city`, `address`, `note`, `canMessage`, `canStart`.

## F4 — Messages (new module)

- One conversation per booking, created by its first message. Only its client and specialist can read or write; others get
  404. Writing is refused (409) once the booking is declined, cancelled, expired or not started; reading stays possible.
- Messages are numbered per conversation (`sequence`), so polling can never skip one.
- The app sends a `clientMessageId`. Sending it twice returns the first message, so Retry never duplicates.
- Text only, 1–2000 characters.
- `GET /api/conversations?page=&pageSize=` → `{ bookingId, otherParty, lastMessage { body, sentAt, isMine }, unreadCount }`,
  latest first.
- `GET /api/conversations/{bookingId}/messages?after=&before=&limit=` → `{ items: [{ id, clientMessageId, sequence, body,
  sentAt, isMine }], otherReadSequence, canSend }`, oldest first. No cursor means the latest. Limit defaults to 50, at most 100.
- `POST /api/conversations/{bookingId}/messages` `{ clientMessageId, body }` → 201.
- `PUT /api/conversations/{bookingId}/read` `{ sequence }` → 204. Never moves backwards.
- `GET /api/conversations/unread-count` → `{ count }`.
- **Polling, not SignalR.** The open chat asks for new messages every 4 seconds. That is enough before push exists and
  needs no connection state on the server.

## F5 — App

- **Specialist setup:** description and photos, trades and services, payment methods, weekly hours, notifications, go live.
  It resumes at the first unfinished step.
- **Client tabs:** Search, Bookings, Messages, Settings. **Specialist tabs:** Bookings, Messages, Settings.
- Times at a place use the place's zone and say so when it differs from the phone's.
- Every list has loading, empty and error states. English and Arabic, right-to-left included.
