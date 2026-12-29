# Architecture

The React client uses same-origin HTTP. WebApi validates the session, maps transport data and delegates to services. Application holds contracts and DTOs. Infrastructure contains EF queries, transaction boundaries and Quartz jobs. Domain contains entities and state enums.

```mermaid
flowchart LR
  React --> Nginx --> WebApi
  WebApi --> Application --> Domain
  Infrastructure --> Application
  WebApi --> Infrastructure --> PostgreSQL
  WebApi --> Redis
  PostgreSQL --> OutboxWorker --> RabbitMQ --> OutboxWorker
  WebApi --> SignalR --> React
```

Chat sends a conversation ID to participants. The client reads messages through the authorized paging endpoint. Long polling supports the existing browser session header. The periodic read also recovers missed updates.

The worker publishes event IDs with publisher confirms. A consumer claims each row once and inserts favorite notifications in the same SQL statement. Quorum delivery is limited to five retries with a failed queue. Other event kinds are recorded for auditing. Monitor failed messages and outbox growth.

## Background work

Quartz checks promotion and reservation expiry every minute. The existing reminder job runs daily at 09:00 Asia/Dushanbe. PostgreSQL triggers write event IDs within the transaction. EventWorker claims pending rows with FOR UPDATE SKIP LOCKED and publishes with broker confirms. Consumers use handled timestamps for replay-safe favorite alerts. NotificationCreated prompts the connected user to refresh via SignalR. The UI retains periodic refresh when the broker is unavailable. Chat revisions are sent only to participants.
