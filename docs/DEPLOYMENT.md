# Linux VPS checklist

Install Docker Engine and Compose with !reset support. Restrict .env to the deployment account. Set CLIENT_URL to the public HTTPS origin. Keep the same database, RabbitMQ credentials, upload volumes and Data Protection keys across restarts. Use a staging copy to rehearse the [database upgrade](DATABASE.md).

    docker compose -f docker-compose.yml -f docker-compose.production.yml config --quiet
    docker compose -f docker-compose.yml -f docker-compose.production.yml up -d --build

Terminate TLS at a host reverse proxy pointing to the loopback client port. Allow long polling, set a proxy timeout above 90 seconds and forward the original host. Keep PostgreSQL, Redis and RabbitMQ private. Verify readiness from the internal network, inspect failed deliveries and check backups before accepting traffic. For rollback keep the previous images and a verified database backup. Avoid removing volumes.

Upgrade through MarketAudit before starting the updated API. Serve /ocr assets from the same origin as the Vite bundle. There are no new mandatory secrets. Validate subscription actions and reservation approval in staging.
