# Runtime and Execution Internals

## Why architects need runtime mechanics

An architect does not need to reproduce JIT source code, but must recognize when
a design claim depends on runtime behavior. “Async makes it faster,” “structs do
not allocate,” “the GC cleans everything,” and “Native AOT is always cheaper” are
all incomplete statements that can produce expensive decisions.

The useful level of understanding connects a mechanism to an observable symptom:

| Mechanism | Possible symptom | Evidence |
| --- | --- | --- |
| Allocation rate and object lifetime | GC CPU, pauses, larger working set | Runtime counters, allocation profiles, traces |
| Thread blocking | Queue growth and latency under load | Thread-pool counters, stacks, load tests |
| JIT compilation and tiering | Startup or warm-up behavior | Startup traces and steady-state benchmarks |
| Buffer copying | Allocation and CPU hot spots | Profiler, benchmark, payload-size distribution |
| Unbounded concurrency | Dependency saturation and memory growth | In-flight work, queue depth, dependency telemetry |
| AOT/trimming incompatibility | Publish warnings or runtime feature loss | Analyzer results, publish tests, smoke tests |

## From source to execution

The ordinary .NET path is:

```text
C# source -> Roslyn compiler -> IL and metadata -> runtime loader
-> JIT-compiled native code -> tiered/profile-guided optimization
```

The compiler catches language and static-analysis violations. The runtime loads
types, manages memory, schedules managed work over OS threads, compiles methods,
and provides diagnostics. Optimized native code depends on runtime version,
architecture, method shape, call-site data, and execution history; do not infer
machine code from source aesthetics.

.NET 10 improves JIT inlining, devirtualization, struct handling, stack
allocation, loop optimization, and hardware support. Applications can benefit
without source changes, but representative measurement is still required because
workload shape and regressions differ.

## Managed allocation and reachability

Managed allocation is usually a fast pointer bump. Its cost includes the future
work required to discover live objects, relocate survivors, update references,
and manage memory pressure. The GC uses reachability from roots, not business
usefulness, to determine whether an object is alive.

Roots include active stack references, GC handles, and statics. A memory leak in
managed code therefore usually means an object remains reachable longer than
intended—through a cache, event subscription, static collection, timer, closure,
or unfinished task—not that the collector forgot it.

Generational collection is based on the empirical observation that many objects
die young. Short-lived objects begin in generation 0; survivors can be promoted.
Generation 2 and large-object collections are generally more expensive. Object
lifetime distribution matters more than a simplistic count of `new` expressions.

Architectural consequences include:

- unbounded caches turn availability incidents into slow memory growth;
- retaining a small slice can retain a large backing buffer;
- long-running tasks and event handlers can extend graph lifetime;
- pooling may reduce allocations but adds ownership, clearing, and data-leak risks;
- forcing `GC.Collect()` usually fights adaptive policy and requires exceptional evidence.

## Resources are not only memory

GC reclaims managed memory; it does not provide prompt semantic release of file
handles, sockets, database connections, locks, pooled buffers, or native objects.
Use `IDisposable`/`IAsyncDisposable` and lexical ownership:

```csharp
await using Stream stream = await source.OpenAsync(cancellationToken);
await processor.ProcessAsync(stream, cancellationToken);
```

Finalizers are a last-resort safety mechanism for types that directly own
unmanaged resources, typically implemented with safe handles. A finalizer delays
reclamation and runs without ordinary application guarantees. Business logic,
network calls, and required persistence do not belong there.

## Async is about waiting, not automatically parallelism

For I/O, `await` allows the current thread to perform other work while an
operation is incomplete. The compiler transforms an async method into a state
machine that stores continuation state across suspension. If an awaited operation
is already complete, execution may continue synchronously.

For CPU work, async syntax does not create compute capacity. `Task.Run` schedules
CPU work to the thread pool; it can keep a client UI responsive but does not make
server CPU work disappear. Adding `Task.Run` around naturally asynchronous I/O
consumes another worker and often reduces throughput.

The architecture questions are:

- Is the operation I/O-bound, CPU-bound, or mixed?
- Who owns cancellation and timeout policy?
- How many operations may be in flight?
- What resource becomes saturated first?
- Where are failures observed?
- Does completion need to survive process failure?

