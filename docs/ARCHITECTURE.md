# Architecture

Qaryati uses a layered monolith to maintain clear boundaries
without unnecessary distributed-system complexity.

## Component Diagram

```mermaid
flowchart TD
    C["API Client"] --> API["API"]
    API --> APP["Application"]
    API --> INF["Infrastructure"]
    APP --> D["Domain"]
    INF --> APP
    INF --> D
    INF --> SQL[("SQL Server")]
    INF --> R[("Redis")]
    INF --> E["Open-Meteo"]
```

## Responsibilities

| Layer | Responsibility |
|---|---|
| Domain | Entities and domain rules |
| Application | Use cases, DTOs and repository contracts |
| Infrastructure | Database, identity, caching and external provider |
| API | HTTP endpoints, policies and middleware |

Dependencies point toward business abstractions.
Controllers delegate business logic to application services.

## Engineering Decisions

- Explicit DTO mapping separates API contracts from entities.
- Scoped DbContext and Unit of Work coordinate writes.
- Entity changes and audit entries share a transaction.
- Version tokens protect against stale updates.
- EF Core handles CRUD; Dapper handles parameterized search.
- Structured logging includes request duration and trace ID.

## External Integration

```mermaid
flowchart LR
    S["Geocoding Service"] --> I["IGeocodingProvider"]
    I --> C["Cached Provider"]
    C --> R[("Redis")]
    C -->|Cache miss| H["HTTP Provider"]
    H --> O["Open-Meteo"]
```

- HTTP timeout: 4 seconds.
- Overall operation budget: 12 seconds.
- One retry for transient failures.
- Local request throttling.
- Cache TTL: 24 hours; empty results: 5 minutes.
- Provider failure returns HTTP 503.
- External suggestions require human verification.

Public village search uses a separate 10-second output cache
with a 16 MB limit and tag-based invalidation.

## Trade-off

The system is easier to deploy and test as one application,
but independent feature scaling is limited.
