# Academy Module Catalog

The catalog defines the intended learning sequence. It does not imply that
unpublished modules are complete. Each module must satisfy the
[Academy Module Standard](MODULE_STANDARD.md) before its status changes to
published.

## Foundation

Volume 0, [The Principal Engineer's Operating System](../../academy/volume-0/README.md),
precedes the technology modules. It teaches outcomes, constraints, evidence,
reviewable decisions, and durable engineering context.

## Technology and architecture modules

| Module | Phase | Primary outcome | Reference-platform evidence | Status |
| --- | --- | --- | --- | --- |
| 01. Modern C# and .NET | 1 | Select language and runtime capabilities from allocation, correctness, compatibility, and maintenance evidence | Domain types, concurrency examples, performance evidence | Review ready |
| 02. ASP.NET Core and HTTP APIs | 2 | Design secure, evolvable HTTP contracts and delivery boundaries | Invoice endpoints, Problem Details, ETags, idempotency | Planned |
| 03. EF Core and persistence | 1–2 | Map domain and relational models without hiding query or transaction behavior | Persistence mappings, concurrency, query diagnostics | Planned |
| 04. SQL Server engineering | 1–3 | Design, diagnose, secure, and evolve transactional data contracts | Tenant constraints, indexes, Query Store, migration evidence | Planned |
| 05. API and integration design | 2–4 | Govern synchronous and asynchronous contracts across organizational boundaries | Versioning, compatibility tests, outbox and events | Planned |
| 06. Identity and application security | 2–3 | Design identity, authorization, tenant isolation, and threat controls | OIDC flow, policy enforcement, threat model | Planned |
| 07. Testing and quality engineering | 2 | Build a risk-based evidence portfolio rather than optimize a coverage number | Unit, integration, contract, architecture, mutation, and security tests | Planned |
| 08. Performance and capacity | 2–3 | Measure bottlenecks and defend performance decisions with representative workloads | Benchmarks, load tests, budgets, capacity model | Planned |
| 09. Observability and operations | 3 | Connect telemetry, SLOs, alerts, and incident learning to user outcomes | OpenTelemetry traces, metrics, logs, runbooks | Planned |
| 10. Distributed systems and messaging | 3–4 | Reason about consistency, delivery semantics, failure, and service boundaries | Outbox, idempotent consumers, failure injection | Planned |
| 11. Containers and workload packaging | 2–3 | Produce secure, reproducible artifacts with explicit runtime constraints | Container image, local orchestration, supply-chain evidence | Planned |
| 12. Azure architecture | 3 | Select managed services from reliability, security, operability, and cost constraints | Azure deployment, managed identity, recovery validation | Planned |
| 13. CI/CD and software supply chain | 2–3 | Create auditable delivery with progressive verification and safe promotion | GitHub Actions, scanning, provenance, rollback | Planned |
| 14. Infrastructure as Code | 3–4 | Design governed infrastructure modules and reconcile Bicep/Terraform trade-offs | Repeatable environments, policy tests, drift process | Planned |
| 15. Enterprise architecture and modernization | 4–5 | Connect system decisions to capabilities, portfolios, economics, and migration strategy | Modernization roadmap and architecture review | Planned |
| 16. AI-native engineering | 4 | Build AI features with evaluation, safety, privacy, cost, fallback, and human accountability | Governed assistant/RAG workflow with operational evidence | Planned |

## Cross-module architecture thread

The Invoice Management Platform evolves through the modules without becoming a
pattern showcase. Each architectural addition requires a demonstrated force and
measurable acceptance criteria. The default path remains a modular monolith;
distribution, separate read stores, orchestration platforms, and agentic behavior
are introduced only when the module can prove why the simpler design is no
longer sufficient.

## Interview progression

Interview preparation grows with the learner:

- Modules 01–04 emphasize technical depth, diagnostics, and implementation judgment.
- Modules 05–10 emphasize boundaries, failure, security, and system design.
- Modules 11–14 emphasize delivery, cloud operations, governance, and cost.
- Modules 15–16 emphasize portfolio decisions, modernization, responsible AI,
  leadership, and executive communication.

The final capstone draws questions from all published modules and requires the
learner to defend a coherent architecture rather than optimize each technology
in isolation.
