# Architecture and Technology Decisions

## Decision 1: language baseline versus runtime baseline

A target framework, SDK, language version, runtime patch, and deployment model
are related but different controls. Treating “we use .NET 10” as a complete
baseline leaves builds non-reproducible and operational assumptions implicit.

### Context

The academy wants C# 14 examples and .NET 10 LTS behavior while contributors use
different operating systems and servicing patches.

### Options

1. Allow each machine to use any compatible SDK.
2. Pin an SDK feature band with `global.json` and roll forward only within policy.
3. Build in a pinned container image and allow local variation.
4. Combine a repository SDK pin with a pinned CI environment.

### Decision guidance

Use option 4 for production repositories. The SDK pin controls compiler, CLI, and
build behavior; CI provides the canonical environment. Runtime container or host
versions are governed separately and remain on supported patches. Language
version normally follows the target framework unless a deliberate compatibility
case requires an explicit setting.

### Consequences and evidence

Pins require an update workflow and can block contributors who have only a newer
feature band. Floating versions reduce friction initially but make analyzer,
generator, and build differences harder to reproduce. Validate an upgrade with
restore, formatting, Release build, tests, publish profiles, analyzers, generated
source, performance smoke tests, and deployment rollback.

The current repository exposes the consequence: it validates with SDK 10.0.100
while the latest verified SDK is 10.0.302, and a Roslyn analyzer reports a
compatibility warning. That warning is evidence for coordinated SDK/analyzer
servicing, not evidence that the language baseline is wrong.

## Decision 2: domain value types

### Context

Invoice identifiers, tenant identifiers, invoice numbers, and currency codes
are easily confused when represented by `Guid` and `string` throughout the code.

### Options

- keep primitives and rely on naming;
- use readonly record structs;
- use sealed record classes;
- use richer classes with private construction and behavior.

### Decision guidance

Use small readonly record structs for identifiers when copy and equality semantics
match the domain and zero/default handling is explicit. Use a richer value type
when normalization or validation is substantial. Use classes when reference
identity, polymorphism, or large representation makes copying misleading.

Do not expose strong types directly in every external contract without evaluating
serialization, OpenAPI, database mapping, logging, and client compatibility.
Adapters can preserve a primitive wire representation while the trusted core
uses stronger types.

### Revisit trigger

Revisit when profiling shows boxing/copying cost, source generation or serializers
cannot honor the contract, interoperability becomes expensive, or the type grows
beyond clear value semantics.

## Decision 3: exception, result, or nullable return

### Context

Parsing and domain operations can fail because input is invalid, a resource is
missing, a concurrency conflict occurs, cancellation is requested, or an
unexpected defect happens. One error channel does not communicate all meanings.

### Guidance

- Use `TryXxx` with `bool` and an `out` value for compact, expected parse failure
  when callers need no rich error detail.
- Use a result type for expected business outcomes that need structured codes or
  multiple validation errors.
- Use `T?` when absence is the only expected outcome and is unambiguous.
- Throw for violated programmer contracts, impossible internal state, or failures
  that cannot be handled locally.
- Preserve `OperationCanceledException` as cancellation rather than mapping it to
  an ordinary business error.

Avoid a universal result wrapper around every method; it can erase exception
diagnostics, produce nested handling, and force callers to inspect success for
operations that cannot reasonably fail. Avoid exceptions for ordinary row-level
validation in a bulk import; exception volume is expensive and obscures expected
control flow.

## Decision 4: async API shape

### Context

Invoice import reads a stream, parses rows, and writes results to a slower store.

### Options

- synchronous enumeration;
- `Task<IReadOnlyList<T>>` materialization;
- `IAsyncEnumerable<T>` streaming;
- bounded `Channel<T>` producer/consumer pipeline;
- `System.IO.Pipelines` for buffer-oriented parsing.

### Decision guidance

