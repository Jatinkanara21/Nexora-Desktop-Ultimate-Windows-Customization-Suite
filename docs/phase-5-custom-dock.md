# Phase 5 — Custom dock shortcuts

## Implemented
- Add a custom Windows application shortcut by selecting an existing .exe file through the standard Windows file picker.
- Save shortcut display name and absolute target path in the NEXORA desktop configuration.
- Render custom shortcuts alongside the built-in Explorer, Notepad, Settings, and browser launchers.
- Remove custom entries from the dock button context menu; changes are saved to the local configuration.
- Reject duplicate paths and validate that a selected target still exists and has an .exe extension before launch.

## Safety and limitations
- NEXORA does not accept arbitrary shell commands or command-line arguments for dock shortcuts.
- Custom application shortcuts are selected through a file picker and launched with shell execution of that exact existing executable path.
- This phase does not yet include drag-to-reorder, custom icons, auto-hide, or multi-monitor positioning.
