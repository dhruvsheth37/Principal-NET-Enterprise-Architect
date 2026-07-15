using InvoiceManagement.Domain.Invoices;

namespace InvoiceManagement.ArchitectureTests;

public sealed class DependencyTests
{
    [Fact]
    public void Domain_DoesNotReferenceApplicationInfrastructureOrApi()
    {
        var forbidden = new[] { "InvoiceManagement.Application", "InvoiceManagement.Infrastructure", "InvoiceManagement.Api" };
        var references = typeof(Invoice).Assembly.GetReferencedAssemblies().Select(x => x.Name).ToHashSet();
        Assert.DoesNotContain(forbidden, references.Contains);
    }
}
