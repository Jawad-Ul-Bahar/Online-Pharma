@echo off
setlocal
cd /d %~dp0
echo InnovaMedix Pharmora - local demo run
echo Requires: .NET SDK 8.0.428 (or any 8.0.x SDK) - https://dotnet.microsoft.com/download/dotnet/8.0
where dotnet >nul 2>nul
if errorlevel 1 (
  echo ERROR: dotnet was not found. Install the .NET 8 SDK first, then double-click run.bat again.
  pause
  exit /b 1
)
set Database__Provider=Sqlite
set Demo__AdminEmail=admin@innovamedix.local
set Demo__AdminPassword=admin123
set ASPNETCORE_ENVIRONMENT=Development
echo Restoring packages and starting at http://localhost:5080
echo Demo admin (local only): admin@innovamedix.local / admin123
echo Press Ctrl+C to stop.
dotnet run --project Project.csproj --urls http://localhost:5080
pause
