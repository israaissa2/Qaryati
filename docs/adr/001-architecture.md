# ADR-001: Layered Monolith

## Context
The system contains related features requiring shared
business rules and consistent transactions.

## Alternatives
Traditional layers, dependency inversion, microservices.

## Decision
Use a layered monolith with Domain, Application,
Infrastructure and API projects.

## Rationale
Clear boundaries, testability and simpler deployment.

## Trade-offs
Independent feature deployment and scaling are limited.
