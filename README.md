# JailMine · 桌面管理系统

**简体中文** · [English](README.en.md) · [项目详情](https://a279679426.github.io/jailmine-desktop.html)

## 怎么用 C# WinForms 和 SQLite 做多角色积分管理？

用 C#、WinForms 和 SQLite 演示多角色桌面应用，从积分登记、消费记录到表格导出。

## 快速开始

在 Windows 上准备 .NET 6 SDK 和桌面开发组件。也可以用 Visual Studio 打开解决方案。

```powershell
dotnet build JailMineSystem.sln
dotnet run --project JailMineSystem/JailMineSystem.csproj
```

使用虚构记录验证数据库初始化，再用不同演示角色检查菜单权限和导出字段。

## 使用说明

已解析项目文件并确认目标为 net6.0-windows。尚未在 Windows 中构建或操作数据库。

项目包含固定演示账号、明文口令处理及记忆登录逻辑，仅供隔离环境中的课程练习。请勿录入真实身份信息。

## 相关文件

[JailMineSystem.sln](JailMineSystem.sln) · [JailMineSystem/Utils/DatabaseManager.cs](JailMineSystem/Utils/DatabaseManager.cs) · [JailMineSystem/Utils/LogExporter.cs](JailMineSystem/Utils/LogExporter.cs) · [JailMineSystem/Views](JailMineSystem/Views)
