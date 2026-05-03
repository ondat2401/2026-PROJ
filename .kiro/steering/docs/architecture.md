---
inclusion: always
---

# Architecture — 3D First-Person Horror Story Game (HDRP)

## Project Overview
- **Engine**: Unity 6 + HDRP (High Definition Render Pipeline)
- **Genre**: 3D First-Person Horror, Story-Driven
- **Perspective**: First-person camera
- **Framework**: Amanotes Playable Core (package)
- **Animation**: DOTween
- **UI Text**: TextMesh Pro

## Tech Stack
- **Rendering**: HDRP (volumetric fog, ray tracing, screen-space effects)
- **Audio**: Unity Audio + framework AudioManager
- **Input**: Unity Input System (new)
- **Physics**: Unity 3D Physics (Rigidbody, Colliders, Raycasts)
- **AI**: Custom state machine + NavMesh
- **Lighting**: Baked + Realtime mixed, HDRP volumetric lighting

## Project Structure

```
Assets/_Project/
├── _Scripts/
│   ├── Managers/           # Game-level managers (singleton)
│   │   ├── GameManager/    # Game state, pause, save/load
│   │   ├── LevelManager/   # Scene loading, level transitions
│   │   ├── InputManager/   # Input handling (new Input System)
│   │   └── DialogueManager/# Dialogue/story system
│   ├── GUI/                # UI screens (inherit GUIBase)
│   │   ├── HUDScreen/      # In-game HUD (health, stamina, crosshair)
│   │   ├── PauseScreen/    # Pause menu
│   │   ├── InventoryScreen/# Inventory UI
│   │   ├── DialogueScreen/ # Dialogue/subtitle display
│   │   └── MainMenuScreen/ # Main menu
│   ├── GameConfigs/        # ScriptableObject configs (inherit GameConfigBase)
│   ├── Core/               # ICore implementations (game logic)
│   │   ├── Player/         # Player controller, camera, interaction
│   │   ├── Horror/         # Horror events, scare system
│   │   ├── AI/             # Enemy AI, state machines
│   │   ├── Puzzle/         # Puzzle mechanics
│   │   ├── Inventory/      # Inventory logic
│   │   ├── Dialogue/       # Story/dialogue logic
│   │   └── SaveSystem/     # Save/load game state
│   ├── Utils/              # Utility classes
│   └── Tools/              # Editor tools
├── Prefabs/
│   ├── Gameplay/           # Player, enemies, interactables, puzzles
│   │   ├── Player/
│   │   ├── Enemies/
│   │   ├── Interactables/
│   │   ├── Puzzles/
│   │   └── Environment/
│   └── GUI/                # UI prefabs
├── Audios/
│   ├── BGM/                # Background music (ambient, tension, chase)
│   ├── SFX/                # Sound effects
│   │   ├── Player/         # Footsteps, breathing, heartbeat
│   │   ├── Environment/    # Doors, objects, ambient
│   │   ├── Horror/         # Jump scares, whispers, stingers
│   │   └── UI/             # UI click, hover
│   └── Ambience/           # Ambient loops (wind, rain, creaks)
├── Animations/             # Animation clips and controllers
│   ├── Player/
│   ├── Enemies/
│   └── Environment/
├── Materials/              # HDRP materials
│   ├── Environment/
│   ├── Characters/
│   └── Effects/
├── Shaders/                # Custom HDRP shaders, ShaderGraph
├── Textures/
│   ├── Common/             # Shared textures
│   ├── GUI/                # UI textures
│   ├── Environment/        # Environment textures
│   └── Effects/            # VFX textures
├── Fonts/
├── VFX/                    # Visual effects (particles, post-processing)
│   ├── Particles/
│   └── PostProcessing/     # HDRP volume profiles
├── Scenes/                 # Game scenes
│   ├── MainMenu/
│   ├── Levels/
│   └── Loading/
├── _Configs/               # ScriptableObject config assets
└── Lighting/               # Light probes, lightmaps, reflection probes
```

