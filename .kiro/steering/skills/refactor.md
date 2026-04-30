---
inclusion: manual
---

# Skill: Refactor

## Workflow
1. Read current code, identify issues
2. Propose refactor plan briefly → wait for confirmation
3. Execute refactor
4. Validate with `getDiagnostics`

## Refactor Checklist
- Extract method/class when function exceeds ~50 lines
- Remove duplicate code → extract common logic
- Replace magic numbers → const or config
- Replace inheritance → composition (when appropriate)
- Split God Object → single responsibility
- Replace switch/if chains → Strategy/State pattern
- Use EventBus instead of direct coupling
- Use interfaces for dependency inversion

## Rules
- Do not change behavior (unless fixing a bug)
- Preserve public API when possible
- Refactor in small steps, verify each step
