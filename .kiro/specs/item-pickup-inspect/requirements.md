# Requirements Document

## Introduction

Hệ thống **Item Pickup & 360° Inspection** cho game kinh dị/trinh thám góc nhìn thứ nhất. Khi người chơi tương tác với vật phẩm trong thế giới 3D, vật phẩm được nhặt lên và hiển thị ở giữa màn hình để người chơi xoay 360° quan sát chi tiết — tương tự cơ chế trong Resident Evil, Condemned, hoặc các game trinh thám. Hệ thống tích hợp với PlayerCore (raycast interaction), InventoryCore, InputManager, EventBus, và GUIManager hiện có trong project.

## Glossary

- **Inspection_System**: Hệ thống core logic (ICore) quản lý trạng thái nhặt đồ và kiểm tra vật phẩm
- **Inspectable_Item**: Component MonoBehaviour gắn trên GameObject vật phẩm trong thế giới 3D, chứa metadata và mesh reference
- **Inspection_Screen**: Màn hình UI (GUIBase) hiển thị khi đang kiểm tra vật phẩm, bao gồm render của item và các nút điều khiển
- **Inspection_Renderer**: Component sử dụng riêng một Camera + RenderTexture để render vật phẩm 3D lên UI, tách biệt khỏi camera chính
- **Item_Data**: ScriptableObject chứa thông tin vật phẩm (tên, mô tả, model prefab, loại item, có thể thêm vào inventory hay không)
- **Inspection_Config**: ScriptableObject (GameConfigBase) chứa các giá trị cấu hình cho hệ thống inspection (tốc độ xoay, khoảng cách camera, v.v.)
- **Player**: Nhân vật người chơi, điều khiển bởi PlayerCore
- **Interaction_Raycast**: Hệ thống raycast từ camera của Player để phát hiện vật phẩm có thể tương tác trong tầm nhìn
- **EventBus**: Hệ thống event publish/subscribe của framework Amanotes Playable Core
- **InputManager**: Singleton quản lý input tập trung qua Unity Input System
- **Rotate_Input**: Input xoay vật phẩm, sử dụng chuột (drag) hoặc action map "Inspect" trong InputManager
- **Zoom_Input**: Input zoom vào/ra vật phẩm khi đang kiểm tra, sử dụng scroll wheel

## Requirements

### Requirement 1: Phát hiện vật phẩm có thể nhặt

**User Story:** Là người chơi, tôi muốn nhìn thấy dấu hiệu khi hướng camera vào vật phẩm có thể nhặt, để tôi biết vật nào tương tác được.

#### Acceptance Criteria

1. WHEN the Player aims the Interaction_Raycast at an Inspectable_Item within the configured interaction range, THE Inspection_System SHALL publish an event indicating the item is in focus
2. WHEN the Player moves the Interaction_Raycast away from an Inspectable_Item, THE Inspection_System SHALL publish an event indicating no item is in focus
3. THE Inspection_System SHALL use a LayerMask to filter raycast hits to only Inspectable_Item objects
4. IF the Interaction_Raycast hits multiple Inspectable_Item objects, THEN THE Inspection_System SHALL select the closest item to the Player

### Requirement 2: Nhặt vật phẩm và mở chế độ kiểm tra

**User Story:** Là người chơi, tôi muốn nhấn nút tương tác để nhặt vật phẩm và xem nó ở giữa màn hình, để tôi có thể quan sát chi tiết.

#### Acceptance Criteria

1. WHEN the Player presses the Interact input while an Inspectable_Item is in focus, THE Inspection_System SHALL transition to inspection mode
2. WHEN the Inspection_System transitions to inspection mode, THE Inspection_Screen SHALL display at the center of the screen showing the 3D model of the picked-up item
3. WHEN the Inspection_System transitions to inspection mode, THE InputManager SHALL disable the Player action map to prevent movement and camera look
4. WHEN the Inspection_System transitions to inspection mode, THE Inspection_System SHALL hide the Inspectable_Item from the game world
5. WHEN the Inspection_System transitions to inspection mode, THE Inspection_Screen SHALL display the item name and description from Item_Data using TextMesh Pro

### Requirement 3: Xoay vật phẩm 360°

**User Story:** Là người chơi, tôi muốn xoay vật phẩm theo mọi hướng khi đang kiểm tra, để tôi có thể quan sát mọi góc của vật phẩm.

#### Acceptance Criteria

1. WHILE the Inspection_Screen is active, WHEN the Player holds left mouse button and drags, THE Inspection_Renderer SHALL rotate the item model around the Y-axis (horizontal drag) and X-axis (vertical drag) based on drag delta
2. WHILE the Inspection_Screen is active, THE Inspection_Renderer SHALL allow continuous 360-degree rotation on the Y-axis without angle clamping
3. WHILE the Inspection_Screen is active, THE Inspection_Renderer SHALL clamp the X-axis rotation to the range configured in Inspection_Config to prevent flipping
4. THE Inspection_Renderer SHALL apply rotation smoothing using the rotation speed value from Inspection_Config
5. WHILE the Inspection_Screen is active, WHEN the Player uses Zoom_Input (scroll wheel), THE Inspection_Renderer SHALL adjust the distance between the inspection camera and the item within the min/max zoom range defined in Inspection_Config