## Architecture Layers

### Layer 1: Framework (Package — DO NOT MODIFY)
Located in `Library/PackageCache/com.amanotes.playable-core/`
- `CoreManager` — manages ICore lifecycle
- `GUIManager` — manages UI screens
- `AudioManager` — audio playback
- `ObjectPoolManager` — object pooling
- `EventBus` — event system
- `SingletonMono<T>` / `SingletonMonoDontDestroy<T>` — singleton patterns
- `GameConfigBase` — config base class
- `SDebug` — debug logging
- `MegaExtension` — DOTween helpers
- `TimerHandler` — timer system

### Layer 2: Managers (Project-level singletons)
Located in `Assets/_Project/_Scripts/Managers/`
- `GameManager` — game state (MainMenu, Playing, Paused, GameOver)
- `LevelManager` — scene transitions, loading screens
- `InputManager` — input abstraction (new Input System)
- `DialogueManager` — dialogue/story progression
- Inherit `SingletonMonoDontDestroy<T>` for cross-scene persistence

### Layer 3: Core Logic (ICore implementations)
Located in `Assets/_Project/_Scripts/Core/`
- `PlayerCore` — player movement, camera, stamina, health
- `HorrorCore` — scare events, tension system, atmosphere control
- `AICore` — enemy behavior, pathfinding, detection
- `PuzzleCore` — puzzle state, validation
- `InventoryCore` — item management
- `DialogueCore` — story progression, triggers
- `SaveCore` — save/load game state
- Register in `GameBootstrap`, managed by `CoreManager`

### Layer 4: GUI (UI Screens)
Located in `Assets/_Project/_Scripts/GUI/`
- Inherit `GUIBase` or `AnimatedGUIBase`
- Register via `GUIManager`
- Screens: HUD, Pause, Inventory, Dialogue, MainMenu, Settings, GameOver

### Layer 5: Configs (ScriptableObjects)
Located in `Assets/_Project/_Scripts/GameConfigs/`
- `PlayerConfig` — movement speed, health, stamina
- `HorrorConfig` — scare intervals, tension thresholds
- `EnemyConfig` — AI parameters, detection ranges
- `AudioConfig` — volume levels, audio settings
- Inherit `GameConfigBase`

## Communication Flow
```
User Input → InputManager → EventBus → PlayerCore / GUI
                                     → HorrorCore (tension update)
                                     → AICore (player position)

Horror Event → EventBus → AudioManager (play stinger)
                        → HUDScreen (visual effect)
                        → PlayerCore (camera shake)

Enemy Detection → AICore → EventBus → HorrorCore (increase tension)
                                    → AudioManager (chase music)
                                    → HUDScreen (danger indicator)
```

## Key Design Patterns
- **State Machine**: Game states, AI states, player states
- **Observer/EventBus**: Decoupled communication between systems
- **Strategy**: Different AI behaviors, puzzle types
- **Command**: Input actions, save/load operations
- **Factory**: Enemy spawning, item creation
- **Composition**: Player abilities, enemy behaviors

## HDRP-Specific Features
- Volumetric fog for atmosphere
- Screen-space reflections for wet surfaces
- Contact shadows for close-range detail
- Volumetric lighting (god rays, flashlight)
- Post-processing: color grading, vignette, film grain, chromatic aberration
- Decal system for blood, dirt, damage
- Custom pass for horror effects (distortion, glitch)

## Horror Game Systems
1. **Tension System**: Dynamic fear level affecting visuals, audio, AI behavior
2. **Scare Events**: Scripted and procedural jump scares
3. **Sanity/Fear Meter**: Player mental state affecting gameplay
4. **Flashlight System**: Battery-limited light source
5. **Interaction System**: Raycast-based object interaction
6. **Note/Document System**: Collectible story elements
7. **Safe Room System**: Areas where enemies cannot enter
