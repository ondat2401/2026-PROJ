---
inclusion: auto
---

# Commit Message Convention

## Format

```
[TAG] Short description
```

## Tags

| Tag | Purpose | Example |
|-----|---------|---------|
| `[DEV]` | New feature, new logic | `[DEV] Add resize handle to overlays` |
| `[FIX]` | Bug fix, compile error fix, logic fix | `[FIX] Fix emoji icons not showing on Unity 2022` |
| `[ART]` | Asset changes: texture, sprite, animation, UI | `[ART] Update intro screen background` |
| `[AUDIO]` | Add/modify audio: BGM, SFX | `[AUDIO] Add button click SFX` |
| `[UI]` | UI layout changes, GUI prefab | `[UI] Redesign settings popup` |
| `[REFACTOR]` | Code refactor, no behavior change | `[REFACTOR] Extract resize logic to base class` |
| `[DOCS]` | Update README, comments, steering | `[DOCS] Add install instructions to README` |
| `[CONFIG]` | Config changes, settings, asmdef, package.json | `[CONFIG] Bump version to 1.2.0` |
| `[PERF]` | Performance optimization | `[PERF] Reduce GC allocation in EventBus` |
| `[CLEANUP]` | Remove unused code, unused files | `[CLEANUP] Remove deprecated scripts` |
| `[WIP]` | Work in progress, incomplete | `[WIP] Partial implementation of pool system` |

## Rules

- Always start commit message with `[TAG]`
- Keep description short, write in English
- No period at the end
- If commit involves multiple tags, use the primary tag (most significant change)
- When bumping UPM version, use format: `[CONFIG] vX.Y.Z: Short description`

## Examples

```
[DEV] Add close button and resize handle to all editor overlays
[FIX] Remove #if UNITY_EDITOR from Editor asmdef scripts
[CONFIG] v1.1.0: Bump playable-core version
[DOCS] Add UPM install order to README
[UI] Update GameConfigManager inspector layout
[REFACTOR] Move drag logic to shared OverlayDragHandle class
```
