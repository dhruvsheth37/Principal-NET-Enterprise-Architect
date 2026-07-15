using System.Runtime.ExceptionServices;
using System.Threading.Channels;
using ModernDotNet.Examples.Improved;

namespace ModernDotNet.Examples.ProductionReference;

public sealed record InvoiceImportPipelineOptions
{
    public required int Capacity
    {
        get;
        init => field = value > 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value));
    }

    public required int WorkerCount
    {
        get;
        init => field = value > 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value));
    }
}

public static class BoundedInvoiceImportPipeline
{
    public static async Task RunAsync(
        IAsyncEnumerable<InvoiceImportRow> rows,
        Func<InvoiceImportRow, CancellationToken, ValueTask> handler,
        InvoiceImportPipelineOptions options,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(handler);
        ArgumentNullException.ThrowIfNull(options);

        using CancellationTokenSource pipelineCancellation =
            CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

        Channel<InvoiceImportRow> channel = Channel.CreateBounded<InvoiceImportRow>(
            new BoundedChannelOptions(options.Capacity)
            {
                FullMode = BoundedChannelFullMode.Wait,
                SingleWriter = true,
                SingleReader = options.WorkerCount == 1,
                AllowSynchronousContinuations = false
            });

        Task producer = ProduceAsync(
            rows,
            channel.Writer,
            pipelineCancellation.Token);

        Task[] workers = Enumerable.Range(0, options.WorkerCount)
            .Select(_ => ConsumeAsync(
                channel.Reader,
                handler,
                pipelineCancellation))
            .ToArray();

        Task[] allTasks = [producer, .. workers];

        try
        {
            await Task.WhenAll(allTasks).ConfigureAwait(false);
        }
        catch
        {
            pipelineCancellation.Cancel();
            channel.Writer.TryComplete();
            await ObserveCompletionAsync(allTasks).ConfigureAwait(false);

            Exception? workerFailure = workers
                .Where(worker => worker.IsFaulted)
                .SelectMany(worker => worker.Exception!.Flatten().InnerExceptions)
                .FirstOrDefault(exception => exception is not OperationCanceledException);

            if (workerFailure is not null)
            {
                ExceptionDispatchInfo.Capture(workerFailure).Throw();
            }

            cancellationToken.ThrowIfCancellationRequested();
            await producer.ConfigureAwait(false);
            throw;
        }
    }

    private static async Task ProduceAsync(
        IAsyncEnumerable<InvoiceImportRow> rows,
        ChannelWriter<InvoiceImportRow> writer,
        CancellationToken cancellationToken)
    {
        Exception? completionError = null;

        try
        {
            await foreach (InvoiceImportRow row in rows
                .WithCancellation(cancellationToken)
                .ConfigureAwait(false))
            {
                await writer.WriteAsync(row, cancellationToken).ConfigureAwait(false);
            }
        }
        catch (Exception exception)
        {
            completionError = exception;
            throw;
        }
        finally
        {
            writer.TryComplete(completionError);
        }
    }

    private static async Task ConsumeAsync(
        ChannelReader<InvoiceImportRow> reader,
        Func<InvoiceImportRow, CancellationToken, ValueTask> handler,
        CancellationTokenSource pipelineCancellation)
    {
        try
        {
            await foreach (InvoiceImportRow row in reader
                .ReadAllAsync(pipelineCancellation.Token)
                .ConfigureAwait(false))
            {
                await handler(row, pipelineCancellation.Token).ConfigureAwait(false);
            }
        }
        catch
        {
            await pipelineCancellation.CancelAsync().ConfigureAwait(false);
            throw;
        }
    }

    private static async Task ObserveCompletionAsync(IEnumerable<Task> tasks)
    {
        foreach (Task task in tasks)
        {
            try
            {
                await task.ConfigureAwait(false);
            }
            catch
            {
                // The caller receives the selected root failure after all tasks are observed.
            }
        }
    }
}
