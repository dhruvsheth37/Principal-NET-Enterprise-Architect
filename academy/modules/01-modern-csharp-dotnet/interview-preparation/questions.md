# Modern C# and .NET Architect Questions

Each question identifies what is being evaluated, an interview-ready answer,
deeper reasoning, a reference-platform example, trade-offs, follow-ups, and weak
signals. The common strong-answer test is: establish context, name alternatives,
explain failure behavior, connect security/operations, propose evidence, and give
a revisit trigger.

## 1. How do you choose between class, record class, struct, and record struct?

- **Signal:** type semantics, equality, copy behavior, and allocation nuance.
- **Short answer:** choose identity and mutation semantics first. Use classes for
  entities/services, records for value-like snapshots, and small readonly structs
  for genuine values with appropriate copy/default behavior; profile representation.
- **Deep answer:** structs are not guaranteed to live on the stack and can box;
  records are shallowly immutable and generated equality is only as correct as
  component equality. Public serialization and ORM behavior also matter.
- **Example:** `Invoice` is an identity-bearing class; `InvoiceId` can be a
  readonly record struct; an import message can be a record class.
- **Trade-off/follow-up:** ask about default structs, large structs, arrays in
  records, boxing, and cross-process contracts. Revisit if profiling or mapping
  shows material cost.
- **Weak signal:** “struct for performance, record for immutability” without context.

## 2. What guarantee do nullable reference types provide?

- **Signal:** compiler versus runtime contracts.
- **Short answer:** annotations express intent and drive compiler flow analysis;
  `T` and `T?` remain the same runtime reference type, so external boundaries
  still need runtime validation.
- **Deep answer:** reflection, older assemblies, deserializers, and `!` can violate
  the annotation. Attributes can describe richer flow contracts but not business truth.
- **Example:** validate an imported `InvoiceNumber` before constructing the trusted value.
- **Trade-off/follow-up:** discuss staged legacy migration and narrow suppressions.
  Revisit suppressions when frameworks or annotations improve.
- **Weak signal:** claiming `string` can never be null at runtime.

## 3. How would you introduce stronger domain types without damaging interoperability?

- **Signal:** domain integrity and boundary pragmatism.
- **Short answer:** use strong types in the trusted core and explicit adapters at
  HTTP, messaging, persistence, and logging boundaries; retain stable primitive
  wire representations when compatibility requires them.
- **Deep answer:** centralize parsing/normalization, define default behavior and
  equality, and test converters. Authorization and uniqueness remain external concerns.
- **Example:** `TenantId` wraps a GUID internally while OpenAPI continues to expose
  a UUID-formatted string.
- **Trade-off/follow-up:** mapping ceremony versus prevention of high-cost confusion.
  Ask how EF and JSON converters are tested.
- **Weak signal:** wrapping every primitive or exposing framework converters from the domain.

## 4. Explain a managed memory leak.

- **Signal:** reachability, roots, and diagnostic reasoning.
- **Short answer:** the GC reclaims unreachable objects; a managed leak usually
  means objects remain reachable longer than intended through statics, events,
  caches, timers, closures, tasks, or other roots.
- **Deep answer:** distinguish allocation rate from retention and inspect a heap
  dump/root path. Gen 2 growth is a clue, not proof of one cause.
- **Example:** a static progress event retains request-scoped invoice-import subscribers.
- **Trade-off/follow-up:** deterministic unsubscribe, weak events, scoped ownership,
  cache eviction. Ask why `GC.Collect()` is not a fix.
- **Weak signal:** blaming GC or proposing forced collection before finding a root.

## 5. When is high allocation rate an architecture problem?

- **Signal:** evidence-based performance judgment.
- **Short answer:** when allocation and lifetime produce measurable CPU, pause,
  working-set, or cost impact against a representative workload—not merely because
  a profiler shows many objects.
- **Deep answer:** short-lived allocations may collect cheaply; retained or large
  objects can be more damaging. Optimize the dominant path and preserve correctness.
- **Example:** temporary substrings in a million-row parser may matter; DTO
  allocations around a 100 ms database call may not.
- **Trade-off/follow-up:** span, pooling, batching, or simpler code. Ask which GC
  and latency metrics validate improvement.
- **Weak signal:** treating every allocation as a defect.

## 6. What actually happens when C# awaits an incomplete task?

- **Signal:** async state machines and thread usage.
- **Short answer:** the compiler-generated state machine records continuation
  state, returns control to the caller, and resumes after completion according to
  awaiter/context rules; no thread must block for naturally asynchronous I/O.
- **Deep answer:** already-completed awaits may continue synchronously. Async does
  not automatically create parallelism or make CPU work cheaper.
- **Example:** an async database call releases the request thread while the driver
  waits for I/O.
- **Trade-off/follow-up:** state-machine/allocation overhead, context capture,
  exception flow. Ask about CPU-bound work and `Task.Run` on servers.
- **Weak signal:** “await creates a new thread.”

## 7. Why is sync-over-async dangerous in ASP.NET Core even without a classic UI context?

