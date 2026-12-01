# Qaryati Performance Evaluation

## Test Environment

- ASP.NET Core 8
- SQL Server 2022
- Redis 7
- Docker Desktop
- k6 version 1.0.0
- Local single-instance deployment
- 200 synthetic read records
- 5 independent write targets

## Workload

### Read Scenario

- 20 virtual users
- Duration: 30 seconds
- Village search, filtering and pagination
- 100 ms think time

### Write Scenario

- 5 virtual users
- Duration: 30 seconds
- Authenticated village updates
- JWT validation
- Optimistic concurrency
- Audit logging
- 200 ms think time

## Identified Optimization Opportunity

Repeated village search requests execute database
queries even when the requested parameters and
underlying data remain unchanged.

The workload repeatedly accesses the same ten
result pages, creating an opportunity to reduce
redundant database access.

This is an identified optimization opportunity,
not proof of database resource saturation.

## Implemented Optimization

ASP.NET Core Output Caching was introduced for
public village search responses.

The implementation includes:

- 10-second cache expiration.
- 16 MB cache size limit.
- Cache variation by query parameters.
- Cache variation by Accept header.
- Tag-based invalidation after successful mutations.
- Default exclusion of authenticated responses.
- Default exclusion of unsuccessful responses.

Redis remains responsible for external geocoding
result caching.

## Performance Results

| Metric | Baseline | Optimized |
|---|---:|---:|
| Read average latency | 4.03 ms | 1.62 ms |
| Read P95 latency | 6.13 ms | 4.58 ms |
| Read maximum latency | 141.30 ms | 14.05 ms |
| Read throughput | 190.25 req/s | 194.93 req/s |
| Read total requests | 5724 | 5860 |
| Read error rate | 0% | 0% |
| Write average latency | 12.89 ms | 13.85 ms |
| Write P95 latency | 18.04 ms | 20.65 ms |
| Write throughput | 23.37 req/s | 23.26 req/s |
| Write total requests | 705 | 700 |
| Write error rate | 0% | 0% |

## Observed Improvements

- Read average latency decreased by 59.77%.
- Read P95 latency decreased by approximately 25.22%.
- Read throughput increased by approximately 2.46%.
- Both workloads maintained a zero HTTP error rate.
- All workload checks passed.

## Trade-offs

Write average latency increased by approximately 7.45%.
Cache invalidation may contribute to this overhead,
but further profiling is required to establish causation.

The workload includes think time, limiting the
observable throughput increase.

The cache introduces additional memory consumption.

Concurrent reads and writes may produce temporarily
stale responses until cache expiration.

The local output cache is suitable for the current
single-instance deployment. A multi-instance deployment
would require coordinated cache invalidation.

## Regression Testing

After optimization:

- Unit tests: 53 passed, 0 failed.
- Integration tests: 5 passed, 0 failed.
- Total: 58 passed, 0 failed.

## Reproducing the Benchmark

Run the baseline implementation:

    pwsh -NoProfile -File scripts/Run-PerformanceTests.ps1 -Phase baseline

Run the optimized implementation:

    pwsh -NoProfile -File scripts/Run-PerformanceTests.ps1 -Phase optimized

Each phase must be executed using its corresponding
application revision and rebuilt Docker image.

Raw measured results are stored in performance/results.

## Limitations

The benchmark uses synthetic data and short local
workloads. It does not establish maximum system capacity
or production-level scalability.

The reported measurements represent one run per phase.
Repeated trials are recommended.

The read-heavy workload favors repeated cacheable
queries and may not represent every usage pattern.

## Conclusion

Output caching reduced observed read latency while
maintaining successful requests and passing regression
tests. The modest write latency increase is a trade-off
that should be monitored in future performance testing.
