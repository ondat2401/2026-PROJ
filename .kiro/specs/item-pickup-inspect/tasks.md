# Implementation Plan: Item Pickup & 360° Inspection

## Overview

Triển khai hệ thống nhặt vật phẩm và kiểm tra 360° cho game kinh dị góc nhìn thứ nhất. Hệ thống bao gồm InspectionCore (ICore), InspectionRenderer (MonoBehaviour), InspectionScreen (AnimatedGUIBase), InspectionConfig (GameConfigBase), ItemData (ScriptableObject), và InspectableItem (MonoBehaviour). Giao tiếp qua EventBus, input qua InputManager, UI qua GUIManager.

## Tasks

- [x] 1. Tạo data models, enums, và event structs
  - [x] 1.1 Tạo `InspectionState` enum và `ItemType` enum
    - Tạo file `Assets/_Project/_Scripts/Core/Inspection/InspectionState.cs`
    - Định nghĩa `InspectionState` enum: `Idle`, `Focused`, `Inspecting`
    - Tạo file `Assets/_Project/_Scripts/GameConfigs/ItemData.cs`
    - Định nghĩa `ItemType` enum: `Key`, `Document`, `Tool`, `Clue`, `Misc`
    - _Requirements: 2.1, 7.3_

  - [x] 1.2 Tạo `ItemData` ScriptableObject
    - Trong file `Assets/_Project/_Scripts/GameConfigs/ItemData.cs`
    - Implement ScriptableObject với các SerializeField: `displayName`, `description` (TextArea), `inspectionModelPrefab` (GameObject), `itemType` (ItemType), `isCollectible` (bool)
    - Expose public properties read-only
    - Thêm `[CreateAssetMenu(fileName = "ItemData", menuName = "Game Config/Item Data")]`
    - _Requirements: 7.3_

  - [x] 1.3 Tạo `InspectionEvents.cs` — tất cả EventBus event structs
    - Tạo file `Assets/_Project/_Scripts/Core/Inspection/InspectionEvents.cs`
    - Định nghĩa `InspectionFocusChangedEvent` (HasFocus, Item)
    - Định nghĩa `InspectionStartedEvent` (ItemData, SourceItem)
    - Định nghĩa `InspectionEndedEvent` (ItemData, AddedToInventory)
    - Định nghĩa `AddItemToInventoryEvent` (ItemData)
    - _Requirements: 1.1, 1.2, 2.1, 5.4, 8.2_

  - [x] 1.4 Tạo `InspectionScreenData` struct
    - Tạo file `Assets/_Project/_Scripts/GUI/InspectionScreen/InspectionScreenData.cs`
    - Định nghĩa struct với `ItemName`, `ItemDescription`, `RenderOutput` (RenderTexture)
    - _Requirements: 2.5_

- [x] 2. Tạo InspectionConfig (GameConfigBase)
  - [x] 2.1 Implement `InspectionConfig` ScriptableObject
    - Tạo file `Assets/_Project/_Scripts/GameConfigs/InspectionConfig.cs`
    - Inherit `GameConfigBase`, thêm `[CreateAssetMenu]`
    - SerializeField cho: `interactionRange`, `rotationSpeed`, `rotationSmoothing`, `xAxisClampMin`, `xAxisClampMax`, `minZoomDistance`, `maxZoomDistance`, `defaultZoomDistance`, `zoomSpeed`, `inspectionFOV`, `fadeInDuration`, `fadeOutDuration`, `pickupSFX`, `putdownSFX`
    - Sử dụng `[Header]` để nhóm: Raycast, Rotation, Zoom, Camera, Animation, Audio
    - Expose public properties read-only
    - Override `Validate(out string errorMessage)`: kiểm tra range > 0, min < max, durations > 0, clamp min < clamp max
    - _Requirements: 7.1, 7.2_

  - [ ]* 2.2 Write property test cho config validation — Property 6
    - **Property 6: Config validation rejects invalid values**
    - Dùng NUnit + FsCheck, generate random invalid config values (interactionRange ≤ 0, rotationSpeed ≤ 0, minZoom ≥ maxZoom, durations ≤ 0, clampMin ≥ clampMax)
    - Verify `Validate` trả về false với error message non-empty cho mọi trường hợp invalid
    - **Validates: Requirements 7.2**

