# Phase 1: Domain and Database Foundation

## Objective

Turn the academy's reference platform into an explicit, testable domain and data
contract before persistence and API implementation expand.

## Deliverables

- Functional requirements, assumptions, invariants, and measurable quality attributes.
- Conceptual ERD and data dictionary.
- Idempotent, ordered SQL Server scripts for database, tables, constraints,
  indexes, seed data, and verification data.
- .NET 10 solution boundaries and the first create-invoice domain/application slice.
- Unit and architecture tests; SQL execution remains an environment gate.

## Exit criteria

- [x] Requirements and assumptions distinguish confirmed scope from open questions.
- [x] Tenant isolation, invoice lifecycle, audit, soft delete, and concurrency are explicit.
- [x] SQL scripts are ordered, transactional where appropriate, and statically reviewed.
- [x] Domain invariants have automated unit tests.
- [x] Project references enforce inward dependencies.
- [ ] SQL scripts execute successfully against SQL Server 2022.
- [ ] Integration tests execute against SQL Server Testcontainers.

The final two criteria require Docker or another approved SQL Server 2022 runtime.
