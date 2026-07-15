# Mock Architect Interview

Duration: 75 minutes.

## Structure

### 0–5 minutes: frame the role

Candidate summarizes one .NET architecture decision, its constraints, evidence,
and a later change in direction. The interviewer evaluates concise communication
and willingness to revise decisions.

### 5–20 minutes: technical depth

Ask questions 1, 6, 10, 13, and 16 from [core questions](questions.md). Require
short answers first, then select two follow-ups based on uncertainty.

### 20–45 minutes: system design

Use [multi-tenant invoice ingestion](system-design.md#exercise-1-multi-tenant-invoice-ingestion).
Introduce these facts gradually:

1. p99 file size grows from 5,000 to 2,000,000 rows.
2. SQL throttles above eight concurrent writes.
3. an import must resume after deployment interruption.
4. one tenant contributes 80% of load.
5. failed rows contain sensitive customer data.

The candidate should revise the design rather than defend the first sketch.

### 45–60 minutes: code and incident review

Use the unsafe pooled-buffer exercise, then scenario 5's analyzer failure. Evaluate
whether the candidate connects local defects to security, operations, and platform governance.

### 60–70 minutes: modernization leadership

Ask for a .NET 8 to .NET 10 rollout across 200 services. Probe ownership,
exceptions, evidence, communication, end-of-support risk, and rollback.

### 70–75 minutes: candidate synthesis

Ask: “Which decision in your proposed design has the weakest evidence, and what
would you do next?” Strong candidates identify uncertainty without prompting.

## Interviewer rules

- Do not reward trivia over decision quality.
- Reveal constraints consistently across candidates.
- Distinguish missing knowledge from a dangerous reasoning pattern.
- Accept credible alternatives when consequences and evidence are explicit.
- Record observable evidence rather than personality impressions.
