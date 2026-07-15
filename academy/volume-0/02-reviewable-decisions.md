# Chapter 2: Make Architecture Decisions Reviewable

## Why this matters

Architecture is the set of consequential decisions that shape change, risk, and
cost. A diagram without context and trade-offs cannot explain why today's design
is reasonable or when it should evolve.

## Learning outcomes

You will be able to identify decision significance, compare viable alternatives,
write a concise ADR, expose consequences, and define a trigger for revisiting a
decision.

## Decision method

1. State the decision and its deadline.
2. Describe the forces: domain, scale, security, operations, team, cost, and time.
3. Identify at least three viable alternatives, including “defer the decision.”
4. Define decision criteria before scoring options.
5. Record the choice, rejected alternatives, positive and negative consequences,
   and evidence gaps.
6. Define signals that would justify reassessment.

An ADR is not a victory note. It preserves the context that made a decision
reasonable. Future engineers should be able to disagree intelligently when the
context changes.

## Failure modes

- Naming a preferred pattern before defining the problem.
- Comparing a credible favorite with deliberately weak alternatives.
- Recording benefits but omitting costs and irreversible consequences.
- Treating “accepted” as permanent truth.
- Using AI-generated rationale without validating assumptions.

## Assignment

Write an ADR comparing a modular monolith, traditional layered monolith, and
microservices for the first invoice-platform release. Include organizational and
operational forces, not only code structure.

## Validation

A reviewer can trace every criterion to a known requirement or explicit
assumption, identify the main downside of the chosen option, and name the evidence
that would trigger reassessment.
