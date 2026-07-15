# Module 01: Modern C# and .NET

Status: Review ready

Last technically verified: 2026-07-15

## Problem

Enterprise .NET systems rarely fail because a team cannot remember C# syntax.
They fail when code makes ownership ambiguous, permits invalid state, blocks
threads during I/O, creates unbounded work, allocates without measurement, or
adopts runtime features without understanding deployment constraints.

This module develops the judgment to choose language and runtime capabilities
from evidence. The running case is invoice ingestion: values cross an untrusted
boundary, are validated into domain concepts, and are processed concurrently
without losing cancellation, tenant isolation, or operational control.

## Audience and prerequisites

The module is for senior engineers, technical leads, and architects who can
already write C# applications. Learners should understand classes, interfaces,
generics, exceptions, tasks, and unit testing. Review
[Volume 0](../../volume-0/README.md) first so that outcomes, constraints, evidence,
and reviewable decisions have consistent meanings.

## Learning outcomes

After completing this module, the learner can:

1. model required, optional, mutable, and immutable state explicitly;
2. select classes, records, record structs, and readonly structs from semantic
   and runtime consequences rather than fashion;
3. explain allocations, object reachability, generational collection, JIT
   compilation, and Native AOT at an architecture-review level;
4. implement cancellable asynchronous flows and diagnose sync-over-async,
   `async void`, fire-and-forget work, and unbounded concurrency;
5. use spans, memory, pooling, channels, pipelines, frozen collections, and
   `ValueTask` only when workload evidence justifies their complexity;
6. evaluate C# 14 features for readability, compatibility, tooling, and
   operational value;
7. design a measured modernization path from .NET 8/C# 12 to .NET 10/C# 14;
8. defend language and runtime decisions in an architect interview using
   constraints, alternatives, evidence, consequences, and revisit triggers.

## Scope and non-goals

The module covers C# 14, the .NET 10 runtime, type and nullability semantics,
domain-oriented modeling, asynchronous execution, allocation-aware programming,
managed memory, concurrency primitives, runtime compilation modes, analyzers,
and compatibility governance.

It does not attempt to reproduce the language specification, teach beginner
syntax, provide exhaustive API reference, or claim that lower allocation always
improves the business outcome. ASP.NET Core, EF Core, SQL Server, distributed
messaging, and cloud operations receive dedicated modules; they appear here only
when needed to explain a language or runtime boundary.

## Version contract

| Field | Version | Verification source and date |
| --- | --- | --- |
| Latest stable | .NET runtime 10.0.10, SDK 10.0.302, C# 14 | [.NET 10 release metadata](https://builds.dotnet.microsoft.com/dotnet/release-metadata/10.0/releases.json) and [C# 14 changes](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-14), 2026-07-15 |
| Academy implementation baseline | Target framework `net10.0`, C# 14; current validation machine has SDK 10.0.100 | Repository build and `dotnet --info`, 2026-07-15 |
| Compatibility floor | No binary compatibility promise for module examples; migration exercises begin at .NET 8/C# 12 | Module scope decision, 2026-07-15 |
| Preview/future direction | .NET 11 preview is awareness-only and excluded from production examples | [.NET support policy](https://dotnet.microsoft.com/platform/support/policy), 2026-07-15 |

The patch mismatch is visible by design. The module will be validated with the
available SDK, while a repository-wide SDK update requires its own compatibility
evidence. Package and SDK versions never float to “latest.”

## Technology evolution matrix

| Legacy context | Current standard | Migration trigger | Future direction | Rollback concern |
| --- | --- | --- | --- | --- |
| .NET Framework libraries | Modern .NET 10 for new services | OS, library, deployment, and support readiness | Isolate Windows-only dependencies and retire compatibility bridges | Preserve a deployable legacy path until behavioral parity is proven |
| .NET 8/C# 12 estate | .NET 10 LTS/C# 14 | Support horizon, security, performance, or required capability | Incremental target-framework and package upgrades | Pin the last known-good SDK and deployment artifact |
| Reflection-heavy runtime discovery | Generated or explicit metadata where justified | AOT, trimming, startup, or governance requirements | More compile-time validation | Preserve a dynamic/JIT deployment profile if dependencies are incompatible |
| Unbounded task fan-out | Structured, cancellable, bounded concurrency | Queue growth, throttling, memory, or dependency saturation | Workload-specific scheduling and backpressure | Feature flag worker counts and retain a simpler sequential path |
| Copy-heavy buffer processing | Ordinary strings/arrays by default; spans or pools after measurement | Allocation or copying is a proven bottleneck | Hardware-aware runtime optimizations | Keep the clear implementation for correctness comparison |

## Learning path

1. [Fundamentals and domain modeling](01-fundamentals.md)
2. [Runtime and execution internals](02-internals.md)
3. [Architecture and technology decisions](03-architecture-and-decisions.md)
4. [Contextual best practices](04-best-practices.md)
5. [Worked anti-patterns](05-anti-patterns.md)
6. [Security, performance, and operations](06-security-performance-operations.md)
7. [Examples](examples/README.md)
8. [Labs](labs/README.md)
9. [Diagrams](diagrams/README.md)
10. [Architect interview preparation](interview-preparation/README.md)
11. [Assessment](assessment.md)
12. [Primary references](references.md)
13. [Validation record](validation.md)

## Reference-platform outcome

The module produces a bounded invoice-import example and decision guidance that
the reference platform can reuse later. It does not add ingestion to the
production application yet; that would cross the current Phase 1 boundary.

The example must prove that:

- input becomes valid domain-oriented values before business processing;
- caller cancellation reaches every asynchronous boundary;
- concurrency has an explicit maximum;
- worker failures are observable and do not disappear into background tasks;
- buffer and collection choices have stated ownership and lifetime;
- clear code remains the baseline until measurements justify optimization.

## Completion evidence

A learner completes the module by submitting:

- the guided modeling and async exercises;
- one measured optimization with a correctness baseline;
- one review of an intentionally flawed invoice-import implementation;
- one migration decision from .NET 8 to .NET 10;
- a defended system-design answer and a scored mock interview;
- passing build, test, formatting, and link-validation results.

## Current validation status

The module is Review ready. Narrative chapters, executable examples, diagrams,
labs, assessments, interview material, links, formatting, Release build, and
tests passed the [academy module standard](../../../docs/curriculum/MODULE_STANDARD.md).
See the [validation record](validation.md). Catalog status becomes Published only
after branch review and merge.
