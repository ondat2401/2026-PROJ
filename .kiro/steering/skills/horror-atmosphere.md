---
inclusion: manual
---

# Skill: Horror Atmosphere (HDRP)

## Workflow
1. Identify atmosphere goal (tension, dread, jump scare, calm)
2. Propose approach (lighting, fog, post-processing, audio) → wait for confirmation
3. Implement using HDRP Volume profiles + AudioManager + EventBus

## Tension System Integration
All atmosphere changes should flow through the tension system:
- Low tension (0-30): calm ambient, normal lighting
- Medium tension (30-60): subtle fog increase, desaturated colors, distant sounds
- High tension (60-85): heavy fog, flickering lights, heartbeat audio, vignette
- Critical tension (85-100): screen distortion, chase music, chromatic aberration

## HDRP Volume Profiles
Create separate Volume profiles for each atmosphere state:
- `VP_Calm.asset` — default, warm tones, minimal effects
- `VP_Tension.asset` — desaturated, increased vignette, film grain
- `VP_Horror.asset` — heavy vignette, chromatic aberration, color grading shift
- `VP_Chase.asset` — motion blur, extreme vignette, red tint

### Key Post-Processing Effects
| Effect | Calm | Tension | Horror | Chase |
|--------|------|---------|--------|-------|
| Vignette | 0.2 | 0.35 | 0.5 | 0.65 |
| Film Grain | 0.1 | 0.25 | 0.4 | 0.3 |
| Chromatic Aberration | 0 | 0.05 | 0.15 | 0.25 |
| Color Temperature | 0 | -10 | -25 | -5 |
| Saturation | 0 | -15 | -30 | -10 |
| Motion Blur | off | off | off | on (0.3) |

## Lighting Techniques
- **Flickering lights**: Animate light intensity with random noise
- **Flashlight cone**: Spot light with cookie texture, volumetric enabled
- **God rays**: Directional light through windows/cracks with volumetric fog
- **Emergency lighting**: Red-tinted point lights, low intensity, slow pulse
- **Darkness zones**: Areas with no light sources, force flashlight dependency

## Fog Settings
- Use HDRP Volumetric Fog (not legacy fog)
- Base height fog for ground-level atmosphere
- Local volumetric fog volumes for specific areas (hallways, rooms)
- Animate fog density based on tension level

## Audio Atmosphere
- Layer ambient sounds: base loop + random one-shots
- Use AudioManager for BGM transitions (crossfade between tension levels)
- Spatial audio for 3D positioned sounds (footsteps behind player, whispers)
- Low-frequency rumble for dread (sub-bass drone)
- Sudden silence before jump scares (contrast technique)

## Common Patterns

### Tension-based atmosphere blend
```csharp
// Blend between Volume profiles based on tension
float tension = HorrorCore.Instance.TensionLevel;
calmVolume.weight = Mathf.InverseLerp(30f, 0f, tension);
tensionVolume.weight = Mathf.InverseLerp(0f, 60f, tension) * Mathf.InverseLerp(85f, 60f, tension);
horrorVolume.weight = Mathf.InverseLerp(60f, 100f, tension);
```

### Light flicker
```csharp
light.intensity = baseIntensity + Mathf.PerlinNoise(Time.time * flickerSpeed, 0f) * flickerAmount;
```

### Ambient sound layering
```csharp
// Base ambient always playing, layer additional sounds based on tension
EventBus.Publish(new PlayAmbienceEvent { ClipName = "wind_loop", Volume = 0.3f });
if (tension > 50f)
    EventBus.Publish(new PlayAmbienceEvent { ClipName = "creaks_random", Volume = tension / 100f });
```
