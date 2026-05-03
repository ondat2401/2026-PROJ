---
inclusion: manual
---

# Skill: Review Code

## Workflow
1. Read file/diff to review
2. Check against criteria:

### Correctness
- Logic is correct, no hidden bugs
- Null safety (null checks, `?.`, `TryGetValue`)
- Edge cases handled
- State machine transitions are valid (no impossible states)

### Standards Compliance
- Naming convention correct (PascalCase, camelCase, I prefix)
- Code organization in correct order (#region, lifecycle order)
- Uses `SDebug` instead of `Debug.Log`
- Debug code wrapped in `#if UNITY_EDITOR`
- Event structs follow `XxxEvent` naming
- Configs follow `XxxConfig` naming

### Architecture
- Correct layer (Manager/Core/GUI/Utility) per architecture.md
- Uses existing framework (EventBus, Singleton, GUIBase, ObjectPoolManager...)
- No God Object, no Singleton abuse
- SOLID principles
- Communication via EventBus (not direct references between systems)
- ICore implementations registered with CoreManager

### Performance
- No allocations in Update/FixedUpdate (new, string concat, LINQ)
- Cached WaitForSeconds, component references, Transform
- DOTween: kill before creating new
- Object pooling for frequent create/destroy
- Physics: RaycastNonAlloc, OverlapSphereNonAlloc
- AI: staggered updates, LOD for distant enemies

### HDRP Specific
- Volume profiles used correctly (not modifying global settings)
- Light count reasonable per view
- Shadow settings appropriate
- Post-processing effects controlled via Volume weight

### Horror Game Specific
- Scare events integrate with tension system
- Audio atmosphere matches visual atmosphere
- Player feedback is diegetic where possible
- Save/load handles all relevant state

3. Output: list issues by severity (🔴 Critical, 🟡 Warning, 🟢 Suggestion)
