---
inclusion: always
---

# Framework Usage — Tận dụng module có sẵn trước khi viết mới

## Nguyên tắc
- **Unity 6** (6000.x) — chú ý API changes so với Unity 2022/2023 (vd: `FindObjectOfType` → `FindFirstObjectByType`, `FindObjectsOfType` → `FindObjectsByType`)
- Khi implement feature mới, **BẮT BUỘC** kiểm tra framework đã có sẵn chưa trước khi tự viết
- Framework nằm ở `Library/PackageCache/com.amanotes.playable-core/` — KHÔNG ĐƯỢC sửa

---

## Module Lookup Table

### Cần Singleton?
→ Dùng `SingletonMonoDontDestroy<T>` (persist qua scene) hoặc `SingletonMono<T>` (destroy khi đổi scene)
```csharp
public class MyManager : SingletonMonoDontDestroy<MyManager> { }
// Truy cập: MyManager.Instance.DoSomething();
// Kiểm tra: MyManager.IsInstanceValid()
```
❌ KHÔNG tự viết static instance, KHÔNG dùng `FindObjectOfType` thủ công

### Cần giao tiếp giữa các hệ thống?
→ Dùng `EventBus`
```csharp
// Định nghĩa event struct
public struct PlayerDamagedEvent { public float Damage; public Vector3 Source; }

// Subscribe (OnEnable) / Unsubscribe (OnDisable)
EventBus.Subscribe<PlayerDamagedEvent>(OnPlayerDamaged);
EventBus.Unsubscribe<PlayerDamagedEvent>(OnPlayerDamaged);

// Publish
EventBus.Publish(new PlayerDamagedEvent { Damage = 25f, Source = enemyPos });
```
❌ KHÔNG reference trực tiếp giữa các system, KHÔNG dùng SendMessage, KHÔNG dùng static event trong class

### Cần game logic chạy mỗi frame?
→ Implement `ICore`, register với `CoreManager`
```csharp
public class PlayerCore : ICore
{
    public void OnAwake() { }
    public void OnStart() { }
    public void OnUpdate() { /* logic mỗi frame */ }
    public void OnFixedUpdate() { /* physics logic */ }
}
// Register trong GameBootstrap:
CoreManager.Instance.Register(new PlayerCore(), priority: 0);
// Query: CoreManager.Instance.GetCore<PlayerCore>();
```
❌ KHÔNG tạo MonoBehaviour riêng chỉ để chạy Update, KHÔNG dùng Coroutine cho logic chính

### Cần UI screen?
→ Inherit `GUIBase` (không animation) hoặc `AnimatedGUIBase` (có DOTween animation)
```csharp
public class HUDScreen : GUIBase
{
    public override void OnScreenInitialize() { /* setup */ }
    public override void OnScreenShow() { /* khi hiện */ }
    public override void OnScreenHide() { /* khi ẩn */ }
}
// Hiện screen: GUIManager.Instance.ShowScreen("HUD");
// Ẩn tất cả: GUIManager.Instance.HideAllScreens();
// Quay lại: GUIManager.Instance.GoBack();
// Lấy screen: GUIManager.Instance.GetScreen<HUDScreen>("HUD");
```
- Screen cần `Canvas` + `CanvasGroup` component (auto require)
- Set `ScreenId` trong Inspector
- `ScreenLayer`: Background(0), Main(100), Popup(200), Overlay(300), System(400)
- Truyền data: implement `IScreenWithData<T>` → dùng `ShowScreen<T>(id, data)`

❌ KHÔNG tự quản lý show/hide bằng SetActive thủ công, KHÔNG tự viết UI stack

### Cần phát âm thanh?
→ Dùng `AudioManager`
```csharp
// BGM (có fade transition)
AudioManager.Instance.PlayBGM("ambient_horror", fadeTime: 1f);
AudioManager.Instance.StopBGM(fadeTime: 0.5f);
AudioManager.Instance.PauseBGM();
AudioManager.Instance.ResumeBGM();

// SFX (pooled AudioSource)
AudioManager.Instance.PlaySFX("door_creak", volume: 0.8f);
AudioManager.Instance.PlaySFXAtPosition("footstep", worldPos);
AudioManager.Instance.PlaySFXRandomPitch("impact", 0.9f, 1.1f);
AudioManager.Instance.PlaySFXOneShot("click");

// Volume
AudioManager.Instance.MasterVolume = 0.8f;
AudioManager.Instance.BGMVolume = 0.5f;
AudioManager.Instance.SFXVolume = 1f;

// Query
AudioManager.Instance.HasClip("clip_name");
AudioManager.Instance.IsBGMPlaying;
```
❌ KHÔNG tạo AudioSource thủ công, KHÔNG dùng `AudioSource.PlayClipAtPoint` trực tiếp

