# Module 01 Labs

The labs move from mechanics to architecture judgment. Do not read a solution
before recording your own assumptions and evidence.

## Lab 1: Model trusted invoice-import values

### Task

Extend the improved example with `CustomerId` and a money value. Define equality,
default-value behavior, parsing, normalization, and external representation.

### Constraints

- Ordinary invalid input must not use exceptions for control flow.
- A valid identifier cannot contain the empty GUID after parsing.
- Amount and currency remain one semantic value.
- The wire representation stays backward-compatible.
- Database and tenant-authorization responsibilities must be stated separately.

### Acceptance evidence

- Unit tests cover valid, missing, boundary-length, default, equality, and
  serialization-adapter cases.
- A short decision record explains class versus record struct and result versus exception.
- `dotnet test` passes with warnings treated as errors.

## Lab 2: Repair an asynchronous import

### Task

Start from `UnboundedInvoiceImporter`. Add an artificial dependency that permits
only four concurrent calls and fails one selected invoice. Implement the smallest
correction that bounds work, propagates cancellation, and observes the root failure.

### Failure injection

Run 1,000 rows with a slow handler. Capture maximum in-flight work, completion
count, failure, and cancellation behavior before and after the change.

### Acceptance evidence

- Maximum in-flight work never exceeds the configured limit.
- No task failure is unobserved.
- Cancellation interrupts a producer waiting for capacity.
- The learner explains why the solution is not durable across process failure.

## Lab 3: Allocation investigation

### Task

Implement invoice-number parsing in two correct forms: a clear string-based
baseline and a span-based variant. Use representative short, long, valid, and
invalid values.

### Method

Record SDK/runtime, OS, architecture, inputs, warm-up policy, operations per
iteration, allocated bytes, and timing distribution. Use BenchmarkDotNet or an
equivalent reviewed harness; do not use one `Stopwatch` measurement as evidence.

### Acceptance evidence

- Both variants pass the same property and boundary tests.
- Results identify whether parsing is material in an end-to-end import profile.
- The recommendation may be to keep the baseline.
- The report states where results do not generalize.

## Lab 4: Diagnose retention

### Scenario

Memory grows slowly after each import. Gen 0 collections are frequent but healthy;
generation 2 heap size continues to rise. A static event aggregator retains batch
progress subscribers after requests complete.

### Task

Describe the investigation, expected root path, correction, regression test, and
production telemetry. Explain why calling `GC.Collect()` does not fix ownership.

### Acceptance evidence

- The diagnosis distinguishes allocation rate from retained reachability.
- Subscription lifetime has an explicit owner and cleanup path.
- A test proves subscribers become collectible or are removed deterministically.

## Lab 5: .NET 8 to .NET 10 modernization decision

### Scenario

A .NET 8 invoice service has 40 packages, one incremental generator, reflection-
based serialization, Linux containers, and a strict 15-minute rollback target.

### Task

Produce an upgrade plan covering inventory, support horizon, SDK pin, package and
analyzer compatibility, breaking changes, characterization tests, performance,
container base images, security review, canary, rollback, and team communication.

### Acceptance evidence

- The plan separates framework upgrade from C# 14 feature adoption.
- Preview features are excluded from the production critical path.
- Go/no-go signals and rollback ownership are measurable.
- The learner identifies unknowns instead of inventing certainty.

## Lab 6: Native AOT decision spike

### Task

Evaluate Native AOT for a command-line invoice verifier and for the main web API.
Run analyzers and publish the CLI for the actual host RID. For the API, inventory
dynamic dependencies before attempting conversion.

### Acceptance evidence

- Startup, artifact size, memory, build time, and diagnostic behavior are compared.
- Trimming/AOT warnings are resolved or explicitly block adoption.
- Each workload receives an independent decision.
- A JIT rollback artifact and trigger are documented.

## Validation commands

From the repository root:

```bash
dotnet format InvoiceManagement.sln --verify-no-changes
dotnet build InvoiceManagement.sln --configuration Release
dotnet test InvoiceManagement.sln --configuration Release --no-build
```
