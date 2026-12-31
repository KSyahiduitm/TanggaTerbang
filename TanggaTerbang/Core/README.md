# Database setup

The app requires SQL Server LocalDB with the `(LocalDB)\MSSQLLocalDB` instance. On startup, it creates the `TanggaTerbang` database if needed and applies embedded DbUp migrations in order:

1. `DatabaseCreator.sql` creates the schema.
2. `Seed.sql` inserts sample employee, compensation, weekday attendance, job, and inventory data.
3. `Password.sql` inserts sample login records.
4. `AdminUser.sql` adds the `admin` account with the `Administrator` role. Sign in with username `admin` and password `admin123`.
5. `DatabaseManager` generates any missing attendance rows in VB after migrations, applying each employee's Monday-Friday or Monday-Saturday schedule.

DbUp records completed migrations in `dbo.SchemaVersions`, so the seed scripts run once rather than being reinserted on every launch. Attendance seeding is idempotent and only inserts missing sample rows. Do not execute these scripts manually against a populated database.

For future schema or seed changes, add a new SQL migration with the next numbered resource name in `TanggaTerbang.vbproj`. Do not edit a migration that has already shipped; create a new migration instead. The app creates a fresh `TanggaTerbang` database and does not import data from an older MDF file.

