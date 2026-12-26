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
