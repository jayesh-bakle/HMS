# Extended Troubleshooting — MediCore HMS Development

## XAML Fixes (from recent session)

### MC3072: The property 'Ignorable' does not exist in XML namespace error
**Cause**: XAML files had incorrect `mc:Ignorable` namespace  
**Fix**: Change `xmlns:mc="http://schemas.openxmlformats.org/schema/2008/compatibility"` to `xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"`  
**Pattern**: All XAML files with mc:Ignorable need the correct namespace  
**Prevention**: Use correct XAML namespace for markup-compatibility

### MC3000: The 'Grid' start tag does not match the end tag of 'StackPanel'
**Cause**: Nested Grid inside StackPanel without proper closing tags  
**Resolution**: Ensure every `<Grid>` has `</Grid>` before `</StackPanel>`  
**Pattern**: `<StackPanel><Grid>...</StackPanel>` should be `<StackPanel><Grid>...</Grid></StackPanel>`  
**Prevention**: Validate XAML structure; use proper nesting

### CS0246: The type or namespace name 'TextBlock' could not be found
**Cause**: Missing `using System.Windows.Controls` in ViewNameConverter.cs  
**Resolution**: Add `using System.Windows.Controls;` namespace  
**Pattern**: WPF controls need proper namespace imports

## Npgsql/EF Core Version Compatibility (.NET 10)

### CS1705: Assembly version mismatch between Npgsql and EF Core
**Cause**: Npgsql.EntityFrameworkCore.PostgreSQL 10.0.0 requires Microsoft.EntityFrameworkCore 10.0.0, but project references 9.x  
**Resolution**: Update all EF Core and Npgsql packages to 10.0.0 to match .NET 10 target framework  
**Pattern**: For .NET 10, use Microsoft.EntityFrameworkCore 10.0.0 and Npgsql.EntityFrameworkCore.PostgreSQL 10.0.0  
**Prevention**: Keep package versions aligned with target framework version

### Method not found errors
**Cause**: Npgsql version incompatibility with EF Core  
**Fix**: Ensure Npgsql and EF Core versions match; use 10.0.0 for .NET 10  
**Prevention**: Check package compatibility before updating

## PostgreSQL Type Compatibility

### Npgsql.PostgresException 42704: type 'nvarchar' does not exist
**Cause**: Using SQL Server specific type nvarchar(max) in EF Core model for PostgreSQL  
**Resolution**: Change `HasColumnType("nvarchar(max)")` to `HasColumnType("text")` in ApplicationDbContext configuration  
**Pattern**: PostgreSQL uses 'text' for large text columns, not 'nvarchar(max)'  
**Prevention**: Use PostgreSQL-compatible types in model configuration

## Database Creation via SQL Scripts (EF Core Migration Fallback)

### EF Core migrations fail due to Npgsql version issues or missing tools
**Cause**: EF Core migration tooling issues in sandboxed environment  
**Resolution**: Run SQL schema scripts directly using psql: `psql -U postgres -d postgres -f schema.sql` then `psql -U postgres -d MediCoreHMS -f seed.sql`  
**Pattern**: SQL scripts work when EF Core tooling fails; database created and seeded successfully  
**Prevention**: Keep SQL scripts synchronized with model changes

## API Binding Issues

### API shows "Now listening on: http://[::]:5000" but localhost:5000 refuses connection
**Cause**: Kestrel binding to IPv6 only ([::]:5000) without IPv4 (0.0.0.0:5000)  
**Resolution**: Use `--urls "http://*:5000"` or explicit `--urls "http://0.0.0.0:5000"` to bind both IPv4 and IPv6  
**Pattern**: Default binding may be IPv6-only; explicit URL needed for localhost access  
**Prevention**: Always specify explicit URLs for API startup

## Process Management

### Multiple dotnet.exe processes running, port conflicts
**Cause**: Previous runs not properly terminated  
**Resolution**: Kill existing dotnet processes before starting: `taskkill /F /IM dotnet.exe`  
**Pattern**: Check and clean up processes before each run  
**Prevention**: Use proper shutdown handling or explicit cleanup

## PostgreSQL Service

### PostgreSQL service not running or not installed
**Cause**: PostgreSQL not installed or service stopped  
**Resolution**: Install PostgreSQL via winget (PostgreSQL.PostgreSQL.16 or .19), start service: `sc query postgresql-x64-19` to verify  
**Pattern**: PostgreSQL 19 installed as Windows service, runs on port 5432  
**Prevention**: Verify PostgreSQL service is running before database operations

## Recent Session Fixes (December 2026)

### XAML Namespace Migration (Dec 5, 2026)
- Fixed all 14 XAML files in MediCore.Desktop to use correct `mc:Ignorable` namespace
- Updated from `http://schemas.openxmlformats.org/schema/2008/compatibility` to `http://schemas.openxmlformats.org/markup-compatibility/2006`

### Grid/StackPanel Nesting Fix (Dec 5, 2026)
- Fixed inner Grid closing tags within StackPanel elements
- Ensured proper XML structure: `<Grid>` closes before `</StackPanel>`

### ViewNameConverter.cs Fix (Dec 5, 2026)
- Added `using System.Windows.Controls;` for TextBlock type resolution
- Fixed CS0246 compile error

### EF Core Package Version Update (Dec 5, 2026)
- Updated all EF Core packages from 9.0.4/9.0.6 to 10.0.0 for .NET 10 compatibility
- Updated Npgsql.EntityFrameworkCore.PostgreSQL from 9.0.4/9.0.6 to 10.0.0

### Migration Creation (Dec 5, 2026)
- Created InitialCreate migration with text type for PostgreSQL compatibility
- Created FixNvarcharToText migration for existing database migration
- Applied database schema and seed data via PostgreSQL psql commands

### ApplicationDbContext Entity Configuration (Dec 5, 2026)
- Fixed AuditLog PerformedBy relationship configuration
- Changed nvarchar(max) to text type for ClinicalNote and ClinicalAmendment entities
- Ensured PostgreSQL-compatible entity configurations
