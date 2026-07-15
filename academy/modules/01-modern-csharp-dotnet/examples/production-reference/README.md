# Production-reference Example

`BoundedInvoiceImportPipeline` uses a bounded channel to transfer ownership from
one producer to a fixed number of workers. The options make capacity and worker
count explicit. The pipeline:

- applies backpressure when the channel is full;
- propagates caller cancellation;
- cancels sibling work after a producer or worker failure;
- completes the channel and awaits every started task;
- surfaces a non-cancellation worker failure instead of losing it.

The implementation is process-local and non-durable. It is suitable only when
losing unfinished work during process failure is acceptable or the source can be
replayed. A later distributed-systems module will introduce durable messaging,
idempotency, and transactional handoff.
