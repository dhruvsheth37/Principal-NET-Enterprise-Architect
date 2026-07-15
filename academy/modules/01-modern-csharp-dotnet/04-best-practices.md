# Contextual Best Practices

Best practices are defaults with boundaries. This chapter states when a practice
helps, what it costs, and when another choice is reasonable.

## Enable nullable analysis and treat warnings deliberately

Enable nullable reference analysis for modern projects and prevent new warnings
from entering production code. The benefit is earlier detection of mismatched
optionality. The cost is migration work and annotations around legacy or
reflection-based boundaries.

Do not mass-add `!` or disable warnings to make a migration green. Establish
boundary annotations, fix high-risk paths first, and track suppressions with a
runtime reason. Generated code and external packages may require targeted policy.

## Prefer explicit domain types where confusion is costly

Strong identifiers and value objects reduce argument-order mistakes and centralize
normalization. They add mapping and serialization work. Apply them to concepts
whose confusion or invalid state has material consequences; a wrapper for every
string can create ceremony without risk reduction.

## Keep mutation local and ownership visible

Private mutation inside a cohesive entity is often clearer than constructing a
new graph for every state transition. Across threads, modules, or public APIs,
immutable snapshots and explicit ownership reduce races and temporal coupling.

Expose collections according to their real semantics. `IReadOnlyList<T>` is a
read-only view, not proof of an immutable snapshot. Copy when consumers require
stable observation; transfer ownership only with an explicit contract.

## Use async end to end for asynchronous I/O

Propagate `async`, `await`, and `CancellationToken` through I/O call chains. This
protects thread-pool capacity and keeps cancellation observable. A synchronous
compatibility boundary may be unavoidable in legacy APIs; isolate and measure it
instead of spreading blocking throughout the system.

Default to `Task`. Use `ValueTask` after profiling a frequently called path with
common synchronous completion. Never return `async void` except for event-handler
contracts.

## Bound concurrency and queues

Set an explicit upper bound wherever input can arrive faster than work completes.
The limit should protect a named resource and have telemetry. Sequential execution
is a valid bound of one and is often the best correctness baseline.

Unbounded queues trade visible rejection or delay for invisible memory growth.
If the business cannot lose work, a durable broker or database queue is required;
an in-memory channel only governs process-local work.

## Separate parsing from trusted construction

Parse syntax without performing database or network access. Normalize deliberately
and construct domain values only after required facts are present. Keep tenant
authorization separate from value parsing because tenant membership depends on
authenticated context, not merely data shape.

This separation makes tests deterministic and prevents a domain constructor from
becoming an I/O service locator.

## Measure before using allocation-oriented APIs

Use strings, arrays, `List<T>`, and `Task` until a representative profile identifies
allocation or copying as material. When optimizing, preserve the baseline,
benchmark realistic sizes, measure allocations and latency distributions, and
test ownership failures.

Span and pooling are justified in hot parsing or protocol paths; they are rarely
justified in low-volume orchestration code where database or network latency
dominates.

## Dispose according to ownership

The component that creates or accepts ownership of a disposable resource must
release it, including exceptional and cancellation paths. Dependency-injection
containers may own registered services; application code should not dispose
resources it merely borrows.

Use `await using` for asynchronous cleanup. Avoid transient creation of expensive
clients whose intended lifetime is longer, but do not turn every dependency into
a global singleton—thread safety, configuration reload, tenant state, and test
isolation still matter.

## Use analyzers as executable policy

Compiler and analyzer warnings catch repeatable local defects earlier than review.
Pin analyzer versions, document material rules, and suppress narrowly with a
reason. Analyzer adoption is not a substitute for architecture review; analyzers
cannot infer business boundaries, consistency requirements, or operating-model
constraints.

Treat analyzer exceptions as toolchain defects to resolve. Silently ignoring a
broken analyzer creates false confidence; making every warning fatal without a
compatible toolchain can stop delivery. The policy needs both rigor and servicing.

## Keep generated code deterministic and inspectable

Generators must avoid time, random values, network access, machine-specific paths,
and hidden mutable state. Report actionable diagnostics at the source location.
Test generator inputs, outputs, compilation, and consumer behavior.

Generated code should reduce total complexity. If debugging requires intimate
Roslyn knowledge for a small amount of boilerplate, explicit code is cheaper.

## Prefer structured concurrency

Every started operation should have a parent scope that awaits completion,
observes failure, and controls cancellation. .NET does not enforce structured
concurrency as a language rule, so design it explicitly with awaited task groups,
supervised background services, and bounded queues.

If an operation must outlive the request, transfer it to a component with a
longer lifetime and an explicit reliability contract. Never assume assigning a
task to `_` makes it safe.

## Use frozen collections for stable lookup data

Frozen collections can benefit lookup-heavy data built once and read many times.
They are not appropriate when updates are frequent, construction dominates, or
configuration needs in-place mutation. Prefer atomic replacement of an entire
snapshot for reloadable read-mostly configuration.

## Document behavioral compatibility

Language and runtime upgrades can change overload resolution, analyzers, runtime
optimization, globalization, serialization, and dependency behavior without
changing business source code. Maintain characterization tests around external
contracts and high-risk algorithms. Read breaking-change documentation for every
major upgrade and deploy with rollback.

## Practice review card

For every claimed best practice, reviewers ask:

1. What context makes it beneficial?
2. Which failure does it prevent?
3. What complexity or cost does it add?
4. What is a legitimate counterexample?
5. How will we validate it here?
6. When will we revisit it?

Continue with [worked anti-patterns](05-anti-patterns.md).
