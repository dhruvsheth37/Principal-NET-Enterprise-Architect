# Invoice Management Database

Run scripts in numeric order against SQL Server 2022. Scripts use SQLCMD `GO`
batch separators and target `InvoiceManagementDb`.

| Script | Purpose |
| --- | --- |
| `001_create_database.sql` | Create the database when absent |
| `002_create_tables.sql` | Create tenant, invoice, and status-history tables |
| `003_create_constraints.sql` | Add relational and domain constraints |
| `004_create_indexes.sql` | Add tenant-scoped workload indexes |
| `005_seed_data.sql` | Add deterministic development tenants |
| `006_test_data.sql` | Add deterministic verification invoices |

Live execution is required before Phase 1 exits. Static review does not replace a
SQL Server integration run.
