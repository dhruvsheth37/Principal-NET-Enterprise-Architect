# Platform Technology Baseline

Verified against official Microsoft documentation on 2026-07-15.

## Latest stable landscape

“Latest stable” and “academy implementation baseline” are deliberately separate.
The first keeps the curriculum current; the second keeps executable examples
reproducible and changes only through compatibility evidence and an ADR.

| Technology | Latest stable verified on 2026-07-15 | Academy implementation position |
| --- | --- | --- |
| .NET | .NET 10.0.10 runtime and 10.0.302 SDK, active LTS through 2028-11-14 | Target `net10.0`; update the pinned SDK after build and test validation |
| C# | C# 14 | Current implementation language |
| ASP.NET Core | ASP.NET Core 10 on .NET 10 | Current implementation framework |
| EF Core | EF Core 10 LTS | Current implementation baseline when persistence is introduced |
| SQL Server | SQL Server 2025 (17.x) GA | Teach current capabilities; preserve the existing SQL Server 2022 reference-platform contract until a migration ADR and execution evidence approve a change |
| OpenAPI | OpenAPI Specification 3.2.0 | Teach the current specification; keep generated contracts at the version actually supported and validated by the selected ASP.NET tooling |
| SQL development tooling | SSMS on Windows or VS Code with the MSSQL extension cross-platform | Azure Data Studio is excluded because it retired on 2026-02-28 |

Primary verification sources:

- [.NET 10 release metadata](https://builds.dotnet.microsoft.com/dotnet/release-metadata/10.0/releases.json)
- [C# 14 language changes](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-14)
- [ASP.NET Core 10 release notes](https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-10.0)
- [EF Core 10 release notes](https://learn.microsoft.com/ef/core/what-is-new/ef-core-10.0/whatsnew)
- [SQL Server 2025 release notes](https://learn.microsoft.com/sql/sql-server/sql-server-2025-release-notes?view=sql-server-ver17)
- [OpenAPI Specification 3.2.0](https://spec.openapis.org/oas/latest.html)
- [Azure Data Studio retirement guidance](https://learn.microsoft.com/sql/tools/whats-happening-azure-data-studio?view=sql-server-ver17)

## Current standard

| Component | Academy baseline | Adoption rule |
| --- | --- | --- |
| Runtime and language | .NET 10 LTS, C# 14 | Stay on supported .NET 10 servicing releases |
| Web and data | ASP.NET Core 10, EF Core 10, OpenAPI 3.1 implementation compatibility | Teach OpenAPI 3.2 and pin packages; change generated-contract versions only after tooling validation |
| Database | SQL Server 2022 | Preserve compatibility unless a module is labelled otherwise |
| Identity | OAuth 2.1 and OpenID Connect concepts | Select a provider only from requirements |
| Observability | OpenTelemetry | Vendor-neutral instrumentation first |
| Testing | xUnit v3 + Microsoft.Testing.Platform target | Migrate deliberately from the existing runner |
| Performance | BenchmarkDotNet plus workload tests | Benchmarks support decisions, not vanity numbers |
| Delivery | Docker and GitHub Actions | Pin images and action revisions |
| Azure compute | Container Apps or AKS | Choose from workload and operating-model evidence |
| IaC | Bicep and Terraform | Teach Azure-native and cross-platform trade-offs |

## Technology evolution matrix

| Technology | Legacy context | Current standard | Future direction to evaluate |
| --- | --- | --- | --- |
| .NET | .NET Framework, .NET 6/8 | .NET 10 LTS | Next LTS after support and ecosystem review |
| C# | C# 9–12 | C# 14 | Adopt new language features when tooling is stable |
| ASP.NET Core | Versions 6/8 | ASP.NET Core 10 | AOT and hosting evolution based on constraints |
| EF Core | Versions 6/8 | EF Core 10 | Provider and database evolution with compatibility tests |
| SQL Server | Earlier supported estates | SQL Server 2022 | SQL Server 2025 features after enterprise adoption review |

Every chapter extends this matrix with migration steps, breaking changes,
operational impact, security implications, and rollback strategy.

## Modern C# curriculum

Teach C# 14 features—extension members, null-conditional assignment, field-backed
properties, partial events/constructors, improved `Span<T>` conversions, and
related language changes—alongside enduring platform topics: records and record
structs, required members, pattern matching, collection expressions, generic
math, UTF-8 literals, source generators, spans/memory, frozen collections, async
streams, `ValueTask`, channels, and pipelines. Features are taught with allocation,
maintainability, debugging, and compatibility trade-offs.

## ASP.NET Core curriculum

Cover Minimal APIs and controllers, endpoint filters, native AOT suitability,
rate limiting, output caching, Problem Details, OpenAPI 3.1, HTTP logging, health
checks, versioning, ETags, idempotency, request timeouts, and distributed tracing.
The academy compares approaches rather than declaring one endpoint style universal.

## EF Core curriculum

Cover compiled models and queries, bulk update/delete, split queries, named global
query filters, temporal tables, JSON mapping within provider compatibility,
interceptors, concurrency tokens/`rowversion`, query tags, diagnostics, and query
plan evidence. Third-party bulk libraries require separate evaluation.

## SQL Server curriculum

Cover Query Store, temporal and ledger tables, graph and JSON capabilities,
partitioning, compression, In-Memory OLTP overview, Always Encrypted, row-level
security, dynamic data masking, CDC, and change tracking. Each module distinguishes
security controls from convenience features and states edition/compatibility limits.

## AI-native engineering

Cover Microsoft.Extensions.AI, Semantic Kernel, MCP, RAG, vector stores, agents,
multi-agent orchestration, prompt engineering, evaluation, governance, privacy,
safety, observability, latency, cost, fallback, and rollback. Agentic behavior is
introduced only when a deterministic workflow cannot meet the requirement more
safely or simply.

## Upgrade governance

Review the baseline quarterly and before each major release. An upgrade proposal
must include official support dates, dependency readiness, breaking changes,
security and performance evidence, deployment/rollback design, training impact,
and an ADR. “Latest” alone is never sufficient justification.
