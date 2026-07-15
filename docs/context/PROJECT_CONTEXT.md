# Project Context

Last updated: 2026-07-15

## Identity

- Repository: `Principal-NET-Enterprise-Architect`
- Mission: build a rigorous, AI-native .NET enterprise architecture academy.
- Current phase: Phase 1 — Domain and Database Foundation.
- Reference platform: Enterprise Multi-Tenant Invoice Management Platform.
- Primary audience: senior engineers through heads of engineering.

## Technology baseline

- .NET 10 and C# 14
- ASP.NET Core 10, Entity Framework Core 10, and OpenAPI 3.1
- SQL Server 2022
- Azure
- .NET Aspire and OpenTelemetry
- xUnit v3 with VSTest compatibility during the Microsoft.Testing.Platform migration
- Microsoft.Extensions.AI, Semantic Kernel, and Model Context Protocol when an
  explicit use case justifies them

Versions are a teaching baseline, not a claim that every module must use every
technology.

## Architecture baseline

The reference platform begins as a modular monolith organized around vertical
slices. Domain rules remain independent from frameworks. The design is CQRS-ready
but introduces separate models, messaging, read stores, and distributed services
only when evidence makes the trade-off worthwhile.

The data model is designed explicitly in SQL Server before application mapping.
EF Core migrations and reviewed SQL scripts will coexist: migrations optimize
developer flow while scripts support transparent database review and controlled
promotion.

Cross-cutting baselines include tenant isolation, auditability, optimistic
concurrency, structured errors, observability, security-by-design, and automated
quality evidence.

## Current state

Phase 0 is merged. Phase 1 defines the invoice requirements and database contract,
contains ordered SQL Server scripts, and adds a .NET 10 solution with domain,
application, infrastructure, API, shared, and test boundaries. Invoice creation
and lifecycle invariants have unit coverage. Live SQL Server execution remains an
explicit gate because the current environment has neither Docker nor `sqlcmd`.

The academy module catalog, reusable templates, architect interview contract,
and validation standard are now defined. Module status remains planned until its
content independently passes those gates. The latest-stable landscape records
.NET 10.0.10/SDK 10.0.302, SQL Server 2025, and OpenAPI 3.2 while preserving the
existing executable compatibility contracts until migration evidence approves
their change.

Module 01, Modern C# and .NET, is review ready on its academy branch. It contains
source-backed chapters, executable anti-pattern/improved/production examples,
six reviewed diagrams, six labs, mapped assessment, and a complete architect
interview pack. Its validation record reports a warning-free Release build,
eleven passing tests, and the existing skipped SQL Server environment gate.

## Known validation limitations

- The available local SDK is 10.0.100 rather than the latest verified 10.0.302.
- The Release build succeeds but reports a pre-existing Roslyn analyzer
  `MissingMethodException`; align the SDK/analyzer versions before claiming a
  warning-free build.
- SQL Server integration coverage remains skipped until an approved runtime is available.

## Next milestone

Complete the SQL Server 2022 execution gate, then implement persistence mapping,
tenant resolution, and the first create-invoice HTTP contract with integration
tests. See `CURRENT_SPRINT.md` and `BACKLOG.md` for actionable work.

## Durable decisions

1. Standardize on .NET 10 and C# 14.
2. Start with a modular monolith and vertical-slice organization.
3. Design the SQL Server contract before application persistence mapping.
4. Treat AI output as untrusted until a human validates it.
5. Keep this file as the canonical handoff; update it whenever project direction
   or phase status changes.
6. Apply ADR 0006 and the technology-evolution matrix to every technology chapter.
7. Apply ADR 0007 and the module quality standard before publishing new modules.

## Curriculum publication contract

The academy has sixteen planned technology and architecture modules documented
in `docs/curriculum/MODULE_CATALOG.md`. They are published one at a time. Each
must pass `docs/curriculum/MODULE_STANDARD.md`, including a dated version
contract, contextual practices, worked anti-patterns, reviewable diagrams,
executable evidence, and architect-level interview preparation. Planned status
does not imply completed content.

## Session restart prompt

> Continue as the Principal Engineer for the
> `Principal-NET-Enterprise-Architect` repository. Read `README.md`,
> `docs/context/PROJECT_CONTEXT.md`, and `docs/context/CURRENT_SPRINT.md` first.
> Preserve recorded ADRs and complete only work authorized by the active phase.
