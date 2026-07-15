# Chapter 3: Build a Durable Engineering Context

## Why this matters

Chat histories, individual memory, and undocumented meetings are fragile. Durable
engineering systems make current intent, decisions, state, and next work available
to people and tools without requiring the original participants.

## Learning outcomes

You will be able to distinguish canonical context from historical discussion,
structure a repository handoff, prevent planning documents from drifting, and
use AI without making a model's hidden context part of the architecture.

## Context layers

- **Charter:** enduring purpose, audience, principles, and governance.
- **Roadmap:** ordered outcomes and phase gates.
- **ADRs:** historical decisions and consequences.
- **Architecture and standards:** current technical baseline.
- **Current sprint and backlog:** active and candidate work.
- **Project context:** concise cross-session handoff linking the sources above.

The project context is an index and current-state summary, not a duplicate of the
entire repository. Duplication creates contradictions.

## Session handoff

A useful handoff states the objective, completed work, validation, decisions,
changed assumptions, risks, unresolved questions, and next safe step. It links to
canonical files and never relies on “remember our previous conversation.”

## AI collaboration

Provide AI tools the smallest necessary verified context. Treat outputs as
proposals. Check technical facts, commands, security, licensing, and alignment
with recorded decisions. Update canonical files only when the project itself
changed—not merely because a conversation was long.

## Assignment

Create a handoff for Phase 1 discovery that a new engineer could execute. Remove
all references to private conversation state, distinguish facts from assumptions,
and link each decision to its ADR.

## Validation

Ask another person or a fresh tool session to identify the current phase,
technology baseline, architecture direction, known risks, and next task using
only the repository. Any contradiction or required oral explanation is a defect.
