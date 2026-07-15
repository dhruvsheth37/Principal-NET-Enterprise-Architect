# Architecture Scenarios

## Scenario 1: Import latency collapses after a customer grows

The same code handled 5,000-row files but now receives 2,000,000 rows. Memory
reaches the container limit, SQL timeouts rise, and p99 latency becomes hours.

- **Evaluation:** ability to separate representation, queueing, dependency
  saturation, and durability rather than propose one language trick.
- **Strong direction:** establish workload and SLOs; profile allocation/retention;
  stream input; validate early; use bounded workers tied to SQL capacity; measure
  queue time; define partial failure, replay, idempotency, and process-failure behavior.
- **Example:** replace materialization plus unbounded `WhenAll` with a bounded
  channel only if process-local replay is acceptable; otherwise design durable handoff.
- **Trade-offs:** throughput versus database protection, batch size versus recovery,
  memory versus repeated reads, in-process simplicity versus durability.
- **Follow-ups:** tenant fairness, cancellation after partial commit, poison rows,
  metrics, and why span parsing may not address the dominant cost.
- **Weak signals:** increase memory, add `Task.Run`, or use parallelism without bounds.

## Scenario 2: A nullable migration produces 8,000 warnings

Management wants all warnings removed in one sprint. Teams propose project-wide
`#nullable disable` or automated `!` insertion.

- **Evaluation:** risk-based modernization and leadership.
- **Strong direction:** inventory boundaries, enable warnings incrementally,
  characterize high-risk flows, annotate public contracts, validate external data,
  forbid unexplained new suppressions, and publish progress/risk metrics.
- **Example:** migrate invoice creation end to end before reporting/dashboard code.
- **Trade-offs:** uniformity versus change risk; temporary suppressions versus
  blocked delivery. Suppress only with a runtime fact and removal trigger.
- **Follow-ups:** generated code, EF interpretation, public libraries, CI policy,
  and how to communicate incomplete migration honestly.
- **Weak signals:** equating a warning-free compile with runtime null safety.

## Scenario 3: Platform team mandates Native AOT

The API uses reflection-based plugins and a serialization library that produces
trim warnings. The stated reason is “cloud cost reduction,” but no baseline exists.

- **Evaluation:** evidence, influence, and proportional architecture.
- **Strong direction:** convert the mandate into startup, density, memory, and
  cost targets; inventory compatibility; spike one representative workload;
  compare JIT and AOT artifacts; test diagnostics and rollback; decide per workload.
- **Example:** adopt AOT for an invoice validation CLI while keeping the plugin API JIT.
- **Trade-offs:** standardization versus workload fit, build complexity versus
  cold start, dynamic extensibility versus trimming.
- **Follow-ups:** RID matrix, symbols/dumps, source-generated serialization, and
  how to challenge a mandate without blocking useful experimentation.
- **Weak signals:** unconditional rejection or unconditional adoption.

## Scenario 4: Sensitive data appears across pooled-buffer consumers

Rarely, one tenant's invoice fragment appears in another tenant's failed-row
diagnostic. The parser rents buffers and enqueues `ReadOnlyMemory<byte>` views.

- **Evaluation:** ownership, concurrency, and incident response.
- **Strong direction:** stop/contain the feature, treat as a security incident,
  trace buffer ownership, reproduce delayed consumption, ensure consumers finish
  before return, clear sensitive regions, and add cross-tenant tests and safe telemetry.
- **Example:** transfer an owned memory lease or copy the required slice before enqueueing.
- **Trade-offs:** copy cost versus isolation assurance; pooling may be removed if
  evidence does not justify its risk.
- **Follow-ups:** dump/log handling, affected-data assessment, pool clearing limits,
  and proving no use-after-return.
- **Weak signals:** clearing only on rent or assuming `ReadOnlyMemory` means immutable ownership.

## Scenario 5: Analyzer upgrades break every build

After a servicing update, a Roslyn analyzer throws `MissingMethodException`.
Production code compiles, but the organization treats all warnings as errors.

- **Evaluation:** toolchain governance and truthful quality controls.
- **Strong direction:** reproduce with the pinned SDK, identify compiler/analyzer
  compatibility, keep the failure visible, test an aligned version matrix, and
  restore the gate quickly through a reviewed pin or narrow temporary suppression.
- **Example:** the academy's current local SDK/analyzer warning becomes an explicit
  upgrade item rather than a hidden “successful” build.
- **Trade-offs:** delivery continuity versus loss of analyzer coverage. Time-box
  exceptions and retain other validation gates.
- **Follow-ups:** generated code, IDE parity, dependency provenance, rollback, and
  who owns developer-platform servicing.
- **Weak signals:** disabling all analyzers indefinitely or ignoring tool exceptions.
