# Academy Charter

## Purpose

The Principal .NET Enterprise Architect academy helps experienced engineers grow
from competent implementation to organization-level technical leadership. It
connects architecture theory to a production-minded reference platform and makes
engineering judgment observable through decisions, code, tests, operations, and
retrospectives.

## Audience

The primary audience is senior .NET engineers, staff and principal engineers,
solution and enterprise architects, engineering managers, and heads of
engineering. Learners should already understand programming fundamentals; the
academy develops breadth, depth, and decision quality rather than teaching syntax
in isolation.

## Graduate capabilities

A graduate can:

- translate ambiguous business needs into testable requirements and constraints;
- design secure, observable, evolvable enterprise systems;
- evaluate architectural alternatives and communicate trade-offs;
- guide implementation without losing domain integrity;
- build quality into delivery through automated evidence;
- lead reviews, incident learning, modernization, and technical strategy;
- apply AI responsibly with human ownership and measurable controls.

## Learning principles

1. **Context before pattern.** A pattern without forces and trade-offs is trivia.
2. **Evidence before confidence.** Tests, benchmarks, telemetry, and operational
   outcomes validate design claims.
3. **Progressive realism.** The reference platform grows only when the curriculum
   establishes the reason and prerequisites.
4. **Production is a lifecycle.** Delivery, security, support, cost, and change
   are part of design.
5. **Teach the negative space.** Every module explains when not to use the idea.
6. **AI remains accountable.** Humans verify output, protect data, and own every
   decision.

## Reference platform

The academy's primary case study is a multi-tenant Invoice Management Platform.
It begins as a modular monolith and evolves through database design, APIs,
testing, delivery, Azure operations, distributed-system boundaries, analytics,
and AI-enabled workflows. The curriculum may introduce additional platforms only
when they demonstrate concerns that the invoice domain cannot teach honestly.

## Content quality bar

Every module contains explicit outcomes, a practical example, trade-offs, a
failure-mode discussion, an assignment, and acceptance criteria. Primary sources
are preferred for version-sensitive claims. Examples target the versions declared
in the project context.

Every technology chapter includes an evolution matrix covering legacy context,
the current academy standard, future scenarios, migration triggers, compatibility
risks, and rollback considerations. Future direction is evaluated rather than
presented as guaranteed product behavior.

Every module follows the [Academy Module Standard](curriculum/MODULE_STANDARD.md),
including contextual best practices, worked anti-patterns, progressive examples,
purposeful diagrams, labs, validation evidence, and architect-level interview
preparation. Page count is capacity guidance rather than evidence of learning.

## Governance

- The roadmap defines sequence; phase documents define exit gates.
- ADRs record material, durable decisions and their consequences.
- `docs/context/PROJECT_CONTEXT.md` is the canonical cross-session handoff.
- Changes to scope, technology baselines, or architecture require an ADR and a
  project-context update.
- Completed content may be revised when evidence, platform versions, or learner
  feedback invalidates its assumptions.

## Non-goals

The academy does not optimize for the largest possible topic list, endorse tools
without context, present generated text as validated expertise, or promise that
one architecture fits every organization.