- [x] 3. Tạo InspectableItem (MonoBehaviour)
  - [x] 3.1 Implement `InspectableItem` component
    - Tạo file `Assets/_Project/_Scripts/Core/Inspection/InspectableItem.cs`
    - SerializeField `ItemData itemData`
    - Property `ItemData`, `OriginalPosition`, `OriginalRotation`
    - Cache original position/rotation trong `Awake()`
    - Method `Hide()`: `gameObject.SetActiveSafe(false)`
    - Method `Show()`: restore position/rotation, `gameObject.SetActiveSafe(true)`
    - Guard: nếu `itemData == null` → `SDebug.LogWarning` trong Awake
    - _Requirements: 1.1, 5.5_

- [x] 4. Checkpoint — Đảm bảo data models và config compile thành công
  - Ensure all tests pass, ask the user if questions arise.

- [x] 5. Mở rộng InputManager — thêm Inspect action map
  - [x] 5.1 Thêm Inspect action map support vào `InputManager`
    - Sửa file `Assets/_Project/_Scripts/Managers/InputManager/InputManager.cs`
    - Thêm cached actions cho Inspect map: `inspectRotateAction`, `inspectZoomAction`, `inspectCloseAction`
    - Thêm properties: `InspectRotateInput` (Vector2), `InspectZoomInput` (float), `InspectClosePressed` (bool)
    - Thêm method `SetInspectInputEnabled(bool enabled)`: enable/disable Inspect action map
    - Cache Inspect actions trong `CacheActions()` (guard nếu map chưa tồn tại)
    - Đọc Inspect input trong `ReadInput()` chỉ khi Inspect map enabled
    - _Requirements: 8.5, 2.3, 5.3_

- [x] 6. Implement InspectionCore (ICore) — state machine và logic chính
  - [x] 6.1 Implement `InspectionCore` class
    - Tạo file `Assets/_Project/_Scripts/Core/Inspection/InspectionCore.cs`
    - Implement `ICore` interface
    - Constructor nhận: `InspectionConfig config`, `Transform raycastOrigin`, `LayerMask inspectableLayer`
    - Pre-allocate `RaycastHit[10]` buffer
    - State machine: `currentState` (InspectionState), `focusedItem`, `inspectingItem`
    - `OnUpdate()`: gọi `UpdateDetection()` khi Idle/Focused, check input khi Focused/Inspecting
    - _Requirements: 8.1, 8.4_

  - [x] 6.2 Implement raycast detection (`UpdateDetection`)
    - Dùng `Physics.RaycastNonAlloc` với buffer, `inspectableLayer`, `config.InteractionRange`
    - Lọc hit có `InspectableItem` component (với `itemData != null`)
    - Gọi `SelectClosestItem` để chọn item gần nhất
    - Publish `InspectionFocusChangedEvent` khi focus thay đổi
    - Transition Idle ↔ Focused dựa trên kết quả raycast
    - _Requirements: 1.1, 1.2, 1.3, 1.4_

  - [x] 6.3 Implement `SelectClosestItem` — chọn item gần nhất từ raycast hits
    - Nhận `RaycastHit[]` và `hitCount`, trả về `InspectableItem` gần nhất
    - Duyệt qua hits, lấy `InspectableItem` component, so sánh distance
    - Trả về item có distance nhỏ nhất, null nếu không tìm thấy
    - _Requirements: 1.4_

  - [ ]* 6.4 Write property test cho closest item selection — Property 1
    - **Property 1: Closest item selection**
    - Generate random lists of (item, distance) pairs, verify item với min distance được chọn
    - **Validates: Requirements 1.4**

  - [x] 6.5 Implement `TryEnterInspection` — vào inspection mode
    - Guard: chỉ từ state Focused, `focusedItem != null`
    - Đọc `InputManager.Instance.InteractPressed`
    - Set state → Inspecting, lưu `inspectingItem`
    - Publish `InspectionStartedEvent`
    - Gọi `InputManager.Instance.SetPlayerInputEnabled(false)` — disable Player map
    - Gọi `InputManager.Instance.SetInspectInputEnabled(true)` — enable Inspect map
    - Gọi `focusedItem.Hide()` — ẩn item trong world
    - Play pickup SFX qua `AudioManager.Instance.PlaySFX(config.PickupSFX)`
    - Show InspectionScreen qua `GUIManager.Instance.ShowScreen<InspectionScreenData>("InspectionScreen", data)`
    - _Requirements: 2.1, 2.2, 2.3, 2.4, 2.5, 6.1, 6.2_

  - [x] 6.6 Implement `ExitInspection` — thoát inspection mode
    - Guard: chỉ từ state Inspecting
    - Đọc `InputManager.Instance.InspectClosePressed`
    - Set state → Idle, clear `focusedItem` và `inspectingItem`
    - Publish `InspectionEndedEvent` (với `AddedToInventory` flag)
    - Nếu `itemData.IsCollectible` → publish `AddItemToInventoryEvent`, giữ item hidden
    - Nếu không collectible → gọi `inspectingItem.Show()` để trả item về world
    - Gọi `InputManager.Instance.SetInspectInputEnabled(false)` — disable Inspect map
    - Gọi `InputManager.Instance.SetPlayerInputEnabled(true)` — re-enable Player map
    - Play putdown SFX qua `AudioManager.Instance.PlaySFX(config.PutdownSFX)`
    - Hide InspectionScreen qua `GUIManager.Instance.GoBack()`
    - _Requirements: 5.1, 5.2, 5.3, 5.4, 5.5, 5.6, 6.3_

  - [ ]* 6.7 Write property test cho exit behavior — Property 5
    - **Property 5: Exit behavior matches collectible flag**
    - Generate random items với collectible flag, verify: collectible → inventory event + hidden, non-collectible → no event + shown
    - **Validates: Requirements 5.4, 5.5**

