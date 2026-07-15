# Project Context

Last updated: 2026-07-15

## Identity

- Repository: `Principal-NET-Enterprise-Architect`
- Mission: build a rigorous, AI-native .NET enterprise architecture academy.
- Current phase: Phase 0 — Knowledge Foundation.
- Reference platform: Enterprise Multi-Tenant Invoice Management Platform.
- Primary audience: senior engineers through heads of engineering.

## Technology baseline

- .NET 10 and C# 14
- ASP.NET Core and Entity Framework Core aligned with .NET 10
- SQL Server 2022
- Azure
- .NET Aspire and OpenTelemetry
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

Phase 0 has been restarted from the shared planning conversation. The repository
now contains the academy charter, governance and context documents, initial ADRs,
curriculum gates, and Volume 0 foundation content. No application solution or
database implementation has been created yet.

## Next milestone

Phase 1 begins with requirements and assumptions for the Invoice Management
Platform, followed by a database-first model and versioned SQL Server scripts.
See `CURRENT_SPRINT.md` and `BACKLOG.md` for actionable work.

## Durable decisions

1. Standardize on .NET 10 and C# 14.
2. Start with a modular monolith and vertical-slice organization.
3. Design the SQL Server contract before application persistence mapping.
4. Treat AI output as untrusted until a human validates it.
5. Keep this file as the canonical handoff; update it whenever project direction
   or phase status changes.

## Session restart prompt

> Continue as the Principal Engineer for the
> `Principal-NET-Enterprise-Architect` repository. Read `README.md`,
> `docs/context/PROJECT_CONTEXT.md`, and `docs/context/CURRENT_SPRINT.md` first.
> Preserve recorded ADRs and complete only work authorized by the active phase.
