# Architecture Baseline

## Reference-platform shape

The Invoice Management Platform starts as a modular monolith. A single deployable
keeps operational complexity proportional to the early domain while modules and
vertical slices preserve boundaries that can evolve independently.

```text
HTTP/API
  -> Application use case / vertical slice
    -> Domain model and policies
      -> Ports implemented by infrastructure
        -> SQL Server and external systems
```

Dependencies point toward domain behavior. The domain does not depend on ASP.NET
Core, EF Core, SQL Server clients, logging providers, or cloud SDKs.

## Initial modules

- Tenancy
- Invoicing
- Dashboard/Reporting
- Identity and authorization, introduced when requirements are explicit

## Data strategy

- SQL Server 2022 is the transactional source of truth.
- Every tenant-owned record carries a tenant identifier.
- Tenant-scoped uniqueness is enforced in the database.
- Audit history and soft deletion preserve accounting traceability.
- `rowversion` supports optimistic concurrency; HTTP ETags carry the contract to
  API consumers.
- EF Core global query filters add defense in depth but do not replace database
  constraints, authorization, and isolation tests.
- Read replicas, OLAP stores, and CQRS read models are evolution options, not
  Phase 1 defaults.

## API strategy

APIs use resource-oriented routes, OpenAPI, RFC 9457 Problem Details, explicit
versioning, pagination, filtering, sorting, cancellation, and idempotency where
retry semantics demand it. Status transitions are domain commands rather than
unrestricted entity updates.

## Quality strategy

- Unit tests protect domain invariants and application policy.
- Integration tests run against SQL Server through Testcontainers.
- Architecture tests enforce dependency rules.
- Contract, performance, security, resilience, and end-to-end tests are added
  according to risk.
- Coverage is diagnostic evidence, not an outcome by itself.

## Operational strategy

OpenTelemetry provides traces, metrics, and logs with correlation and tenant
context that does not disclose sensitive data. Azure deployment will use managed
identity, Key Vault, health checks, safe rollouts, backup/restore validation, and
service-level objectives.

## Evolution rule

Splitting a module into a service requires evidence: independent scaling,
security isolation, deployment autonomy, ownership boundaries, or materially
different availability needs. Team fashion is not sufficient evidence.
