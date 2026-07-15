# Academy Module Standard

This document is the acceptance contract for every technology and architecture
module in the academy. It prevents breadth, page count, or generated prose from
being mistaken for learning quality. A module is complete only when its claims,
examples, diagrams, exercises, and interview guidance satisfy the validation
gates below.

## Required module shape

```text
academy/modules/<number>-<topic>/
  README.md
  01-fundamentals.md
  02-internals.md
  03-architecture-and-decisions.md
  04-best-practices.md
  05-anti-patterns.md
  06-security-performance-operations.md
  examples/
    anti-pattern/
    improved/
    production-reference/
  labs/
  diagrams/
  interview-preparation/
    questions.md
    scenarios.md
    system-design.md
    code-review.md
    mock-interview.md
    scoring-rubric.md
  assessment.md
  references.md
```

Small modules may combine adjacent chapters, but they may not omit a required
learning concern. Code shared with the Invoice Management Platform remains under
`src` and `tests`; a module links to it rather than copying production examples.

## Opening contract

Every module starts with:

- the business and engineering problem;
- intended audience and prerequisites;
- measurable learning outcomes;
- scope, non-goals, and terminology;
- a version contract;
- the reference-platform capability that the module develops;
- completion evidence expected from the learner.

Outcomes use observable verbs such as design, implement, diagnose, compare,
measure, defend, and revise. “Understand” by itself is not measurable.

## Version contract

Version-sensitive modules record four separate facts:

| Field | Meaning |
| --- | --- |
| Latest stable | Latest generally available version verified from a primary source |
| Academy implementation baseline | Version used by executable repository examples |
| Compatibility floor | Oldest version intentionally supported or compared |
| Preview or future direction | Non-production material that is explicitly labelled |

The module records the verification date and primary-source links. “Latest” is
never used as a floating dependency version. SDKs, packages, container images,
GitHub Actions, and infrastructure providers are pinned for reproducibility and
reviewed through an explicit upgrade process.

When the latest stable product cannot be the implementation baseline, the module
must state the constraint, feature gap, migration trigger, and validation needed
to adopt it. This allows the academy to teach current capabilities without
silently breaking the reference platform.

## Depth model

Each major concept is taught through six lenses:

1. **Purpose:** the problem and forces that make the concept relevant.
2. **Mechanics:** how the runtime, framework, protocol, or platform behaves.
3. **Decision:** when to use it, when not to use it, and viable alternatives.
4. **Evidence:** tests, query plans, benchmarks, telemetry, threat analysis, or
   operational results that can validate the decision.
5. **Failure:** misuse, boundary conditions, and recovery behavior.
6. **Evolution:** legacy context, current standard, migration path, and future
   direction.

Content that only describes an API surface is incomplete.

## Best-practice and anti-pattern contract

Practices are conditional recommendations, not universal laws. Every practice
states its context, benefit, cost, limits, and counterexample. Every anti-pattern
uses this sequence:

```text
Context -> tempting implementation -> hidden force -> observable failure
-> smallest responsible correction -> production hardening -> trade-offs
```

Each module contains at least three fully worked anti-pattern examples connected
to its topic. Examples show behavior through executable tests, measurements, or
review evidence wherever practical. Labels such as “bad” and “clean” without an
explained failure mechanism do not meet the standard.

Common architecture concerns include inappropriate coupling, accidental shared
state, boundary leakage, unsafe retries, missing idempotency, unbounded work,
tenant-data exposure, weak consistency assumptions, premature distribution,
unmeasured caching, and abstraction without a demonstrated force.

## Example progression

Examples progress through three states:

1. `anti-pattern` is a realistic implementation that exposes a teachable risk.
2. `improved` applies the smallest correction and proves the changed behavior.
3. `production-reference` adds the security, operability, compatibility, and
   failure handling justified by the scenario.

Each state includes a README explaining what changed and why. Production code
must compile with warnings treated as errors, propagate cancellation for I/O,
avoid credentials and personal data, and use deterministic test data.

## Diagram standard

A diagram is included only when it communicates relationships, boundaries, or
behavior more clearly than prose. Appropriate types include:

- context, container, component, and deployment views;
- sequence diagrams for temporal interaction and failure paths;
- state diagrams for lifecycle invariants;
- data models for ownership, cardinality, and constraints;
- flowcharts and decision trees for choices;
- observability, trust-boundary, and threat-flow views.

Every diagram has a purpose, legend where needed, accessible textual explanation,
source that can be reviewed in version control, and a statement of what it
intentionally omits. Diagrams must agree with code and current architecture.
Decorative diagrams and screenshots of editable source are not accepted.

## Labs and assessment

Every module contains at least:

- one guided lab that establishes the mechanics;
- one independent implementation or architecture assignment;
- one failure-injection or troubleshooting exercise;
- one migration or modernization decision exercise;
- acceptance criteria and a reproducible validation command;
- a self-assessment that tests reasoning, not definition recall.

Solutions explain alternatives and evidence. They do not only reveal completed
code.

## Architect interview preparation

Every module concludes with an architect-level interview pack containing:

- 20 to 30 questions spanning fundamentals, internals, application, security,
  performance, operations, modernization, and leadership;
- five scenario questions;
- two system-design exercises;
- two code-review exercises with intentional defects;
- one troubleshooting case study;
- one modernization case study;
- one mock interview and scoring rubric.

Every question includes the seniority signal, interviewer intent, concise answer,
detailed answer, concrete example, trade-offs, anti-patterns, likely follow-ups,
weak-answer warning signs, and a strong-answer checklist. Answers use the
decision frame `context -> constraints -> options -> decision -> consequences
-> evidence -> revisit trigger`.

## Size guidance

Page count is a capacity estimate, not an acceptance criterion. A substantial
module will often render to 140–180 PDF-equivalent pages, including code and
interview preparation, and contain roughly 10–20 purposeful diagrams. A module
may be shorter when it meets its outcomes without repetition. It may exceed the
range only when added material is independently useful and validated.

## Validation gates

### Sources and claims

- Version-sensitive facts cite primary specifications, vendor documentation, or
  original research and include a verification date.
- Recommendations are distinguished from facts and assumptions.
- Links resolve, quotations are minimal, and third-party material is paraphrased.
- Preview features and provider-specific behavior are labelled.

### Executable examples

- Restore, formatting verification, Release build, and relevant tests pass.
- Database behavior is tested against SQL Server rather than an in-memory substitute.
- Benchmarks include environment details and do not overclaim generality.
- Security-sensitive examples include failure and abuse cases.

### Architecture and operations

- Decisions identify alternatives, consequences, and revisit triggers.
- Trust boundaries, tenant boundaries, data classification, failure behavior,
  telemetry, rollout, and rollback are addressed where relevant.
- Code, diagrams, ADRs, and prose describe the same system state.

### Learning and interview quality

- Outcomes map to examples, labs, assessments, and interview questions.
- Model answers explain judgment and trade-offs rather than reward memorization.
- Exercises include acceptance criteria and evidence a reviewer can inspect.
- Repetition and unsupported “best practice” claims are removed.

## Publication workflow

Modules are published one at a time:

```text
scope -> primary-source research -> outline review -> concepts and decisions
-> examples and tests -> diagrams -> labs -> interview pack -> validation
-> focused commit -> review -> merge
```

Validation results, known limitations, and the next safe step are recorded in
the contribution and canonical project context before publication.
