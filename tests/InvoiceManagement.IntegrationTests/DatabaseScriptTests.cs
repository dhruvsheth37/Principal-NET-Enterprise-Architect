namespace InvoiceManagement.IntegrationTests;

public sealed class DatabaseScriptTests
{
    [Fact(Skip = "Requires an approved SQL Server 2022 runtime; Docker is not available in the current environment.")]
    public void OrderedScripts_CreateAndVerifyTheDatabase()
    {
    }
}
