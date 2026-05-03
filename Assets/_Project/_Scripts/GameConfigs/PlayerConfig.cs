using UnityEngine;

/// <summary>
/// Player movement, camera, stamina configuration.
/// All tunable values — no hard-coding in PlayerCore.
/// </summary>
[CreateAssetMenu(fileName = "PlayerConfig", menuName = "Game Config/Player Config")]
public class PlayerConfig : GameConfigBase
{
    #region Movement

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 3.5f;
    [SerializeField] private float sprintSpeed = 6f;
    [SerializeField] private float crouchSpeed = 1.8f;
    [SerializeField] private float speedSmoothTime = 0.12f;

    [Header("Gravity & Ground")]
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float groundedGravity = -2f;
    [SerializeField] private float coyoteTime = 0.15f;

    [Header("Crouch")]
    [SerializeField] private float standHeight = 2f;
    [SerializeField] private float crouchHeight = 1.2f;
    [SerializeField] private float crouchTransitionSpeed = 8f;

    #endregion

    #region Stamina

    [Header("Stamina")]
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float staminaDrainRate = 20f;
    [SerializeField] private float staminaRegenRate = 15f;
    [SerializeField] private float staminaRegenDelay = 1.5f;

    #endregion

    #region Camera

    [Header("Camera — Look")]
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float verticalLookLimit = 85f;
    [SerializeField] private float lookSmoothTime = 0.03f;

    [Header("Camera — Head Bob")]
    [SerializeField] private float headBobFrequency = 8f;
    [SerializeField] private float headBobAmplitude = 0.035f;
    [SerializeField] private float sprintBobMultiplier = 1.4f;
    [SerializeField] private float crouchBobMultiplier = 0.5f;

    [Header("Camera — Tilt")]
    [SerializeField] private float strafeTiltAngle = 1.5f;
    [SerializeField] private float tiltSmoothTime = 0.15f;

    [Header("Camera — Landing Impact")]
    [SerializeField] private float landingImpactMultiplier = 0.06f;
    [SerializeField] private float landingRecoverySpeed = 6f;
    [SerializeField] private float minFallSpeedForImpact = 4f;

    #endregion

    #region Footstep

    [Header("Footstep")]
    [SerializeField] private float walkStepInterval = 0.55f;
    [SerializeField] private float sprintStepInterval = 0.35f;
    [SerializeField] private float crouchStepInterval = 0.8f;

    [Header("Footstep — Camera Shake")]
    [Tooltip("Shake intensity when walking.")]
    [SerializeField] private float walkShakeIntensity = 0.015f;
    [Tooltip("Shake intensity when sprinting.")]
    [SerializeField] private float sprintShakeIntensity = 0.035f;
    [Tooltip("Shake intensity when crouching.")]
    [SerializeField] private float crouchShakeIntensity = 0.005f;
    [Tooltip("How fast the shake decays back to zero.")]
    [SerializeField] private float shakeDecaySpeed = 8f;

    #endregion

    #region Properties — Movement

    public float WalkSpeed => walkSpeed;
    public float SprintSpeed => sprintSpeed;
    public float CrouchSpeed => crouchSpeed;
    public float SpeedSmoothTime => speedSmoothTime;
    public float Gravity => gravity;
    public float GroundedGravity => groundedGravity;
    public float CoyoteTime => coyoteTime;
    public float StandHeight => standHeight;
    public float CrouchHeight => crouchHeight;
    public float CrouchTransitionSpeed => crouchTransitionSpeed;

    #endregion

    #region Properties — Stamina

    public float MaxStamina => maxStamina;
    public float StaminaDrainRate => staminaDrainRate;
    public float StaminaRegenRate => staminaRegenRate;
    public float StaminaRegenDelay => staminaRegenDelay;

    #endregion

    #region Properties — Camera

    public float MouseSensitivity => mouseSensitivity;
    public float VerticalLookLimit => verticalLookLimit;
    public float LookSmoothTime => lookSmoothTime;
    public float HeadBobFrequency => headBobFrequency;
    public float HeadBobAmplitude => headBobAmplitude;
    public float SprintBobMultiplier => sprintBobMultiplier;
    public float CrouchBobMultiplier => crouchBobMultiplier;
    public float StrafeTiltAngle => strafeTiltAngle;
    public float TiltSmoothTime => tiltSmoothTime;
    public float LandingImpactMultiplier => landingImpactMultiplier;
    public float LandingRecoverySpeed => landingRecoverySpeed;
    public float MinFallSpeedForImpact => minFallSpeedForImpact;

    #endregion

    #region Properties — Footstep

    public float WalkStepInterval => walkStepInterval;
    public float SprintStepInterval => sprintStepInterval;
    public float CrouchStepInterval => crouchStepInterval;
    public float WalkShakeIntensity => walkShakeIntensity;
    public float SprintShakeIntensity => sprintShakeIntensity;
    public float CrouchShakeIntensity => crouchShakeIntensity;
    public float ShakeDecaySpeed => shakeDecaySpeed;

    #endregion

    #region Validation

    public override bool Validate(out string errorMessage)
    {
        if (walkSpeed <= 0f || sprintSpeed <= 0f || crouchSpeed <= 0f)
        {
            errorMessage = "Movement speeds must be positive.";
            return false;
        }

        if (maxStamina <= 0f)
        {
            errorMessage = "Max stamina must be positive.";
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }

    #endregion
}
