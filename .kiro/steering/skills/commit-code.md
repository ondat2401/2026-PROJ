---
inclusion: manual
---

# Skill: Commit Code

## Workflow
1. Check `git status` to see changed files
2. Brief diff review
3. Create commit message following project convention
4. Stage related files → commit

## Commit Message Format
```
[TAG] Short description
```

## Tags
| Tag | Purpose |
|-----|---------|
| `[DEV]` | New feature, new logic |
| `[FIX]` | Bug fix, compile error fix |
| `[ART]` | Asset changes: texture, model, animation |
| `[AUDIO]` | Add/modify audio: BGM, SFX, ambience |
| `[UI]` | UI layout changes, GUI prefab |
| `[REFACTOR]` | Code refactor, no behavior change |
| `[DOCS]` | Update README, comments, steering |
| `[CONFIG]` | Config changes, settings, package.json |
| `[PERF]` | Performance optimization |
| `[CLEANUP]` | Remove unused code/files |
| `[WIP]` | Work in progress, incomplete |

## Examples
```
[DEV] Add PlayerCore with FPS movement and camera
[DEV] Implement tension system in HorrorCore
[FIX] Fix enemy NavMesh pathfinding on stairs
[ART] Add basement environment materials
[AUDIO] Add ambient horror loops and stingers
[UI] Add HUD screen with health and stamina bars
[REFACTOR] Extract AI detection into separate component
[CONFIG] Add HDRP volume profiles for horror atmosphere
```

## Rules
- Each commit contains only 1 logical change
- Never commit `.meta` files alone (always with their source file)
- Do not commit debug/test code
- Keep description short, English only
- No period at the end
