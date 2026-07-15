USE [InvoiceManagementDb];
GO

IF OBJECT_ID(N'dbo.Tenant', N'U') IS NULL
CREATE TABLE dbo.Tenant
(
    TenantId uniqueidentifier NOT NULL CONSTRAINT PK_Tenant PRIMARY KEY,
    TenantCode nvarchar(32) NOT NULL,
    Name nvarchar(200) NOT NULL,
    Status tinyint NOT NULL CONSTRAINT DF_Tenant_Status DEFAULT (1),
    CreatedOnUtc datetime2(3) NOT NULL CONSTRAINT DF_Tenant_Created DEFAULT (sysutcdatetime()),
    ModifiedOnUtc datetime2(3) NULL
);
GO

IF OBJECT_ID(N'dbo.Invoice', N'U') IS NULL
CREATE TABLE dbo.Invoice
(
    InvoiceId uniqueidentifier NOT NULL CONSTRAINT PK_Invoice PRIMARY KEY,
    TenantId uniqueidentifier NOT NULL,
    InvoiceNumber nvarchar(50) NOT NULL,
    CustomerName nvarchar(200) NOT NULL,
    InvoiceDate date NOT NULL,
    DueDate date NOT NULL,
    Amount decimal(19,4) NOT NULL,
    Currency char(3) NOT NULL,
    Status tinyint NOT NULL CONSTRAINT DF_Invoice_Status DEFAULT (0),
    Description nvarchar(1000) NULL,
    CreatedBy nvarchar(100) NOT NULL,
    CreatedOnUtc datetime2(3) NOT NULL CONSTRAINT DF_Invoice_Created DEFAULT (sysutcdatetime()),
    UpdatedBy nvarchar(100) NULL,
    UpdatedOnUtc datetime2(3) NULL,
    IsDeleted bit NOT NULL CONSTRAINT DF_Invoice_IsDeleted DEFAULT (0),
    DeletedBy nvarchar(100) NULL,
    DeletedOnUtc datetime2(3) NULL,
    RowVersion rowversion NOT NULL
);
GO

IF OBJECT_ID(N'dbo.InvoiceStatusHistory', N'U') IS NULL
CREATE TABLE dbo.InvoiceStatusHistory
(
    StatusHistoryId bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_InvoiceStatusHistory PRIMARY KEY,
    InvoiceId uniqueidentifier NOT NULL,
    OldStatus tinyint NULL,
    NewStatus tinyint NOT NULL,
    ChangedBy nvarchar(100) NOT NULL,
    ChangedOnUtc datetime2(3) NOT NULL CONSTRAINT DF_StatusHistory_Changed DEFAULT (sysutcdatetime()),
    Remarks nvarchar(500) NULL
);
GO
