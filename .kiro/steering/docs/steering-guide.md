---
inclusion: manual
---

# Steering Guide — Setup & Keywords

## Structure

```
.kiro/steering/
├── coding-standards/
│   └── coding-standards.md      # always — naming, organization, performance, DOTween rules
├── coding-style/
│   └── coding-style.md          # always — AI persona, response style, coding traits
├── rules/
│   ├── commit-convention.md     # auto — commit message convention
│   └── feature-rules.md        # always — rules when adding/modifying features
├── skills/
│   ├── code-smell-detector.md   # manual — auto-detect code smells
│   ├── commit-code.md           # manual — git commit workflow
│   ├── compress.md              # manual — size/asset optimization
│   ├── optimize.md              # manual — performance optimization
│   ├── refactor.md              # manual — refactor workflow & checklist
│   ├── review-code.md           # manual — code review criteria
│   ├── shader-code.md           # manual — shader writing guide
│   └── tween-animation.md      # manual — DOTween animation patterns
└── docs/
    ├── README.md                # manual — docs folder placeholder
    └── steering-guide.md        # manual — this file
```

## Inclusion Types
- `always` — auto-loaded every session (coding-standards, coding-style, feature-rules)
- `auto` — auto-loaded based on context
- `manual` — only loaded when called via `#` in chat

## Keywords to Call Manual Files

| Keyword in chat | File loaded |
|---|---|
| `#commit-code` | skills/commit-code.md |
| `#compress` | skills/compress.md |
| `#optimize` | skills/optimize.md |
| `#refactor` | skills/refactor.md |
| `#review-code` | skills/review-code.md |
| `#shader-code` | skills/shader-code.md |
| `#code-smell-detector` | skills/code-smell-detector.md |
| `#tween-animation` | skills/tween-animation.md |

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
