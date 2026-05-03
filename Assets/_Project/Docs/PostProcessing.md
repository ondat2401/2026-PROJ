# Post-Processing Pipeline — Horror Visual Style

Style reference: **Static Dread** (analog horror, washed-out palette, pixel art, VHS aesthetic)

---

## Tổng quan

Pipeline gồm 3 custom shader + HDRP built-in effects, điều khiển bởi 1 runtime controller.

```
Scene Render → [HDRP Built-in Post Process] → [Pixelation] → [Color Quantization] → [Static Noise] → Final Output
                                                                                          ↑
                                                                              HorrorPostProcessController
                                                                              (tension / glitch control)
```

---

## File Structure

```
Assets/_Project/
├── Shaders/
│   ├── PixelationPostProcess.shader        # Pixel art downscale/upscale
│   ├── ColorQuantizationPostProcess.shader # Giới hạn palette + Bayer dither
│   └── StaticNoisePostProcess.shader       # TV static, scanlines, VHS distortion
├── _Scripts/
│   ├── Utils/
│   │   ├── PixelationEffect.cs             # Volume component — pixelation
│   │   ├── ColorQuantizationEffect.cs      # Volume component — color quantization
│   │   └── StaticNoiseEffect.cs            # Volume component — static noise
│   ├── Managers/PostProcessManager/
│   │   └── HorrorPostProcessController.cs  # Runtime controller (tension/glitch)
│   └── Tools/
│       ├── HorrorVolumeSetup.cs            # Editor tool tạo Volume Profile
│       └── RegisterPixelationPostProcess.cs# Editor tool hướng dẫn đăng ký
└── VFX/PostProcessing/
    └── HorrorVolumeProfile.asset           # Volume Profile (tạo bởi tool)
```

---

## 1. Pixelation Effect

**Mục đích:** Render 3D scene với pixel art look (downsample → upscale).

| Parameter | Range | Mô tả |
|-----------|-------|-------|
| `pixelSize` | 1–32 | Kích thước pixel block. Cao hơn = pixelated hơn |
| `intensity` | 0–1 | Blend giữa original và pixelated |

**Gợi ý:** pixelSize 4–6, intensity 1.0

**Kỹ thuật:** Snap UV về pixel grid center, dùng `LOAD_TEXTURE2D_X` để sample. Không tạo thêm render target — zero allocation.

---

## 2. Color Quantization Effect

**Mục đích:** Giới hạn số bậc màu mỗi RGB channel + Bayer dithering giảm banding.

| Parameter | Range | Mô tả |
|-----------|-------|-------|
| `colorLevels` | 2–256 | Số bậc màu/channel. Thấp = retro hơn |
| `ditherStrength` | 0–1 | Cường độ Bayer 4x4 dither |
| `intensity` | 0–1 | Blend giữa original và quantized |

**Gợi ý:** colorLevels 12–16, ditherStrength 0.3–0.5, intensity 1.0

**Kỹ thuật:** Bayer 4x4 matrix tính toán hoàn toàn trong shader (static const array), không cần texture lookup. Quantize bằng `floor()` — ALU only, không có texture fetch phụ.

---

## 3. Static Noise Effect

**Mục đích:** TV static, CRT scanlines, VHS tracking distortion. Tăng cường khi tension/sanity thay đổi.

| Parameter | Range | Mô tả |
|-----------|-------|-------|
| `noiseIntensity` | 0–1 | Cường độ nhiễu hạt TV static |
| `scanlineIntensity` | 0–1 | Độ tối của scanlines |
| `scanlineSpeed` | 0–50 | Tốc độ cuộn scanlines |
| `distortionStrength` | 0–0.05 | Độ mạnh méo hình VHS |
| `distortionFrequency` | 0–1 | Tần suất xuất hiện distortion (0=hiếm, 1=liên tục) |
| `distortionRate` | 1–30 | Số lần pulse/giây |

**Gợi ý theo gameplay state:**

| State | noise | scanline | distortion freq | distortion str |
|-------|-------|----------|-----------------|----------------|
| Bình thường | 0 | 0 | 0 | 0 |
| Hơi căng | 0.03 | 0.1 | 0.1 | 0.005 |
| Căng thẳng | 0.08 | 0.2 | 0.3 | 0.015 |
| Max fear | 0.15 | 0.3 | 0.5 | 0.025 |
| Glitch burst | 0.6 | 0.5 | 1.0 | 0.04 |

