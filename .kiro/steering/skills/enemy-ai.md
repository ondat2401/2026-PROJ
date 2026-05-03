---
inclusion: manual
---

# Skill: Enemy AI (Horror)

## Workflow
1. Define enemy type and behavior requirements
2. Design state machine states and transitions
3. Propose approach → wait for confirmation
4. Implement using ICore + NavMesh + EventBus

## AI Architecture
- Each enemy type has its own state machine
- States implement a common `IEnemyState` interface
- AI logic registered as ICore with CoreManager
- Communication via EventBus (detection events, alert events)
- NavMeshAgent for pathfinding

## State Machine Pattern
```
IEnemyState
├── IdleState        — patrol point, wait, look around
├── PatrolState      — follow waypoints, random patrol
├── InvestigateState — heard noise, go to last known position
├── ChaseState       — player detected, pursue aggressively
├── SearchState      — lost player, search nearby area
├── AttackState      — in range, attack player
└── RetreatState     — (optional) flee to safe position
```

## Detection System
- **Vision cone**: Raycast-based, configurable angle + distance
- **Hearing radius**: Sphere overlap, sound events have loudness
- **Proximity**: Close-range detection regardless of line-of-sight
- Detection is NOT instant — use awareness meter (0→100)
- Awareness decays over time when player is not detected

### Detection Parameters (via EnemyConfig SO)
| Parameter | Description | Default |
|-----------|-------------|---------|
| viewAngle | Vision cone half-angle | 55° |
| viewDistance | Max sight range | 15m |
| hearingRadius | Sound detection range | 10m |
| awarenessGainRate | How fast awareness builds | 30/sec |
| awarenessDecayRate | How fast awareness drops | 15/sec |
| chaseThreshold | Awareness level to start chase | 80 |
| searchThreshold | Awareness level to start search | 40 |

## NavMesh Integration
- Use NavMeshAgent for pathfinding
- Set agent parameters per enemy type (speed, acceleration, stopping distance)
- Use NavMesh.SamplePosition for valid position checks
- Off-mesh links for climbing, jumping, crawling through vents

## Horror AI Behaviors
- **Patrol with personality**: Random pauses, head turns, idle animations
- **Sound investigation**: Move to sound source, look around, return to patrol
- **Chase with prediction**: Predict player path, cut corners
- **Search pattern**: Spiral search from last known position
- **Ambient presence**: Appear in distance, disappear when player looks away
- **Door interaction**: Open/break doors during chase

## EventBus Integration
```csharp
// Enemy publishes
EventBus.Publish(new EnemyDetectedPlayerEvent { Enemy = this, DetectionLevel = awareness });
EventBus.Publish(new EnemyStateChangedEvent { Enemy = this, NewState = currentState });
EventBus.Publish(new EnemyAttackEvent { Enemy = this, Damage = attackDamage });

// Enemy subscribes
EventBus.Subscribe<PlayerMadeNoiseEvent>(OnPlayerMadeNoise);
EventBus.Subscribe<TensionChangedEvent>(OnTensionChanged);
```

## Performance
- Use `Physics.OverlapSphereNonAlloc` for detection
- Stagger AI updates (not every frame — use timer intervals)
- LOD for AI: reduce update frequency when far from player
- Pool enemy instances with ObjectPoolManager
- Cache NavMeshAgent and Transform references

## Config (ScriptableObject)
```csharp
public class EnemyConfig : GameConfigBase
{
    [Header("Detection")]
    [SerializeField] private float viewAngle = 55f;
    [SerializeField] private float viewDistance = 15f;
    [SerializeField] private float hearingRadius = 10f;
    
    [Header("Movement")]
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float chaseSpeed = 5f;
    
    [Header("Combat")]
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackDamage = 25f;
    [SerializeField] private float attackCooldown = 1.5f;
}
```
