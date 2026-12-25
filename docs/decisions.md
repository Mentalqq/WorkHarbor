# Decisions

Choices that shape the code, with the reason and the cost.

| Decision | Why | Cost |
|---|---|---|
| Modular monolith, one database per module | Clear boundaries without running several services | No joins or transactions across modules |
| Opaque refresh tokens, stored as hashes and rotated | A session can be revoked, and a replayed token revokes the whole family | A database read on every refresh |
| 10-second grace for a replayed refresh token | A phone may send the same refresh twice on a bad network | A stolen token replayed in that window is refused but does not trigger revocation |
| OTP codes stored as an HMAC keyed by `Otp:HashKey` | A plain hash of six digits is quickly brute-forced; without the key a leaked table is useless | One more secret to manage. Changing it invalidates codes that are still open |
| At most 3 SMS codes per phone in 24 hours, counting only codes since the last successful sign-in | Limits SMS cost and code guessing without locking out people who sign in often | Someone who knows a phone number can still use up its codes for a day |
| Rate limits per IP address, applied before authentication | A flood is refused before any token or database work | Users behind one address share a limit, so the refresh limit is set high |
| Working hours stored as local time plus an IANA zone | Storing UTC would shift every schedule when the clocks change | Conversion happens per date |
| Overlapping bookings rejected by a PostgreSQL exclusion constraint | Two parallel requests can both pass a check in code; the database cannot be raced | EF Core cannot model it, so it is hand-written in the migration and guarded by a test |
| A request holds the slot for one hour, for at most 24 hours | The client is not left waiting, and the calendar is not blocked for long | The specialist sets the real duration on accepting, which can clash with a later booking and is then refused |
| Expired requests are recognised when read; a background task only updates the stored status | Correct at once, even if the task is late | The rule is applied in every query that reads a status |
| The client's address is shown to the specialist only after accepting | An address should not go to strangers | The specialist decides knowing only the city |
| Chat uses polling every 4 seconds, not WebSockets | Works with several API instances and bad networks without a message broker | Up to 4 seconds of delay, and more requests |
| The lowest price in search is calculated, not stored | It cannot go out of date | More work per search; revisit when a city has many thousands of specialists |
| Search shows the newest profiles first | There are no reviews yet, and oldest-first would bury every new specialist | Ranking must change once reviews exist |
| City matched by coordinates, not by name | Geocoders spell cities differently ("Kyiv", "Kiev") | Needs coordinates for every city |
| Photos stored in PostgreSQL behind `IFileStorage` | No extra service before launch | Must move to object storage as volume grows |
| MapLibre with OpenFreeMap and Nominatim | Free for commercial use | The public Nominatim server allows one request per second, so lookups share a queue of eight and extra ones get a 503. Production needs its own server |
| No integration-test project; `Scripts/api-check` calls the real running API instead | Unit tests stay fast and need no database, while sign-in, search, booking and chat are still checked against PostgreSQL on every pull request | These checks do not count towards the .NET coverage numbers, and a failure takes longer to trace |
| No MediatR, AutoMapper or FluentAssertions | Their current versions need a commercial licence | A little more hand-written code |
| Google, Apple and SMS are mocked in Development | The flows can be built before paid accounts exist | The host refuses to start outside Development until real providers are added |