## Cancellation is a cooperative contract

A `CancellationToken` communicates that work is no longer required. Passing a
token only to the outer method is insufficient; every cancellable boundary must
receive it. Code must also decide when cancellation is no longer safe—for example,
after a durable commit has succeeded but before a response is written.

Do not convert cancellation into a generic failure by catching
`OperationCanceledException` indiscriminately. Preserve the distinction so HTTP,
messaging, telemetry, and callers can interpret the outcome correctly. Cleanup
must still run through `finally`, `using`, or `await using`.

Timeout and cancellation are related but not identical. A timeout is a policy
deadline; caller cancellation means demand disappeared. Their telemetry and retry
decisions may differ even when both eventually cancel an operation.

## Task, ValueTask, and completion shape

`Task` is the default asynchronous contract because it is widely understood,
can be awaited multiple times, composes with standard APIs, and safely represents
one eventual completion.

`ValueTask` can avoid a `Task` allocation when a hot operation often completes
synchronously. The trade-off is a more complex consumption contract: a
`ValueTask` should generally be awaited once, and arbitrary repeated awaiting,
concurrent awaiting, or mixing with task combinators may be unsafe unless it is
converted with `AsTask()`.

Use `ValueTask` only when profiling shows the allocation matters, synchronous
completion is common, and the API is performance-sensitive enough to justify
consumer complexity. Returning `ValueTask` from every async method is an
anti-pattern disguised as optimization.

## Sync-over-async and async-over-sync

Calling `.Result`, `.Wait()`, or `GetAwaiter().GetResult()` blocks a thread until
completion. In a context that captures continuations, this can deadlock; in a
server without that classic context, it can still starve the thread pool and
inflate tail latency. The preferred correction is asynchronous flow to the top
boundary.

Wrapping synchronous I/O in `Task.Run` is async-over-sync. It may isolate blocking
work in a constrained compatibility adapter, but it consumes a thread per blocked
operation and is not equivalent to a truly asynchronous API. Bound it, measure
it, and attach a removal plan.

## Fire-and-forget is an ownership decision

Discarding a task does not transfer responsibility:

```csharp
_ = auditWriter.WriteAsync(entry, cancellationToken);
```

The operation may outlive scoped dependencies, lose exceptions, ignore shutdown,
or disappear when the process exits. In-process background work needs an owner:
a bounded queue, supervised worker, failure telemetry, graceful shutdown, and a
clear durability statement. Work that must survive process failure belongs in a
durable external mechanism rather than an unobserved task.

## Bounded concurrency and backpressure

`Task.WhenAll(items.Select(ProcessAsync))` starts work for every item as the
sequence is enumerated. For ten items this may be ideal; for ten million it can
exhaust memory, connections, rate limits, or a dependency. Concurrency is a
resource budget, not a boolean feature.

Channels support asynchronous producer/consumer flows. A bounded channel makes
the overload policy explicit: wait, drop newest, drop oldest, or reject according
to configuration and surrounding contract. Waiting applies backpressure by
slowing producers when consumers cannot keep up.

Worker count should come from the constrained resource and measurements:

- CPU-bound work relates to available processors and scheduling overhead;
- database work relates to connection pools, transaction cost, and database capacity;
- HTTP calls relate to rate limits, connection limits, latency, and dependency SLOs;
- memory-heavy work relates to per-item footprint and container limits.

The production metric is not only throughput. Observe queue depth, time in queue,
in-flight work, completion/failure/cancellation counts, dependency saturation,
and end-to-end latency.

## Span, Memory, and lifetime

`Span<T>` and `ReadOnlySpan<T>` are stack-only views over contiguous memory. A
span may reference an array, stack allocation, string data through a readonly
view, or unmanaged memory. Slicing changes the view; it does not copy the data.

The stack-only restriction prevents spans from being stored in ordinary class
fields or surviving across `await` in unsupported ways. `Memory<T>` and
`ReadOnlyMemory<T>` can live on the managed heap and cross asynchronous boundaries.

Use the ownership questions before choosing an API:

