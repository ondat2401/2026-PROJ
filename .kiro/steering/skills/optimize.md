---
inclusion: manual
---

# Skill: Optimize

## Workflow
1. Identify bottleneck (CPU, memory, GC, draw calls)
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

### Rendering
- Reduce draw calls: atlas, batching
- Disable unused renderers
- LOD for 3D objects
- Particle system: reduce count, simple materials

### DOTween
- Kill tween before creating new
- Use `SetAutoKill(true)`
- Avoid tweens in Update

### Unity-Specific
- `SetActiveSafe` instead of `SetActive` (avoid redundant calls)
- Disable unused components
- Use `CompareTag` instead of `== "tag"`
