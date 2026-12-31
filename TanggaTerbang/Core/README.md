# Database setup

The app requires SQL Server LocalDB with the `(LocalDB)\MSSQLLocalDB` instance. On startup, it creates the `TanggaTerbang` database if needed and applies embedded DbUp migrations in order:

1. `DatabaseCreator.sql` creates the schema.
2. `Seed.sql` inserts the sample workshop data.
3. `Password.sql` inserts sample login records.

DbUp records completed migrations in `dbo.SchemaVersions`, so the seed scripts run once rather than being reinserted on every launch. Do not execute these scripts manually against a populated database.

For future schema or seed changes, add a new SQL migration with the next numbered resource name in `TanggaTerbang.vbproj`. Do not edit a migration that has already shipped; create a new migration instead. The app creates a fresh `TanggaTerbang` database and does not import data from an older MDF file.

