using InvoiceManagement.Domain.Invoices;

namespace InvoiceManagement.Application.Invoices;

public sealed record CreateInvoiceCommand(Guid TenantId, string InvoiceNumber,
    string CustomerName, DateOnly InvoiceDate, DateOnly DueDate, decimal Amount,
    string Currency);

public interface IInvoiceRepository
{
    Task<bool> NumberExistsAsync(Guid tenantId, string number, CancellationToken cancellationToken);
    Task AddAsync(Invoice invoice, CancellationToken cancellationToken);
}

public sealed class CreateInvoiceHandler(IInvoiceRepository repository)
{
    public async Task<Guid> HandleAsync(CreateInvoiceCommand command, CancellationToken cancellationToken)
    {
        if (await repository.NumberExistsAsync(command.TenantId, command.InvoiceNumber, cancellationToken))
            throw new InvalidOperationException("An active invoice with this number already exists for the tenant.");
        var id = Guid.NewGuid();
        var invoice = Invoice.Create(id, command.TenantId, command.InvoiceNumber,
            command.CustomerName, command.InvoiceDate, command.DueDate,
            command.Amount, command.Currency);
        await repository.AddAsync(invoice, cancellationToken);
        return id;
    }
}
