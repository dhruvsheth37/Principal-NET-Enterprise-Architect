# Phase 0: Knowledge Foundation

## Objective

Create a trustworthy operating system for the academy before producing a large
volume of technical content or application code. Phase 0 makes purpose, scope,
sequence, decisions, standards, and current state explicit.

## Scope

Phase 0 delivers:

- a coherent repository entry point and academy charter;
- a canonical context and planning system under `docs/context`;
- a versioned technology and architecture baseline;
- contribution and AI-use standards;
- an ADR mechanism and initial foundation decisions;
- Volume 0, which teaches learners and contributors how to reason and work in
  the academy;
- validation of internal documentation links and repository hygiene.

Phase 0 intentionally does **not** create the .NET solution, SQL schema, Azure
resources, or production CI/CD. Those artifacts belong to later phases after
their requirements and learning outcomes have been established.

## Learning outcomes

After Phase 0, a learner or contributor can:

1. explain the academy's mission and learning model;
2. navigate from the roadmap to a phase, volume, chapter, assignment, and
   reference-platform outcome;
3. distinguish a decision, assumption, requirement, standard, and backlog item;
4. use ADRs to make consequential choices reviewable;
5. continue work across sessions using the canonical project context;
6. apply the academy's responsible-AI and evidence standards.

## Deliverables

| Deliverable | Source of truth |
| --- | --- |
| Repository entry point | `README.md` |
| Mission and governance | `docs/ACADEMY_CHARTER.md` |
| Canonical handoff | `docs/context/PROJECT_CONTEXT.md` |
| Phase sequence | `docs/context/ROADMAP.md` |
| Architecture baseline | `docs/context/ARCHITECTURE.md` and ADRs |
| Engineering standards | `docs/context/STANDARDS.md` |
| Active work | `docs/context/CURRENT_SPRINT.md` and `BACKLOG.md` |
| Foundation learning content | `academy/volume-0` |
| Contribution workflow | `CONTRIBUTING.md` |

## Acceptance criteria

- A new contributor can identify the current phase and next task in under five
  minutes.
- Technology references consistently use .NET 10, C# 14, and SQL Server 2022.
- Every material baseline choice is represented in an ADR.
- All local Markdown links resolve.
- Context documents agree on status, scope, architecture, and next actions.
- Volume 0 contains outcomes, exercises, and completion evidence.
- No application implementation is implied to be complete.

## Completion checklist

- [x] Replace the inconsistent .NET 8 repository entry point.
- [x] Publish the academy charter and learning contract.
- [x] Publish canonical context, roadmap, sprint, backlog, and release plan.
- [x] Record architecture and technology baseline decisions.
- [x] Publish engineering, documentation, and responsible-AI standards.
- [x] Publish Volume 0 and its first three chapters.
- [x] Add contribution, license, editor, and ignore policies.
- [ ] Merge the Phase 0 branch after review.

## Exit evidence

The Phase 0 branch must pass repository link validation and a clean-tree review.
After merge, Phase 1 may begin with requirements discovery and a database-first
design for the reference platform.
