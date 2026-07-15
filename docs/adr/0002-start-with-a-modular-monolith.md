# ADR 0002: Start with a Modular Monolith

- Date: 2026-07-15
- Status: Accepted

## Context

The academy must teach strong boundaries and evolution without imposing the
operational cost of distributed services before scale, ownership, and deployment
requirements justify them.

## Decision

Start the Invoice Management Platform as one deployable modular monolith,
organized by business modules and vertical slices. Keep domain behavior
framework-independent and make module boundaries testable.

## Alternatives

- Traditional horizontal layers: familiar but encourage cross-feature coupling.
- Microservices from the start: offer deployment autonomy but add premature
  network, data consistency, testing, security, and operational complexity.

## Consequences

The platform remains simple to run while teaching meaningful boundaries. Modules
may be extracted later when measurable forces justify the cost. CQRS readiness
does not require separate stores or a mediator abstraction by default.
