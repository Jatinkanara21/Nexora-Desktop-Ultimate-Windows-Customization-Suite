# NEXORA OS

A native Windows 11 desktop personalization platform built with C# and WPF.

**Status: Phase 1 foundation.** This release provides a native dashboard, Quick Setup and Custom Setup, JSON configuration, a generated dark-blue wallpaper, supported current-user Windows appearance preferences, and a captured restore snapshot. Dock, Dynamic Island, widgets, media controls and advanced shell modules are planned, not implemented.

## Requirements
- Windows 11
- .NET 8 SDK
- Visual Studio 2022 with .NET desktop development, or .NET CLI

## Build and run
~~~powershell
dotnet restore .\Nexora-OS.sln
dotnet build .\Nexora-OS.sln -c Release
dotnet run --project .\src\Nexora.App\Nexora.App.csproj
~~~

## First run
1. Launch NEXORA.
2. Choose Quick Setup for the recommended Apple Glass foundation, or edit the switches and choose Custom Setup.
3. NEXORA captures the current-user settings before applying changes.
4. Choose Restore original Windows to return the captured values.

Configuration and the original snapshot are stored under %AppData%\NexoraOS. The generated wallpaper is stored under %LocalAppData%\NexoraOS\wallpapers.

## Implemented
- Native WPF dashboard and first-run setup surface
- Quick Setup and Custom Setup
- JSON configuration persistence
- Original-settings snapshot and restore
- Windows dark/light preference
- Windows transparency preference
- Taskbar alignment preference
- Generated 2560×1440 blue abstract wallpaper

All changes are per-user and do not require administrator privileges. Sign-out or shell refresh may be needed for some preferences.

## Not implemented yet
Dynamic Island, dock, widgets, live media controls, notification history, video wallpaper, custom Start menu and custom Explorer surfaces are roadmap modules. Windows does not expose supported APIs to replace every shell surface. Optional integrations such as Windhawk must be installed and approved separately.

## Safety
- No protected Windows files are replaced.
- No hidden PowerShell or command execution.
- No security, Defender or Windows Update settings are modified.
- No administrator elevation is requested.
- Restore uses the values captured before the first NEXORA apply.

The original snapshot is retained and is not overwritten by later profile applies. Windows appearance changes made outside NEXORA after that initial capture are not included in the snapshot.

## Roadmap
1. Foundation and reversible first-run setup
2. Profile/theme editor and preview
3. Native Dynamic Island and media session integration
4. Dock and app launcher
5. Widgets and system monitoring
6. Wallpaper playlists and multi-monitor support
7. Supported taskbar, Start and Explorer preferences
8. Notifications and clipboard module
9. Backup/restore manager and profile switching
10. Installer, tests, performance and release hardening
