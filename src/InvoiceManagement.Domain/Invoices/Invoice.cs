namespace InvoiceManagement.Domain.Invoices;

public sealed class Invoice
{
    private Invoice() { }

    private Invoice(Guid id, Guid tenantId, string number, string customerName,
        DateOnly invoiceDate, DateOnly dueDate, decimal amount, string currency)
    {
        Id = id;
        TenantId = tenantId;
        Number = number;
        CustomerName = customerName;
        InvoiceDate = invoiceDate;
        DueDate = dueDate;
        Amount = amount;
        Currency = currency;
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public string Number { get; private set; } = string.Empty;
    public string CustomerName { get; private set; } = string.Empty;
    public DateOnly InvoiceDate { get; private set; }
    public DateOnly DueDate { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = string.Empty;
    public InvoiceStatus Status { get; private set; } = InvoiceStatus.Draft;

    public static Invoice Create(Guid id, Guid tenantId, string number,
        string customerName, DateOnly invoiceDate, DateOnly dueDate,
        decimal amount, string currency)
    {
        if (id == Guid.Empty || tenantId == Guid.Empty) throw new ArgumentException("Identifiers are required.");
        if (string.IsNullOrWhiteSpace(number) || number.Length > 50) throw new ArgumentException("Invoice number is invalid.", nameof(number));
        if (string.IsNullOrWhiteSpace(customerName) || customerName.Length > 200) throw new ArgumentException("Customer name is invalid.", nameof(customerName));
        if (dueDate < invoiceDate) throw new ArgumentException("Due date cannot precede invoice date.", nameof(dueDate));
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");
        var normalizedCurrency = currency?.Trim().ToUpperInvariant() ?? string.Empty;
        if (normalizedCurrency.Length != 3 || normalizedCurrency.Any(c => c is < 'A' or > 'Z')) throw new ArgumentException("Currency must contain three letters.", nameof(currency));
        return new Invoice(id, tenantId, number.Trim(), customerName.Trim(), invoiceDate, dueDate, amount, normalizedCurrency);
    }

    public void TransitionTo(InvoiceStatus next)
    {
        var allowed = (Status, next) switch
        {
            (InvoiceStatus.Draft, InvoiceStatus.Submitted) => true,
            (InvoiceStatus.Submitted, InvoiceStatus.Approved) => true,
            (InvoiceStatus.Approved, InvoiceStatus.Paid) => true,
            (InvoiceStatus.Draft or InvoiceStatus.Submitted or InvoiceStatus.Approved, InvoiceStatus.Cancelled) => true,
            _ => false
        };
        if (!allowed) throw new InvalidOperationException($"Cannot transition invoice from {Status} to {next}.");
        Status = next;
    }
}

public enum InvoiceStatus : byte { Draft, Submitted, Approved, Paid, Cancelled }
