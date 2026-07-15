# Chapter 1: Think in Outcomes, Constraints, and Evidence

## Why this matters

Senior engineers can implement a request. Principal engineers determine whether
the request describes the right outcome, expose missing constraints, and define
evidence that will distinguish success from activity.

## Learning outcomes

You will be able to separate a business outcome from a proposed solution, classify
requirements and assumptions, define measurable quality attributes, and design
validation before implementation.

## The problem frame

Use five questions:

1. Who experiences the problem and what changes for them?
2. Which business or user outcome matters?
3. Which constraints are fixed, negotiable, assumed, or unknown?
4. What can fail—functionally, operationally, financially, or ethically?
5. What evidence will prove the outcome and constraints were satisfied?

“Build an invoice API” is a solution-shaped request. A stronger frame is: “Allow
authorized tenant users to issue traceable invoices without cross-tenant exposure,
while keeping the common request path within an agreed latency objective.”

## Quality attributes

Replace vague adjectives with scenarios. Instead of “fast,” identify the actor,
stimulus, environment, response, and measure. For example: “At the agreed peak
load, a tenant's first page of invoices completes within the selected percentile
latency while preserving tenant isolation.” The number is finalized only after
workload discovery; inventing it early creates false precision.

## Failure modes

- Treating stakeholder suggestions as immutable requirements.
- Selecting technology before understanding the workload.
- Hiding uncertainty inside confident architecture diagrams.
- Measuring delivery output while ignoring user and operational outcomes.
- Defining non-functional requirements that cannot be tested.

## Assignment

Create `problem-frame.md` for “create and submit an invoice.” Include actors,
outcomes, in-scope and out-of-scope behavior, domain invariants, assumptions,
open questions, quality-attribute scenarios, abuse cases, and acceptance evidence.

## Validation

Another engineer must be able to identify what should be built, what remains
unknown, and how success will be measured without asking for the original chat.
