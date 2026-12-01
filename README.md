# Qaryati | Palestinian Villages Knowledge Platform

Advanced Software Engineering - Fall 2026

## Overview

Qaryati is a RESTful backend for managing structured,
source-based information about Palestinian villages.

## Features

- Village identity, historical names and administrative information.
- Geographic coordinates and nearby places.
- Historical population records and source references.
- History, heritage, agriculture, economy and public facilities.
- Data verification, role-based authorization and audit history.
- External geocoding and caching.

## Technology Stack

| Technology | Purpose |
|---|---|
| ASP.NET Core / .NET 8 | REST API |
| SQL Server | Relational database |
| EF Core / Dapper | ORM and native SQL |
| Identity / JWT | Authentication and authorization |
| Redis | Geocoding cache |
| Output Caching | Search optimization |
| Open-Meteo | External geocoding |
| Swagger / Apidog | API documentation |
| xUnit / k6 | Testing and performance |
| Docker Compose | Deployment |

## Why ASP.NET Core / .NET 8?

ASP.NET Core was selected after considering Spring Boot,
Node.js and Python-based backend frameworks.

| Criterion | Justification |
|---|---|
| Maintainability | Strong typing, dependency injection and explicit layer boundaries reduce coupling and improve refactoring. |
| Security | ASP.NET Core Identity provides password hashing, JWT authentication, authorization policies and account lockout. |
| Testability | Repository interfaces and dependency injection support isolated xUnit tests and integration testing. |
| Scalability | Asynchronous I/O, connection pooling, Redis caching and containerization support increasing workloads. |
| Development Efficiency | EF Core migrations, mature tooling and built-in API infrastructure reduce repetitive development work. |

### Trade-offs

Spring Boot provides comparable enterprise capabilities but
requires a different ecosystem. Node.js offers rapid development
and asynchronous I/O, while Python provides concise development
and strong API frameworks.

.NET was selected for its balance of maintainability, security,
performance and development efficiency within the project.

Horizontal scaling would require distributed cache invalidation
and coordinated rate limiting.

## Getting Started

Requirements: Docker Desktop, PowerShell 7 and .NET 8 SDK
for local development and testing.

```powershell
git clone https://github.com/israaissa2/Qaryati.git
cd Qaryati
pwsh -NoProfile -File scripts/Initialize-LocalSecrets.ps1
docker compose up -d --build
```

- Swagger: http://localhost:8080/swagger/index.html
- Health check: http://localhost:8080/health

Database migrations run automatically.

Administrator credentials are generated in the local
.env file. Never commit this file.

## Architecture

Layered monolith with dependency inversion:

- Domain: entities and business rules.
- Application: services, DTOs and interfaces.
- Infrastructure: persistence and external integrations.
- API: controllers, middleware and security.

## Testing

```powershell
dotnet test tests/Qaryati.UnitTests/Qaryati.UnitTests.csproj
pwsh -NoProfile -File scripts/Run-IntegrationTests.ps1
```

Recorded results: 53 unit tests and 5 integration tests passed.

## Performance

| Metric | Before | After |
|---|---:|---:|
| Read average | 4.03 ms | 1.62 ms |
| Read P95 | 6.13 ms | 4.58 ms |
| Read throughput | 190.25 req/s | 194.93 req/s |
| Write average | 12.89 ms | 13.85 ms |
| Write P95 | 18.04 ms | 20.65 ms |
| Write throughput | 23.37 req/s | 23.26 req/s |
| Error rate | 0% | 0% |

Output caching reduced observed average read latency by 59.77%.
Write latency increased slightly.

Results are based on one local benchmark run per phase.

## Documentation

- [Architecture](docs/ARCHITECTURE.md)
- [Database ERD](docs/ERD.md)
- [REST API](docs/API.md)
- [Published Apidog Documentation](https://slmqijo34t.apidog.io)
- [OpenAPI Specification](docs/openapi.json)
- [Deployment and Security](docs/DEPLOYMENT.md)
- [Architecture Decisions](docs/adr/README.md)
- [Performance Report](performance/README.md)
- [Requirements Traceability](docs/TRACEABILITY.md)

## Data Policy

Test and benchmark records are synthetic and must not be
treated as verified Palestinian village information.

## Stop

```powershell
docker compose down
```

Database data is preserved in the Docker volume.


