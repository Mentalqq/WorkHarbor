# Decisions

Choices that shape the code, with the reason and the cost.

| Decision | Why | Cost |
|---|---|---|
| Modular monolith, one database per module | Clear boundaries without running several services | No joins or transactions across modules |
| Opaque refresh tokens, stored as hashes and rotated | A session can be revoked, and a replayed token revokes the whole family | A database read on every refresh |
| 10-second grace for a replayed refresh token | A phone may send the same refresh twice on a bad network | A stolen token replayed in that window is refused but does not trigger revocation |
| OTP codes stored in plain text | A plain hash of six digits is quickly brute-forced; expiry, attempt and send limits do the protecting | A database leak exposes unexpired codes. A keyed hash would close this |
| Working hours stored as local time plus an IANA zone | Storing UTC would shift every schedule when the clocks change | Conversion happens per date |
| City matched by coordinates, not by name | Geocoders spell cities differently ("Kyiv", "Kiev") | Needs coordinates for every city |
| Photos stored in PostgreSQL behind `IFileStorage` | No extra service before launch | Must move to object storage as volume grows |
| MapLibre with OpenFreeMap and Nominatim | Free for commercial use | The public Nominatim server allows one request per second, so production needs its own |
| Unit tests only, no integration-test project | Keeps the suite fast and free of test databases. Infrastructure and Api are checked against the running host | Those layers have little or no automated coverage |
| No MediatR, AutoMapper or FluentAssertions | Their current versions need a commercial licence | A little more hand-written code |
| Google, Apple and SMS are mocked in Development | The flows can be built before paid accounts exist | The host refuses to start outside Development until real providers are added |
