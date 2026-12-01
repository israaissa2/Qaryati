# ADR-002: EF Core and Dapper

## Context
The system requires reliable CRUD and flexible SQL queries.

## Alternatives
ORM only, raw SQL only, hybrid data access.

## Decision
Use EF Core for persistence and transactions.
Use Dapper for parameterized village search.

## Rationale
Combine maintainable CRUD with explicit query control.

## Trade-offs
Both ORM mappings and native SQL must be maintained.
