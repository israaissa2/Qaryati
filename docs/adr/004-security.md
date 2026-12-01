# ADR-004: Authentication and Secrets

## Context
Write operations and sensitive information require protection.

## Alternatives
Custom authentication, ASP.NET Identity, external identity.

## Decision
Use ASP.NET Core Identity, JWT, role-based authorization
and Docker Secrets for API credentials.

## Rationale
Avoid custom password security and hard-coded credentials.

## Trade-offs
Security stamp validation adds database access.
Local secret files are not encrypted.
