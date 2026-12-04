# Phase 10 — Windows installer and portable packaging

## Distribution design

- Framework: .NET 8 WPF, self-contained Windows x64.
- Installer: Inno Setup 6, per-user installation under LocalAppData; no elevation.
- Portable: the same self-contained apphost copied as NexoraOS-Portable.exe.
- Installed data: %AppData%\NexoraOS.
- Portable data: PortableData beside NexoraOS-Portable.exe, selected before the WPF main window is created.
- Custom themes, configuration, original-settings snapshots, and generated wallpaper data all use the selected data root.

## Installer behavior

The wizard provides the standard Inno Setup welcome, license, destination, progress, and completion pages. It installs a Start menu shortcut and offers checkboxes for a desktop shortcut, sign-in startup, and launch after installation. Startup is a current-user Run key and can be removed by the uninstaller. Installation is current-user only and does not request administrator rights.

## Safety and data retention

The installer does not disable Defender, bypass SmartScreen, modify protected Windows files, or invoke hidden commands. The application applies Windows appearance preferences only after the user explicitly invokes Apply. The uninstaller removes application files and shortcuts but leaves user settings and restore snapshots in place so reinstalling does not destroy user data. Use the dashboard's Restore control to restore settings captured before NEXORA's first Apply operation.

## Build and release

The workflow restores, builds, checks for dedicated test projects, publishes self-contained x64 output with native-library extraction, compiles the Inno Setup installer, creates the portable archive, runs package smoke checks, generates SHA-256 checksums, and uploads the four release files. Tag pushes matching v* publish a GitHub Release only after all preceding steps succeed. Manual workflow dispatch defaults to artifact-only and requires explicit release selection.

## Current limitations

- ARM64 is intentionally not published until it has its own validated build and package test.
- The current repository has no dedicated automated test project. The workflow reports that fact and runs mandatory package smoke checks; it does not misrepresent those checks as unit tests.
- Update checking, in-app update download/confirmation, transactional update rollback, custom installer artwork, and code signing are not implemented by this packaging phase.
- No signature is claimed. Configure a trusted code-signing certificate and add signing plus signature-verification steps before claiming signed releases.