### Requirement 4: Render vật phẩm 3D lên UI

**User Story:** Là người chơi, tôi muốn thấy vật phẩm được render rõ ràng với ánh sáng phù hợp ở giữa màn hình, để trải nghiệm kiểm tra chân thực.

#### Acceptance Criteria

1. THE Inspection_Renderer SHALL use a dedicated Camera rendering to a RenderTexture, separate from the main game camera
2. THE Inspection_Renderer SHALL render the item on a dedicated layer (e.g., "InspectItem") that only the inspection camera can see
3. THE Inspection_Renderer SHALL provide dedicated lighting for the inspected item, independent of the game world lighting
4. THE Inspection_Screen SHALL display the RenderTexture output on a RawImage UI element centered on screen
5. WHEN the Inspection_System transitions to inspection mode, THE Inspection_Renderer SHALL instantiate the item model prefab from Item_Data at the inspection render position

### Requirement 5: Đóng chế độ kiểm tra

**User Story:** Là người chơi, tôi muốn đóng màn hình kiểm tra và quay lại gameplay, với vật phẩm được thêm vào inventory hoặc đặt lại thế giới tùy loại.

#### Acceptance Criteria

1. WHILE the Inspection_Screen is active, WHEN the Player presses the close input (right mouse button or Escape key), THE Inspection_System SHALL exit inspection mode
2. WHEN the Inspection_System exits inspection mode, THE Inspection_Screen SHALL hide with a fade-out animation using DOTween
3. WHEN the Inspection_System exits inspection mode, THE InputManager SHALL re-enable the Player action map to restore movement and camera look
4. WHEN the Inspection_System exits inspection mode with an Inspectable_Item that has Item_Data marked as collectible, THE Inspection_System SHALL publish an event to add the item to InventoryCore
5. WHEN the Inspection_System exits inspection mode with an Inspectable_Item that has Item_Data marked as non-collectible, THE Inspection_System SHALL re-show the Inspectable_Item in the game world at its original position
6. WHEN the Inspection_System exits inspection mode, THE Inspection_Renderer SHALL destroy the instantiated inspection model clone

### Requirement 6: Hiệu ứng chuyển cảnh và âm thanh

**User Story:** Là người chơi, tôi muốn có hiệu ứng mượt mà khi nhặt và kiểm tra vật phẩm, để trải nghiệm nhập vai hơn trong bối cảnh kinh dị.

#### Acceptance Criteria

1. WHEN the Inspection_System transitions to inspection mode, THE Inspection_Screen SHALL fade in using DOTween with duration configured in Inspection_Config
2. WHEN the Inspection_System transitions to inspection mode, THE AudioManager SHALL play a pickup SFX sound
3. WHEN the Inspection_System exits inspection mode, THE AudioManager SHALL play a put-down SFX sound
4. WHILE the Inspection_Screen is active, THE Inspection_Screen SHALL display a dark semi-transparent background overlay behind the item to focus attention

### Requirement 7: Cấu hình hệ thống Inspection

**User Story:** Là developer, tôi muốn điều chỉnh các thông số của hệ thống inspection qua ScriptableObject, để dễ dàng tuning mà không cần sửa code.

#### Acceptance Criteria

1. THE Inspection_Config SHALL expose configurable values for: interaction raycast range, rotation speed, rotation smoothing, X-axis clamp angles, min/max zoom distance, fade-in duration, fade-out duration, and inspection camera field of view
2. THE Inspection_Config SHALL inherit from GameConfigBase and provide validation for all configurable values
3. THE Item_Data SHALL expose configurable values for: item display name, item description, inspection model prefab, item type enum, and collectible flag

### Requirement 8: Tích hợp với hệ thống hiện có

**User Story:** Là developer, tôi muốn hệ thống inspection tích hợp đúng pattern của project (ICore, EventBus, GUIBase, InputManager), để codebase nhất quán và dễ bảo trì.

#### Acceptance Criteria

1. THE Inspection_System SHALL implement the ICore interface and register with CoreManager via a setup MonoBehaviour
2. THE Inspection_System SHALL communicate with other systems exclusively through EventBus events
3. THE Inspection_Screen SHALL inherit from AnimatedGUIBase and register with GUIManager
4. THE Inspection_System SHALL read interact input from InputManager.Instance.InteractPressed, not directly from Unity Input System
5. WHEN the Inspection_System transitions to inspection mode, THE Inspection_System SHALL add a dedicated "Inspect" action map to InputManager for rotate and zoom inputs
6. THE Inspection_System SHALL use SDebug for all debug logging with the format "[InspectionSystem] message"
