# Release Plan

## Versioning

The academy uses milestone releases during its foundation:

- `0.1.0`: Phase 0 knowledge foundation
- `0.2.0`: Phase 1 requirements, database design, and first executable slice
- `0.3.0`: Phase 2 engineering-quality and delivery foundation
- `1.0.0`: coherent foundation-through-production learning path with a validated
  reference platform

## Release gates

Every release requires:

- its phase exit criteria to be complete;
- local links and navigation to pass validation;
- examples to build and tests to pass when code exists;
- security and dependency findings to be reviewed;
- ADRs, context, roadmap, and release notes to agree with implementation;
- known limitations and migration guidance to be documented.

## Phase 0 release content

Release `0.1.0` contains the repository entry point, academy charter, governance,
canonical context, roadmap, standards, ADRs, contributor workflow, and Volume 0.
It deliberately contains no claim of a working invoice application.

## Promotion

Feature branches are reviewed before merging to `main`. Tags are created only
from `main` after the corresponding phase checklist and release gate are
verified.
