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

### Standards Compliance
- Naming convention correct (PascalCase, camelCase, I prefix)
- Code organization in correct order (#region, lifecycle order)
- Uses `SDebug` instead of `Debug.Log`
- Debug code wrapped in `#if UNITY_EDITOR`

### Architecture
- Correct layer (Manager/Core/GUI/Utility)
- Uses existing framework (EventBus, Singleton, GUIBase...)
- No God Object, no Singleton abuse
- SOLID principles

### Performance
- No allocations in Update/FixedUpdate
- Cached WaitForSeconds, component references
- DOTween: kill before creating new
- Object pooling for frequent create/destroy

### Luna Compatibility (if Luna code)
- C# 6.0 compatible
- No unsupported features

3. Output: list issues by severity (🔴 Critical, 🟡 Warning, 🟢 Suggestion)
