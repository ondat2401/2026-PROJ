# Design Document — Item Pickup & 360° Inspection

## Overview

Hệ thống Item Pickup & 360° Inspection cho phép người chơi nhặt vật phẩm trong thế giới 3D và kiểm tra chúng ở chế độ xem 360° — tương tự Resident Evil hoặc Condemned. Hệ thống bao gồm:

- **InspectionCore** (ICore): quản lý state machine (Idle → Focused → Inspecting), xử lý logic nhặt/trả vật phẩm
- **InspectionRenderer** (MonoBehaviour): render vật phẩm 3D lên RenderTexture bằng camera riêng, xử lý xoay/zoom
- **InspectionScreen** (AnimatedGUIBase): hiển thị UI inspection với RawImage, overlay, thông tin vật phẩm
- **InspectionConfig** (GameConfigBase): cấu hình toàn bộ thông số hệ thống
- **ItemData** (ScriptableObject): metadata vật phẩm (tên, mô tả, prefab, loại, collectible flag)
- **InspectableItem** (MonoBehaviour): component gắn trên vật phẩm trong world

Giao tiếp giữa các hệ thống qua EventBus. Input đọc từ InputManager (Player map cho interact, Inspect map cho rotate/zoom).

## Architecture

```mermaid
graph TD
    subgraph Input
        IM[InputManager]
    end

    subgraph Core Layer
        IC[InspectionCore<br/>ICore]
        PC[PlayerCore]
        INV[InventoryCore]
    end

    subgraph World
        II[InspectableItem<br/>MonoBehaviour]
    end

    subgraph Rendering
        IR[InspectionRenderer<br/>MonoBehaviour]
        CAM[Inspection Camera]
        RT[RenderTexture]
    end

    subgraph GUI
        IS[InspectionScreen<br/>AnimatedGUIBase]
    end

    subgraph Config
        CFG[InspectionConfig]
        ID[ItemData SO]
    end

    IM -->|InteractPressed| IC
    IM -->|Inspect Map: Rotate/Zoom| IR
    IC -->|EventBus| IS
    IC -->|EventBus| IR
    IC -->|EventBus| INV
    IC -->|EventBus| PC
    II -->|ItemData ref| IC
    IR --> CAM --> RT
    RT --> IS
    CFG --> IC
    CFG --> IR
    ID --> II
```

### State Machine

```mermaid
stateDiagram-v2
    [*] --> Idle
    Idle --> Focused : Raycast hits InspectableItem
    Focused --> Idle : Raycast loses target
    Focused --> Inspecting : InteractPressed
    Inspecting --> Idle : Close input (RMB/Escape)
```

### Design Decisions

1. **Dedicated Camera + RenderTexture** thay vì move item trước main camera: tránh xung đột với world lighting, post-processing, và culling. Item render trên layer riêng với lighting riêng → kiểm soát hoàn toàn visual.

2. **ICore cho InspectionCore** thay vì MonoBehaviour Update: tuân thủ project pattern, logic chạy qua CoreManager, dễ control execution order.

3. **Inspect action map riêng** trong InputManager: khi vào inspection mode, disable Player map và enable Inspect map. Tránh conflict giữa camera look và item rotation.

4. **InspectionRenderer là MonoBehaviour** (không phải ICore): cần SerializeField references (Camera, Light, Transform) và tồn tại trong scene hierarchy. Logic xoay/zoom chạy trong Update của nó, chỉ active khi inspection mode.

5. **ItemData là ScriptableObject thuần** (không inherit GameConfigBase): vì mỗi item có instance riêng, không phải config chung. GameConfigBase dành cho InspectionConfig (config hệ thống).

## Components and Interfaces

### InspectionCore (ICore)

```csharp
public class InspectionCore : ICore
{
    // State
    private InspectionState currentState; // Idle, Focused, Inspecting
    private InspectableItem focusedItem;
    private InspectableItem inspectingItem;
    
    // Dependencies (injected via constructor)
    private readonly InspectionConfig config;
    private readonly Transform raycastOrigin; // camera transform
    private readonly LayerMask inspectableLayer;
    
    // ICore lifecycle
    public void OnAwake();
    public void OnStart();
    public void OnUpdate(); // raycast detection, state transitions
    public void OnFixedUpdate();
    
    // Internal methods
    private void UpdateDetection();      // raycast + closest item selection
    private void TryEnterInspection();   // on interact press
    private void ExitInspection();       // on close input
    private InspectableItem SelectClosestItem(RaycastHit[] hits, int hitCount);
}
```

