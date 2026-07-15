# Conceptual Entity Relationship Diagram

```mermaid
erDiagram
    TENANT ||--o{ INVOICE : owns
    INVOICE ||--o{ INVOICE_STATUS_HISTORY : records
    TENANT {
        uniqueidentifier TenantId PK
        nvarchar TenantCode UK
        nvarchar Name
        tinyint Status
    }
    INVOICE {
        uniqueidentifier InvoiceId PK
        uniqueidentifier TenantId FK
        nvarchar InvoiceNumber UK
        nvarchar CustomerName
        date InvoiceDate
        date DueDate
        decimal Amount
        char Currency
        tinyint Status
        bit IsDeleted
        rowversion RowVersion
    }
    INVOICE_STATUS_HISTORY {
        bigint StatusHistoryId PK
        uniqueidentifier InvoiceId FK
        tinyint OldStatus
        tinyint NewStatus
        datetime2 ChangedOnUtc
    }
```

`TenantId + InvoiceNumber` is unique. Tenant-aware indexes lead with `TenantId`.
Status values are constrained to Draft (0), Submitted (1), Approved (2), Paid (3),
and Cancelled (4).
