# Engineering and Content Standards

## Technology

- Target .NET 10 and C# 14 unless a module explicitly compares versions.
- Target ASP.NET Core 10, EF Core 10, and OpenAPI 3.1 for current examples.
- Use SQL Server 2022 as the reference relational database.
- Use xUnit v3 and Microsoft.Testing.Platform for new test infrastructure after
  the repository migration is validated; do not silently mix runner models.
- Prefer supported platform capabilities before adding third-party abstractions.
- Pin dependencies and document why each non-trivial dependency exists.
- Every technology chapter includes a legacy/current/future evolution matrix and
  an upgrade or migration decision exercise.

## Design

- Model business invariants in the domain, not controllers or persistence code.
- Prefer simple, explicit code; introduce patterns only for a demonstrated force.
- Keep public contracts backward-compatible or version them deliberately.
- Record material trade-offs in ADRs.
- Treat tenant isolation, security, accessibility, privacy, and operability as
  acceptance criteria.

## C# and .NET

- Enable nullable reference types and warnings-as-errors for production projects.
- Use asynchronous APIs for I/O and propagate `CancellationToken`.
- Prefer immutable value objects and explicit result/error contracts.
- Avoid sync-over-async, unbounded concurrency, and hidden ambient state.
- Use structured logging; never log secrets, tokens, invoice contents, or other
  sensitive data by default.

## Data

- Define keys, relationships, nullability, checks, uniqueness, and indexes
  explicitly.
- Include tenant identifiers in tenant-owned uniqueness and query indexes.
- Validate SQL behavior with SQL Server, not EF Core's in-memory provider.
- Make schema changes forward-compatible and include rollback or roll-forward
  reasoning.

## Testing

- Name tests after behavior and outcome rather than implementation details.
- Test tenant boundaries and failure paths as first-class scenarios.
- Use deterministic data and isolate tests from developer machines.
- Prefer Testcontainers for database integration tests.
- Do not mock types merely to increase unit-test counts.

## Documentation

- Use one top-level heading per Markdown file.
- Link related decisions, phases, and assignments with relative links.
- State versions and dates for time-sensitive guidance.
- Prefer primary sources and paraphrase rather than reproducing copyrighted text.
- Distinguish verified facts, assumptions, recommendations, and future options.
- Apply `docs/curriculum/MODULE_STANDARD.md` to new academy modules.
- Treat page and diagram counts as capacity estimates, never completion evidence.
- Give each architect interview answer context, alternatives, consequences,
  evidence, and a revisit trigger.

## Responsible AI

- Do not provide secrets, private source, production data, or personal data to an
  AI system without explicit authorization and appropriate controls.
- Review generated code for correctness, licensing, security, performance, and
  maintainability.
- Record meaningful AI assistance in the contribution or review notes.
- Require human approval for architecture, security, data, and production
  changes.
- Evaluate AI features with representative datasets, failure cases, abuse cases,
  cost limits, and rollback mechanisms.
