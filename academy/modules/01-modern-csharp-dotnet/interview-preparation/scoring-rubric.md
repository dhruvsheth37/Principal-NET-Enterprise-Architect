# Architect Interview Scoring Rubric

Score each dimension from 0 to 4 using observable evidence.

| Dimension | 0 | 1 | 2 | 3 | 4 |
| --- | --- | --- | --- | --- | --- |
| C# type semantics | Materially incorrect | Feature labels only | Correct local choices | Connects equality, ownership, boundaries | Guides migration and organization standards |
| Runtime mechanics | Incorrect folklore | Names GC/JIT/async | Explains mechanisms | Connects mechanisms to diagnostics | Builds evidence strategy across workloads |
| Concurrency/failure | Loses work/failures | Happy path only | Bounded and cancellable | Defines overload, shutdown, telemetry | Connects process-local and durable guarantees |
| Security/tenancy | Omits boundaries | Generic security statements | Validates and authorizes | Threat/data/diagnostic handling | Governance and incident implications |
| Performance | Unsupported claims | Microbenchmark fixation | Representative baseline | Profiles, budgets, distributions | Economics, capacity, and deletion of complexity |
| Architecture decisions | Pattern prescription | One option | Alternatives/trade-offs | Evidence and revisit trigger | Portfolio and organizational consequences |
| Modernization | Target-framework edit only | Package checklist | Tested staged upgrade | Canary, rollback, support risk | Estate governance and executive communication |
| Communication | Incoherent | Long unsupported answer | Clear technical answer | Layered, context-first explanation | Teaches, adapts, and exposes uncertainty |

## Interpretation

- **0–11:** not ready for a senior system ownership role.
- **12–19:** senior implementation capability with architecture-development needs.
- **20–25:** solution/application architect readiness.
- **26–29:** strong architect with cross-team decision capability.
- **30–32:** principal-level technical and organizational judgment.

No candidate passes an architect bar with a zero in security/tenancy,
concurrency/failure, or architecture decisions regardless of total score.

## Strong-answer checklist

- Establishes context and asks material clarifying questions.
- Names constraints and at least one credible alternative.
- Explains failure, cancellation, overload, and recovery.
- Connects type/runtime choices to security and operations.
- Distinguishes process-local mechanics from durable guarantees.
- Proposes representative evidence and safe rollout.
- States uncertainty and a revisit trigger.
- Communicates a concise recommendation before deep detail.

## Weak-answer warning signs

- universal “always/never” rules without a counterexample;
- confusing compiler annotations with runtime enforcement;
- claiming async creates threads or structs never allocate;
- adding concurrency without a protected resource or limit;
- treating Native AOT, spans, pooling, or generators as status symbols;
- ignoring tenant boundaries and sensitive diagnostic data;
- using a microbenchmark as proof of end-to-end capacity;
- upgrading everything at once without rollback;
- refusing to revise a design after constraints change.
