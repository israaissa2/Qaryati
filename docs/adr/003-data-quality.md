# ADR-003: Data Provenance and Verification

## Context
Historical and population information may conflict.

## Alternatives
Overwrite existing values, preserve observations,
or implement event sourcing.

## Decision
Preserve source-specific observations, verification states
and audit snapshots.

## Rationale
Maintain historical accuracy and traceability without
event-sourcing complexity.

## Trade-offs
Additional storage and manual verification are required.
