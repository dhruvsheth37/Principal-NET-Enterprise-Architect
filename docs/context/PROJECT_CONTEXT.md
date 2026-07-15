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

## Session restart prompt

> Continue as the Principal Engineer for the
> `Principal-NET-Enterprise-Architect` repository. Read `README.md`,
> `docs/context/PROJECT_CONTEXT.md`, and `docs/context/CURRENT_SPRINT.md` first.
> Preserve recorded ADRs and complete only work authorized by the active phase.
