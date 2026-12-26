# KitobX 2.0 — feature/kitobx-2.0

Base e96da96. Changes are local. No production deployment or user database upgrade.

## Implemented

- [x] Review of marketplace, account, chat, database and delivery paths. Retained four existing layers and legacy routes.
- [x] Reservation API, history, partial unique index, 30-minute expiry, Quartz cleanup and promotion expiry. Conflicts covered by a ten-client test.
- [x] Optional paired exchange, purchase transitions, closing competing purchase requests, active reservation metric in admin.
- [x] JWT browser refresh rotation, revocation and optional email verification. FluentValidation for reservation IDs. Trace header and health checks.
- [x] ISBN and trigram queries, personalized ranking and book-based view history.
- [x] SignalR typing and new message signals with HTTP history and fallback polling.
- [x] Redis category and genre lists, invalidation and TTL. RabbitMQ worker, transactional SQL outbox, replay-safe favorite alerts, failed queue.
- [x] Testcontainers PostgreSQL fixture, Docker stack, GitHub workflow and English/Russian documentation.

## Remaining work

- [ ] Review every legacy repository and transition. Purchase requests still use the existing API. The primary UI flow is chat and handover. Some legacy failures lack precise HTTP conflict codes. FluentValidation is incremental.
- [ ] Expand Redis coverage beyond unfiltered reference lists, test invalidation under multiple replicas and replace the in-process cache gate with distributed coordination if scaling out.
- [ ] Add SignalR scale-out, global unread alerts outside chat, more mobile UI checks and per-listing analytics. Fallback polling remains. Book history groups listings of the same title by book ID.
- [ ] Add active downstream handlers for audit-only events, cleanup of processed outbox and expired refresh records, SMTP retry and slow SQL telemetry. Popularity is sorted from live counts. No scheduled aggregate rollup.
- [ ] Verify external SMTP, domain TLS, CI runner, failover, load, backups and migration rehearsal on a staging copy. New production schema requires pg_trgm. Review consent and retention requirements before public launch.

See [README](README.md) and [Russian guide](docs/LEARNING_GUIDE_RU.md).

## Changed files (35)

- .env.example
- README.md
- backend/Application/DTOs/Books/BookListingDtos.cs
- backend/Application/Interfaces/Repositories/IHandoverRepository.cs
- backend/Application/Interfaces/Services/IAuthService.cs
- backend/Application/Interfaces/Services/IHandoverService.cs
- backend/Application/Services/HandoverService.cs
- backend/Infrastructure/Data/KitobXDbContext.cs
- backend/Infrastructure/Data/Migrations/KitobXDbContextModelSnapshot.cs
- backend/Infrastructure/DependencyInjection.cs
- backend/Infrastructure/Repositories/BookListingRepository.cs
- backend/Infrastructure/Repositories/CommunityRepository.cs
- backend/Infrastructure/Repositories/HandoverRepository.cs
- backend/Infrastructure/Repositories/PurchaseRequestRepository.cs
- backend/Infrastructure/Services/AuthService.cs
- backend/KitobX.IntegrationTests/ApiTests.cs
- backend/KitobX.IntegrationTests/KitobX.IntegrationTests.csproj
- backend/WebApi/Controllers/AuthController.cs
- backend/WebApi/Controllers/CategoriesController.cs
- backend/WebApi/Controllers/GenresController.cs
- backend/WebApi/Controllers/HandoversController.cs
- backend/WebApi/Controllers/MessagesController.cs
- backend/WebApi/Program.cs
- backend/WebApi/Services/PasswordMail.cs
- backend/WebApi/WebApi.csproj
- docker-compose.yml
- frontend/package-lock.json
- frontend/package.json
- frontend/src/AdView.jsx
- frontend/src/Admin.jsx
- frontend/src/App.jsx
- frontend/src/Chat.jsx
- frontend/src/Handovers.jsx
- frontend/src/api.js
- frontend/src/languages.js

## New files (20)

- .github/workflows/ci.yml
- PROGRESS.md
- backend/Domain/Entities/Sales/Reservation.cs
- backend/Infrastructure/Configurations/ReservationConfiguration.cs
- backend/Infrastructure/Data/Migrations/20261222175915_Reservations.Designer.cs
- backend/Infrastructure/Data/Migrations/20261222175915_Reservations.cs
- backend/Infrastructure/Services/ReservationService.cs
- backend/KitobX.UnitTests/ExpiryTests.cs
- backend/WebApi/Controllers/ReservationsController.cs
- backend/WebApi/Hubs/ChatHub.cs
- backend/WebApi/Messaging/EventWorker.cs
- backend/WebApi/ReferenceCache.cs
- docs/API.md
- docs/ARCHITECTURE.md
- docs/BUSINESS_RULES.md
- docs/CHANGELOG.md
- docs/DATABASE.md
- docs/DEPLOYMENT.md
- docs/LEARNING_GUIDE_RU.md
- docs/LOCAL_RU.md