- [x] 7. Implement InspectionSetup (MonoBehaviour) — wiring và registration
  - [x] 7.1 Implement `InspectionSetup` component
    - Tạo file `Assets/_Project/_Scripts/Core/Inspection/InspectionSetup.cs`
    - SerializeField: `InspectionConfig config`, `Transform raycastOrigin`, `LayerMask inspectableLayer`, `int corePriority = 5`
    - Trong `Start()`: validate references, tạo `InspectionCore`, register với `CoreManager`
    - Guard: null check config, raycastOrigin; check `CoreManager.IsInstanceValid()`
    - Trong `OnDestroy()`: unregister core
    - Theo pattern của `PlayerSetup`
    - _Requirements: 8.1_

- [x] 8. Checkpoint — Đảm bảo core logic compile và state machine hoạt động
  - Ensure all tests pass, ask the user if questions arise.

- [x] 9. Implement InspectionRenderer (MonoBehaviour) — render 3D item lên RenderTexture
  - [x] 9.1 Implement `InspectionRenderer` — setup và show/hide item
    - Tạo file `Assets/_Project/_Scripts/Core/Inspection/InspectionRenderer.cs`
    - SerializeField: `Camera inspectionCamera`, `Transform itemPivot`, `Light[] inspectionLights`, `RenderTexture renderTexture`, `InspectionConfig config`
    - `ShowItem(ItemData)`: instantiate `inspectionModelPrefab` dưới `itemPivot`, set layer "InspectItem" cho tất cả children, reset rotation, set `isActive = true`, set camera distance = `config.DefaultZoomDistance`
    - `HideItem()`: destroy clone, set `isActive = false`
    - Subscribe `InspectionStartedEvent` → `ShowItem`, `InspectionEndedEvent` → `HideItem` trong OnEnable/OnDisable
    - Guard: null check camera, renderTexture trong Awake → `SDebug.LogError` + disable
    - _Requirements: 4.1, 4.2, 4.3, 4.5_

  - [x] 9.2 Implement rotation logic (`UpdateRotation`)
    - Đọc `InputManager.Instance.InspectRotateInput` (Vector2 từ mouse drag)
    - Y-axis rotation (horizontal drag): `currentYRotation += input.x * config.RotationSpeed` — không clamp
    - X-axis rotation (vertical drag): `currentXRotation -= input.y * config.RotationSpeed` — clamp trong `[config.XAxisClampMin, config.XAxisClampMax]`
    - Apply smoothing với `Mathf.Lerp` hoặc `Mathf.SmoothDamp` dùng `config.RotationSmoothing`
    - Apply rotation lên `itemPivot`: `Quaternion.Euler(smoothedX, smoothedY, 0f)`
    - _Requirements: 3.1, 3.2, 3.3, 3.4_

  - [ ]* 9.3 Write property test cho rotation constraints — Property 3
    - **Property 3: Rotation axes constraints**
    - Generate random drag input sequences, verify Y-axis unclamped và X-axis trong [clampMin, clampMax]
    - **Validates: Requirements 3.1, 3.2, 3.3**

  - [x] 9.4 Implement zoom logic (`UpdateZoom`)
    - Đọc `InputManager.Instance.InspectZoomInput` (float từ scroll wheel)
    - `currentZoomDistance -= input * config.ZoomSpeed`
    - Clamp trong `[config.MinZoomDistance, config.MaxZoomDistance]`
    - Apply camera position: `inspectionCamera.transform.localPosition = new Vector3(0, 0, -currentZoomDistance)`
    - _Requirements: 3.5_

  - [ ]* 9.5 Write property test cho zoom invariant — Property 4
    - **Property 4: Zoom distance invariant**
    - Generate random scroll sequences, verify distance luôn trong [minZoom, maxZoom]
    - **Validates: Requirements 3.5**

  - [x] 9.6 Kết nối Update loop
    - Trong `Update()`: guard `if (!isActive) return;`
    - Gọi `UpdateRotation()` và `UpdateZoom()`
    - `ApplyCameraPosition()` — set camera transform dựa trên zoom distance
    - _Requirements: 3.1, 3.4, 3.5_