- **Signal:** scalability beyond deadlock folklore.
- **Short answer:** blocking consumes a thread while the operation waits; under
  load this can starve the thread pool, grow queues, and damage tail latency even
  when no captured context causes deadlock.
- **Deep answer:** thread injection is adaptive, not instantaneous. Nested blocking
  amplifies saturation. The correction is async flow to the framework boundary.
- **Example:** `.Result` on invoice persistence inside a request handler.
- **Trade-off/follow-up:** isolate unavoidable synchronous interfaces and bound
  them. Ask whether `Task.Run` fixes blocking I/O.
- **Weak signal:** “ASP.NET Core cannot deadlock, so `.Result` is safe.”

## 8. When should an API return `ValueTask`?

- **Signal:** optimization discipline and consumer contracts.
- **Short answer:** when a measured hot method often completes synchronously and
  avoiding `Task` allocation matters; otherwise return `Task` for simpler composition.
- **Deep answer:** consumers should normally await once; repeated/concurrent awaits
  can be invalid depending on backing source, and task combinators may require `AsTask()`.
- **Example:** a cache lookup with very high hit rate after profiling, not ordinary repository I/O.
- **Trade-off/follow-up:** reduced allocation versus larger state machine/API
  complexity. Revisit when hit rate or runtime behavior changes.
- **Weak signal:** using `ValueTask` everywhere because it is a value type.

## 9. How do you define cancellation semantics for a business operation?

- **Signal:** correctness across request, commit, and cleanup boundaries.
- **Short answer:** propagate caller cancellation while work is safely abortable,
  distinguish it from timeout/failure, and define the point after which a durable
  commit must complete or its result must be reconciled.
- **Deep answer:** cancellation is cooperative; cleanup still runs. Never report
  “cancelled with no effect” when a database commit may have succeeded.
- **Example:** invoice import can cancel before persistence; after commit, return
  or reconcile the committed identifier even if the client disconnects.
- **Trade-off/follow-up:** responsiveness versus atomicity. Ask about linked tokens,
  shutdown, and telemetry classification.
- **Weak signal:** passing a token blindly into every call after commit.

## 10. Why is `Task.WhenAll(items.Select(ProcessAsync))` sometimes an anti-pattern?

- **Signal:** workload bounds and dependency protection.
- **Short answer:** enumeration can start one operation per item; if volume is not
  explicitly small, tasks and dependency calls become an unbounded queue.
- **Deep answer:** memory, connections, rate limits, and partial failure semantics
  matter. `WhenAll` is correct for a known bounded set.
- **Example:** 20 invoice rows are fine; five million persistence calls require
  bounded workers/backpressure.
- **Trade-off/follow-up:** semaphore, `Parallel.ForEachAsync`, channel, or durable
  broker. Ask what each bounds and how errors stop producers.
- **Weak signal:** mechanically banning `Task.WhenAll`.

## 11. How do channel capacity and worker count differ?

- **Signal:** backpressure and capacity modeling.
- **Short answer:** capacity limits queued/buffered items and burst absorption;
  worker count limits in-flight processing against the constrained resource.
- **Deep answer:** both affect memory and latency. Full-mode policy decides wait,
  drop, or reject behavior; durability is a separate property.
- **Example:** capacity 100 absorbs a short file-read burst while four workers
  protect the SQL connection budget.
- **Trade-off/follow-up:** queue delay versus utilization. Ask which metrics tune
  them and what happens during shutdown.
- **Weak signal:** choosing worker count from CPU count for an I/O dependency without evidence.

## 12. What makes fire-and-forget work safe?

- **Signal:** work ownership, durability, and failure supervision.
- **Short answer:** the task needs an owner that observes failure, controls lifetime,
  awaits shutdown, and states durability; required work must be durably handed off
  before the request reports success.
- **Deep answer:** discarding a task does not transfer scoped dependencies or
  survive process failure. In-memory queues are supervised but not durable.
- **Example:** transactionally persist an audit/outbox record rather than discard
  `AppendAuditAsync`.
- **Trade-off/follow-up:** response latency, consistency, replay, idempotency.
  Ask when an in-process queue is acceptable.
- **Weak signal:** “add try/catch inside `Task.Run`.”

## 13. When would you use `Span<T>` versus `Memory<T>`?

- **Signal:** lifetime and ownership.
- **Short answer:** use span for synchronous, temporary, non-retained views; use
  memory when the representation must be stored or cross asynchronous boundaries.
- **Deep answer:** both view underlying storage; slicing does not copy. Ownership
  and mutation remain external contracts, and retained slices can retain buffers.
- **Example:** parse an invoice number synchronously with `ReadOnlySpan<char>`;
  pass `ReadOnlyMemory<byte>` through an async pipeline.
- **Trade-off/follow-up:** fewer copies versus API/lifetime complexity. Ask about
  stack-only restrictions and C# 14 span conversions.
- **Weak signal:** “span means stack allocation.”

## 14. What contract is required when using `ArrayPool<T>`?

