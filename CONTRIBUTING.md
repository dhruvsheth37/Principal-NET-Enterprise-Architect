# Contributing

Thank you for helping build the Principal .NET Enterprise Architect academy.

## Before starting

1. Read the [Academy Charter](docs/ACADEMY_CHARTER.md).
2. Read the [Project Context](docs/context/PROJECT_CONTEXT.md).
3. Select work from the [Backlog](docs/context/BACKLOG.md).
4. Confirm the active phase and its exit criteria.
5. For a material technical decision, create or update an ADR.

## Branch and commit conventions

- Branches: `phase/<number>-<topic>`, `feature/<topic>`, `docs/<topic>`, or
  `fix/<topic>`.
- Commits use an imperative summary, for example `Add Phase 0 academy charter`.
- Keep a commit focused on one coherent change.

## Learning-content contract

Every module must satisfy the
[Academy Module Standard](docs/curriculum/MODULE_STANDARD.md). Each chapter or
module must state:

- the problem and why it matters;
- prerequisites and learning outcomes;
- concepts, trade-offs, and failure modes;
- an example connected to the reference platform;
- an assignment or decision exercise;
- validation criteria and further learning.

Claims about rapidly changing technologies should link to primary documentation
and identify the version being discussed.

Use the templates under `academy/_templates` for module openings and interview
questions. Templates are prompts for complete reasoning, not forms whose empty
headings count as content.

## Definition of done

A contribution is done when:

- Markdown renders correctly and relative links resolve;
- terminology matches `docs/context/STANDARDS.md`;
- examples are safe, deterministic, and version-aware;
- decisions and project context are updated when necessary;
- no secrets, credentials, personal data, or generated build artifacts are
  committed;
- the relevant phase checklist is updated.

## Pull request description

Explain the problem, the scope, how it was validated, known limitations, and the
next logical step. Link the relevant phase, backlog item, and ADR.
