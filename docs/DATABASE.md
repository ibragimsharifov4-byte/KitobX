# PostgreSQL

Migration 20261222175915_Reservations adds reservation history, partial uniqueness on open holds, trigram indexes, a transactional event table and four triggers. The database role needs permission to install pg_trgm or an administrator must provide it first. The SQL event table is managed in the migration.

```mermaid
erDiagram
  Books ||--o{ BookListings : listed
  BookListings ||--o{ Favorites : saved
  BookListings ||--o{ Reservations : history
  BookListings ||--o| Handovers : transfer
  Handovers ||--o{ Feedbacks : reviews
  Conversations ||--o{ Messages : contains
```

Reservation listing IDs are logical references so history survives removal. Back up and restore to staging before applying migrations. Check Infrastructure/Data/CheckDuplicates.sql before the previous index migration. On existing installations stop writes, verify the selected connection, then run from backend

    dotnet ef database update --project Infrastructure --startup-project WebApi

Never roll back the new migration without exporting reservation and event history.

MarketplaceTools adds ApprovedAt, PriceChanges, PriceOffers, SavedSearches and ExchangeVotes. ActivityEvents adds outbox triggers. MarketAudit records selected administrative changes and corrects the listing-insert trigger. Apply in sequence with EF Core. Existing unapproved holds retain their original deadlines.
