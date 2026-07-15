# Anti-pattern Example

`MutableImportBatch` accepts and exposes the caller's mutable list. A test proves
that mutation after construction changes the batch unexpectedly.

`UnboundedInvoiceImporter` creates one task for every row before awaiting the
group. It has no concurrency budget, backpressure, or dependency protection. It
can be acceptable only when the caller proves that the collection is small and
bounded; the type itself does not express that constraint.

The example is realistic because both implementations are concise, compile, and
often pass small tests. Their failure mechanism appears only when ownership or
input volume violates an unstated assumption.
