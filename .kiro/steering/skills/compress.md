---
inclusion: manual
---

# Skill: Compress / Size Optimization

## Workflow
1. Analyze target (code, assets, build size)
2. Propose compression strategy → wait for confirmation
3. Implement

## Code Compression
- Remove dead code, unused imports
- Merge duplicate logic
- Simplify complex expressions
- Remove verbose comments (keep meaningful ones)

## Asset Compression

### Textures
- Reduce resolution where not noticeable (distant objects, small props)
- Use compressed formats: BC7 (quality), BC5 (normal maps), BC4 (single channel)
- HDRP: use streaming mipmaps for large textures
- Normal maps: use BC5 format (2-channel compression)
- Environment textures: atlas where possible

### Audio
- BGM: Vorbis compression, quality 70-80%
- SFX: ADPCM for short clips, Vorbis for longer
- Ambience: Vorbis, streaming for long loops
- Mono for non-spatial sounds, stereo only when needed

### 3D Models
- Reduce poly count for non-hero objects
- Remove unused UV channels
- Compress mesh data (vertex compression)
- LOD groups for environment objects
- Combine static meshes where possible

### Lighting
- Lightmap resolution: balance quality vs size
- Light probe density: reduce in non-gameplay areas
- Reflection probe resolution: 256 for most, 512 for key areas

## Build Size
- Strip unused Unity modules (Edit > Project Settings > Player)
- Exclude unused packages
- Enable managed code stripping (IL2CPP)
- Addressables for on-demand asset loading
- Scene streaming for large levels

## Tools
- Unity Profiler → memory breakdown
- Build Report → asset size analysis
- Frame Debugger → draw call analysis
- HDRP Render Pipeline Debug → rendering stats
