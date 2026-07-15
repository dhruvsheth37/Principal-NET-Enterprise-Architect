# Invoice Management Platform Requirements

## Actors and scope

An authorized user acts within exactly one tenant context to create, view, list,
and transition sales invoices. Phase 1 models the domain contract; authentication,
payments, tax calculation, document rendering, and notifications are deferred.

## Functional requirements

- Create a draft invoice with a tenant-scoped invoice number, customer, dates,
  positive amount, and ISO-style three-letter currency code.
- Preserve tenant isolation for every read and write.
- Allow lifecycle transitions `Draft -> Submitted -> Approved -> Paid`, with
  cancellation from Draft, Submitted, or Approved.
- Reject duplicate invoice numbers within a tenant while allowing the same
  number in different tenants.
- Preserve status history and audit timestamps.
- Soft-delete records without exposing them in normal queries.
- Detect concurrent updates with SQL Server `rowversion` and future HTTP ETags.

## Domain invariants

- Tenant, invoice, and customer identifiers are required.
- Invoice number and customer name are non-blank and length-bounded.
- Amount is greater than zero; currency contains three uppercase letters.
- Due date is on or after invoice date.
- Paid and cancelled invoices cannot transition again.
- Tenant identity is never accepted from a persisted request payload without
  comparing it to the authenticated execution context.

## API target for later slices

- `POST /api/v1/invoices`
- `GET /api/v1/invoices`
- `GET /api/v1/invoices/{id}`
- `PATCH /api/v1/invoices/{id}/status`
- `GET /api/v1/dashboard`

## Quality attributes

- Tenant-isolation tests must prove that cross-tenant identifiers do not reveal existence.
- Database constraints must protect invariants even when application validation is bypassed.
- Common operations must be cancellable and observable without logging invoice content.
- The initial deployable remains a modular monolith; distribution requires workload evidence.
