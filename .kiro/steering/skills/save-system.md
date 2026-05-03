---
inclusion: manual
---

# Skill: Save/Load System

## Workflow
1. Identify what data needs saving
2. Design save data structure
3. Propose approach → wait for confirmation
4. Implement as ICore, use JSON serialization

## Save Data Categories
- **Player State**: position, rotation, health, stamina, flashlight battery
- **Inventory**: items list, quantities, equipped items
- **Story Progress**: completed objectives, triggered events, dialogue flags
- **World State**: door states (open/locked/broken), item positions, enemy states
- **Settings**: audio volume, sensitivity, graphics quality

## Architecture
```
SaveCore (ICore)
├── SaveDataContainer      — root save data object
│   ├── PlayerSaveData     — player state
│   ├── InventorySaveData  — inventory items
│   ├── StorySaveData      — story progress flags
│   ├── WorldSaveData      — world object states
│   └── SettingsSaveData   — user settings
├── ISaveable interface    — components that can save/load
└── SaveSlot              — save file metadata
```

## ISaveable Interface
```csharp
public interface ISaveable
{
    string SaveId { get; }
    object CaptureState();
    void RestoreState(object state);
}
```

## Save File Format
- JSON serialization (JsonUtility or Newtonsoft.Json)
- Save location: `Application.persistentDataPath + "/Saves/"`
- File naming: `save_slot{N}.json`
- Auto-save: checkpoint-based (entering safe rooms, completing objectives)
- Manual save: from pause menu (limited to safe rooms for horror tension)

## Save Flow
```
Save Request → SaveCore.Save()
  → Find all ISaveable in scene
  → CaptureState() from each
  → Serialize to SaveDataContainer
  → Write JSON to file
  → EventBus.Publish(GameSavedEvent)
```

## Load Flow
```
Load Request → SaveCore.Load(slotIndex)
  → Read JSON from file
  → Deserialize SaveDataContainer
  → Load correct scene (LevelManager)
  → Find all ISaveable in scene
  → RestoreState() on each
  → EventBus.Publish(GameLoadedEvent)
```

## Horror-Specific Save Rules
- Auto-save at checkpoints (safe rooms, key story moments)
- No quicksave during chase sequences
- Save file stores tension level — restore atmosphere on load
- Limited save slots (3-5) for tension
- Save notification: subtle, non-intrusive (small icon, no popup)

## Performance
- Async file I/O to prevent frame drops
- Serialize only changed data when possible
- Compress save files for large worlds
- Validate save data integrity on load (checksum)
