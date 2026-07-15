USE [InvoiceManagementDb];
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Invoice_Tenant')
    ALTER TABLE dbo.Invoice ADD CONSTRAINT FK_Invoice_Tenant FOREIGN KEY (TenantId) REFERENCES dbo.Tenant(TenantId);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_StatusHistory_Invoice')
    ALTER TABLE dbo.InvoiceStatusHistory ADD CONSTRAINT FK_StatusHistory_Invoice FOREIGN KEY (InvoiceId) REFERENCES dbo.Invoice(InvoiceId);
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Tenant_Status')
    ALTER TABLE dbo.Tenant ADD CONSTRAINT CK_Tenant_Status CHECK (Status IN (0,1));
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Invoice_Status')
    ALTER TABLE dbo.Invoice ADD CONSTRAINT CK_Invoice_Status CHECK (Status BETWEEN 0 AND 4);
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Invoice_Amount')
    ALTER TABLE dbo.Invoice ADD CONSTRAINT CK_Invoice_Amount CHECK (Amount > 0);
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Invoice_Dates')
    ALTER TABLE dbo.Invoice ADD CONSTRAINT CK_Invoice_Dates CHECK (DueDate >= InvoiceDate);
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Invoice_Currency')
    ALTER TABLE dbo.Invoice ADD CONSTRAINT CK_Invoice_Currency CHECK (Currency NOT LIKE '%[^A-Z]%');
GO
