---
inclusion: always
---

# Feature Rules — Rules for adding/modifying features

## Before coding a new feature or modifying an existing one:

### 1. Understand context
- Read `architecture.md` to understand project structure
- Read related source code in `Assets/Framework/` before writing new code
- Identify which layer the feature belongs to: Manager, Core (ICore), GUI, Utility

### 2. Prioritize existing Framework utilities
- Singleton → use `SingletonMono<T>` or `SingletonMonoDontDestroy<T>`
- Events → use `EventBus`
- UI Screen → inherit `GUIBase`, register via `GUIManager`
- Game Logic → implement `ICore`, register in `GameBoostrap`
- Config → inherit `GameConfigBase`
- Pooling → use `ObjectPoolManager`
- Debug → use `SDebug.Log/LogWarning/LogError`
- Animation → use DOTween + `MegaExtension` helpers
- Timer → use `TimerHandler`

### 3. Place files in correct locations
- New Manager → `Assets/Framework/Managers/{ManagerName}/`
- New Utility → `Assets/Framework/Utils/`
- New UI screen → inherit `GUIBase`, prefab in `Assets/Prefabs/UI/`
- New game logic → implement `ICore`, register in Bootstrap
- New config → inherit `GameConfigBase`
- Editor tool → `Assets/Framework/Editor/`

### 4. Before implementation
- Propose idea briefly → wait for confirmation
- List files to create/modify
- Confirm patterns to use

### 5. After implementation
- Validate code with `getDiagnostics`
- Ensure compliance with coding-standards
