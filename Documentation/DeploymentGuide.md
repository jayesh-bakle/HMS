# MediCore HMS Deployment Guide

## Overview
This guide provides instructions for deploying MediCore HMS to production environments.

## Prerequisites

### Server Requirements
- Windows Server 2019/2022 (or Windows 10/11 for workstation deployment)
- PostgreSQL 13+ server
- .NET 10.0 Runtime
- Minimum 8GB RAM
- 2GB available disk space
- IIS 10+ (optional, for web deployment)

### Database Requirements
- Create database: `CREATE DATABASE MediCoreHMS;`
- Create user: `CREATE USER mediadmin WITH PASSWORD 'strong_password';`
- Grant permissions: `GRANT ALL PRIVILEGES ON DATABASE MediCoreHMS TO mediadmin;`
- Grant schemas: `GRANT ALL ON SCHEMA core, security, patient, opd, clinical, ipd, billing, pharmacy, laboratory, radiology, inventory, hr, accounts TO mediadmin;`

## Production Deployment Steps

### Step 1: Database Deployment
```bash
# Connect to PostgreSQL as superuser
psql -U postgres

# Create database and user
CREATE DATABASE MediCoreHMS;
CREATE USER mediadmin WITH ENCRYPTED PASSWORD 'StrongPassword123!';
GRANT ALL PRIVILEGES ON DATABASE MediCoreHMS TO mediadmin;

# Grant schema permissions
ALTER DEFAULT PRIVILEGES IN SCHEMA core GRANT ALL PRIVILEGES TO mediadmin;
ALTER DEFAULT PRIVILEGES IN SCHEMA security GRANT ALL PRIVILEGES TO mediadmin;
-- Repeat for all 14 schemas

# Load the schema script
psql -U postgres -d MediCoreHMS -f MediCoreHMS_Database_Schema.sql

# Verify tables
\dt *.*
```

### Step 2: Application Build
```bash
# Navigate to solution directory
cd D:/HMS/MediCoreHMS

# Restore NuGet packages
dotnet restore

# Build all projects
dotnet build

# Publish API project
dotnet publish src/MediCore.Api/MediCore.Api.csproj -c Release -o /var/www/MediCoreHMS/API

# Publish Desktop application
dotnet publish src/MediCore.Desktop/MediCore.Desktop.csproj -c Release -o /opt/MediCoreHMS/Desktop
```

### Step 3: IIS Configuration (Windows Server)
```powershell
# Add Web Server Role Features
Install-WindowsFeature Web-Server, Web-Asp-Net45, Web-Mgmt-Console

# Create website
New-WebSite -Name "MediCoreHMS" -Port 80 -PhysicalPath "C:\MediCoreHMS\API"

# Configure application pool
Set-ItemProperty -Path "IIS:\AppPools\MediCoreHMS" -Name "managedPipelineMode" -Value "Integrated"
Set-ItemProperty -Path "IIS:\AppPools\MediCoreHMS" -Name "managedPipelineMode" -Value "Integrated"
```

### Step 4: Firewall Configuration
```bash
# Allow PostgreSQL port
sudo ufw allow 5432/tcp

# Allow HTTP/HTTPS
sudo ufw allow 80/tcp
sudo ufw allow 443/tcp

# Enable firewall
sudo ufw enable
```

### Step 5: SSL/TLS Configuration (Recommended)
```bash
# Obtain SSL certificate
sudo apt-get install certbot
sudo certbot --apache -d api.medicore-hms.com

# Configure HTTPS in IIS or configure reverse proxy
# Update appsettings.json with HTTPS connection string
```

### Step 6: Background Services
```bash
# Set up Windows Services or Systemd services
# - License validation service
# - Backup service
# - Report generation service
# - Log rotation service

# Example Windows Service installation
sc create "MediCoreLicense" binPath= "C:\MediCoreHMS\Services\LicenseService.exe" start= auto
sc create "MediCoreBackup" binPath= "C:\MediCoreHMS\Services\BackupService.exe" start= auto
```

### Step 6: License Activation
```bash
# First run license activation
# - Obtain license key from MediCore sales
# - Enter license key in application
# - System validates and activates
# - Trial license valid for 30 days

# Production license key format
# XXXXX-XXXXX-XXXXX-XXXXX-XXXXX
```

## Deployment Checklist

### ✅ Pre-Deployment
- [ ] Database created and schema applied
- [ ] User accounts created with proper permissions
- [ ] PostgreSQL configured and running
- [ ] Firewall rules configured
- [ ] SSL certificate installed (production)
- [ ] Backup directory created and tested
- [ ] License key obtained and ready