### InspectionRenderer (MonoBehaviour)

```csharp
public class InspectionRenderer : MonoBehaviour
{
    // SerializeField references
    [SerializeField] private Camera inspectionCamera;
    [SerializeField] private Transform itemPivot;       // parent for instantiated model
    [SerializeField] private Light[] inspectionLights;
    [SerializeField] private RenderTexture renderTexture;
    [SerializeField] private InspectionConfig config;
    
    // Runtime state
    private GameObject currentModelClone;
    private float currentXRotation;
    private float currentYRotation;
    private float currentZoomDistance;
    private bool isActive;
    
    // Public API (called via EventBus handlers)
    public void ShowItem(ItemData itemData);
    public void HideItem();
    
    // Private — rotation/zoom in Update
    private void UpdateRotation();
    private void UpdateZoom();
    private void ApplyCameraPosition();
}
```

### InspectionScreen (AnimatedGUIBase)

```csharp
public class InspectionScreen : AnimatedGUIBase, IScreenWithData<InspectionScreenData>
{
    // SerializeField UI references
    [SerializeField] private RawImage itemRenderImage;
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text itemDescriptionText;
    [SerializeField] private Image backgroundOverlay;
    
    // AnimatedGUIBase overrides
    public override void OnScreenInitialize();
    public override void OnScreenShow();
    public override void OnScreenHide();
    
    // IScreenWithData
    public void SetData(InspectionScreenData data);
}

public struct InspectionScreenData
{
    public string ItemName;
    public string ItemDescription;
    public RenderTexture RenderOutput;
}
```

### InspectableItem (MonoBehaviour)

```csharp
public class InspectableItem : MonoBehaviour
{
    [SerializeField] private ItemData itemData;
    
    public ItemData ItemData => itemData;
    public Vector3 OriginalPosition { get; private set; }
    public Quaternion OriginalRotation { get; private set; }
    
    public void Hide();    // SetActive(false)
    public void Show();    // SetActive(true) at original position
}
```

### InspectionSetup (MonoBehaviour)

```csharp
public class InspectionSetup : MonoBehaviour
{
    [SerializeField] private InspectionConfig config;
    [SerializeField] private Transform raycastOrigin;
    [SerializeField] private LayerMask inspectableLayer;
    [SerializeField] private int corePriority = 5;
    
    private InspectionCore inspectionCore;
    
    // Start: create InspectionCore, register with CoreManager
    // OnDestroy: unregister
}
```

### ItemData (ScriptableObject)

```csharp
[CreateAssetMenu(fileName = "ItemData", menuName = "Game Config/Item Data")]
public class ItemData : ScriptableObject
{
    [SerializeField] private string displayName;
    [SerializeField] [TextArea] private string description;
    [SerializeField] private GameObject inspectionModelPrefab;
    [SerializeField] private ItemType itemType;
    [SerializeField] private bool isCollectible;
    
    public string DisplayName => displayName;
    public string Description => description;
    public GameObject InspectionModelPrefab => inspectionModelPrefab;
    public ItemType ItemType => itemType;
    public bool IsCollectible => isCollectible;
}

public enum ItemType
{
    Key,
    Document,
    Tool,
    Clue,
    Misc
}
```

### InspectionConfig (GameConfigBase)

