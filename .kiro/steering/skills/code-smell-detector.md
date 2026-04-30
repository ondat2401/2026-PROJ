---
inclusion: manual
---

# Skill: Code Smell Detector

When reading or modifying existing code, if you spot any of the following issues, immediately suggest a fix inline.

## Auto-detect & Suggest

### Hard-coded values
- Magic numbers, string literals, hardcoded paths
- → Suggest: extract to `const`, `static readonly`, `SerializeField`, or config

### Performance issues
- Allocations in Update/FixedUpdate (new, string concat, LINQ)
- Uncached GetComponent, Find, FindObjectOfType at runtime
- Missing `tween?.Kill()` before creating new DOTween
- `foreach` in hot paths
- Redundant `SetActive` calls
- → Suggest: cache, pool, use `for`, use `SetActiveSafe`

### Bad patterns
- God Object (class doing too many things)
- Singleton abuse / static state overuse
- Deep inheritance chains
- Direct coupling between unrelated systems
- → Suggest: split responsibility, use EventBus, composition, interfaces

### Code quality
- Duplicate code blocks
- Functions longer than ~50 lines
- Nested if/else deeper than 3 levels
- Empty catch blocks
- Missing null checks
- → Suggest: extract method, early return, guard clauses

## Output Format
When detected, append a brief suggestion at the end of your response:

```
💡 Code smell detected:
- [file:line] Issue description → suggested fix
```

Keep suggestions concise. Do not fix automatically — propose and wait for confirmation.
