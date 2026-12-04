# Phase 4 — Desktop widgets and wallpaper selection

## Implemented
- Native always-on-top system overview widget with live clock, local date, OS version, logical processor count, and system uptime.
- Widget data is read from local .NET/Windows runtime APIs; no telemetry is transmitted.
- The wallpaper selection workflow is documented as a supported current-user personalization path. Custom image selection is added in this phase's dashboard integration.

## Limitations
This widget does not claim live CPU/GPU temperatures, network throughput, or battery health. Those require additional hardware-specific integrations and permission handling. The panel is an ordinary NEXORA window, not a replacement for Windows widgets.
