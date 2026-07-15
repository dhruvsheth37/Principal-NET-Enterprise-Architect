USE [InvoiceManagementDb];
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Invoice WHERE InvoiceId='aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa')
BEGIN
    INSERT dbo.Invoice(InvoiceId,TenantId,InvoiceNumber,CustomerName,InvoiceDate,DueDate,Amount,Currency,CreatedBy)
    VALUES ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa','11111111-1111-1111-1111-111111111111',N'INV-1001',N'Northwind Traders','2026-07-01','2026-07-31',1250.00,'USD',N'seed');
END;
GO
