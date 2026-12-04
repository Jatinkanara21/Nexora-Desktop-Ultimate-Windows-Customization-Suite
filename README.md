# NEXORA OS

A native Windows 11 desktop personalization suite built with C# and WPF.

**Current status: Phases 1–10 implemented, including a verified Windows x64 installer and portable package build.**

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
- Windows x64 self-contained apphost, Inno Setup installer/uninstaller, and isolated portable ZIP distribution.

## Not implemented yet
Media-session integration, battery and notification indicators, dock auto-hide and multi-monitor dock placement, per-monitor wallpapers, additional version-aware taskbar/Start/Explorer settings, privacy-controlled notification and clipboard tools, full visual theme editor and live preview, media-session integration, accessibility, and the in-app update/rollback system remain future phases.

## Build
Requires Windows 11 and .NET 8 SDK. Run `dotnet restore .\\Nexora-OS.sln` then `dotnet build .\\Nexora-OS.sln -c Release`.

## Data storage
Installed configuration and original snapshots are stored under `%AppData%\\NexoraOS`. Installed generated wallpapers are stored under `%LocalAppData%\\NexoraOS\\wallpapers`. Portable configuration, themes, backups, and generated wallpapers are stored beside the portable executable under `PortableData`.

## Safety
- No protected Windows files are patched or replaced.
- No hidden PowerShell or arbitrary command execution.
- No Windows Defender, security, or Windows Update settings are modified.
- No administrator elevation is requested.
- Windows appearance changes are limited to the current user.
- Backup import loads settings but does not automatically apply registry changes.

Some Windows preferences may require Explorer refresh or sign-out. NEXORA overlays are ordinary application windows, not replacements for protected Windows shell components.

GitHub Actions validates JSON profiles, builds on Windows, publishes a self-contained win-x64 app, and uploads it as a workflow artifact.


## Windows distribution

The Windows release workflow is defined in `.github/workflows/windows-release.yml`. It builds a self-contained .NET 8 x64 application, packages a per-user Inno Setup installer, creates a portable ZIP, performs package smoke checks, and uploads the outputs. A GitHub Release is created only for a version tag (`v*`). Manual workflow dispatch builds and uploads artifacts without publishing a release.

Expected release assets:
- `NexoraOS-Setup-x64.exe` — per-user installer, Start menu shortcut, optional desktop shortcut, optional sign-in startup, and standard uninstaller.
- `NexoraOS-Portable-x64.zip` — no-install distribution with `NexoraOS-Portable.exe` and a `PortableData` folder.
- `NexoraOS-Checksums.txt` and `NexoraOS-Release-Notes.md`.

The installed application stores settings in `%AppData%\NexoraOS`. The portable executable stores configuration, custom themes, backups, and generated wallpaper data in `PortableData` beside the executable. Portable mode does not automatically apply Windows changes; the user must explicitly choose Apply in the dashboard.

The installer is per-user and does not request administrator elevation. Uninstall removes the installed application and shortcuts but intentionally preserves user configuration and original-settings snapshots. Optional Authenticode signing and signature verification are supported when the GitHub Actions secrets `NEXORA_SIGNING_CERT_BASE64` and `NEXORA_SIGNING_CERT_PASSWORD` are configured. This build had no signing certificate configured and is unsigned.

**Build verification:** GitHub Actions run `47270536725` passed on Windows: .NET build, portable-storage tests, self-contained publish, Inno Setup compilation, portable ZIP checks, and silent installer install/uninstall with user-configuration preservation. The resulting workflow artifact is available from [this run](https://github.com/Jatinkanara21/Nexora-Desktop-Ultimate-Windows-Customization-Suite/actions/runs/47270536725). A GitHub Release page asset is created after the `v*` tag is pushed.
