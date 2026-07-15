# Principal .NET Enterprise Architect

> An AI-native enterprise engineering academy for senior engineers, architects,
> principal engineers, and engineering leaders.

[![.NET](https://img.shields.io/badge/.NET-10%20LTS-512BD4)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-14-239120)](https://learn.microsoft.com/dotnet/csharp/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-10-512BD4)](https://learn.microsoft.com/aspnet/core/)
[![EF Core](https://img.shields.io/badge/EF%20Core-10-512BD4)](https://learn.microsoft.com/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-CC2927)](https://www.microsoft.com/sql-server)
[![Azure](https://img.shields.io/badge/Azure-Cloud-0078D4)](https://azure.microsoft.com/)
[![OpenTelemetry](https://img.shields.io/badge/OpenTelemetry-Enabled-425CC7)](https://opentelemetry.io/)
[![AI Native](https://img.shields.io/badge/AI-Native-7B2CBF)](docs/curriculum/TECHNOLOGY_BASELINE.md#ai-native-engineering)
[![GitHub Actions](https://img.shields.io/badge/GitHub%20Actions-Planned-2088FF)](docs/context/ROADMAP.md)
[![License](https://img.shields.io/badge/License-MIT-2EA44F)](LICENSE)

## Vision

Build a comprehensive, open knowledge base for designing, delivering, and
operating production-grade enterprise systems with modern .NET, SQL Server,
Azure, and responsible AI.

This is not a collection of isolated tutorials. Every topic connects engineering
judgment to a durable reference implementation: a multi-tenant Invoice
Management Platform that evolves with the curriculum.

## Start here

1. Read the [Academy Charter](docs/ACADEMY_CHARTER.md).
2. Review the [Phase 0 plan](docs/curriculum/PHASE_0.md).
3. Begin [Volume 0: The Principal Engineer's Operating System](academy/volume-0/README.md).
4. Use the [Project Context](docs/context/PROJECT_CONTEXT.md) to continue work
   across sessions.
5. Check the [Current Sprint](docs/context/CURRENT_SPRINT.md) before contributing.
6. Review the [Platform Technology Baseline](docs/curriculum/TECHNOLOGY_BASELINE.md).
7. Explore the [Module Catalog](docs/curriculum/MODULE_CATALOG.md) and
   [Module Standard](docs/curriculum/MODULE_STANDARD.md).

## Learning model

Every meaningful feature follows the same evidence-driven lifecycle:

```text
Business problem -> Requirements -> Architecture -> Design -> Implementation
-> Unit tests -> Integration tests -> Architecture tests -> Performance review
-> Security review -> Deployment -> Observability -> Retrospective
```

Learners must be able to explain why a design exists, when it should be used,
when it should not be used, its trade-offs, and how evidence validates it.

## Academy progression

| Phase | Focus | Outcome |
| --- | --- | --- |
| 0 | Foundations and operating model | A governed, navigable knowledge base |
| 1 | Modern C#, SQL Server, ASP.NET Core, EF Core | Strong implementation fundamentals |
| 2 | Clean code, testing, DevOps | Repeatable engineering quality |
| 3 | Architecture, Azure, security, performance, observability | Production-ready systems |
| 4 | System design, AI-native engineering, platform engineering | Organization-scale technical leverage |
| 5 | Principal engineering and leadership | Strategy, governance, and influence |

The complete sequence and release gates live in the
[Roadmap](docs/context/ROADMAP.md).

## Reference platform

The academy builds an Enterprise Multi-Tenant Invoice Management Platform with:

- a modular monolith that is CQRS-ready and organized by vertical slices;
- SQL Server 2022 with explicit constraints, indexing, tenant isolation, and
  read/write evolution paths;
- ASP.NET Core and Entity Framework Core on .NET 10;
- optimistic concurrency through ETags and SQL Server `rowversion`;
- unit, integration, architecture, contract, performance, and security testing;
- Docker, CI/CD, Azure, OpenTelemetry, and operational readiness;
- responsible AI integration with Microsoft.Extensions.AI, Semantic Kernel,
  and Model Context Protocol where the use case warrants them.

## Repository map

```text
academy/                  Learning volumes and chapters
  _templates/             Required module and interview content prompts
docs/
  adr/                    Architecture Decision Records
  context/                Canonical project handoff and planning documents
  curriculum/             Phase definitions and completion gates
  ACADEMY_CHARTER.md       Mission, audience, and governance
README.md                  Repository entry point
```

Phase 1 introduces the domain/application skeleton and reviewed database scripts.
Persistence, full API behavior, production infrastructure, and CI/CD arrive only
when their phase prerequisites and executable tests are explicit.

## Current status

Phase 0 is merged. Phase 1 has established requirements, the database-first
contract, and the first tested .NET 10 domain slice. See the
[Phase 1 exit criteria](docs/curriculum/PHASE_1.md#exit-criteria); live SQL Server
execution remains open until an approved runtime is available.

## Development environment

The command line is the portable baseline. Visual Studio is optional because the
repository must also work on macOS and Linux.

| Tool | Standard |
| --- | --- |
| Visual Studio | Visual Studio 2026, current supported servicing release (Windows) |
| .NET SDK | Latest supported .NET 10 servicing release |
| C# | 14 |
| ASP.NET Core | 10 |
| Entity Framework Core | 10 |
| SQL Server | 2022 Developer Edition |
| SQL tooling | SSMS 22 on Windows or VS Code with the MSSQL extension cross-platform |
| Docker Desktop or engine | Current supported release |
| Git, GitHub CLI, Azure CLI | Current supported release |
| API client | Postman or an equivalent standards-compliant client |

Azure Data Studio is intentionally excluded because Microsoft retired it on
February 28, 2026. Do not use “latest” as an unbounded production dependency;
pin CI images, SDK feature bands, packages, and infrastructure providers.

## Repository setup

```bash
dotnet --info
dotnet workload restore
dotnet restore
dotnet format --verify-no-changes
dotnet build --configuration Release --no-restore
dotnet test --configuration Release --no-build
dotnet test --configuration Release --collect:"XPlat Code Coverage"
```

The current environment also needs an approved SQL Server 2022 runtime before
the database integration gate can run.

## Core principles

- Prefer clarity before abstraction and evidence before opinion.
- Keep business rules independent from frameworks and delivery mechanisms.
- Treat security, tenancy, observability, accessibility, and operability as
  design concerns, not release-time additions.
- Use AI to accelerate reasoning and execution, never to replace validation or
  accountability.
- Record material decisions as ADRs and revisit them when assumptions change.

## Contributing

Start with [CONTRIBUTING.md](CONTRIBUTING.md). All contributions must preserve
the academy's learning contract, link to the relevant phase or backlog item, and
update canonical context when they change project direction.

## License

This project is licensed under the [MIT License](LICENSE).
