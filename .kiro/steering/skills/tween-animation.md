---
inclusion: manual
---

# Skill: Tween Animation (DOTween)

## Workflow
1. Identify animation requirements (what moves, fades, scales, etc.)
2. Propose tween sequence briefly → wait for confirmation
3. Implement using DOTween + existing `MegaExtension` helpers
4. Always kill previous tweens before creating new ones

## Existing Helpers (MegaExtension.cs)
Use these first before writing raw DOTween:
- `go.SetActiveScale(true/false)` — scale in/out with auto SetActive
- `go.ScaleTo(scale)` — scale to specific size
- `img.Fade(target, time)` — fade Image alpha
- `txt.Fade(target, time)` — fade Text alpha
- `go.SetActiveSafe(bool)` — safe SetActive (avoids redundant calls)

## DOTween Rules
- Always `tween?.Kill()` before creating new tween on same target
- Always use `SetEase()` — never leave default
- Use `OnComplete()` for callbacks
- Use `SetDelay()` instead of coroutine waits
- Use `DOTween.Sequence()` for chained/parallel animations

## Default Eases
| Animation type | Default Ease |
|---|---|
| Scale in/out | `Ease.OutBack` |
| Fade | `Ease.Linear` |
| Move | `Ease.OutQuad` |
| Bounce | `Ease.OutBounce` |
| Punch | `Ease.OutElastic` |

## Common Patterns

### Scale popup
```csharp
transform.localScale = Vector3.zero;
transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
```

### Fade in → action → fade out
```csharp
var seq = DOTween.Sequence();
seq.Append(canvasGroup.DOFade(1f, 0.2f));
seq.AppendInterval(1f);
seq.Append(canvasGroup.DOFade(0f, 0.2f));
seq.OnComplete(() => gameObject.SetActiveSafe(false));
```

### Move + scale combo
```csharp
var seq = DOTween.Sequence();
seq.Join(transform.DOLocalMove(targetPos, 0.4f).SetEase(Ease.OutQuad));
seq.Join(transform.DOScale(1.2f, 0.4f).SetEase(Ease.OutBack));
```

### Punch effect
```csharp
transform.DOPunchScale(Vector3.one * 0.2f, 0.3f, 5, 0.5f);
```

### Loop animation
```csharp
transform.DOScale(1.1f, 0.5f)
    .SetEase(Ease.InOutSine)
    .SetLoops(-1, LoopType.Yoyo);
```

## Performance Notes
- Store tween reference if you need to kill it later
- Use `SetAutoKill(true)` (default) for one-shot animations
- Use `SetAutoKill(false)` + manual kill for reusable tweens
- Avoid creating tweens in Update — use Sequence or loops instead
