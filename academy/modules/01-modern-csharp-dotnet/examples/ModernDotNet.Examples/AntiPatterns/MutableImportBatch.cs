namespace ModernDotNet.Examples.AntiPatterns;

public sealed record UntrustedInvoiceRow(string InvoiceNumber, decimal Amount);

public sealed class MutableImportBatch(List<UntrustedInvoiceRow> rows)
{
    public List<UntrustedInvoiceRow> Rows { get; } = rows;
}

public static class UnboundedInvoiceImporter
{
    public static Task ImportAsync(
        IEnumerable<UntrustedInvoiceRow> rows,
        Func<UntrustedInvoiceRow, CancellationToken, Task> import,
        CancellationToken cancellationToken) =>
        Task.WhenAll(rows.Select(row => import(row, cancellationToken)));
}
