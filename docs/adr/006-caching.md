# ADR-006: Output Caching

## Context
Repeated village search requests execute redundant SQL queries.

## Alternatives
Database optimization, no caching, distributed caching,
or local output caching.

## Decision
Cache public village searches for 10 seconds with a
16 MB limit and tag-based invalidation.

## Evidence
Average read latency decreased from 4.03 ms to 1.62 ms
in the recorded benchmark: a 59.77% reduction.

## Trade-offs
Write latency increased by 7.45%.
Concurrent requests may briefly observe stale results.
Multi-instance deployments require coordinated invalidation.

See the performance report for benchmark limitations.
