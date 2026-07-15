# Security, Performance, and Operations

## Language choices participate in security

Memory safety removes classes of native-memory defects but does not protect
authorization, tenant boundaries, injection, denial of service, secrets, or
unsafe deserialization. Modern C# helps express contracts; secure behavior still
depends on boundary validation, least privilege, data handling, and operations.

## Boundary validation and tenant context

Treat deserialized objects, command-line arguments, files, environment variables,
and database content as untrusted representations. Validate size before expensive
parsing, reject malformed encodings deliberately, cap collection counts, and
normalize only under an explicit domain rule.

Never accept tenant authority merely from an invoice payload. Resolve tenant and
user authorization from authenticated execution context, compare it to resource
ownership, and carry an immutable tenant value explicitly. Mutable static or
`AsyncLocal` state can leak context when used without a carefully bounded scope;
explicit parameters and scoped services are easier to audit.

## Denial-of-service through resource shape

Correct code can still be vulnerable when work is unbounded:

- huge input allocates arrays, strings, or object graphs;
- nested or adversarial data consumes parser CPU or stack;
- regexes or algorithms exhibit pathological complexity;
- unlimited tasks saturate threads, connections, and dependencies;
- unlimited channels and caches convert load into memory retention;
- expensive exception creation amplifies invalid-input traffic.

Set limits at the earliest trustworthy boundary and make rejection observable.
Limits need business rationale and compatibility policy; hidden arbitrary caps
become production surprises.

## Sensitive data in memory and pools

Managed strings are immutable and may remain reachable longer than intended.
Avoid creating secret strings unnecessarily, but do not claim that a managed
application can guarantee immediate erasure in every runtime copy. Prefer managed
identity and secret references so fewer secrets enter the process.

Pooled buffers may contain data from previous renters. Clear sensitive logical
regions before return when policy requires it, understanding that clearing has a
cost and copies may exist elsewhere. Never log raw invoice payloads, tokens,
connection strings, or pooled buffer contents.

## Serialization and reflection

Use explicit, bounded contracts. Avoid unrestricted polymorphic deserialization
from untrusted input. Source-generated serializers can improve trim safety and
make metadata explicit, but generated code does not validate domain semantics or
authorization.

Reflection and plugin loading expand the code-execution and compatibility surface.
Restrict assembly sources, validate signatures and versions where appropriate,
and consider process isolation for untrusted extensions. Native AOT's restrictions
may reduce dynamic surface but are not a security boundary by themselves.

## Performance budgets

Define performance from user and resource outcomes:

- accepted throughput at a stated workload;
- p50, p95, and p99 latency including queue time;
- startup/readiness time where deployments scale frequently;
- allocation rate, working set, GC pause/CPU, and container limit;
- thread-pool queue and active worker behavior;
- dependency concurrency, errors, and rate-limit responses;
- cost per useful transaction.

A microbenchmark result without a budget or system context is not an architecture
decision.

## Diagnostic workflow

1. Confirm the user-visible symptom and time window.
2. Check saturation signals: CPU, memory, GC, thread pool, connections, queue depth.
3. Correlate traces and dependency latency.
4. Capture a representative profile or dump with approved data handling.
5. Reproduce safely and establish a baseline.
6. Change the dominant force, validate correctness, and compare distributions.
7. Deploy gradually and watch both improvement and secondary regressions.

Avoid starting with a favored optimization such as spans, pooling, caching, or
Native AOT. Tools follow evidence.

## Runtime counters and traces

Useful .NET signals include allocation rate, heap size, generation collection
counts, time in GC, exception rate, thread-pool queue length, thread count, monitor
lock contention, and CPU. Interpret them together: a high allocation rate may be
healthy when objects die cheaply, while a modest rate with long-lived retention
may exhaust memory.

Profiles and dumps can contain sensitive business data. Production capture needs
authorization, secure storage, limited retention, access auditing, and deletion.

## Operational control of concurrency

Concurrency and queue capacity should be configuration with safe ranges, validated
at startup, observable at runtime, and changeable through a controlled rollout.
Increasing workers can reduce queue time while overwhelming the database; reducing
workers can protect a dependency while violating latency objectives.

Use overload behavior that matches the business contract:

- backpressure when callers can wait;
- reject with a retryable response when capacity is exhausted;
- shed optional work before required work;
- never silently drop accounting obligations;
- move durable work to persistent infrastructure.

## Shutdown and deployment

A service should stop accepting new work, signal producers, complete queues,
await a bounded drain period, cancel remaining operations, and expose whether
shutdown lost work. Long or ignored cancellation delays deployments and autoscaling.

Native AOT and single-file deployment change artifact and diagnostic behavior;
test startup probes, configuration, signal handling, dumps/symbols, and rollback
in the actual target environment.

## Compatibility and rollout

For SDK/runtime upgrades:

1. read support and breaking-change documentation;
2. inventory packages, analyzers, generators, workloads, and publish profiles;
3. update the SDK pin in a branch;
4. restore from trusted sources and review dependency changes;
5. run formatting, analyzers, Release build, unit/integration/architecture tests;
6. publish each deployment model, including AOT/trimming where used;
7. compare performance and contract behavior;
8. canary with runtime and business telemetry;
9. preserve the previous artifact and rollback procedure.

The local analyzer exception discovered while validating this repository is an
example of why compiler, SDK, analyzer, and generator upgrades move together.

## Operational acceptance checklist

- Input and concurrency limits are explicit and tested.
- Cancellation, timeouts, retries, and shutdown have distinct semantics.
- Background work has an owner and durability statement.
- Buffers and disposable resources have one clear owner.
- Tenant context cannot leak through mutable shared state.
- Diagnostics are useful without exposing sensitive payloads.
- Performance claims name workload, environment, and uncertainty.
- Deployment artifacts and rollback are tested for the selected runtime model.

Continue with the [executable examples](examples/README.md).
