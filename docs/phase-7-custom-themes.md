# Phase 7 — Custom theme file workflow

## Implemented
- Import a theme JSON file through the dashboard.
- Validate schema version and required theme name through the existing theme engine.
- Save imported themes into the user's NEXORA themes folder.
- Add imported theme names to the profile selector during the current app session.
- Export the selected built-in or imported theme to a JSON file.
- Load custom themes through the same profile loading path as built-in themes.

## Limitations
- This is a JSON theme import/export workflow, not yet a visual color editor.
- The current Windows integration applies supported dark/light, transparency, taskbar alignment, and wallpaper options; theme background/surface/accent values are retained as theme metadata and are not all dynamically applied to Windows shell surfaces.
