---
inclusion: manual
---

# Skill: Commit Code

## Workflow
1. Check `git status` to see changed files
2. Brief diff review
3. Create commit message: `type(scope): description`
   - Types: `feat`, `fix`, `refactor`, `style`, `docs`, `chore`, `perf`
   - Scope: module/feature name (e.g. `audio`, `gui`, `core`)
4. Stage related files → commit

## Commit Message Examples
```
feat(gui): add SettingsScreen with volume controls
fix(audio): fix SFX pool not returning to pool on disable
refactor(core): extract game state logic into ICore
perf(pool): optimize ObjectPoolManager warm-up
docs(readme): update AudioManager documentation
```

## Rules
- Each commit contains only 1 logical change
- Never commit `.meta` files alone (always with their source file)
- Do not commit debug/test code
