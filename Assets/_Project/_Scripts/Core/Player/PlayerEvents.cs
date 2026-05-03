using UnityEngine;

/// <summary>
/// All player-related events published via EventBus.
/// </summary>

#region Movement Events

/// <summary>
/// Published every frame player is moving. Use for footstep audio, camera effects.
/// </summary>
public struct PlayerMovedEvent
{
    public Vector3 Velocity;
    public float Speed;
    public bool IsGrounded;
    public bool IsSprinting;
    public bool IsCrouching;
}

/// <summary>
/// Published when player lands after being airborne.
/// FallSpeed = vertical speed at moment of landing (positive = downward).
/// </summary>
public struct PlayerLandedEvent
{
    public float FallSpeed;
}

/// <summary>
/// Published when sprint state changes.
/// </summary>
public struct PlayerSprintChangedEvent
{
    public bool IsSprinting;
}

/// <summary>
/// Published when crouch state changes.
/// </summary>
public struct PlayerCrouchChangedEvent
{
    public bool IsCrouching;
}

#endregion

#region Stamina Events

/// <summary>
/// Published when stamina value changes.
/// </summary>
public struct PlayerStaminaChangedEvent
{
    public float Current;
    public float Max;
    public float Normalized;
}

/// <summary>
/// Published when stamina is fully depleted.
/// </summary>
public struct PlayerStaminaDepletedEvent { }

#endregion

#region Footstep Events

/// <summary>
/// Published at footstep intervals based on movement speed.
/// AudioManager or other systems can subscribe to play SFX.
/// </summary>
public struct PlayerFootstepEvent
{
    public Vector3 Position;
    public float Speed;
    public bool IsSprinting;
    public bool IsCrouching;
}

#endregion
