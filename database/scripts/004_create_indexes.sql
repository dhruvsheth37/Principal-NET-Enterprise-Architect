USE [InvoiceManagementDb];
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name=N'UX_Tenant_TenantCode' AND object_id=OBJECT_ID(N'dbo.Tenant'))
    CREATE UNIQUE INDEX UX_Tenant_TenantCode ON dbo.Tenant(TenantCode);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name=N'UX_Invoice_Tenant_Number' AND object_id=OBJECT_ID(N'dbo.Invoice'))
    CREATE UNIQUE INDEX UX_Invoice_Tenant_Number ON dbo.Invoice(TenantId, InvoiceNumber) WHERE IsDeleted = 0;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name=N'IX_Invoice_Tenant_Status_Date' AND object_id=OBJECT_ID(N'dbo.Invoice'))
    CREATE INDEX IX_Invoice_Tenant_Status_Date ON dbo.Invoice(TenantId, Status, InvoiceDate DESC) INCLUDE (InvoiceNumber, CustomerName, Amount, Currency) WHERE IsDeleted = 0;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name=N'IX_StatusHistory_Invoice_Changed' AND object_id=OBJECT_ID(N'dbo.InvoiceStatusHistory'))
    CREATE INDEX IX_StatusHistory_Invoice_Changed ON dbo.InvoiceStatusHistory(InvoiceId, ChangedOnUtc DESC);
GO
