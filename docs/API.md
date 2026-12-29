# API

Development Swagger is served at /swagger. Legacy routes remain under /api. Use Bearer authorization for API clients. Browser requests use the HttpOnly session and X-KitobX header. Inspect X-Trace-Id when reporting failures.

| Method | Route | Behavior |
|---|---|---|
| GET | /api/v1/reservations/{id} | Returns mine and expiresAt in UTC |
| POST | /api/v1/reservations/{id} | Creates or returns the current buyer's hold |
| DELETE | /api/v1/reservations/{id} | Releases a hold owned by the caller |
| GET | /api/v1/booklistings/page?sort=personal | Genre and city recommendations |
| GET | /api/v1/booklistings/page?sort=history | Recently viewed books |
| GET | /health/live | Process response |
| GET | /health/ready | Database and configured external services |

Reservation failures include 400 for invalid IDs, 401 for missing login, 403 for ownership violations, 404 for missing listings and 409 for conflicts. SignalR connects at /api/live and supports Typing(conversationId), changed and typing.

POST /api/v1/handovers/{id}/confirm supports an optional offeredId query parameter for paired exchanges. POST /api/v1/auth/refresh rotates the browser refresh cookie. POST /api/v1/auth/confirm-email accepts userId and code from the email fragment.

## Additional endpoints under /api/v1

| Verb | Path | Purpose |
|---|---|---|
| POST | reservations/{listingId}/{requestId}/approve or reject | Seller decision |
| GET | market | Caller holds, offers (latest 100 each) and subscriptions |
| GET | market/listing/{id} | Price timeline and follower counts |
| PUT | market/watches/{id} | Use 0 to create, existing ID to update |
| DELETE | market/watches/{id} | Unsubscribe |
| DELETE | market/history | Clear personal views |
| POST | market/offers/send, accept or reject | ListingId, Amount and optional PreviousId |
| GET | market/stats?days=30 | Seller metrics |
| GET | market/suggest?q=... | Public title suggestions |
| GET | market/cycles | Exchange candidates |
| POST | market/cycles/{key}?accept=true | Participant vote |
| POST | market/restore/{id} | Admin restoration |

Use sort=following on the listing page endpoint for the subscribed seller feed.
