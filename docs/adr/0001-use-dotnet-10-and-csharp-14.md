# ADR 0001: Use .NET 10 and C# 14 as the Teaching Baseline

- Date: 2026-07-15
- Status: Accepted

## Context

The original repository mixed .NET 8 guidance with a later decision to use .NET
10 everywhere. A learning platform needs one clear baseline while still teaching
version evolution deliberately.

## Decision

Use .NET 10 and C# 14 for new reference-platform code and current curriculum.
Modules that compare older versions must label them explicitly.

## Alternatives

- .NET 8 LTS: mature but contradicts the current project direction.
- Latest unpinned SDK: convenient but makes examples non-reproducible.

## Consequences

Examples can teach the selected platform consistently. Tooling and package
availability must be verified before application work begins, and the baseline
will require a reviewed upgrade policy.