**Kỹ thuật:** Hash-based noise (ALU only, không cần noise texture). VHS distortion dùng `step()` + `Hash()` để tạo random pulse — branchless trên GPU.

---

## 4. HDRP Built-in (Volume Profile)

Tạo bằng menu: **Tools > Post Processing > Create Horror Volume Profile**

| Override | Setting | Mục đích |
|----------|---------|----------|
| Color Adjustments | postExposure -0.8, saturation -30, colorFilter xanh lạnh | Washed-out, tối |
| White Balance | temperature -10 | Tone lạnh |
| Vignette | intensity 0.4 | Tối viền, claustrophobic |
| Film Grain | Medium, 0.3 | Analog noise |
| Bloom | intensity 0.15, threshold 1.2 | Glow nhẹ cho light sources |
| Chromatic Aberration | 0.08 | Lens imperfection |

---

## 5. HorrorPostProcessController

**Mục đích:** Bridge giữa gameplay logic và visual effects. Điều khiển Static Noise theo tension level.

### Setup
1. Gắn lên GameObject có Volume component
2. Volume profile cần có StaticNoiseEffect override
3. Kéo Volume vào field (hoặc auto-detect)

### API

```csharp
// Set tension (smooth lerp)
controller.SetTension(0.7f);    // 0 = calm, 1 = max fear

// Trigger glitch burst (jump scare)
controller.TriggerGlitch();             // Default duration
controller.TriggerGlitch(0.5f);         // Custom duration
```

### Tích hợp với EventBus (ví dụ)

```csharp
// Trong HorrorPostProcessController — subscribe event
EventBus.Subscribe<TensionChangedEvent>(e => SetTension(e.Level));
EventBus.Subscribe<JumpScareEvent>(e => TriggerGlitch(e.Duration));
```

### Debug (Play mode)
Chuột phải vào component header trong Inspector:
- Test — Set Tension 0 / 0.5 / 1.0
- Test — Trigger Glitch

---

## Đăng ký Custom Post Process (bắt buộc)

Mỗi custom effect phải đăng ký 1 lần trong HDRP settings:

1. **Edit > Project Settings > Graphics > HDRP**
2. Scroll xuống **Custom Post Process Orders**
3. Dòng **After Post Process** → nhấn **+** → chọn từng effect:
   - `PixelationEffect`
   - `ColorQuantizationEffect`
   - `StaticNoiseEffect`

Thứ tự trong list = thứ tự render. Recommend: Pixelation → ColorQuantization → StaticNoise.

---

## Performance Notes

### Shader Optimization
- **Zero texture allocation** — tất cả shader dùng `LOAD_TEXTURE2D_X` (direct pixel load), không tạo intermediate render target
- **ALU-heavy, bandwidth-light** — noise và dither tính toán bằng math, không fetch texture phụ
- **Bayer matrix** là `static const` array — compiler inline trực tiếp, không có memory lookup
- **Hash function** dùng `frac()` + `dot()` — 3 instruction, branchless
- **Shader property IDs** cached bằng `Shader.PropertyToID()` — tránh string hashing mỗi frame

### Runtime Optimization
- **IsActive() early-out** — effect tự skip khi intensity = 0, không tốn GPU time
- **Tension dirty check** — controller chỉ gọi `Override()` khi giá trị thực sự thay đổi (threshold 0.001)
- **Smooth lerp** thay vì instant set — tránh visual pop và giảm Override calls khi tension ổn định
- **Effect references cached** trong `Awake()` — không `TryGet()` mỗi frame

### Lưu ý
- 3 custom post-process pass = 3 fullscreen draw calls. Ở 1080p đây là ~6M pixels × 3 = ~18M pixel shader invocations/frame — chấp nhận được cho mid-range GPU
- Nếu cần tối ưu thêm: có thể merge Pixelation + ColorQuantization vào 1 shader pass (giảm 1 draw call + 1 texture read)
- Static Noise effect nên để intensity 0 khi không cần — `IsActive()` sẽ skip hoàn toàn pass đó