- [x] 10. Implement InspectionScreen (AnimatedGUIBase) — UI hiển thị inspection
  - [x] 10.1 Implement `InspectionScreen` class
    - Tạo file `Assets/_Project/_Scripts/GUI/InspectionScreen/InspectionScreen.cs`
    - Inherit `AnimatedGUIBase`, implement `IScreenWithData<InspectionScreenData>`
    - SerializeField: `RawImage itemRenderImage`, `TMP_Text itemNameText`, `TMP_Text itemDescriptionText`, `Image backgroundOverlay`
    - `OnScreenInitialize()`: setup ban đầu
    - `SetData(InspectionScreenData data)`: gán `RenderOutput` cho `itemRenderImage.texture`, set `itemNameText.text` và `itemDescriptionText.text`
    - `OnScreenShow()`: fade in overlay với DOTween, dùng `config.FadeInDuration` (lấy từ InspectionConfig qua SerializeField hoặc data)
    - `OnScreenHide()`: cleanup
    - _Requirements: 2.2, 2.5, 4.4, 5.2, 6.1, 6.4, 8.3_

  - [ ]* 10.2 Write property test cho item data display — Property 2
    - **Property 2: Item data display correctness**
    - Generate random ItemData strings (displayName, description), verify screen hiển thị đúng text
    - **Validates: Requirements 2.5**

- [x] 11. Checkpoint — Đảm bảo toàn bộ hệ thống compile và tích hợp đúng
  - Ensure all tests pass, ask the user if questions arise.

- [x] 12. Tích hợp và kết nối toàn bộ hệ thống
  - [x] 12.1 Kết nối EventBus subscriptions giữa các component
    - Verify InspectionRenderer subscribe `InspectionStartedEvent` / `InspectionEndedEvent`
    - Verify InspectionScreen nhận data qua `IScreenWithData<InspectionScreenData>`
    - Verify InspectionCore publish đúng events ở đúng thời điểm
    - Đảm bảo unsubscribe trong OnDisable để tránh memory leak
    - _Requirements: 8.2_

  - [x] 12.2 Đảm bảo error handling đầy đủ
    - Kiểm tra tất cả guard clauses theo Error Handling table trong design
    - `InspectionConfig` null → `SDebug.LogError`, disable
    - `ItemData` null trên `InspectableItem` → skip, `SDebug.LogWarning`
    - `InspectionModelPrefab` null → show screen text only, `SDebug.LogWarning`
    - `InputManager` / `CoreManager` / `GUIManager` not available → guard với `IsInstanceValid()`
    - `RenderTexture` / Camera null → `SDebug.LogError`, disable renderer
    - _Requirements: 8.6_

  - [ ]* 12.3 Write unit tests cho state transitions và side effects
    - Test Idle → Focused → Inspecting → Idle flow
    - Test enter inspection: disable Player input, hide world item, play SFX, show screen
    - Test exit inspection: re-enable Player input, play SFX, destroy clone, hide screen
    - Test collectible vs non-collectible exit behavior
    - _Requirements: 1.1, 1.2, 2.1, 2.3, 5.1, 5.3, 5.4, 5.5_

- [x] 13. Final checkpoint — Đảm bảo toàn bộ tests pass và hệ thống hoàn chỉnh
  - Ensure all tests pass, ask the user if questions arise.

## Notes

- Tasks đánh dấu `*` là optional, có thể bỏ qua để ra MVP nhanh hơn
- Mỗi task reference cụ thể requirements để đảm bảo traceability
- Checkpoints đảm bảo validate incremental — phát hiện lỗi sớm
- Property tests validate correctness properties từ design document (NUnit + FsCheck)
- Unit tests validate specific examples và edge cases
- Code tuân thủ project conventions: no namespaces, `#region`, `SDebug`, `EventBus`, `ICore` pattern
- Ngôn ngữ implementation: **C#** (Unity 6 + HDRP)