Start with the simplest API that meets payload, latency, cancellation, and memory
constraints. Materialize modest bounded batches because the ownership and failure
contract is clear. Use `IAsyncEnumerable<T>` when consumers benefit from streaming
and one producer/consumer pace is sufficient. Use a bounded channel when stages
need explicit concurrency and backpressure. Use pipelines when parsing and buffer
management are measured bottlenecks, not merely because input is a stream.

### Failure contract

Document whether partial results are possible, when failures stop producers,
which token cancels the pipeline, how all workers are awaited, and whether work
is durable across process failure. A return type alone cannot communicate those
operational semantics.

## Decision 5: concurrency limit

### Context

The importer can parse faster than the persistence dependency can accept writes.

### Decision guidance

Use a bounded queue and fixed worker count initially. Capacity limits memory and
expresses how much burst absorption is allowed. Worker count protects the
constrained dependency. Configure both from tested operating ranges rather than
from arbitrary constants disguised as best practices.

For each item, propagate tenant context explicitly and never store it in mutable
static state. Record queue time separately from processing time. On shutdown,
stop accepting work, complete the writer, allow an explicit drain window, cancel
remaining work, and await workers.

### Revisit trigger

Revisit when queue delay consumes the latency budget, dependency telemetry shows
unused capacity, memory limits change, priorities are required, or work must
survive process failure.

## Decision 6: JIT or Native AOT

### Context

Teams may want smaller images and faster startup for command-line tools, functions,
or high-density services.

### Decision matrix

| Force | JIT/framework-dependent | Native AOT |
| --- | --- | --- |
| Dynamic plugins/runtime generation | Strong fit | Often incompatible |
| Fast cold start | Requires measurement/tuning | Often advantageous |
| Small deployment artifact | Shared runtime can be small | Self-contained native output may vary |
| Maximum ecosystem compatibility | Strongest | Requires dependency analysis |
| Machine-specific optimization | Runtime can optimize current machine | Fixed at publish target |
| Build simplicity | Simpler | Native toolchain and RID-specific publish |
| Diagnostics | Broadest support | Some limitations; validate tooling |

### Decision guidance

Maintain JIT as the default for the reference platform until a workload supplies
a cold-start or density requirement and all dependencies pass AOT/trimming
analysis. AOT is a deployment architecture, not a code-style badge.

## Decision 7: source generation

### Context

Compile-time generation may improve startup, trim safety, metadata consistency,
or repetitive integration code.

### Decision guidance

Adopt an incremental source generator only when the generated surface is
deterministic, the source input is stable, diagnostics can guide users, and build
complexity is lower than maintaining explicit code. Test generated output and
consumer behavior across supported compiler versions. Do not read arbitrary
files or perform network I/O during generation.

For a handful of invoice value types, handwritten code is clearer. Generation
becomes plausible when dozens of consistent adapters or serializers are required
and the contract can be centralized.

## Decision 8: optimize or preserve clarity

Optimization is a hypothesis workflow:

```text
user or resource symptom -> representative reproduction -> profile
-> identify dominant cost -> change one material force -> validate correctness
-> measure improvement and regressions -> deploy safely -> observe
```

Span parsing, pooling, frozen collections, `ValueTask`, custom struct enumerators,
and source generation are tools within that workflow. Adding them before the
symptom is evidence creates an optimization tax: harder code, narrower APIs,
ownership hazards, and a larger test matrix.

The reference implementation should keep a clear baseline and compare optimized
variants against it. Delete the optimized variant when the benefit is immaterial
or the workload changes.

## Architecture review questions

- Which business or quality attribute requires this language/runtime choice?
- Which invalid states become harder to represent, and which still need runtime
  or database enforcement?
- What is the ownership and lifetime of state, tasks, buffers, and resources?
- What bounds work and protects dependencies?
- Which behavior changes under cancellation, failure, shutdown, or retry?
- What part depends on SDK, runtime, OS, CPU, or deployment model?
- What evidence will validate the choice, and what will trigger reversal?

Continue with [contextual best practices](04-best-practices.md).
