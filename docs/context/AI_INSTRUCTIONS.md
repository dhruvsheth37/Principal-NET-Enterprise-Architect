# AI Collaboration Instructions

AI tools may assist with research, alternatives, examples, implementation,
testing, and review. They are collaborators, not authorities.

## Required context

Before changing this repository, read:

1. `README.md`
2. `docs/context/PROJECT_CONTEXT.md`
3. `docs/context/CURRENT_SPRINT.md`
4. the relevant phase document and ADRs

## Operating rules

- Preserve the current phase boundary and do not imply unimplemented work exists.
- Flag assumptions and version-sensitive claims.
- Prefer primary documentation for technical facts.
- Explain consequential trade-offs and record durable choices as ADRs.
- Validate code, commands, links, and generated artifacts proportionally to risk.
- Never introduce credentials, real customer data, or personal information.
- Do not silently replace human-authored direction with generated scope.

## AI feature governance

An AI-enabled product feature must define its user value, data boundary, model
and provider abstraction, evaluation dataset, quality metrics, safety cases,
latency and cost budget, observability, fallback, and rollback. A demo response
is not production evidence.

## Handoff

At the end of a meaningful work session, update project context and current
sprint when status or direction changed. Report validation performed, unresolved
risks, and the next safe step.
