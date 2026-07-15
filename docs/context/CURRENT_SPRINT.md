# Current Sprint

## Sprint 1 — Domain and Database Foundation

Status: implementation complete with a documented SQL Server execution gate.

## Goal

Define the invoice domain and database contract, create ordered SQL Server
scripts, and establish the .NET 10 solution with its first tested domain slice.

## Completed

- Documented requirements, assumptions, invariants, and quality attributes.
- Created a conceptual ERD and ordered, idempotent SQL Server scripts.
- Scaffolded the .NET 10 modular-monolith solution boundaries.
- Implemented invoice creation and lifecycle domain rules.
- Added domain unit tests and a dependency-boundary architecture test.

## Remaining

- Execute all database scripts against SQL Server 2022.
- Implement Testcontainers integration coverage when Docker is available.
- Review and merge `phase/1-domain-database-foundation`.

## Risks

- The planned academy is very broad; depth and evidence must win over module
  count.
- Technology versions will change; version-sensitive content needs an update
  policy.
- Generated content can appear complete without being technically validated.

## Next sprint candidate

Sprint 2: persistence mapping, create-invoice API contract, tenant resolution,
Problem Details, and SQL Server integration tests.
