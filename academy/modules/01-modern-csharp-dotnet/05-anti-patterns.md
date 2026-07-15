# Worked Anti-Patterns

## Primitive soup at the trust boundary

### Context and temptation

An import API accepts tenant ID, invoice number, currency, amount, and dates.
Using framework primitives minimizes initial code and maps directly from JSON or CSV.

```csharp
Task ImportAsync(
    Guid tenantId,
    string invoiceNumber,
    string currency,
    decimal amount,
    DateOnly invoiceDate,
    DateOnly dueDate);
```

### Hidden force and observable failure

The signature allows swapped GUIDs, blank invoice numbers, unnormalized currency,
non-positive amount, and invalid date relationships. Validation is duplicated in
controllers, import jobs, and tests. A new caller can bypass one copy.

### Smallest responsible correction

Parse an untrusted DTO into named values and a validated command. Keep tenant
authorization separate because a syntactically valid tenant ID does not prove
membership. Enforce tenant-scoped uniqueness and monetary constraints in SQL as
well as application code.

### Production hardening and trade-offs

Add explicit serializer and persistence adapters, stable error codes, safe logging,
and contract tests. Strong types increase mapping code and may be excessive for
low-risk values. Use them where ambiguity or invalid state is materially costly.

## Null suppression as migration strategy

### Context and temptation

Enabling nullable reference analysis creates many warnings in an older codebase.
Adding `!` makes the build green quickly.

```csharp
string customerName = row.CustomerName!;
```

### Hidden force and observable failure

The operator changes compiler state, not runtime state. Invalid external data
still produces `NullReferenceException`, now without a warning near the cause.
Suppressions multiply and future reviewers cannot distinguish proven facts from
wishful thinking.

### Smallest responsible correction

Annotate boundary models honestly, validate required fields, and return structured
row errors. Migrate one assembly or feature slice at a time and forbid new
unexplained suppressions.

### Production hardening and trade-offs

Add nullability attributes to legacy APIs, characterization tests at reflection
and serialization boundaries, and analyzer policy. Temporary suppressions can be
acceptable when a framework fact is unmodelled, but each needs a local reason and
removal condition.

## Sync-over-async in request processing

### Context and temptation

A synchronous method needs data from an asynchronous dependency, so it blocks:

```csharp
Invoice invoice = repository.GetAsync(id, cancellationToken).Result;
```

### Hidden force and observable failure

The blocked thread cannot serve other work. Under load, thread-pool growth lags
demand, queue time and tail latency increase, and captured synchronization
contexts may deadlock. Tests with one request often pass.

### Smallest responsible correction

Make the method asynchronous and `await` the dependency. Propagate cancellation
to the top-level framework boundary.

### Production hardening and trade-offs

Use load tests and thread-pool telemetry to validate. If a synchronous external
interface cannot change, isolate the adapter, bound concurrent blocking, document
deadlock conditions, and plan removal. `Task.Run` is not a scalable conversion of
blocking I/O into true async I/O.

## Unbounded `Task.WhenAll`

### Context and temptation

Parallel processing appears concise:

```csharp
await Task.WhenAll(rows.Select(row => ImportAsync(row, cancellationToken)));
```

### Hidden force and observable failure

Enumeration starts one operation per row. A large file creates tasks, buffers,
and dependency requests faster than they complete. Connection pools, rate limits,
or memory become the real queue. Cancellation and partial failure become difficult
to interpret.

### Smallest responsible correction

Use a concurrency limiter or bounded channel with a worker count tied to the
constrained dependency. Await every worker and propagate failures.

### Production hardening and trade-offs

Expose queue depth, wait time, in-flight count, and failure rate. Define overload
and shutdown behavior. For small, explicitly bounded collections, `Task.WhenAll`
is simpler and correct; do not replace it mechanically.

## Fire-and-forget audit work

### Context and temptation

The request should return quickly, so audit persistence is started and discarded.

```csharp
_ = auditStore.AppendAsync(entry, CancellationToken.None);
```

### Hidden force and observable failure

Exceptions are unobserved, scoped services may be disposed, shutdown drops work,
and the caller receives success before a required obligation completes. Audit
durability becomes accidental.

### Smallest responsible correction

If audit is part of the transaction, await it or persist it atomically with the
state change. If it is asynchronous, transfer a message to a supervised durable
mechanism before reporting success.

### Production hardening and trade-offs

Define at-least-once effects, idempotency, backlog alerts, retention, and recovery.
An in-memory bounded queue is acceptable only when loss on process failure is an
explicit business decision.

## Pooling without ownership

### Context and temptation

An import parser rents arrays to reduce allocations and returns them immediately
after passing a memory view to another component.

### Hidden force and observable failure

The next renter can overwrite the buffer while the consumer still reads it.
Sensitive invoice content may be visible to another request. Failures can skip
return and turn a bounded pool into allocation pressure.

### Smallest responsible correction

Keep exclusive ownership until all consumers complete. Return in `finally`, pass
logical length separately, and clear sensitive regions according to data policy.

### Production hardening and trade-offs

Test delayed consumers, cancellation, exceptions, partial buffers, and double
return. Measure before pooling. Ordinary owned arrays are safer when allocation
is not a material bottleneck.

## Large mutable struct

### Context and temptation

A team uses a struct for a rich invoice aggregate to “avoid heap allocation.”

### Hidden force and observable failure

The value is copied across calls and collections, mutations can affect only a
copy, boxing can allocate, and default zero state violates invariants. The entity's
identity semantics are lost.

### Smallest responsible correction

Use a class for the entity and reserve small readonly structs for genuine values.
Profile representation cost in the actual container or collection.

### Production hardening and trade-offs

Large readonly structs can be valid for specialized numeric or interop workloads,
especially with `in`/`ref` APIs and evidence. The anti-pattern is using value
representation against the concept and without measurement, not a fixed byte limit.

## Span everywhere

### Context and temptation

A team adds span overloads across service and domain APIs because spans are
associated with performance.

### Hidden force and observable failure

APIs gain lifetime restrictions and overload complexity while database/network
latency dominates. Callers eventually convert back to strings, moving allocations
rather than removing them. Async composition becomes harder.

### Smallest responsible correction

Keep ordinary APIs and optimize the measured parsing hot path internally. Use
`ReadOnlySpan<T>` for synchronous, non-retaining operations and `ReadOnlyMemory<T>`
when data must cross async boundaries.

### Production hardening and trade-offs

Benchmark representative payloads and retain the clear baseline. Public span APIs
are appropriate for high-throughput libraries whose consumers benefit directly
and understand lifetime constraints.

## Native AOT by default

### Context and temptation

The organization mandates Native AOT for every service to reduce startup and memory.

### Hidden force and observable failure

Reflection-heavy dependencies, runtime code generation, plugins, serializers, or
diagnostics become incompatible. Build and test matrices expand, while steady-state
throughput may not improve.

### Smallest responsible correction

Turn startup, footprint, density, and platform constraints into measurable
requirements. Run AOT/trimming analyzers and a representative publish spike.

### Production hardening and trade-offs

Test the actual RID, configuration, serialization, observability, crash analysis,
and rollback. Native AOT remains an excellent fit for compatible cold-start or
high-density workloads; it is not a universal architecture principle.

Continue with [security, performance, and operations](06-security-performance-operations.md).
