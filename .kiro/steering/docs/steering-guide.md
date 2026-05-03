---
inclusion: manual
---

# Steering Guide — Setup & Keywords

## Structure

```
.kiro/steering/
├── coding-standards/
│   └── coding-standards.md      # always — naming, organization, performance, HDRP, Input System rules
├── coding-style/
│   └── coding-style.md          # always — AI persona, response style, horror game context
├── rules/
│   ├── commit-convention.md     # auto — commit message convention
│   └── feature-rules.md        # always — rules when adding/modifying features (horror-aware)
├── skills/
│   ├── code-smell-detector.md   # manual — auto-detect code smells
│   ├── commit-code.md           # manual — git commit workflow
│   ├── compress.md              # manual — size/asset optimization
│   ├── enemy-ai.md             # manual — enemy AI state machine, detection, NavMesh
│   ├── first-person-player.md  # manual — FPS player controller, camera, interaction
│   ├── hdrp-lighting.md        # manual — HDRP lighting, fog, post-processing, decals
│   ├── horror-atmosphere.md    # manual — tension system, atmosphere, scare events
│   ├── optimize.md              # manual — performance optimization
│   ├── puzzle-system.md        # manual — puzzle design, types, integration
│   ├── refactor.md              # manual — refactor workflow & checklist
│   ├── review-code.md           # manual — code review criteria
│   ├── save-system.md          # manual — save/load system, ISaveable, checkpoints
│   ├── shader-code.md           # manual — shader writing guide (HDRP ShaderGraph)
│   └── tween-animation.md      # manual — DOTween animation patterns
└── docs/
    ├── README.md                # manual — docs folder placeholder
    ├── architecture.md          # always — project architecture, layers, folder structure
    └── steering-guide.md        # manual — this file
```

## Inclusion Types
- `always` — auto-loaded every session (coding-standards, coding-style, feature-rules, architecture)
- `auto` — auto-loaded based on context (commit-convention)
- `manual` — only loaded when called via `#` in chat

## Keywords to Call Manual Files

| Keyword in chat | File loaded | Description |
|---|---|---|
| `#commit-code` | skills/commit-code.md | Git commit workflow |
| `#compress` | skills/compress.md | Size/asset optimization |
| `#code-smell-detector` | skills/code-smell-detector.md | Auto-detect code smells |
| `#enemy-ai` | skills/enemy-ai.md | Enemy AI, state machine, detection |
| `#first-person-player` | skills/first-person-player.md | FPS controller, camera, interaction |
| `#hdrp-lighting` | skills/hdrp-lighting.md | HDRP lighting, fog, post-processing |
| `#horror-atmosphere` | skills/horror-atmosphere.md | Tension system, atmosphere, scares |
| `#optimize` | skills/optimize.md | Performance optimization |
| `#puzzle-system` | skills/puzzle-system.md | Puzzle design and integration |
| `#refactor` | skills/refactor.md | Refactor workflow & checklist |
| `#review-code` | skills/review-code.md | Code review criteria |
| `#save-system` | skills/save-system.md | Save/load, ISaveable, checkpoints |
| `#shader-code` | skills/shader-code.md | Shader writing (HDRP ShaderGraph) |
| `#tween-animation` | skills/tween-animation.md | DOTween animation patterns |

## How to Add New Steering Files
1. Create `.md` file in the appropriate subfolder
2. Add front-matter at the top:
   ```
   ---
   inclusion: manual
   ---
   ```
   Or `inclusion: always` if it should auto-load every session.
3. Use `#filename` in chat to load manual files.
