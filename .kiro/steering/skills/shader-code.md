---
inclusion: manual
---

# Skill: Shader Code

## Workflow
1. Identify visual effect requirements
2. Choose appropriate shader type
3. Propose approach → wait for confirmation
4. Implement + test

## Shader Types
- **Unlit**: UI, particles, simple effects — lightweight
- **Surface**: lighting-based materials — Unity Standard pipeline
- **Vertex/Fragment**: full control — custom effects
- **ShaderGraph**: visual authoring (if project uses URP/HDRP)

## Luna Shader Constraints (if building for Luna)
- Avoid complex shader variants
- Do not use features unsupported by WebGL
- Optimize shader instruction count
- Test on mobile browsers

## Best Practices
- Minimize texture samples
- Avoid branching in fragment shader
- Use half precision when possible
- Combine multiple effects into 1 shader pass
- Use `_MainTex_ST` for tiling/offset
- Properties use attributes: `[HDR]`, `[NoScaleOffset]`, `[Toggle]`

## Naming
- Shader path: `Custom/{Category}/{ShaderName}`
- Properties: `_PropertyName` (underscore prefix)
