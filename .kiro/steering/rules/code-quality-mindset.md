---
inclusion: always
---

# Code Quality Mindset — Luôn áp dụng khi viết code

Mỗi khi viết hoặc sửa code, **tự động áp dụng** 3 tầng tối ưu sau nếu có thể — không cần user yêu cầu.

---

## 1. Tối ưu kiến trúc — Dễ đọc, dễ sửa

### Nguyên tắc
- **Single Responsibility**: mỗi class/method chỉ làm 1 việc
- **Tên rõ nghĩa**: đọc tên biết chức năng, không cần comment giải thích
- **Method ngắn**: tối đa ~30 dòng, quá dài → tách method
- **Early return**: tránh nested if/else sâu, dùng guard clause
- **Composition over inheritance**: ưu tiên ghép component hơn kế thừa sâu

### Hạn chế tối đa hàm Find / Search — Think OOP
**KHÔNG dùng** các hàm tìm kiếm runtime trừ khi thật sự không có cách nào khác:
```csharp
// ❌ CẤM dùng trong runtime (tốn performance, phá vỡ OOP, coupling ngầm)
FindFirstObjectByType<T>()        // Unity 6
FindObjectsByType<T>()            // Unity 6
FindObjectOfType<T>()             // deprecated
FindObjectsOfType<T>()            // deprecated
GameObject.Find("name")
GameObject.FindWithTag("tag")
GameObject.FindGameObjectsWithTag("tag")
transform.Find("child/path")
Resources.Load<T>("path")         // dùng SerializeField hoặc Addressables thay thế
Shader.Find("shader/name")        // dùng SerializeField reference
Material.Find()
```

**Thay thế bằng OOP đúng cách:**

| Thay vì | Dùng |
|---------|------|
| `FindFirstObjectByType<PlayerCore>()` | `CoreManager.Instance.GetCore<PlayerCore>()` |
| `FindFirstObjectByType<GUIManager>()` | `GUIManager.Instance` (Singleton) |
| `GameObject.Find("Player")` | `[SerializeField] private GameObject player;` |
| `transform.Find("child")` | `[SerializeField] private Transform child;` |
| `Shader.Find("Custom/MyShader")` | `[SerializeField] private Shader myShader;` |
| `Resources.Load<Material>("mat")` | `[SerializeField] private Material mat;` |
| Tìm object lúc runtime | Inject qua constructor, SerializeField, hoặc EventBus |
| Tìm component trên object khác | Reference qua interface, EventBus, hoặc Registry pattern |

**Nguyên tắc:**
- **Dependency rõ ràng**: mọi dependency phải nhìn thấy được (SerializeField, constructor param, interface)
- **Inject, không tìm**: object cần gì → truyền vào, không tự đi tìm
- **Singleton cho Manager**: truy cập qua `.Instance`, không Find
- **EventBus cho cross-system**: publish/subscribe, không reference trực tiếp
- **SerializeField cho asset**: shader, material, prefab, audio clip → kéo thả trong Inspector

**Ngoại lệ chấp nhận được** (chỉ trong Awake/Start, KHÔNG trong Update):
- `GetComponent<T>()` trên chính gameObject → cache ngay
- `GetComponentInChildren<T>()` khi cấu trúc prefab cố định → cache ngay
- Editor tool code (`#if UNITY_EDITOR`) — không ảnh hưởng build

### Thực hành
- Tách logic ra khỏi MonoBehaviour khi có thể (pure C# class implement ICore)
- Giao tiếp qua EventBus, không reference trực tiếp giữa systems
- Config values → ScriptableObject (GameConfigBase), không hard-code
- Magic number → `const` hoặc `[SerializeField]`
- Nhóm code bằng `#region` cho class lớn, giữ đúng thứ tự coding-standards
- Comment chỉ khi logic phức tạp, không comment điều hiển nhiên

### Ví dụ
```csharp
// ❌ Khó đọc
if (hp > 0) {
    if (isGrounded) {
        if (input.x != 0) {
            Move(input.x);
        }
    }
}

// ✅ Dễ đọc
if (hp <= 0) return;
if (!isGrounded) return;
if (Mathf.Approximately(input.x, 0f)) return;
Move(input.x);
```

---

## 2. Tối ưu performance — Hiệu năng game, game feel

### Hot path (Update / FixedUpdate)
- `for` thay `foreach` — tránh GC allocation
- Cache component: `GetComponent` chỉ gọi 1 lần trong Awake/Start
- Cache `Transform`: `private Transform cachedTransform;`
- Không `string concat`, `LINQ`, `new object` trong Update
- `CompareTag("tag")` thay `== "tag"`

### Physics
- `Physics.RaycastNonAlloc` / `Physics.OverlapSphereNonAlloc` — tránh allocation
- Dùng `LayerMask` để giới hạn raycast
- FixedUpdate cho physics, Update cho input/visual

### Object lifecycle
- Pool object thường xuyên tạo/xóa → `ObjectPoolManager`
- `SetActiveSafe()` thay `SetActive()` — tránh gọi thừa
- Cache `WaitForSeconds` — không `new` mỗi lần yield

### DOTween
- `tween?.Kill()` trước khi tạo mới trên cùng target
- `SetAutoKill(true)` cho one-shot, `false` + manual kill cho reusable
- Không tạo tween trong Update — dùng Sequence hoặc loop

### AI / Enemy
- Stagger update: không phải mọi enemy update mỗi frame
- LOD cho AI: giảm tần suất update khi xa player
- Detection check: dùng timer interval, không check mỗi frame

### Rendering (HDRP)
- Giới hạn realtime shadow lights (4-6 per view)
- Occlusion culling cho indoor environment
- Static batching cho object không di chuyển
- GPU instancing cho object lặp lại (nến, debris, props)
- Volumetric fog: giảm sample count ở quality thấp

### Game feel
- Input response: xử lý input trong Update, không FixedUpdate
- Camera smooth: `Mathf.SmoothDamp` hoặc `DOTween` cho camera movement
- Hit feedback: kết hợp camera shake + SFX + visual flash cùng lúc
- Animation: luôn có ease, không linear trừ fade

---

## 3. Tối ưu dung lượng game

### Code
- Xóa code chết, unused imports, unused variables
- Gộp logic trùng lặp → extract method/class
- Strip debug code khỏi build: `#if UNITY_EDITOR` hoặc `[Conditional("UNITY_EDITOR")]`
- Dùng `SDebug` (auto-strip) thay `Debug.Log`

### Assets (khi đề cập hoặc tạo config)
- Texture: gợi ý format nén phù hợp (BC7, BC5 cho normal map)
- Audio: Vorbis cho clip dài, ADPCM cho clip ngắn, mono khi không cần stereo
- Mesh: nhắc LOD nếu object phức tạp
- Font: subset characters nếu chỉ dùng ký tự cụ thể

### Build
- Nhắc managed code stripping (IL2CPP) khi relevant
- Addressables cho asset load-on-demand nếu project lớn
- Không include asset không dùng trong build

---

## Tóm tắt — Khi viết mỗi dòng code, tự hỏi:

| Câu hỏi | Nếu không → |
|----------|-------------|
| Người khác đọc hiểu trong 5 giây không? | Đổi tên, tách method, thêm guard clause |
| Có allocation trong hot path không? | Cache, pool, dùng NonAlloc |
| Có cách nào nhẹ hơn không? | Dùng framework có sẵn, bỏ thừa |
