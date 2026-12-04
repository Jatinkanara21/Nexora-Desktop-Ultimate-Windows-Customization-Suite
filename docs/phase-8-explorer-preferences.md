# Phase 8 — Supported File Explorer preferences

## Implemented
- Show or hide known file extensions in File Explorer.
- Show or hide hidden files.
- Choose This PC or Quick Access as the File Explorer start location.
- Enable or disable compact view.
- Capture each current-user registry preference before the first NEXORA apply and restore the saved values through the existing restore workflow.

## Safety and compatibility
- Uses only documented/current-user Explorer Advanced registry preference values; no protected files or shell binaries are patched.
- Changes may require closing and reopening File Explorer or restarting Explorer to become visible.
- These preferences are stored under the current user's Explorer Advanced key; they do not affect other Windows accounts.
