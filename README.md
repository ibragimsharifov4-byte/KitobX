# KitobX 2.0 · development branch

KitobX is a multilingual marketplace for buying, selling, gifting and exchanging books in Tajikistan. Readers can discover local titles, reserve books, chat with sellers and review completed transfers.

## Features and business rules

The catalog supports filters, typo-tolerant search, favorites, viewing history and personalized ranking. An initial reservation request holds a book for 30 minutes. Seller approval starts a 24-hour reservation. Sellers arrange transfers in private chats. See [business rules](docs/BUSINESS_RULES.md) and [current scope](PROGRESS.md).

## Technology stack and project structure

- backend/Domain and Application contain .NET 10 models, contracts and services.
- backend/Infrastructure integrates PostgreSQL 17, EF Core, Identity and Quartz.
- backend/WebApi hosts JWT authentication, FluentValidation, SignalR, Redis, RabbitMQ and Serilog.
- frontend contains React, Vite and Nginx. Both test projects use xUnit.

See the [architecture diagram](docs/ARCHITECTURE.md), [database diagram and migrations](docs/DATABASE.md) and [API documentation](docs/API.md).

## Getting started with Docker

Install Docker Desktop or Docker Engine with Compose v2. For a new checkout copy .env.example to .env. Preserve existing credentials when upgrading and follow the database guide before restarting an existing installation.

| Environment variables | Values |
|---|---|
| POSTGRES_PASSWORD, RABBIT_PASSWORD | Separate random secrets |
| JWT_KEY | At least 32 random bytes |
| ADMIN_EMAIL, ADMIN_PASSWORD | Initial administrator with a strong mixed-case password including digits and symbols |
| CLIENT_URL | http://localhost:3001 for local Compose |
| CLIENT_PORT, API_PORT, DB_PORT | Optional defaults 3001, 5001, 5433 |
| SMTP_HOST, SMTP_PORT, SMTP_FROM, SMTP_USER, SMTP_PASSWORD | Optional password recovery settings |

    docker compose config --quiet
    docker compose up --build -d
    docker compose ps

Open [KitobX](http://localhost:3001), [Swagger](http://localhost:5001/swagger) and [readiness](http://localhost:5001/health/ready). Use docker compose stop to pause the stack.

## Testing and local development

Install .NET SDK 10 and Node.js 22. Start Docker for Testcontainers. Run from the repository root.

    dotnet restore backend/KitobX.slnx
    dotnet build backend/KitobX.slnx -c Release
    dotnet test backend/KitobX.slnx -c Release --no-build
    cd frontend
    npm ci
    npm run lint
    npm test
    npm run build

See [local setup in Russian](docs/LOCAL_RU.md), [learning guide](docs/LEARNING_GUIDE_RU.md), [Linux deployment](docs/DEPLOYMENT.md) and [changelog](docs/CHANGELOG.md).

## Future improvements

Follow [PROGRESS.md](PROGRESS.md) for remaining hardening and deployment verification.

## Marketplace workspace

Open **Сделки и подписки** to manage incoming requests, price negotiations, saved searches, exchange votes and seller statistics. The listing page includes price history and seller follows. Optional ISBN and Russian/English cover reading are available in the new-book form. Review suggested text before publishing. Metadata lookup uses local catalog records.

### Architecture

```mermaid
flowchart LR
  React --> Nginx --> WebApi
  WebApi --> Application --> Domain
  WebApi --> Infrastructure --> PostgreSQL
  Infrastructure --> Quartz
  WebApi --> Redis
  PostgreSQL --> Outbox --> RabbitMQ --> Worker --> SignalR --> React
```

### Database relationships

```mermaid
erDiagram
    Books ||--o{ BookListings : lists
    BookListings ||--o{ Reservations : holds
    BookListings ||--o{ PriceChanges : records
    BookListings ||--o{ PriceOffers : negotiates
    Users ||--o{ SavedSearches : saves
    Users ||--o{ ExchangeVotes : votes
    BookListings ||--o| Handovers : transfers
    Handovers ||--o{ Feedbacks : receives
```

Some relationships above are logical identifiers. Existing databases need a backup and manual migration through MarketAudit before starting this branch. [Testing](docs/TESTING.md) and [implementation status](IMPLEMENTATION_PROGRESS.md) describe verification and limitations.

## Облачная сборка

[Render и Supabase](DEPLOYMENT.md) — единый Docker-образ для React и ASP.NET Core.
