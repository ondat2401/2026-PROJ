---
inclusion: always
---

# Feature Rules — Rules for adding/modifying features

## Before coding a new feature or modifying an existing one:

### 1. Understand context
- Read `architecture.md` to understand project structure
- Framework code is in `Library/PackageCache/com.amanotes.playable-core/` — DO NOT MODIFY
- Project code is in `Assets/_Project/_Scripts/`
- Identify which layer the feature belongs to: Manager, Core (ICore), GUI, Utility

### 2. Prioritize existing Framework utilities
- Singleton → use `SingletonMono<T>` or `SingletonMonoDontDestroy<T>`
- Events → use `EventBus`
- UI Screen → inherit `GUIBase`, register via `GUIManager`
- Game Logic → implement `ICore`, register in `GameBootstrap`
- Config → inherit `GameConfigBase`
- Pooling → use `ObjectPoolManager`
- Debug → use `SDebug.Log/LogWarning/LogError`
- Animation → use DOTween + `MegaExtension` helpers
- Timer → use `TimerHandler`

### 3. Place files in correct locations
- New Manager → `Assets/_Project/_Scripts/Managers/{ManagerName}/`
- New Core Logic → `Assets/_Project/_Scripts/Core/{SystemName}/`
- New Utility → `Assets/_Project/_Scripts/Utils/`
- New UI screen → `Assets/_Project/_Scripts/GUI/{ScreenName}/`, inherit `GUIBase`
- New config → `Assets/_Project/_Scripts/GameConfigs/`
- Editor tool → `Assets/_Project/_Scripts/Tools/`
- Prefabs → `Assets/_Project/Prefabs/Gameplay/` or `Assets/_Project/Prefabs/GUI/`
- Volume profiles → `Assets/_Project/VFX/PostProcessing/`
- Scenes → `Assets/_Project/Scenes/{Category}/`

### 4. Horror-specific considerations
- New scare event → integrate with `HorrorCore` tension system
- New enemy → implement AI state machine, register with `AICore`
- New interactable → use raycast interaction system from `PlayerCore`
- New atmosphere effect → use HDRP Volume + post-processing profiles
- New audio → categorize: BGM (ambient/tension/chase), SFX, Ambience

### 5. Before implementation
- Propose idea briefly → wait for confirmation
- List files to create/modify
- Confirm patterns to use

### 6. After implementation
- Validate code with `getDiagnostics`
- Ensure compliance with coding-standards
