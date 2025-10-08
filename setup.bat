@echo off
echo ============================================
echo Health & Diet Tracking System - Setup
echo ============================================
echo.

echo Step 1: Checking .NET Framework 4.8...
reg query "HKLM\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full" /v Release | find "528040" >nul
if %errorlevel% == 0 (
    echo [OK] .NET Framework 4.8 is installed
) else (
    echo [WARNING] .NET Framework 4.8 not found
    echo Please install from: https://dotnet.microsoft.com/download/dotnet-framework/net48
)
echo.

echo Step 2: Checking SQL Server LocalDB...
sqllocaldb info MSSQLLocalDB >nul 2>&1
if %errorlevel% == 0 (
    echo [OK] SQL Server LocalDB is installed
) else (
    echo [WARNING] SQL Server LocalDB not found
    echo Please install SQL Server Express or LocalDB
)
echo.

echo Step 3: Restoring NuGet packages...
if exist "packages" (
    echo [OK] Packages folder exists
) else (
    mkdir packages
    echo Created packages folder
)

echo.
echo Step 4: Required NuGet Packages
echo --------------------------------
echo Please install these packages in Visual Studio:
echo.
echo 1. EntityFramework (6.4.4)
echo 2. Newtonsoft.Json (13.0.3)
echo.
echo Command: Install-Package EntityFramework -Version 6.4.4
echo Command: Install-Package Newtonsoft.Json -Version 13.0.3
echo.

echo Step 5: DevExpress Installation
echo --------------------------------
echo DevExpress WinForms controls required (v21.1+)
echo Download from: https://www.devexpress.com/
echo.

echo ============================================
echo Setup Check Complete!
echo ============================================
echo.
echo Next Steps:
echo 1. Open solution in Visual Studio
echo 2. Install NuGet packages (see above)
echo 3. Ensure DevExpress is installed
echo 4. Build solution (Ctrl+Shift+B)
echo 5. Run application (F5)
echo.
echo Default Login: demo / demo123
echo.
pause
