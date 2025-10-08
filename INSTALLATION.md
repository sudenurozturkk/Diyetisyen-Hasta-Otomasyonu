# Health & Diet Tracking System - Installation Guide

## Quick Start

### 1. Install Required NuGet Packages

Run these commands in Package Manager Console:

```powershell
Install-Package EntityFramework -Version 6.4.4
Install-Package Newtonsoft.Json -Version 13.0.3
```

Or add to packages.config:
```xml
<package id="EntityFramework" version="6.4.4" targetFramework="net48" />
<package id="Newtonsoft.Json" version="13.0.3" targetFramework="net48" />
```

### 2. DevExpress Installation

**Option A: If you have DevExpress installed:**
- The project will automatically reference DevExpress assemblies
- Required version: 21.1 or higher

**Option B: If you DON'T have DevExpress:**
1. Download from: https://www.devexpress.com/products/net/controls/winforms/
2. Install DevExpress WinForms components
3. Rebuild the solution

### 3. Project Structure Setup

Since we're working with a single project, you need to organize folders:

```
KafeOtomasyonu/
??? Models/
?   ??? Entities/          (Copy all entity files here)
??? DAL/
?   ??? Repositories/      (Copy repository files here)
?   ??? Seed/              (Copy seeder file here)
??? BLL/
?   ??? Services/          (Copy service files here)
??? Forms/                 (Copy all form files here)
```

### 4. Database Setup

The database will be created automatically on first run.

**Connection String** (in App.config):
```xml
<add name="HealthDietDB" 
     connectionString="Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\HealthDietDB.mdf;Integrated Security=True"
     providerName="System.Data.SqlClient" />
```

### 5. Build and Run

1. Clean solution: `Build ? Clean Solution`
2. Rebuild: `Build ? Rebuild Solution`
3. Press F5 to run

### 6. Login

Default credentials:
- **User**: demo / demo123
- **Admin**: admin / admin123

---

## Manual File Organization

If the files were created in separate folders, copy them to KafeOtomasyonu project:

### Copy Entity Models
```
Source: HealthDietAutomation.Models/Entities/*.cs
Destination: KafeOtomasyonu/Models/Entities/
```

### Copy DAL Files
```
Source: HealthDietAutomation.DAL/**/*.cs
Destination: KafeOtomasyonu/DAL/
```

### Copy BLL Files
```
Source: HealthDietAutomation.BLL/**/*.cs
Destination: KafeOtomasyonu/BLL/
```

### Copy UI Forms
```
Source: HealthDietAutomation.UI/Forms/*.cs
Destination: KafeOtomasyonu/Forms/
```

---

## Verify Installation

Check these items:
- [ ] EntityFramework package installed
- [ ] Newtonsoft.Json package installed
- [ ] DevExpress references added
- [ ] App.config has connection string and entityFramework section
- [ ] All using statements resolve (no red underlines)
- [ ] Build succeeds with 0 errors

---

## Common Issues

### Issue: DevExpress assemblies not found
**Solution**: Install DevExpress or use alternative controls

### Issue: EntityFramework errors
**Solution**: 
```powershell
Update-Package EntityFramework -Reinstall
```

### Issue: Database creation fails
**Solution**: 
- Ensure SQL Server LocalDB is installed
- Change connection string to use SQL Server Express

---

## Alternative: Create Class Library Projects

For better organization, create separate class library projects:

1. **Create HealthDietAutomation.Models** (Class Library .NET Framework 4.8)
2. **Create HealthDietAutomation.DAL** (Class Library .NET Framework 4.8)
3. **Create HealthDietAutomation.BLL** (Class Library .NET Framework 4.8)
4. **Rename KafeOtomasyonu to HealthDietAutomation.UI**
5. **Add project references**:
   - UI ? BLL ? DAL ? Models

This provides better separation of concerns.

---

## Contact & Support

For issues or questions about the implementation, review the README.md file for detailed documentation.
