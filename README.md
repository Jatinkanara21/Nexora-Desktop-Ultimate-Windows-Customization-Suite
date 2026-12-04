# NEXORA OS

A native Windows 11 desktop personalization suite built with C# and WPF.

**Current status: Phases 1–9 implementation modules.**

## Implemented
- WPF dashboard with Quick Setup and Custom Setup.
- Versioned JSON theme engine with nine built-in profiles, plus custom theme JSON import/export.
- Reversible current-user Windows dark/light, transparency, taskbar alignment, and File Explorer preferences (file extensions, hidden files, default opening location, compact view).
- Generated Nexora wallpaper and custom PNG/JPG/JPEG/BMP wallpaper selection.
- Persistent wallpaper playlist with timed slideshow controls.
- Native Dynamic Island overlay with live local clock and date.
- Bottom dock with working Explorer, Notepad, Windows Settings, and default-browser launchers.
- Add custom `.exe` application shortcuts from the dashboard; shortcuts are persisted and can be removed from the dock context menu.
- Drag-and-drop reordering of custom dock shortcuts; order is persisted in the NEXORA configuration.
- Local system overview widget: clock, date, OS version, logical processor count, and uptime.
- Portable `.nexora` backup export/import for configuration and original settings snapshot.

## Not implemented yet
Media-session integration, battery and notification indicators, dock auto-hide and multi-monitor dock placement, per-monitor wallpapers, additional version-aware taskbar/Start/Explorer settings, privacy-controlled notification and clipboard tools, full visual theme editor and live preview, installer/uninstaller, signing, accessibility, and release hardening remain future phases.

## Build
Requires Windows 11 and .NET 8 SDK. Run `dotnet restore .\\Nexora-OS.sln` then `dotnet build .\\Nexora-OS.sln -c Release`.

## Data storage
Configuration and original snapshot are stored under `%AppData%\\NexoraOS`. Generated wallpapers are stored under `%LocalAppData%\\NexoraOS\\wallpapers`. Backup archives are saved to a location selected by the user.

## Safety
- No protected Windows files are patched or replaced.
- No hidden PowerShell or arbitrary command execution.
- No Windows Defender, security, or Windows Update settings are modified.
- No administrator elevation is requested.
- Windows appearance changes are limited to the current user.
- Backup import loads settings but does not automatically apply registry changes.

Some Windows preferences may require Explorer refresh or sign-out. NEXORA overlays are ordinary application windows, not replacements for protected Windows shell components.

GitHub Actions validates JSON profiles, builds on Windows, publishes a self-contained win-x64 app, and uploads it as a workflow artifact.