- **Signal:** resource ownership and data safety.
- **Short answer:** one owner controls rent/use/return, tracks logical length,
  returns in `finally`, prevents use-after-return, and clears sensitive regions
  when policy requires.
- **Deep answer:** rented length may exceed requested length and old contents are
  not guaranteed cleared. Pooling can add contention and leak data if misused.
- **Example:** an invoice CSV parser cannot return a buffer while a worker retains
  `ReadOnlyMemory<byte>` into it.
- **Trade-off/follow-up:** allocation reduction versus lifecycle complexity. Ask
  how delayed consumers, exceptions, and double return are tested.
- **Weak signal:** returning the buffer immediately after enqueueing a view.

## 15. When is `System.IO.Pipelines` justified?

- **Signal:** high-performance I/O without trend adoption.
- **Short answer:** when streaming protocol parsing and buffer management are
  measured bottlenecks or sources of complex partial-read code; ordinary streams
  remain the default for simpler workloads.
- **Deep answer:** readers must advance buffers correctly, writers flush, both
  sides complete, and ownership is single-threaded per side.
- **Example:** high-throughput framed invoice-feed parsing, not a daily 2 MB CSV upload.
- **Trade-off/follow-up:** performance and backpressure versus difficult lifetime
  testing. Ask about fragmented frames and cancellation.
- **Weak signal:** choosing pipelines merely because input is a stream.

## 16. How do JIT and Native AOT change architecture decisions?

- **Signal:** deployment-model judgment.
- **Short answer:** JIT maximizes dynamic capability and runtime optimization;
  Native AOT can improve startup/footprint and restricted-environment deployment
  but requires trimming and limits dynamic code and some diagnostics/dependencies.
- **Deep answer:** measure cold start, steady state, image/artifact size, memory,
  build matrix, feature compatibility, and operations independently.
- **Example:** AOT may suit a short-lived invoice CLI while the reflection-heavy
  API remains JIT.
- **Trade-off/follow-up:** ask about RID-specific publishing, analyzers, smoke tests,
  symbols, and rollback.
- **Weak signal:** “AOT is always faster and smaller.”

## 17. When should you build a source generator?

- **Signal:** compile-time tooling economics.
- **Short answer:** when deterministic compile-time generation removes substantial
  repeated work or enables metadata/AOT guarantees and the diagnostic/testing
  burden is lower than explicit code.
- **Deep answer:** incremental generators need stable inputs, deterministic outputs,
  actionable diagnostics, compiler compatibility, and no hidden I/O/state.
- **Example:** generate consistent adapters for dozens of value types, not two wrappers.
- **Trade-off/follow-up:** build/IDE complexity versus consistency and startup.
  Ask how generated output and consuming compilation are tested.
- **Weak signal:** using generation to avoid a small amount of readable boilerplate.

## 18. How do you evaluate a new C# 14 feature for organization-wide adoption?

- **Signal:** governance beyond syntax enthusiasm.
- **Short answer:** identify a problem it solves, confirm SDK/IDE/analyzer/generator
  support, test readability and compatibility, pilot narrowly, and document when
  the feature improves or harms the codebase.
- **Deep answer:** language version, target framework, build agents, onboarding,
  code review, debugging, and public API compatibility all matter.
- **Example:** use `field` for local validated properties after toolchain alignment;
  avoid extension members that hide domain ownership.
- **Trade-off/follow-up:** concision versus novelty and ecosystem readiness. Ask
  how adoption can be reversed.
- **Weak signal:** enabling every feature because the compiler supports it.

## 19. How would you upgrade a large estate from .NET 8 to .NET 10?

- **Signal:** modernization sequencing and risk control.
- **Short answer:** inventory workloads/dependencies, prioritize by support and
  risk, pin the new SDK in a branch, update packages/analyzers, read breaking
  changes, run characterization and non-functional tests, canary, and retain rollback.
- **Deep answer:** separate runtime/framework upgrade from refactoring and C# 14
  adoption. Validate base images, deployment, serialization, globalization,
  performance, security, and operations.
- **Example:** migrate the invoice API unchanged first, then adopt language features
  in later focused reviews.
- **Trade-off/follow-up:** big-bang consistency versus incremental dual support.
  Ask about unsupported dependencies and success metrics.
- **Weak signal:** changing target framework and considering the migration complete.

## 20. How do you prevent performance expertise from becoming premature optimization culture?

- **Signal:** technical leadership and economics.
- **Short answer:** require a user/resource symptom, representative baseline,
  profile, correctness tests, measured improvement, operational validation, and a
  complexity budget before accepting optimization.
- **Deep answer:** teach runtime mechanics while rewarding deletion of unjustified
  optimizations. Maintain clear baselines and distinguish microbenchmark from system evidence.
- **Example:** keep string parsing when SQL latency dominates; optimize only after
  import profiling shows parsing materially affects cost or SLOs.
- **Trade-off/follow-up:** experimentation speed versus maintainability. Ask how
  experts share findings and when optimized code is removed.
- **Weak signal:** either “never optimize early” as dogma or optimization without a business outcome.
