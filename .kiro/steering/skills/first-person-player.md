---
inclusion: manual
---

# Skill: First-Person Player Controller (Horror)

## Workflow
1. Identify player feature requirements
2. Propose approach → wait for confirmation
3. Implement as ICore, register with CoreManager
4. Input via InputManager + EventBus

## Player Systems Overview
- **Movement**: CharacterController-based, walk/run/crouch
- **Camera**: First-person mouse look, head bob, camera effects
- **Stamina**: Sprint costs stamina, regenerates when not sprinting
- **Health**: Damage from enemies/environment, healing items
- **Interaction**: Raycast-based, interact with objects in range
- **Flashlight**: Toggle on/off, battery drain, recharge with items
- **Inventory**: Carry items, use items, examine items

## Movement System
- Use `CharacterController` (not Rigidbody) for precise FPS control
- Gravity handled manually via `CharacterController.Move()`
- Ground check via `CharacterController.isGrounded`
- Crouch: reduce CharacterController height, lower camera

### Movement Parameters (via PlayerConfig SO)
| Parameter | Description | Default |
|-----------|-------------|---------|
| walkSpeed | Normal walk speed | 3.5 |
| runSpeed | Sprint speed | 6.0 |
| crouchSpeed | Crouch walk speed | 1.5 |
| gravity | Gravity force | -9.81 |
| jumpHeight | Jump height (if enabled) | 0 (disabled) |
| staminaMax | Max stamina | 100 |
| staminaDrainRate | Stamina drain while sprinting | 20/sec |
| staminaRegenRate | Stamina regen while not sprinting | 10/sec |
| staminaRegenDelay | Delay before regen starts | 1.5 sec |

## Camera System
- Mouse look: X-axis rotates player body, Y-axis rotates camera pivot
- Clamp vertical look: -80° to 80°
- Head bob: sine wave on camera local position while moving
- Camera effects via EventBus:
  - Shake (damage, explosion)
  - Tilt (lean, drunk effect)
  - FOV change (sprint zoom, scare zoom)

### Head Bob Pattern
```csharp
float bobX = Mathf.Sin(Time.time * bobFrequency) * bobAmountX;
float bobY = Mathf.Abs(Mathf.Sin(Time.time * bobFrequency)) * bobAmountY;
cameraTransform.localPosition = defaultCamPos + new Vector3(bobX, bobY, 0f);
```

## Interaction System
- Raycast from camera center, fixed distance (default 2.5m)
- `IInteractable` interface on interactable objects
- Show interaction prompt on HUD when looking at interactable
- Input action triggers interaction

```csharp
public interface IInteractable
{
    string InteractionPrompt { get; }
    bool CanInteract { get; }
    void Interact(PlayerCore player);
}
```

## Flashlight System
- Child of camera (follows look direction)
- HDRP Spot Light with volumetric enabled
- Battery drains while on, recharges with battery items
- Flicker effect at low battery (< 20%)
- Enemies may react to flashlight (detection modifier)

## Health System
- Damage via EventBus: `PlayerDamageEvent`
- Visual feedback: screen red flash, vignette pulse
- Audio feedback: pain grunt, heartbeat at low health
- Death: trigger GameOver state via GameManager

## EventBus Events
```csharp
// Player publishes
public struct PlayerMovedEvent { public Vector3 Position; public float Speed; public bool IsCrouching; }
public struct PlayerMadeNoiseEvent { public Vector3 Position; public float Loudness; }
public struct PlayerInteractEvent { public IInteractable Target; }
public struct PlayerDiedEvent { }

// Player subscribes
public struct PlayerDamageEvent { public float Damage; public Vector3 Source; }
public struct PlayerHealEvent { public float Amount; }
public struct CameraShakeEvent { public float Intensity; public float Duration; }
public struct FlashlightToggleEvent { }
```

## Input Mapping (Input System)
| Action | Default Binding | Description |
|--------|----------------|-------------|
| Move | WASD | Movement |
| Look | Mouse Delta | Camera rotation |
| Sprint | Left Shift (hold) | Run |
| Crouch | Left Ctrl (toggle) | Crouch |
| Interact | E | Interact with object |
| Flashlight | F | Toggle flashlight |
| Inventory | Tab / I | Open inventory |
| Pause | Escape | Pause menu |

## Performance
- Cache CharacterController, Camera, Transform references
- Use `Physics.RaycastNonAlloc` for interaction raycast
- Head bob calculation only when moving
- Flashlight volumetric: reduce quality when not in focus