```csharp
[CreateAssetMenu(fileName = "InspectionConfig", menuName = "Game Config/Inspection Config")]
public class InspectionConfig : GameConfigBase
{
    [Header("Raycast")]
    [SerializeField] private float interactionRange = 3f;
    
    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float rotationSmoothing = 10f;
    [SerializeField] private float xAxisClampMin = -60f;
    [SerializeField] private float xAxisClampMax = 60f;
    
    [Header("Zoom")]
    [SerializeField] private float minZoomDistance = 0.5f;
    [SerializeField] private float maxZoomDistance = 2f;
    [SerializeField] private float defaultZoomDistance = 1.2f;
    [SerializeField] private float zoomSpeed = 0.3f;
    
    [Header("Camera")]
    [SerializeField] private float inspectionFOV = 40f;
    
    [Header("Animation")]
    [SerializeField] private float fadeInDuration = 0.3f;
    [SerializeField] private float fadeOutDuration = 0.2f;
    
    [Header("Audio")]
    [SerializeField] private string pickupSFX = "item_pickup";
    [SerializeField] private string putdownSFX = "item_putdown";
    
    // Properties...
    // Validate(): range > 0, min < max, durations > 0, etc.
}
```

### EventBus Events

```csharp
// Published when raycast focuses/unfocuses an item
public struct InspectionFocusChangedEvent
{
    public bool HasFocus;
    public InspectableItem Item; // null when unfocused
}

// Published when entering inspection mode
public struct InspectionStartedEvent
{
    public ItemData ItemData;
    public InspectableItem SourceItem;
}

// Published when exiting inspection mode
public struct InspectionEndedEvent
{
    public ItemData ItemData;
    public bool AddedToInventory;
}

// Published to request adding item to inventory
public struct AddItemToInventoryEvent
{
    public ItemData ItemData;
}
```

## Data Models

### InspectionState (Enum)

```csharp
public enum InspectionState
{
    Idle,       // No item in focus, normal gameplay
    Focused,    // Raycast hitting an InspectableItem, show UI hint
    Inspecting  // Item picked up, showing inspection screen
}
```

### Raycast Buffer (Performance)

```csharp
// Pre-allocated in InspectionCore constructor
private readonly RaycastHit[] raycastBuffer = new RaycastHit[10];
```

InspectionCore sử dụng `Physics.RaycastNonAlloc` với buffer pre-allocated để tránh GC allocation mỗi frame.

### Layer Setup

| Layer Name | Usage |
|-----------|-------|
| InspectItem | Dedicated layer cho inspection camera rendering |
| Interactable | Layer cho InspectableItem trong world (raycast filter) |

### File Structure

```
Assets/_Project/_Scripts/
├── Core/Inspection/
│   ├── InspectionCore.cs
│   ├── InspectionEvents.cs
│   ├── InspectionSetup.cs
│   └── InspectionState.cs
├── GUI/InspectionScreen/
│   ├── InspectionScreen.cs
│   └── InspectionScreenData.cs
├── GameConfigs/
│   ├── InspectionConfig.cs
│   └── ItemData.cs
├── Managers/InputManager/
│   └── InputManager.cs (modified — add Inspect action map support)
Assets/_Project/Prefabs/
├── Gameplay/Interactables/
│   └── InspectionRenderer.prefab
├── GUI/
│   └── InspectionScreen.prefab
Assets/_Project/_Configs/
├── InspectionConfig.asset
```

## Correctness Properties

*A property is a characteristic or behavior that should hold true across all valid executions of a system — essentially, a formal statement about what the system should do. Properties serve as the bridge between human-readable specifications and machine-verifiable correctness guarantees.*

### Property 1: Closest item selection

*For any* set of raycast hits containing multiple InspectableItem objects at varying distances, the `SelectClosestItem` function SHALL always return the item with the minimum distance from the ray origin.

**Validates: Requirements 1.4**

### Property 2: Item data display correctness

*For any* valid ItemData (with non-null displayName and description), when the InspectionScreen receives that data, the displayed name text SHALL equal `ItemData.DisplayName` and the displayed description text SHALL equal `ItemData.Description`.

**Validates: Requirements 2.5**

### Property 3: Rotation axes constraints

*For any* sequence of drag inputs applied to the InspectionRenderer, the resulting Y-axis rotation SHALL be unclamped (can exceed 360° or go below 0°), AND the resulting X-axis rotation SHALL always remain within `[config.XAxisClampMin, config.XAxisClampMax]`.

**Validates: Requirements 3.1, 3.2, 3.3**

### Property 4: Zoom distance invariant

