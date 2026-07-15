# Code-review Exercises

## Exercise 1: Unbounded and unowned work

```csharp
public void Import(IEnumerable<Row> rows)
{
    foreach (Row row in rows)
    {
        Task.Run(async () =>
        {
            Invoice invoice = await _repository.FindAsync(row.Id, CancellationToken.None);
            invoice.Apply(row.Amount);
            _repository.SaveAsync(invoice, CancellationToken.None);
        });
    }
}
```

### Review findings

1. `void` gives the caller no completion, failure, or cancellation contract.
2. `Task.Run` creates unbounded thread-pool work and is unnecessary for async I/O.
3. discarded tasks lose exceptions and may outlive scoped repository dependencies.
4. `CancellationToken.None` prevents caller cancellation and graceful shutdown.
5. `SaveAsync` is not awaited, so success/failure and resource lifetime are unknown.
6. no tenant authorization or isolation is visible.
7. no concurrency/duplicate policy protects the repository.
8. partial completion and process failure are undefined.

### Better direction

Return `Task`, validate and authorize before processing, use a bounded/supervised
pipeline, await every operation, propagate cancellation, and choose durable handoff
if work must survive process failure. Measure the repository's safe concurrency.

### Interview follow-up

Ask for the smallest safe fix for 20 bounded rows, then how the answer changes for
five million rows or a requirement to acknowledge before completion.

## Exercise 2: Unsafe optimization

```csharp
public ReadOnlyMemory<byte> ParseInvoice(Stream source)
{
    byte[] buffer = ArrayPool<byte>.Shared.Rent(4096);
    try
    {
        int length = source.Read(buffer, 0, buffer.Length);
        return buffer.AsMemory(0, length);
    }
    finally
    {
        ArrayPool<byte>.Shared.Return(buffer);
    }
}
```

### Review findings

1. returned memory refers to a buffer already returned to the pool.
2. another renter can mutate the data concurrently.
3. old sensitive contents are not cleared.
4. one synchronous read does not guarantee a complete invoice.
5. fixed buffer size truncates or fragments larger input without a contract.
6. synchronous I/O blocks the caller.
7. malformed or adversarial size has no validation strategy.
8. the optimization has no measured requirement or correctness baseline.

### Better direction

Return an owned copy for simple bounded payloads or return an explicit disposable
memory owner whose lifetime extends through consumption. Read asynchronously,
handle partial input, enforce limits, clear according to policy, and preserve a
clear implementation for comparison.

### Interview follow-up

Ask whether `ReadOnlyMemory<byte>` provides immutability, how ownership would be
encoded, and which tests expose use-after-return.
