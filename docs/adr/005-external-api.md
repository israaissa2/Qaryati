# ADR-005: External Integration

## Context
Geographic information requires an external provider.

## Alternatives
Direct HTTP integration, Nominatim, Open-Meteo.

## Decision
Use Open-Meteo behind IGeocodingProvider with bounded retries,
timeouts, throttling and Redis caching.

## Rationale
Isolate provider dependencies and reduce repeated requests.

## Trade-offs
Provider coverage may be incomplete and cached results
may become outdated.
