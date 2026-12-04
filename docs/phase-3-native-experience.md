# Phase 3 — Native desktop overlays and portable backup

## Implemented in this phase
- Native WPF Dynamic Island overlay with a live local clock and date.
- Native WPF bottom dock overlay with working shortcuts for Explorer, Notepad, Windows Settings, and the default browser.
- Portable NEXORA backup archive containing the active JSON configuration and the original Windows-settings snapshot when available.
- Backup import validates schema and rejects unsafe archive paths before reading configuration.

## Scope and limitations
The overlays are ordinary NEXORA windows, not replacements for the protected Windows taskbar or notification center. The Dynamic Island currently displays local time/date and a desktop-ready indicator; media-session, battery, and notification integrations are not claimed. The dock currently has four built-in launchers; custom shortcut editing is a later module.

## Safety
No protected shell files are modified. Launchers call known Windows applications or the default browser directly; no arbitrary command strings are accepted. Backup import reads the archive and returns data to the caller; it does not silently apply Windows registry settings.
