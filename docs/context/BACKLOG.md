# Backlog

## Next — Phase 1 discovery

- Define invoice types, actors, tenant model, authorization boundaries, and
  lifecycle rules.
- Document functional and non-functional requirements.
- Record assumptions, open questions, constraints, and measurable quality
  attributes.
- Define status-transition invariants and audit obligations.
- Produce a conceptual ERD and data dictionary.

## Next — Phase 1 database foundation

- Create `database/scripts/001_create_database.sql`.
- Create tables for tenants, invoices, and invoice status history.
- Add tenant-scoped uniqueness, checks, foreign keys, and `rowversion`.
- Add workload-driven indexes and seed/test data.
- Add a repeatable Docker SQL Server workflow and script verification.

## Later — Application foundation

- Scaffold the .NET 10 solution and project boundaries.
- Implement the first create-invoice vertical slice.
- Add unit, SQL Server integration, and architecture tests.
- Add Problem Details, validation, tenant resolution, and structured telemetry.

## Later — Delivery and production

- Add CI, dependency and secret scanning, container builds, and coverage reports.
- Add Azure deployment, managed identity, Key Vault, OpenTelemetry, and SLOs.
- Validate performance, security, resilience, backup, restore, and incident paths.

## Academy module publication

- Validate and publish modules sequentially using the academy module standard.
- Start Module 01 only after its outline maps outcomes to sources, examples,
  diagrams, labs, assessments, and interview evidence.
- Record validation results and known limitations before each module is merged.

## Decision queue

- Authentication provider and user-to-tenant membership model.
- Single database versus database-per-tenant evolution triggers.
- API versioning policy and compatibility window.
- Reporting freshness and the evidence threshold for a separate read model.
- Scope of the academy's additional reference platforms.
