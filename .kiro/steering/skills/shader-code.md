---
inclusion: manual
---

# Skill: Shader Code (HDRP)

## Workflow
1. Identify visual effect requirements
2. Choose appropriate shader approach
3. Propose approach → wait for confirmation
4. Implement + test in HDRP

## Shader Approaches (HDRP)
- **ShaderGraph**: Primary choice — visual authoring, HDRP-native, easy iteration
- **HDRP/Lit**: Default material shader — PBR, subsurface, clear coat
- **HDRP/Unlit**: UI, particles, emissive effects — no lighting
- **Custom HLSL**: Full control — custom passes, compute shaders (advanced)
- **Fullscreen Custom Pass**: Screen-space effects — distortion, glitch, scan lines

## Horror-Specific Shaders

### Distortion Effect (Scare)
- Fullscreen custom pass
- UV distortion based on noise texture
- Triggered during scare events, fades over time
- Parameters: intensity, speed, noise scale

### Flickering Emissive
- ShaderGraph with time-based noise on emission
- For TVs, monitors, broken lights
- Parameters: flicker speed, min/max intensity, color

### Wet Surface
- HDRP/Lit with high smoothness + normal map detail
- Puddle effect: blend wet/dry based on height map
- Rain drops: animated normal map

### Blood/Damage Overlay
- Fullscreen custom pass or UI shader
- Screen-space blood splatter when taking damage
- Fade out over time with DOTween

### Fog Wall / Barrier
- ShaderGraph: vertex displacement + noise-based opacity
- Volumetric look without actual volumetric fog cost
- For blocking player view in specific areas

## ShaderGraph Best Practices (HDRP)
- Use Sub Graphs for reusable logic (noise, UV manipulation)
- Expose properties with `[HideInInspector]` for script-controlled values
- Use Keywords for shader variants (wet/dry, damaged/clean)
- Preview in Scene view with correct lighting
- Test with both baked and realtime lighting

## Performance
- Minimize texture samples per shader
- Use half precision where possible (mobile/lower-end)
- Avoid complex branching in fragment shader
- Combine multiple effects into single pass when possible
- Use LOD for shader complexity (simpler shader at distance)
- Fullscreen effects: use half-resolution when acceptable

## Naming
- Shader path: `Custom/Horror/{Category}/{ShaderName}`
- Properties: `_PropertyName` (underscore prefix)
- Sub Graphs: `SG_{Name}` prefix
- Keywords: `_KEYWORD_NAME` (uppercase with underscore)