*For any* sequence of zoom inputs (positive or negative scroll values) applied to the InspectionRenderer, the resulting camera distance SHALL always remain within `[config.MinZoomDistance, config.MaxZoomDistance]`.

**Validates: Requirements 3.5**

### Property 5: Exit behavior matches collectible flag

*For any* InspectableItem with associated ItemData, when exiting inspection mode: IF `ItemData.IsCollectible` is true THEN an `AddItemToInventoryEvent` SHALL be published AND the world item SHALL remain hidden; IF `ItemData.IsCollectible` is false THEN no inventory event SHALL be published AND the world item SHALL be re-shown at its original position.

**Validates: Requirements 5.4, 5.5**

### Property 6: Config validation rejects invalid values

*For any* InspectionConfig where any of the following hold: interactionRange ≤ 0, rotationSpeed ≤ 0, minZoomDistance ≥ maxZoomDistance, fadeInDuration ≤ 0, fadeOutDuration ≤ 0, or xAxisClampMin ≥ xAxisClampMax — the `Validate` method SHALL return false with a non-empty error message.

**Validates: Requirements 7.2**

## Error Handling

| Scenario | Handling |
|----------|----------|
| InspectionConfig not assigned in InspectionSetup | `SDebug.LogError`, disable component, don't register core |
| ItemData null on InspectableItem | Skip item during raycast detection, `SDebug.LogWarning` |
| InspectionModelPrefab null in ItemData | Don't instantiate model, show screen with text only, `SDebug.LogWarning` |
| InputManager not available | Guard with `InputManager.IsInstanceValid()`, skip input reading |
| CoreManager not available | Guard in InspectionSetup.Start(), disable if missing |
| GUIManager not available | Guard before ShowScreen call, `SDebug.LogError` |
| RenderTexture null on InspectionRenderer | `SDebug.LogError` in Awake, disable renderer |
| Inspection camera null | `SDebug.LogError` in Awake, disable renderer |
| Exit inspection while model clone is null | Guard with null check before Destroy |
| Multiple rapid interact presses | State machine prevents re-entry (only transition from Focused → Inspecting) |

## Testing Strategy

### Unit Tests (Example-based)

- **State transitions**: Verify Idle → Focused → Inspecting → Idle flow
- **Enter inspection side effects**: disable Player input, hide world item, play SFX, show screen
- **Exit inspection side effects**: re-enable Player input, play SFX, destroy clone, hide screen
- **Inspect action map**: enable on enter, disable on exit
- **Audio**: correct SFX names passed to AudioManager
- **Fade animation**: correct duration from config used

### Property-Based Tests

Library: **NUnit + FsCheck** (C# property-based testing library compatible with Unity Test Framework)

Each property test runs minimum **100 iterations** with random inputs.

| Property | Test Description | Tag |
|----------|-----------------|-----|
| 1 | Generate random lists of (item, distance), verify min-distance item selected | Feature: item-pickup-inspect, Property 1: Closest item selection |
| 2 | Generate random ItemData strings, verify screen displays matching text | Feature: item-pickup-inspect, Property 2: Item data display correctness |
| 3 | Generate random drag sequences, verify Y unclamped and X within bounds | Feature: item-pickup-inspect, Property 3: Rotation axes constraints |
| 4 | Generate random scroll sequences, verify distance within [min, max] | Feature: item-pickup-inspect, Property 4: Zoom distance invariant |
| 5 | Generate random items with collectible flag, verify correct exit behavior | Feature: item-pickup-inspect, Property 5: Exit behavior matches collectible flag |
| 6 | Generate random invalid config values, verify Validate returns false | Feature: item-pickup-inspect, Property 6: Config validation rejects invalid values |

### Integration Tests

- Raycast detection with actual Physics scene (item in range, out of range, behind wall)
- Full flow: focus → interact → inspect → rotate → close → item in inventory
- GUIManager screen show/hide lifecycle
- InputManager action map switching

### Smoke Tests

- InspectionConfig asset loads and validates successfully
- InspectionRenderer prefab has all required components (Camera, Light, RenderTexture)
- InspectableItem layer is correctly set
- InspectionScreen prefab has required UI elements (RawImage, TMP_Text, overlay)
