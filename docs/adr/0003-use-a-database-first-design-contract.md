# ADR 0003: Use a Database-First Design Contract

- Date: 2026-07-15
- Status: Accepted

## Context

The reference platform depends on relational integrity, tenant isolation,
auditability, indexing, and concurrency behavior that must be visible beyond an
ORM model. The project also needs developer-friendly evolution.

## Decision

Design the SQL Server schema, constraints, and workload-driven indexes explicitly
before implementing persistence mapping. Maintain reviewed, versioned SQL scripts
alongside EF Core migrations. Use SQL Server integration tests to verify behavior.

## Alternatives

- EF Core model only: productive but can hide the database contract and review
  surface.
- Hand-written SQL only: transparent but reduces application migration tooling
  and model synchronization support.

## Consequences

Database intent is reviewable and DBA-friendly while developer workflows retain
EF Core migrations. The two representations must be checked for drift. Phase 1
must define which artifact is authoritative for each deployment workflow.
