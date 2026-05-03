---
inclusion: always
---

# Unity Project — Coding Standards

## Language & Framework
- **Unity 6** (6000.x) + C# + HDRP (High Definition Render Pipeline)
- DOTween for animation/tween
- TextMesh Pro for UI text
- Unity Input System (new) for input handling
- No namespaces (current project convention)
- Chú ý Unity 6 API: `FindFirstObjectByType` thay cho `FindObjectOfType`, `FindObjectsByType` thay cho `FindObjectsOfType`

## Naming Convention
- Class/Interface: PascalCase (`CoreManager`, `ICore`)
- Interface prefix: `I`
- Public method: PascalCase
- Private field: camelCase (`clipDict`, `sfxPool`)
- SerializeField private: camelCase + `[SerializeField]`
- Constant/Static: PascalCase
- Enum: PascalCase for both name and values
- Generic type: single letter `T`
- Event struct: PascalCase + `Event` suffix (`PlayerDiedEvent`, `TensionChangedEvent`)
- State enum: PascalCase + `State` suffix (`GameState`, `AIState`, `PlayerState`)
- Config SO: PascalCase + `Config` suffix (`PlayerConfig`, `HorrorConfig`)

## Code Organization
- Use `#region` for large classes
- Order:
  1. Serialized Fields (with `[Header]`)
  2. Private Fields
  3. Properties
  4. Unity Lifecycle (Awake, Start, OnEnable, OnDisable, Update...)
  5. Public Methods
  6. Private Methods
  7. Event Handlers (OnXxx naming)
  8. Debug/Editor code inside `#if UNITY_EDITOR`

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
- Cache Physics raycast results — avoid per-frame allocations
- Use `Physics.RaycastNonAlloc` instead of `Physics.RaycastAll`
- Cache `Transform` references for frequently accessed objects

## Extension Methods
- Place in static class (`MegaExtension.cs`)
- Always check null at method start
- Provide default parameters for animation (time, ease)

## DOTween
- Kill old tween before creating new: `tween?.Kill()`
- Use `SetEase()` on every tween
- Use `OnComplete()` for callbacks
- Defaults: `Ease.OutBack` (scale), `Ease.Linear` (fade)

## HDRP Standards
- Volume profiles: use separate profiles per scene/area, not global overrides
- Post-processing: adjust via Volume component, not direct material changes
- Lighting: prefer baked lighting + light probes for static objects
- Realtime lights: limit count, use shadow distance culling
- Materials: use HDRP/Lit shader as default, custom ShaderGraph for special effects
- Decals: use HDRP Decal Projector for environmental details

## Input System
- Use Unity Input System (new) — not legacy `Input.GetKey`
- Define actions in InputActions asset
- Read input via `InputAction.ReadValue<T>()` or callbacks
- Centralize input reading in `InputManager`, distribute via EventBus
