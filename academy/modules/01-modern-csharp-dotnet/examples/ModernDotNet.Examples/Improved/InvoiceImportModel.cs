using System.Collections.Frozen;
using System.Collections.Immutable;

namespace ModernDotNet.Examples.Improved;

public readonly record struct TenantId
{
    private TenantId(Guid value) => Value = value;

    public Guid Value { get; }

    public static bool TryCreate(Guid value, out TenantId tenantId)
    {
        tenantId = new TenantId(value);
        return value != Guid.Empty;
    }
}

public readonly record struct InvoiceNumber
{
    private InvoiceNumber(string value) => Value = value;

    public string Value { get; }

    public static bool TryCreate(string? value, out InvoiceNumber invoiceNumber)
    {
        string normalized = value?.Trim() ?? string.Empty;
        invoiceNumber = new InvoiceNumber(normalized);
        return normalized.Length is > 0 and <= 50;
    }

    public override string ToString() => Value;
}

public readonly record struct CurrencyCode
{
    private static readonly FrozenSet<string> Supported =
        new[] { "EUR", "GBP", "INR", "USD" }.ToFrozenSet(StringComparer.Ordinal);

    private CurrencyCode(string value) => Value = value;

    public string Value { get; }

    public static bool TryCreate(string? value, out CurrencyCode currencyCode)
    {
        string normalized = value?.Trim().ToUpperInvariant() ?? string.Empty;
        currencyCode = new CurrencyCode(normalized);
        return Supported.Contains(normalized);
    }

    public override string ToString() => Value;
}

public sealed record UntrustedInvoiceImportRow(
    Guid TenantId,
    string? InvoiceNumber,
    string? Currency,
    decimal Amount,
    DateOnly InvoiceDate,
    DateOnly DueDate);

public sealed record InvoiceImportRow(
    TenantId TenantId,
    InvoiceNumber InvoiceNumber,
    CurrencyCode Currency,
    decimal Amount,
    DateOnly InvoiceDate,
    DateOnly DueDate)
{
    public static ImportRowResult TryCreate(UntrustedInvoiceImportRow input)
    {
        ArgumentNullException.ThrowIfNull(input);

        List<string> errors = [];

        if (!TenantId.TryCreate(input.TenantId, out TenantId tenantId))
        {
            errors.Add("TenantId is required.");
        }

        if (!InvoiceNumber.TryCreate(input.InvoiceNumber, out InvoiceNumber invoiceNumber))
        {
            errors.Add("InvoiceNumber must contain 1 to 50 non-whitespace characters.");
        }

        if (!CurrencyCode.TryCreate(input.Currency, out CurrencyCode currency))
        {
            errors.Add("Currency is not supported by this example.");
        }

        if (input.Amount <= 0)
        {
            errors.Add("Amount must be greater than zero.");
        }

        if (input.DueDate < input.InvoiceDate)
        {
            errors.Add("DueDate cannot be before InvoiceDate.");
        }

        return errors.Count == 0
            ? ImportRowResult.Success(new InvoiceImportRow(
                tenantId,
                invoiceNumber,
                currency,
                input.Amount,
                input.InvoiceDate,
                input.DueDate))
            : ImportRowResult.Failure(errors);
    }
}

public sealed record ImportRowResult
{
    private ImportRowResult(InvoiceImportRow? value, ImmutableArray<string> errors)
    {
        Value = value;
        Errors = errors;
    }

    public bool IsSuccess => Value is not null;

    public InvoiceImportRow? Value { get; }

    public ImmutableArray<string> Errors { get; }

    public static ImportRowResult Success(InvoiceImportRow value) =>
        new(value, []);

    public static ImportRowResult Failure(IEnumerable<string> errors) =>
        new(null, [.. errors]);
}

public sealed class ImportBatch(IEnumerable<InvoiceImportRow> rows)
{
    public ImmutableArray<InvoiceImportRow> Rows { get; } = [.. rows];
}
