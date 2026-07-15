# ADR 0007: Standardize Academy Module Quality

Date: 2026-07-15

Status: Accepted

## Context

The planned academy spans sixteen large technology and architecture areas. Each
module may contain extensive prose, code, diagrams, laboratories, and interview
preparation. Volume alone creates a risk: generated content can look complete
while containing shallow advice, inconsistent versions, unverifiable examples,
decorative diagrams, or memorized interview answers.

The existing charter defines an evidence-driven learning model but does not yet
provide a repeatable acceptance contract for this level of content.

## Decision

Adopt `docs/curriculum/MODULE_STANDARD.md` as the required structure and quality
gate for all new modules. Publish modules one at a time. Each module will include
a dated version contract, architecture decisions, contextual best practices,
worked anti-patterns, progressive examples, purposeful diagrams, labs,
assessments, and architect-level interview preparation.

Page and diagram estimates guide capacity but do not define completion. A module
is publishable only after its sources, executable examples, architecture,
operations, diagrams, and learning evidence pass the documented validation gates.

## Alternatives

### Generate the complete academy before review

Rejected because defects and inconsistencies would compound across thousands of
pages before executable evidence or learner feedback could correct them.

### Use a prose-only chapter template

Rejected because architecture learning requires code, failure behavior,
measurements, operations, exercises, and reviewable decisions.

### Allow every author to choose a module format

Rejected for core modules because learners need predictable navigation and
reviewers need a consistent definition of done. Authors may combine small
chapters while preserving every required learning concern.

## Consequences

- Initial publication is slower but defects are found before they propagate.
- Module status can be evaluated from evidence rather than perceived completeness.
- Version drift and preview features become visible.
- Interview material evaluates decision quality instead of memorization.
- The standard itself must evolve when learner feedback or validation evidence
  reveals unnecessary process or missing concerns.
