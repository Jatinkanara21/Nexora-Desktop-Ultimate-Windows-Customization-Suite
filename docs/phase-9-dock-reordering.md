# Phase 9 — Custom dock reordering

## Included
- Drag a custom application shortcut onto another custom shortcut to change its order.
- The updated order is written through the existing NEXORA configuration save callback.
- Existing built-in launchers remain fixed at the beginning of the dock.
- Existing custom shortcut validation and remove-shortcut context menu remain unchanged.

## Interaction
1. Open the NEXORA dock.
2. Press and hold a custom application shortcut.
3. Drag it over another custom application shortcut.
4. Release to place it at the target shortcut's position.

## Scope and safety
- Reordering is limited to custom shortcuts; built-in launchers cannot be moved.
- The feature does not change executable paths or launch behavior.
- No registry changes, elevated privileges, shell patching, or background command execution are introduced.
