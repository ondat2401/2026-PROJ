---
inclusion: manual
---

# Skill: HDRP Lighting & Rendering

## Workflow
1. Identify lighting/rendering requirements
2. Propose approach (baked, realtime, mixed, post-processing) → wait for confirmation
3. Implement using HDRP Volume system + Light components

## HDRP Lighting Strategy for Horror

### Mixed Lighting Setup
- **Baked**: Static environment lights (ceiling lights, wall sconces, candles)
- **Realtime**: Player flashlight, dynamic lights (flickering, moving)
- **Light Probes**: Place densely in gameplay areas for dynamic object lighting
- **Reflection Probes**: Key rooms for wet/reflective surfaces

### Light Types & Usage
| Light Type | Use Case | Shadow | Volumetric |
|-----------|----------|--------|------------|
| Directional | Moonlight through windows | Yes (cascaded) | Yes |
| Point | Room lights, candles, lamps | Yes (contact) | Optional |
| Spot | Flashlight, spotlights, desk lamps | Yes | Yes (flashlight) |
| Area | Soft fill light, TV glow, monitors | Baked only | No |

### Shadow Settings
- Shadow distance: 30-50m (horror games are mostly indoor/close range)
- Contact shadows: enabled for close-range detail
- Shadow resolution: High for player flashlight, Medium for environment
- Shadow cascade count: 2-3 (indoor scenes don't need 4)

## Volumetric Fog
- Global fog: low density base for atmosphere
- Local fog volumes: dense fog in specific areas (hallways, basements)
- Animate fog density for dynamic atmosphere
- Fog color: slightly blue/grey for cold horror feel

### Fog Parameters by Area
| Area | Density | Color | Height |
|------|---------|-------|--------|
| Normal room | 0.5 | Grey | 2m |
| Basement | 2.0 | Dark grey | 1m |
| Hallway | 1.0 | Blue-grey | 3m |
| Outdoor | 0.3 | White-grey | 10m |
| Scare zone | 3.0+ | Dark | 0.5m |

## Post-Processing Stack
Use HDRP Volume with these overrides:

### Always Active
- **Color Adjustments**: Slight desaturation, cool temperature
- **Vignette**: Subtle darkening at edges
- **Film Grain**: Low intensity for cinematic feel
- **Tonemapping**: ACES for cinematic look

### Tension-Dependent
- **Chromatic Aberration**: Increases with tension
- **Lens Distortion**: Subtle at high tension
- **Bloom**: Reduce for darker feel, increase for flashlight glow

### Event-Triggered
- **Motion Blur**: Chase sequences only
- **Panini Projection**: Brief distortion during scares
- **Screen Space Refraction**: Wet surfaces, glass

## Decal System
- Blood splatters: Decal Projector with blood texture atlas
- Dirt/grime: Layered decals on walls and floors
- Damage marks: Scratch, burn, impact decals
- Footprints: Projected decals following player/enemy path
- Use Decal Layer to control which surfaces receive decals

## Performance Guidelines
- Limit realtime shadow-casting lights to 4-6 per view
- Use shadow distance culling aggressively
- Bake static lighting where possible
- Light probe density: higher in gameplay areas, sparse in corridors
- Reflection probe: box projection, update mode = On Enable
- Volumetric fog: reduce sample count on lower quality settings
- Screen-space effects: use half-resolution where acceptable

## Scene Lighting Workflow
1. Place static lights → set to Baked or Mixed
2. Bake lightmaps (Progressive GPU recommended)
3. Place light probes in gameplay areas
4. Place reflection probes in key rooms
5. Add realtime lights for dynamic elements
6. Set up Volume profiles for atmosphere
7. Test with flashlight as primary light source
8. Adjust shadow bias to eliminate artifacts
