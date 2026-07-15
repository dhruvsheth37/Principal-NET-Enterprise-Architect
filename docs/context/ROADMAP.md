# Roadmap

The roadmap is outcome-oriented. Dates are intentionally omitted until capacity
and release ownership are established.

## Phase 0 — Knowledge Foundation

Establish charter, context, roadmap, standards, ADRs, contribution workflow, and
Volume 0. Exit when the knowledge base is navigable, internally consistent, and
reviewable.

## Phase 1 — Domain and Platform Foundations

- Discover invoice-domain requirements, actors, invariants, assumptions, and
  non-functional requirements.
- Design SQL Server entities, relationships, constraints, indexes, tenancy,
  audit, soft-delete, and `rowversion` concurrency.
- Create versioned database scripts and an executable local database workflow.
- Scaffold the .NET 10 solution and establish dependency boundaries.
- Deliver the first vertical slice with unit, integration, and architecture
  tests.

## Phase 2 — Engineering Quality and Delivery

- Expand vertical slices, validation, errors, ETags, idempotency, pagination,
  filtering, and API versioning.
- Establish testing strategy, coverage evidence, contract testing, and mutation
  testing where valuable.
- Introduce Docker, continuous integration, static analysis, and supply-chain
  controls.
- Teach clean code through measured refactoring rather than slogans.

## Phase 3 — Production Architecture

- Deploy to Azure with managed identity, Key Vault, Azure SQL, and safe rollout
  practices.
- Add OpenTelemetry, service-level objectives, alerting, incident readiness, and
  cost observability.
- Validate performance, resilience, backup, restore, threat models, and tenant
  isolation.
- Introduce read/write separation, background processing, outbox, and analytics
  only when workload evidence requires them.

## Phase 4 — Scale, Platforms, and AI

- Explore distributed-system boundaries, event-driven integration, platform
  engineering, and architecture governance.
- Build responsible AI capabilities using evaluation, safety, privacy, and
  operational controls.
- Apply Microsoft.Extensions.AI, Semantic Kernel, and MCP to explicit platform
  use cases.

## Phase 5 — Principal Engineering and Leadership

- Lead technical strategy, modernization, architecture review, portfolio
  decisions, and organizational learning.
- Practice executive communication, influence without authority, engineering
  economics, and succession systems.
- Complete a capstone that defends decisions using business, engineering,
  security, operational, and financial evidence.
