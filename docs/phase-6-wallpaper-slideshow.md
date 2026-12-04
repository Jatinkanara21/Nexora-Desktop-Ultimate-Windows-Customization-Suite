# Phase 6 — Wallpaper playlists and slideshow

## Implemented
- Add multiple local PNG, JPG, JPEG, or BMP images to a persistent wallpaper playlist.
- Start and stop a timed slideshow from the dashboard.
- Default change interval is 30 minutes; the stored interval is clamped to a safe range of 1–1440 minutes.
- The slideshow applies wallpapers through the Windows current-user personalization API and saves the active image path.
- Missing playlist files are skipped; if no valid images remain, the slideshow stops.

## Limitations
- This is a single-display wallpaper slideshow.
- Per-monitor wallpaper assignment, schedule windows (for example, daytime/nighttime), and folder watching are not implemented in this phase.
- The app must remain running for the in-app timer to change the wallpaper.
