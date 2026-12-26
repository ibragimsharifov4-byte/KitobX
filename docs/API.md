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
