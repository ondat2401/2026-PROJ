---
inclusion: manual
---

# Skill: Optimize

## Workflow
1. Identify bottleneck (CPU, GPU, memory, GC, draw calls)
2. Propose optimization plan → wait for confirmation
3. Implement → validate

## Common Optimizations

### Memory / GC
- Avoid allocations in Update: string concat, LINQ, new objects
- Cache WaitForSeconds, WaitForEndOfFrame
- Use `StringBuilder` for string operations
- Object pooling for frequent instantiate/destroy
- `List<T>` with capacity hint

### CPU
- `for` instead of `foreach` in hot paths
- Cache component references (GetComponent is costly)
- Avoid `Find`, `FindObjectOfType` at runtime
- Batch operations when possible
- Stagger AI updates across frames
- Use `Physics.RaycastNonAlloc` / `OverlapSphereNonAlloc`

### GPU / Rendering (HDRP)
- Limit realtime shadow-casting lights (4-6 per view)
- Use shadow distance culling aggressively
- Bake static lighting where possible
- Volumetric fog: reduce sample count on lower quality
- Screen-space effects: half-resolution when acceptable
- LOD for 3D models (environment, enemies)
- Occlusion culling for indoor environments
- Reduce overdraw: minimize transparent materials
- Decals: limit count per area, use atlas textures

### Lighting
- Light probe density: high in gameplay areas, sparse in corridors
- Reflection probes: box projection, update mode = On Enable
- Shadow cascade count: 2-3 for indoor scenes
- Disable shadow casting on small/unimportant lights

### DOTween
- Kill tween before creating new
- Use `SetAutoKill(true)`
- Avoid tweens in Update

### Unity-Specific
- `SetActiveSafe` instead of `SetActive` (avoid redundant calls)
- Disable unused components
- Use `CompareTag` instead of `== "tag"`
- Static batching for non-moving environment objects
- GPU instancing for repeated objects (candles, debris, props)

### Horror-Specific
- AI LOD: reduce update frequency for distant enemies
- Audio: limit concurrent audio sources, use priority system
- Post-processing: quality tiers (Low/Medium/High/Ultra)
- Volumetric effects: quality scaling based on settings
