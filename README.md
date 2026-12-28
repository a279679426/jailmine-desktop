# WinForms 管理系统课程项目 / jailmine-desktop

简体中文 · [English](README.en.md)

**用 C#、WinForms 和 SQLite 演示多角色管理、积分与日志导出。**

WinForms coursework example for management with SQLite.

以虚构账号和样例记录体验桌面数据库应用的工作流程。

## 项目入口

[JailMineSystem](JailMineSystem)

## 当前范围

交接记录验证过 .NET 构建，界面和数据库流程需在 Windows 复核。

---

<!-- catalog-intro-end -->
## JailMine Desktop · WinForms 管理系统课程项目

用 C#、WinForms 和 SQLite 实现多角色管理、积分记录、消费登记与日志导出。

A Windows desktop coursework example combining WinForms, SQLite and spreadsheet export.

## 在 Windows 构建

安装 .NET 6 SDK 和 Windows 桌面开发组件，或使用 Visual Studio 打开 [解决方案](JailMineSystem.sln)。

```powershell
dotnet build JailMineSystem.sln
dotnet run --project JailMineSystem/JailMineSystem.csproj
```

数据库初始化逻辑在 [DatabaseManager.cs](JailMineSystem/Utils/DatabaseManager.cs)。界面在 [Views](JailMineSystem/Views/)。本版本不附带历史数据库、备份、身份资料、徽标和编译文件。

仅供课程演示。原实现包含固定演示账户、明文口令处理及本地记忆登录逻辑，不能用于管理真实人员。编译通过后仍需验证首次初始化、权限和导出流程。