### ✅ Deployment
- [ ] API project published and running
- [ ] Desktop application deployed
- [ ] IIS/Web server configured
- [ ] Firewall rules active
- [ ] Background services installed
- [ ] Login tested with administrator account
- [ ] All modules accessible per role
- [ ] Backup functionality tested
- [ ] Report generation tested

### ✅ Post-Deployment
- [ ] Monitoring set up (Application Insights, Serilog)
- [ ] Log rotation configured
- [ ] Update procedure documented
- [ ] Support contact information posted
- [ ] User training completed
- [ ] SLA documented

## Configuration Files

### appsettings.json
Modify the following for production:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.EntityFrameworkCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Server=your-server-db;Port=5432;Database=MediCoreHMS;User Id=mediadmin;Password=your_strong_password;Timeout=60"
  },
  "JwtSettings": {
    "Key": "your_very_secret_key_minimum_32_characters",
    "Issuer": "MediCoreHMS",
    "Audience": "MediCoreHMS-Users"
  },
  "License": {
    "Path": "C:\ProgramData\MediCoreHMS\licenses.txt",
    "TrialDays": 30
  },
  "Backup": {
    "Path": "D:\Backups\MediCoreHMS",
    "Schedule": "Daily at 2:00 AM"
  }
}
```

### Web.config (IIS)
Ensure the following settings are in your Web.config:
```xml
<configuration>
  <system.web>
    <httpRuntime targetFramework="net10.0" />
    <compilation debug="false" />
  </system.web>
  <system.webServer>
    <security>
      <authentication>
        <windowsAuthentication enabled="true" />
        <anonymousAuthentication enabled="false" />
      </authentication>
    </security>
    <asp scriptErrorSentToBrowser="false" />
    <defaultDocument>
      <files>
        <add value="index.html" />
      </files>
    </defaultDocument>
    <rewrite>
      <rules>
        <rule name="Redirect to HTTPS" stopProcessing="true">
          <match url="^(.*)$" />
          <conditions>
            <add input="{HTTPS}" pattern="off" />
          </conditions>
          <action type="Redirect" url="https://{HTTP_HOST}{REQUEST_URI}" redirectType="SeeOther" />
        </rule>
      </rules>
    </rewrite>
  </system.webServer>
</configuration>
```

## Maintenance

### Regular Tasks
- **Daily**: Check backup status, review logs
- **Weekly**: Verify user accounts, review license expiry
- **Monthly**: Update NuGet packages, apply security patches
- **Quarterly**: Performance optimization, capacity planning
- **Annually**: License renewal, database optimization

### Monitoring
- Application Insights or Serilog for logging
- PostgreSQL performance monitoring
- Disk space monitoring
- Backup verification
- License expiry tracking

### Update Procedure
```bash
# Pull latest changes
git pull origin main

# Update packages
dotnet tool update --global dotnet-ef

# Rebuild and redeploy
dotnet build
dotnet publish -c Release -o /new/deployment/path

# Run migrations if needed
dotnet ef migrations update --project src/MediCore.Infrastructure/MediCore.Infrastructure.csproj

# Restart services
# (Windows: net restart W3SVC, systemctl restart medi* services)
```

## Rollback Procedure

### If Deployment Fails
1. Stop the application
2. Restore from last verified backup
3. `dotnet ef database update` to previous migration
4. Redeploy previous version
5. Investigate and fix issues
6. Redeploy fixed version

### Backup Verification
```bash
# Verify backup integrity
psql -U postgres -d MediCoreHMS -c "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema NOT IN ('pg_catalog', 'information_schema');"

# Check backup file
ls -la /backups/MediCoreHMS/
```

## Security Guidelines

### Password Policy
- Minimum 12 characters
- Mixed case (upper and lower)
- At least one number and one special character
- No dictionary words
- Change every 90 days

### Network Security
- Always use HTTPS in production
- Configure firewall to restrict access
- Use VPN for remote administration
- Regular security audits

### Data Protection
- Encrypt sensitive fields at rest
- Mask PII in logs
- Regular database backups
- Disaster recovery plan

## Compliance

### Healthcare Regulations
- HIPAA compliance considerations
- Data privacy protection
- Audit trail maintenance
- Record retention policies

### International Standards
- ISO 27001 information security
- GDPR data protection (if applicable)
- Local healthcare regulations

## Version History

### v1.0.0 (Current)
- Initial production release
- All 10 modules complete
- JWT authentication
- QuestPDF reporting
- WiX installer
- Full documentation

### Planned Features (v1.1+)
- HL7 FHIR integration
- Telemedicine module
- Mobile patient portal
- Advanced analytics dashboard
- Multi-tenant support
- FHIR API endpoints

---
**MediCore HMS v1.0.0 - Deployment Guide**
**Last Updated:** {DateTime.Now:yyyy-MM-dd}
**Documentation Path:** Documentation/DeploymentGuide.md
