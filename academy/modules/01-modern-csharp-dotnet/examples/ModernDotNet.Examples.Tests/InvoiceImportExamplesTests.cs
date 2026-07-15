using System.Collections.Concurrent;
using ModernDotNet.Examples.AntiPatterns;
using ModernDotNet.Examples.Improved;
using ModernDotNet.Examples.ProductionReference;

namespace ModernDotNet.Examples.Tests;

public sealed class InvoiceImportExamplesTests
{
    [Fact]
    public void MutableBatch_CallerMutationChangesConstructedBatch()
    {
        List<UntrustedInvoiceRow> callerOwnedRows = [new("INV-001", 10m)];
        var batch = new MutableImportBatch(callerOwnedRows);

        callerOwnedRows.Add(new UntrustedInvoiceRow("INV-002", 20m));

        Assert.Equal(2, batch.Rows.Count);
    }

    [Fact]
    public void ImportRow_InvalidInputReturnsAllLocalValidationFailures()
    {
        var input = new UntrustedInvoiceImportRow(
            Guid.Empty,
            " ",
            "XYZ",
            0m,
            new DateOnly(2026, 7, 15),
            new DateOnly(2026, 7, 14));

        ImportRowResult result = InvoiceImportRow.TryCreate(input);

        Assert.False(result.IsSuccess);
        Assert.Null(result.Value);
        Assert.Equal(5, result.Errors.Length);
    }

    [Fact]
    public void ImportBatch_CreatesStableSnapshot()
    {
        List<InvoiceImportRow> callerOwnedRows = [CreateRow("INV-001")];
        var batch = new ImportBatch(callerOwnedRows);

        callerOwnedRows.Add(CreateRow("INV-002"));

        Assert.Single(batch.Rows);
        Assert.Equal("INV-001", batch.Rows[0].InvoiceNumber.Value);
    }

    [Fact]
    public async Task BoundedPipeline_NeverExceedsConfiguredWorkerCount()
    {
        const int workerCount = 3;
        int inFlight = 0;
        int maximumInFlight = 0;
        var processed = new ConcurrentBag<string>();

        async ValueTask HandleAsync(InvoiceImportRow row, CancellationToken token)
        {
            int current = Interlocked.Increment(ref inFlight);
            UpdateMaximum(ref maximumInFlight, current);
            try
            {
                await Task.Delay(10, token);
                processed.Add(row.InvoiceNumber.Value);
            }
            finally
            {
                Interlocked.Decrement(ref inFlight);
            }
        }

        await BoundedInvoiceImportPipeline.RunAsync(
            CreateRowsAsync(12),
            HandleAsync,
            new InvoiceImportPipelineOptions { Capacity = 2, WorkerCount = workerCount },
            TestContext.Current.CancellationToken);

        Assert.Equal(12, processed.Count);
        Assert.InRange(maximumInFlight, 1, workerCount);
    }

    [Fact]
    public async Task BoundedPipeline_SurfacesWorkerFailure()
    {
        static ValueTask HandleAsync(InvoiceImportRow row, CancellationToken _)
        {
            if (row.InvoiceNumber.Value == "INV-003")
            {
                throw new InvalidOperationException("Simulated persistence failure.");
            }

            return ValueTask.CompletedTask;
        }

        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => BoundedInvoiceImportPipeline.RunAsync(
                CreateRowsAsync(20),
                HandleAsync,
                new InvoiceImportPipelineOptions { Capacity = 2, WorkerCount = 2 },
                TestContext.Current.CancellationToken));

        Assert.Equal("Simulated persistence failure.", exception.Message);
    }

    [Fact]
    public async Task BoundedPipeline_PropagatesCallerCancellation()
    {
        using var cancellation = new CancellationTokenSource();

        async ValueTask HandleAsync(InvoiceImportRow _, CancellationToken token)
        {
            await cancellation.CancelAsync();
            await Task.Delay(Timeout.InfiniteTimeSpan, token);
        }

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => BoundedInvoiceImportPipeline.RunAsync(
                CreateRowsAsync(20),
                HandleAsync,
                new InvoiceImportPipelineOptions { Capacity = 1, WorkerCount = 1 },
                cancellation.Token));
    }

    private static InvoiceImportRow CreateRow(string invoiceNumber)
    {
        ImportRowResult result = InvoiceImportRow.TryCreate(
            new UntrustedInvoiceImportRow(
                Guid.Parse("c9ad637e-f2b1-4805-b6c6-19b2455150de"),
                invoiceNumber,
                "INR",
                100m,
                new DateOnly(2026, 7, 15),
                new DateOnly(2026, 8, 15)));

        return Assert.IsType<InvoiceImportRow>(result.Value);
    }

    private static async IAsyncEnumerable<InvoiceImportRow> CreateRowsAsync(
        int count)
    {
        for (int index = 1; index <= count; index++)
        {
            await Task.Yield();
            yield return CreateRow($"INV-{index:D3}");
        }
    }

    private static void UpdateMaximum(ref int maximum, int candidate)
    {
        int observed;
        do
        {
            observed = Volatile.Read(ref maximum);
            if (candidate <= observed)
            {
                return;
            }
        }
        while (Interlocked.CompareExchange(ref maximum, candidate, observed) != observed);
    }
}
