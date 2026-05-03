---
inclusion: manual
---

# Skill: Puzzle System (Horror)

## Workflow
1. Define puzzle type and mechanics
2. Design puzzle state machine
3. Propose approach → wait for confirmation
4. Implement using ICore + EventBus + IInteractable

## Puzzle Architecture
```
PuzzleCore (ICore)
├── IPuzzle interface          — common puzzle contract
├── PuzzleBase (abstract)      — shared puzzle logic
│   ├── KeyLockPuzzle          — find key, unlock door
│   ├── CombinationPuzzle      — enter correct code/sequence
│   ├── ItemCombinePuzzle      — combine items to create solution
│   ├── EnvironmentPuzzle      — interact with environment objects
│   ├── SequencePuzzle         — activate objects in correct order
│   └── FusePuzzle             — restore power by placing fuses
└── PuzzleConfig (SO)          — puzzle parameters
```

## IPuzzle Interface
```csharp
public interface IPuzzle
{
    string PuzzleId { get; }
    PuzzleState State { get; }
    string HintText { get; }
    bool TrySubmit(object input);
    void Reset();
}

public enum PuzzleState
{
    Locked,      // Not yet accessible
    Available,   // Player can attempt
    InProgress,  // Player is working on it
    Solved,      // Completed
    Failed       // (optional) wrong answer penalty
}
```

## Horror Puzzle Design Principles
- Puzzles should feel organic to the environment (not gamey)
- Clues scattered in notes, environment details, audio logs
- Wrong attempts may trigger scare events or increase tension
- Some puzzles are time-sensitive (enemy approaching while solving)
- Dark rooms require flashlight to see puzzle elements
- Puzzle solutions can be randomized per playthrough (replayability)

## Common Puzzle Types

### Key-Lock
- Find key item → use on locked door/container
- Key can be hidden, guarded by enemy, or behind another puzzle
- Visual/audio feedback on unlock

### Combination Lock
- 3-4 digit code found in environment (notes, paintings, dates)
- Diegetic UI: player interacts with lock directly
- Wrong code: click sound, optional tension increase

### Fuse/Power Restoration
- Find fuse items → place in fuse box → restore power to area
- Restoring power changes environment (lights on, doors unlock)
- May attract enemies to the noise

### Sequence
- Activate objects in correct order (buttons, levers, symbols)
- Order clue in environment (painting, note, audio)
- Reset on wrong sequence with feedback

## EventBus Integration
```csharp
// Puzzle publishes
public struct PuzzleSolvedEvent { public string PuzzleId; public string RewardType; }
public struct PuzzleFailedEvent { public string PuzzleId; public int AttemptCount; }
public struct PuzzleHintEvent { public string PuzzleId; public string HintText; }

// Puzzle subscribes
public struct ItemUsedOnPuzzleEvent { public string PuzzleId; public string ItemId; }
```

## Save Integration
- Puzzles implement ISaveable
- Save: puzzle state, current progress, attempt count
- Load: restore puzzle to saved state
- Solved puzzles remain solved (doors stay open, power stays on)