1. Who owns the underlying buffer?
2. May the callee retain it after return?
3. Can another participant mutate it concurrently?
4. When is it returned to a pool or disposed?
5. Could a small retained view keep a large buffer alive?

Span-based parsing can remove temporary substrings and copies from a proven hot
path. It can also produce lifetime mistakes and complex code. Maintain a clear
reference implementation and benchmark representative payloads.

## Pooling

Array and memory pools amortize buffer allocation. Renting a buffer does not
guarantee its contents are zeroed; returning a buffer while a consumer still uses
it creates data corruption, and returning sensitive data without clearing may
expose it to another renter.

Pooling is justified when allocation profiles show repeated large or frequent
buffers materially affect the workload. The contract must cover minimum versus
actual length, logical data length, exclusive ownership, clearing policy,
exception-safe return, and observability. Never return a span or memory view whose
pooled owner has already been returned.

## Pipelines

`System.IO.Pipelines` coordinates buffered asynchronous I/O using a reader and
writer. It addresses complex streaming parsing, buffer management, and
backpressure. Correctness requires disciplined advancement and completion:

- advance the reader after examining data;
- do not access a buffer after `AdvanceTo` invalidates the ownership window;
- flush writers and observe completion/cancellation;
- complete both sides, including error paths;
- give each reader and writer one logical owner because they are not thread-safe.

Pipelines are not a default replacement for `Stream`. Use them when profiling or
protocol complexity demonstrates a need and the team can test fragmented input,
partial reads, cancellation, malformed frames, backpressure, and shutdown.

## JIT, tiering, and measurement

JIT compilation allows the runtime to generate code for the current machine and
to optimize hot methods using execution information. Startup includes loading and
compilation costs; steady state may use different code after tiering. A benchmark
that measures only the first call or only warmed-up execution answers a different
question from production startup.

Benchmark design states:

- runtime and SDK version;
- OS, architecture, CPU, power mode, and container limits;
- input distribution and data size;
- cold-start versus steady-state intent;
- allocation and GC metrics;
- baseline and statistical uncertainty;
- why the result is representative of a decision.

Microbenchmarks identify local costs; they do not prove end-to-end capacity or
user impact. Use load tests and production telemetry for system claims.

## Native AOT

Native AOT compiles IL to a platform-specific native executable at publish time.
It can improve startup and memory footprint and does not require an installed
runtime. It also requires trimming and restricts dynamic loading, runtime code
generation, some reflection patterns, and portions of the ecosystem.

Choose Native AOT when startup density, constrained environments, or deployment
shape creates measurable value and dependencies are compatible. Do not choose it
because “native” sounds inherently faster; steady-state throughput, build time,
binary size, diagnostics, platform targeting, and feature compatibility may move
in different directions.

Enable AOT/trimming analyzers early and treat warnings as design feedback. A
successful compile is not sufficient: publish for the actual runtime identifier,
execute representative smoke and integration tests, validate configuration and
serialization, and confirm operational diagnostics.

## Frozen and immutable collections

Immutable collections optimize repeated functional updates while preserving old
versions. Frozen collections are built for a construction phase followed by
read-heavy lookup/enumeration. Construction can be more expensive, and neither
choice is automatically faster for small or infrequently accessed data.

A frozen set is appropriate for a stable currency allowlist loaded once and read
many times, provided configuration reload is not required or uses atomic snapshot
replacement. A mutable concurrent dictionary is appropriate for different
semantics. Choose from update model and measurement, not the word “optimized.”

## Runtime-internals review checklist

- Which claim depends on runtime, OS, hardware, or workload behavior?
- Is the symptom allocation, retention, blocking, contention, copying, startup,
  dependency saturation, or something else?
- Who owns cancellation, background work, buffers, and cleanup?
- What bounds concurrency and queue growth?
- Does an optimization preserve a clear correctness baseline?
- Are AOT, trimming, reflection, and dynamic-code assumptions tested at publish time?
- Do measurements distinguish cold start, steady state, and end-to-end behavior?
- What production signals would cause the decision to be revisited?

Continue with [architecture and technology decisions](03-architecture-and-decisions.md).
