---
inclusion: always
---

# Unity Project — Coding Standards

## Language & Framework
- Unity Engine + C#
- DOTween for animation/tween
- TextMesh Pro for UI text
- No namespaces (current project convention)

## Naming Convention
- Class/Interface: PascalCase (`CoreManager`, `ICore`)
- Interface prefix: `I`
- Public method: PascalCase
- Private field: camelCase (`clipDict`, `sfxPool`)
- SerializeField private: camelCase + `[SerializeField]`
- Constant/Static: PascalCase
- Enum: PascalCase for both name and values
- Generic type: single letter `T`

## Code Organization
- Use `#region` for large classes
- Order:
  1. Serialized Fields (with `[Header]`)
  2. Private Fields
  3. Unity Lifecycle (Awake, Start, Update...)
  4. Public Methods
  5. Private Methods
  6. Debug/Editor code inside `#if UNITY_EDITOR`

## Debug & Logging
- Use `SDebug.Log/LogWarning/LogError` (not `Debug.Log` directly)
- Format: `[ClassName] Message`
- Debug code: `#if UNITY_EDITOR` or `[Conditional("UNITY_EDITOR")]`
- Editor debug: `[ContextMenu("...")]`

## Null Safety
- Always check null before operations: `if (go == null) return;`
- Null-conditional: `callback?.Invoke()`
- Use `TryGetValue` instead of `ContainsKey` + access

## Performance
- Cache `WaitForSeconds`
- Object pooling for frequent create/destroy
- `List<T>` with capacity hint
- `for` instead of `foreach` in Update/FixedUpdate
- `SetActiveSafe` to avoid redundant `SetActive` calls

## Extension Methods
- Place in static class (`MegaExtension.cs`)
- Always check null at method start
- Provide default parameters for animation (time, ease)

## DOTween
- Kill old tween before creating new: `tween?.Kill()`
- Use `SetEase()` on every tween
- Use `OnComplete()` for callbacks
- Defaults: `Ease.OutBack` (scale), `Ease.Linear` (fade)
