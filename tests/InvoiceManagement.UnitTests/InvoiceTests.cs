using InvoiceManagement.Domain.Invoices;

namespace InvoiceManagement.UnitTests;

public sealed class InvoiceTests
{
    [Fact]
    public void Create_WithValidValues_CreatesDraftAndNormalizesCurrency()
    {
        var invoice = Invoice.Create(Guid.NewGuid(), Guid.NewGuid(), "INV-1001",
            "Acme", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31), 100m, "usd");
        Assert.Equal(InvoiceStatus.Draft, invoice.Status);
        Assert.Equal("USD", invoice.Currency);
    }

    [Fact]
    public void Create_WithDueDateBeforeInvoiceDate_Throws() =>
        Assert.Throws<ArgumentException>(() => Invoice.Create(Guid.NewGuid(), Guid.NewGuid(),
            "INV-1001", "Acme", new DateOnly(2026, 7, 2), new DateOnly(2026, 7, 1), 100m, "USD"));

    [Fact]
    public void Transition_DraftToSubmitted_Succeeds()
    {
        var invoice = Invoice.Create(Guid.NewGuid(), Guid.NewGuid(), "INV-1001",
            "Acme", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31), 100m, "USD");
        invoice.TransitionTo(InvoiceStatus.Submitted);
        Assert.Equal(InvoiceStatus.Submitted, invoice.Status);
    }

    [Fact]
    public void Transition_DraftToPaid_Throws()
    {
        var invoice = Invoice.Create(Guid.NewGuid(), Guid.NewGuid(), "INV-1001",
            "Acme", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31), 100m, "USD");
        Assert.Throws<InvalidOperationException>(() => invoice.TransitionTo(InvoiceStatus.Paid));
    }
}