### Cần object pooling?
→ Dùng `ObjectPoolManager`
```csharp
// Lấy object từ pool
GameObject obj = ObjectPoolManager.Instance.Get(PoolName.BulletHole);
GameObject obj = ObjectPoolManager.Instance.Get("BulletHole", position, rotation);

// Trả về pool
ObjectPoolManager.Instance.Return(obj, PoolName.BulletHole);

// Query
int available = ObjectPoolManager.Instance.GetPoolCount(PoolName.BulletHole);
```
- Config pool trong Inspector: prefab, prewarm count, parent
- Thêm enum value vào `PoolName` khi cần pool mới

❌ KHÔNG tự Instantiate/Destroy cho object tạo/xóa thường xuyên

### Cần config data (ScriptableObject)?
→ Inherit `GameConfigBase`
```csharp
[CreateAssetMenu(fileName = "PlayerConfig", menuName = "Game Config/Player Config")]
public class PlayerConfig : GameConfigBase
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 3.5f;
    [SerializeField] private float runSpeed = 6f;

    public float WalkSpeed => walkSpeed;
    public float RunSpeed => runSpeed;

    public override void OnConfigLoaded() { /* init */ }
    public override bool Validate(out string errorMessage) { /* validate */ }
}
```
❌ KHÔNG hard-code giá trị, KHÔNG dùng const cho giá trị cần tuning

### Cần timer/delay?
→ Dùng `Timer`
```csharp
// Delay rồi gọi callback
TimerHandle handle = Timer.CountDown(2f, () => { /* sau 2 giây */ });

// Hủy timer
Timer.Cancel(handle);
```
❌ KHÔNG dùng Coroutine chỉ để delay đơn giản, KHÔNG dùng Invoke/InvokeRepeating

### Cần animation/tween?
→ Dùng DOTween + `MegaExtension` helpers
```csharp
// Extension methods có sẵn
gameObject.SetActiveScale(true);           // scale in + SetActive
gameObject.SetActiveScale(false);          // scale out + SetActive(false)
gameObject.ScaleTo(1.2f, 0.3f);           // scale to size
gameObject.SetActiveSafe(true);            // safe SetActive (tránh redundant)
image.Fade(1f, 0.3f);                     // fade Image alpha
text.Fade(0f, 0.2f);                      // fade Text alpha

// DOTween trực tiếp
transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
canvasGroup.DOFade(1f, 0.2f).SetEase(Ease.Linear);
transform.DOLocalMove(targetPos, 0.4f).SetEase(Ease.OutQuad);
```
- Luôn `tween?.Kill()` trước khi tạo tween mới
- Luôn dùng `SetEase()` trên mọi tween

❌ KHÔNG dùng Animation component cho UI tween đơn giản, KHÔNG dùng Coroutine cho lerp

### Cần debug log?
→ Dùng `SDebug`
```csharp
SDebug.Log("[PlayerCore] Initialized");
SDebug.LogWarning("[AICore] Enemy path not found");
SDebug.LogError("[SaveCore] Failed to write save file");
SDebug.LogColored("[HorrorCore] Tension: 75", "red");
```
- Auto-strip khỏi build (chỉ chạy trong Editor)
- Format: `[ClassName] Message`

❌ KHÔNG dùng `Debug.Log` trực tiếp, KHÔNG dùng `print()`

---

## Checklist trước khi viết code mới

1. ☐ Singleton? → `SingletonMono<T>` / `SingletonMonoDontDestroy<T>`
2. ☐ Giao tiếp giữa systems? → `EventBus`
3. ☐ Game logic loop? → `ICore` + `CoreManager`
4. ☐ UI screen? → `GUIBase` / `AnimatedGUIBase` + `GUIManager`
5. ☐ Âm thanh? → `AudioManager`
6. ☐ Object pooling? → `ObjectPoolManager`
7. ☐ Config data? → `GameConfigBase`
8. ☐ Timer/delay? → `Timer.CountDown`
9. ☐ Animation/tween? → DOTween + `MegaExtension`
10. ☐ Debug log? → `SDebug`

Nếu feature cần thứ gì KHÔNG có trong danh sách trên → mới viết mới.
