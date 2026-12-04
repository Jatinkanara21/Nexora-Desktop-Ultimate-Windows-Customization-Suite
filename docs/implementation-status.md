# NEXORA OS — Implementation status

Native Windows 11 desktop customization suite built with C# and WPF.

## Implemented
- Phase 1: WPF application foundation, Quick Setup/Custom Setup, JSON configuration, reversible current-user appearance settings, generated wallpaper, and restore snapshot.
- Phase 2: versioned theme engine and nine built-in desktop profiles.
- Phase 3: native Dynamic Island clock/date overlay, bottom dock with Explorer/Notepad/Settings/browser launchers, and portable `.nexora` backup export/import.
- Phase 4: local system overview widget (clock, date, OS version, processor count, uptime) and user-selected wallpaper images.

## Not implemented yet
- Media-session integration, battery/notification indicators, and media controls in Dynamic Island.
- Custom dock shortcut editor, drag/reorder, auto-hide, and multi-monitor support.
- Wallpaper playlists, scheduling, and per-monitor wallpapers.
- More version-aware taskbar, Start, and Explorer settings.
- Privacy-controlled notification history and clipboard tools.
- Full visual theme editor, live preview, installer/uninstaller, signing, accessibility testing, and release hardening.

## Build
Requires Windows 11 and .NET 8 SDK. Build with `dotnet restore .\Nexora-OS.sln` followed by `dotnet build .\Nexora-OS.sln -c Release`.

## Safety
All Windows appearance changes are current-user settings. No protected Windows files are patched, no administrator elevation is requested, and backup import does not automatically apply registry settings. Dock launchers are fixed known targets rather than arbitrary command execution.

GitHub Actions validates profile JSON, builds on Windows, publishes a self-contained win-x64 application, and uploads the output as a workflow artifact.