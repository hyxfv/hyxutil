# Windows Utility

A free Windows utility designed to provide useful system tweaks, optimizations, and advanced fixes in one place.

## ⚠️ Disclaimer

**Please read before using this tool.**

Some features and tweaks included in this utility are advanced and may modify important Windows settings, services, system configurations, or other components.

Although these options are provided for optimization and customization purposes, applying certain tweaks incorrectly or without understanding their effects may cause unexpected behavior, system instability, software compatibility issues, or other problems with your PC.

- Use advanced tweaks at your own risk.
- Make sure you understand what a tweak does before applying it.
- Create a system restore point or backup before making significant system changes.
- I am not responsible for any damage, data loss, system errors, instability, or other issues that may occur from using this tool or applying its tweaks.

By using this utility, you acknowledge that you are responsible for the changes you make to your system.

## 💚 Free to Use

This utility is **completely free**. There are no paid features, subscriptions, or hidden costs. It is provided for personal use and to help users manage and customize their Windows experience.

If you find it useful, feel free to share it with others!

---

## Requirements

- Windows 10/11 (64-bit)
- .NET 10 SDK to build from source
- [Microsoft Edge WebView2 Runtime](https://developer.microsoft.com/en-us/microsoft-edge/webview2/) ([Microsoft Store](https://apps.microsoft.com/detail/9pldp3t1w965)) to display the interface

## Build and run

Run these commands from the repository root:

```powershell
dotnet restore .\src\hyxutil.App\hyxutil.App.csproj
dotnet build .\src\hyxutil.App\hyxutil.App.csproj --verbosity minimal
dotnet run --project .\src\hyxutil.App\hyxutil.App.csproj
```

This is a Windows GUI application (`WinExe`), so it does not keep a console window open. A successful `dotnet run` should open the hyxutil window. The WPF project explicitly embeds `app.ico` as a Resource (separate from the executable icon setting) so the window icon can be resolved at runtime.

If startup fails, the application displays an error screen or dialog and writes details to:

`%LOCALAPPDATA%\hyxutil\Logs\startup.log`

## Notes

Some features require Administrator privileges. Review each operation before applying system changes.

## Third-Party Notices

This Utility may use, integrate with, reference, or provide access to third-party tools and software to offer additional functionality.

The following projects are developed and maintained by their respective authors. They are not owned by, affiliated with, or endorsed by this project unless explicitly stated otherwise.

Third-Party Projects

Autoruns — Microsoft Sysinternals

LatencyMon — Resplendence Software Projects

MSI Mode Utility — Third-party utility

NVCleanstall — TechPowerUp

Ownership and Licensing

All third-party names, trademarks, logos, and software remain the property of their respective owners.

This Utility does not claim ownership of any third-party software listed above. Their respective licenses, copyrights, and terms of use continue to apply.
