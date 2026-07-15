# ADR 0006: Platform Technology Baseline

- Date: 2026-07-15
- Status: Accepted
- Extends: ADR 0001

## Context

ADR 0001 selected .NET 10 and C# 14 but did not define the complete enterprise
platform, tooling policy, or how chapters should teach platform evolution. The
academy needs a consistent 2026 baseline without confusing “latest” with an
uncontrolled dependency strategy.

## Decision

Reference implementations target .NET 10 LTS, C# 14, ASP.NET Core 10, EF Core
10, SQL Server 2022, OpenAPI 3.1, OAuth 2.1/OpenID Connect concepts,
OpenTelemetry, xUnit v3 with Microsoft.Testing.Platform after migration,
BenchmarkDotNet, Docker, GitHub Actions, and Azure.

Azure Container Apps and AKS are both taught through workload-driven selection.
Bicep is the Azure-native IaC baseline; Terraform is covered for multi-platform
and organizational comparison. AI modules use Microsoft.Extensions.AI and
Semantic Kernel where appropriate, with MCP, RAG, agents, evaluation, safety,
privacy, cost, and governance treated as system concerns.

Tooling uses supported servicing releases. CI and production dependencies are
pinned and upgraded deliberately. SQL Server 2022 remains the compatibility
baseline; SQL Server 2025 capabilities are taught only in clearly labelled
comparison or migration modules.

## Technology evolution requirement

Each technology chapter contains a matrix covering legacy context, current
academy standard, future direction, migration triggers, compatibility risks, and
rollback considerations. “Future” is a scenario to evaluate, not a commitment.

## Exceptions

Earlier versions may appear in migration, interoperability, and legacy-support
content. Exceptions identify the version, business constraint, support state,
and exit plan. New reference implementation code remains on the accepted baseline.

## Consequences

The academy gains a consistent ecosystem and teaches upgrade judgment. Maintainers
must review the baseline against official support policy at least quarterly.
Examples cannot use features unsupported by SQL Server 2022 unless clearly
guarded. The test stack requires an explicit xUnit v3 migration rather than a
documentation-only claim.
