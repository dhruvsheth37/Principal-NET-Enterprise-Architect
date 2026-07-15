# Module 01 Assessment

## Evidence portfolio

Submit one repository or review package containing:

1. trusted invoice-import value types and boundary tests;
2. a bounded async pipeline with cancellation and injected failure tests;
3. one allocation or startup measurement with a clear baseline;
4. a runtime-upgrade ADR with rollback;
5. a code review identifying at least five failure mechanisms;
6. a scored architect mock interview.

## Outcome mapping

| Outcome | Assessment evidence |
| --- | --- |
| Model optionality, identity, equality, and ownership | Value-type implementation and boundary tests |
| Select class/record/struct responsibly | Decision record and counterexample |
| Explain GC, JIT, and AOT | Diagnostic case and deployment decision |
| Implement cancellable bounded work | Pipeline, failure injection, and telemetry plan |
| Use performance APIs conditionally | Measurement report retaining a correctness baseline |
| Evaluate C# 14 adoption | Compatibility review and one justified feature use |
| Modernize from .NET 8 | Upgrade plan, canary, and rollback evidence |
| Defend architecture decisions | System-design response and mock-interview rubric |

## Knowledge and reasoning questions

1. Why does `string` versus `string?` not provide runtime validation?
2. Give one case where a record is semantically wrong despite convenient equality.
3. Explain why a small struct can still be allocated on the heap.
4. What root path would make a completed request remain reachable?
5. Why can a high allocation rate be healthy while a low rate still leaks memory?
6. Contrast caller cancellation, timeout, dependency failure, and business rejection.
7. When is `ValueTask` worth its consumption constraints?
8. Why can `Task.WhenAll` be safe for one collection and dangerous for another?
9. What does channel capacity protect, and what does worker count protect?
10. What must be tested before a span references a pooled buffer?
11. Why might Native AOT improve startup but not steady-state throughput?
12. Which evidence would justify a source generator over explicit code?

## Architecture defense

Design invoice ingestion for files containing between 10 and 5,000,000 rows.
Address representation, validation, tenant authorization, streaming, concurrency,
backpressure, failure, partial completion, durability, observability, shutdown,
security, performance validation, and evolution. State which responsibilities
belong to later modules rather than pretending C# alone solves them.

## Scoring

- **0 — Unsupported:** terminology or implementation is materially incorrect.
- **1 — Local:** solution works for the happy path but ignores boundaries and failure.
- **2 — Senior:** correct implementation with tests and stated trade-offs.
- **3 — Architect:** connects business constraints, runtime mechanics, security,
  operations, evidence, and revisit triggers.
- **4 — Principal:** adds migration sequencing, organizational consequences,
  economics, governance, and teaches the decision clearly.

A passing portfolio has no score below 2 and averages at least 3 across the eight outcomes.
