# JailMine Desktop

[简体中文](README.md) · **English**

A C# and WinForms coursework application for role-based screens, point balances, spending records and spreadsheet exports backed by SQLite.

## Quick start

On Windows install the .NET 6 SDK and desktop development tools, or open the solution in Visual Studio.

```powershell
dotnet build JailMineSystem.sln
dotnet run --project JailMineSystem/JailMineSystem.csproj
```

Use fictional records to check database initialization. Compare visible menus across demo roles and inspect exported columns.

## Usage notes

The example includes fixed demo accounts, plaintext password handling and remembered logins. Use an isolated classroom environment and fictional identities only.

## Files and resources

[JailMineSystem.sln](JailMineSystem.sln) · [JailMineSystem/Utils/DatabaseManager.cs](JailMineSystem/Utils/DatabaseManager.cs) · [JailMineSystem/Utils/LogExporter.cs](JailMineSystem/Utils/LogExporter.cs) · [JailMineSystem/Views](JailMineSystem/Views)
