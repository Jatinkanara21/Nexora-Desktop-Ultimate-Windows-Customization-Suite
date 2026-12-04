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

The workflow restores, builds, runs the portable-storage test project, publishes self-contained x64 output with native-library extraction, compiles the Inno Setup installer, creates the portable archive, checks package contents, installs and uninstalls the installer silently while verifying user settings are preserved, generates SHA-256 checksums, and uploads the four release files. Tag pushes matching v* publish a GitHub Release only after all preceding steps succeed. Manual workflow dispatch builds and uploads artifacts only.

## Current limitations

- ARM64 is intentionally not published until it has its own validated build and package test.
- The automated test project verifies that configuration and custom themes use the portable data root. The workflow also performs package-content and actual installer lifecycle smoke tests.
- Update checking, in-app update download/confirmation, transactional update rollback, and custom installer artwork are not implemented by this packaging phase.
- Optional Authenticode signing is supported by the workflow when `NEXORA_SIGNING_CERT_BASE64` and `NEXORA_SIGNING_CERT_PASSWORD` repository secrets contain a valid certificate and password. The current build is unsigned because no certificate was configured.
