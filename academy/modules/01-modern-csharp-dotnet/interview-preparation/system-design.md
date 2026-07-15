# System-design Exercises

## Exercise 1: Multi-tenant invoice ingestion

Design ingestion for CSV and JSON batches ranging from 10 to 5,000,000 rows.
Interactive requests should acknowledge small valid batches quickly; large batches
may complete asynchronously. One tenant must not starve others, and accounting
work cannot disappear silently.

### Clarify first

- size distribution, arrival rate, peak concurrency, SLO, retention, and replay;
- row and batch atomicity, duplicate policy, ordering, and partial-success contract;
- tenant authorization, data sensitivity, and fairness;
- SQL capacity, process/container limits, and durability expectations;
- operational ownership and cost limits.

### Expected design content

- untrusted DTOs and bounded parsing into domain values;
- streaming rather than unconditional materialization;
- explicit tenant context and quotas;
- bounded process-local concurrency or durable queue according to reliability;
- cancellation before and after durable handoff;
- idempotency key and persistence constraints;
- quarantine for invalid rows without logging sensitive content;
- queue, processing, failure, saturation, and business telemetry;
- shutdown, replay, deployment, and rollback;
- performance tests with representative tenant mixes.

### Interviewer probes

Ask why a channel is not durable, how worker count is selected, what a small
tenant experiences behind a large tenant, how a committed row is reported after
client cancellation, and where spans or pools would be introduced.

### Strong answer

The candidate separates C# mechanics from distributed/data guarantees, begins
with constraints, chooses the simplest reliable shape, and identifies evidence
and evolution triggers. A single fashionable pattern is not sufficient.

## Exercise 2: Runtime platform for 200 .NET services

Design governance for upgrading 200 services from mixed .NET 8/9 estates to .NET
10 LTS while allowing selective Native AOT and C# 14 adoption.

### Clarify first

- service criticality, owners, deployment models, OS/RID matrix, and support dates;
- shared packages, analyzers, generators, base images, and internal templates;
- contract and performance test maturity;
- rollout, incident, and rollback capability;
- regulatory and supply-chain requirements.

### Expected design content

- portfolio inventory and risk segmentation;
- approved SDK/runtime/container bill of materials with pinned versions;
- compatibility lab for packages, analyzers, generators, and publish models;
- automated characterization, security, contract, and performance gates;
- pilot cohorts, canaries, exception process, and upgrade telemetry;
- separate decisions for target framework, language features, and AOT;
- deprecation timeline, owner communication, and escalation;
- rollback artifacts and end-of-support risk acceptance.

### Interviewer probes

Ask what happens to an unsupported vendor dependency, how false standardization is
avoided, how analyzer failures are handled, and how success is reported to executives.

### Strong answer

The candidate treats modernization as a socio-technical portfolio change, not a
global search-and-replace, and balances standardization with workload evidence.
