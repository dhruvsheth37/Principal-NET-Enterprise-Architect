# Improved Example

The improved model separates untrusted fields from trusted values:

- `TenantId`, `InvoiceNumber`, and `CurrencyCode` expose semantic meaning;
- `InvoiceImportRow.TryCreate` returns expected validation errors without using
  exceptions for ordinary invalid input;
- `ImportBatch` creates an immutable snapshot, so the caller cannot mutate the
  batch through a retained collection reference.

This is not complete production validation. Tenant authorization and duplicate
invoice detection require authenticated context and shared persistence state.
The types deliberately do not pretend otherwise.
