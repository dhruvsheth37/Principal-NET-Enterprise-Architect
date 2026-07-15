# Assumptions and Open Questions

## Working assumptions

- Phase 1 covers sales invoices, not purchase invoices, credit notes, or tax engines.
- One SQL Server database stores multiple tenants using a mandatory `TenantId`.
- Invoice numbers are tenant-scoped and supplied by the caller in the first slice.
- All timestamps are UTC and monetary values use `decimal(19,4)`.
- Currency conversion and exchange-rate history are out of scope.
- Cancellation preserves the invoice for audit; hard deletion is prohibited.

## Open questions

- Which identity provider and user-to-tenant membership model will be used?
- May an approved invoice be cancelled, and what audit approval is required?
- Are line items required before the first external API release?
- Which jurisdictions, tax rules, and retention periods apply?
- What workload defines percentile latency and scale targets?
- Who owns invoice numbering and collision recovery?

Answers that alter schema or lifecycle rules require an ADR before implementation.
