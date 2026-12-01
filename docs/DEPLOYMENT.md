# Deployment and Security

## Deployment

```mermaid
flowchart LR
    C["Local Client"] --> A["API :8080"]
    A --> S[("SQL Server")]
    A --> R[("Redis")]
    A --> E["Open-Meteo"]
    S --- V[("Persistent Volume")]
```

```powershell
pwsh -NoProfile -File scripts/Initialize-LocalSecrets.ps1
docker compose up -d --build
docker compose ps
```

SQL Server and Redis health checks precede API startup.
Database migrations are applied automatically.

## Security

- ASP.NET Core Identity handles password hashing.
- JWT authentication and role-based authorization.
- Configured CORS origins.
- Authentication rate limiting.
- Optimistic concurrency protection.
- Request tracing without intentional credential logging.

API credentials are mounted through Docker Secrets.
Local .env and secrets/ files are excluded from Git.

SQL Server and Redis receive passwords through local
deployment configuration.

## Limitations

The local secret files are not encrypted.

The deployment uses loopback-bound ports and is intended
for academic evaluation.

Production requires HTTPS, least-privilege SQL accounts,
managed secrets and distributed cache coordination.

## Operations

```powershell
docker compose logs --tail 100 api
docker compose down
```

Stopping the containers preserves the database volume.
