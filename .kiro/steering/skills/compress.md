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
- Texture: reduce resolution, use compressed formats (ETC2, ASTC)
- Audio: reduce bitrate, mono instead of stereo when possible
- Mesh: reduce poly count, remove unused UV channels
- Font: subset characters (include only needed glyphs)

## Build Size (especially Luna)
- Exclude unused SDKs, plugins, assets
- Strip unused Unity modules
- Enable minification
- Disable runtime analysis
- Check `luna.json` exclusion lists

## Tools
- Unity Profiler → memory breakdown
- Build Report → asset size analysis
- `ResizeTexture.cs` (Editor tool available in Framework)
