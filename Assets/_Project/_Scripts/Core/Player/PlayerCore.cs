using UnityEngine;

/// <summary>
/// First-person player controller using CharacterController.
/// Handles: movement, sprint, crouch, gravity, stamina, footstep,
///          mouse look, head bob, strafe tilt, landing impact.
/// Registered as ICore — all logic runs via CoreManager.
/// </summary>
public class PlayerCore : ICore
{
    #region Private Fields — References

    private readonly CharacterController controller;
    private readonly Transform playerTransform;
    private readonly Transform cameraTransform;
    private readonly PlayerConfig config;

    #endregion

    #region Private Fields — Movement

    private Vector3 velocity;
    private float currentSpeed;
    private float speedSmoothVelocity;
    private float targetSpeed;
    private bool isSprinting;
    private bool isCrouching;

    #endregion

    #region Private Fields — Ground & Gravity

    private bool wasGrounded;
    private float coyoteTimer;
    private float verticalVelocity;

    #endregion

    #region Private Fields — Stamina

    private float currentStamina;
    private float staminaRegenTimer;
    private float lastStaminaNormalized;

    #endregion

    #region Private Fields — Footstep

    private float footstepTimer;

    #endregion

    #region Private Fields — Crouch

    private float currentHeight;
    private float targetHeight;

    #endregion

    #region Private Fields — Camera Look

    private float xRotation;
    private float yRotation;
    private float xRotationVelocity;
    private float yRotationVelocity;
    private float targetXRotation;
    private float targetYRotation;

    #endregion

    #region Private Fields — Camera Effects

    private float bobTimer;
    private float bobOffsetY;
    private float bobOffsetX;
    private float defaultCamLocalY;
    private float currentTilt;
    private float tiltVelocity;
    private float landingOffset;

    // Footstep shake — impulse-based, random direction per step
    private float shakeOffsetX;
    private float shakeOffsetY;
    private float shakeIntensity;

    #endregion

    #region Private Fields — Cache

    private float deltaTime;

    #endregion

    #region Properties

    public bool IsGrounded => controller.isGrounded || coyoteTimer > 0f;
    public bool IsSprinting => isSprinting;
    public bool IsCrouching => isCrouching;
    public float CurrentSpeed => currentSpeed;
    public float StaminaNormalized => currentStamina / config.MaxStamina;
    public Vector3 Velocity => velocity;
    public Transform Transform => playerTransform;

    #endregion

    #region Constructor

    public PlayerCore(CharacterController controller, Transform cameraTransform, PlayerConfig config)
    {
        this.controller = controller;
        this.config = config;
        this.playerTransform = controller.transform;
        this.cameraTransform = cameraTransform;
    }

    #endregion

    #region ICore Implementation

    public void OnAwake()
    {
        currentStamina = config.MaxStamina;
        currentHeight = config.StandHeight;
        targetHeight = config.StandHeight;
        controller.height = config.StandHeight;
        defaultCamLocalY = cameraTransform.localPosition.y;

        InputManager.Instance.LockCursor();

        SDebug.Log("[PlayerCore] Initialized");
    }

    public void OnStart() { }

    public void OnUpdate()
    {
        deltaTime = Time.deltaTime;

        // Movement
        UpdateGroundState();
        UpdateCrouch();
        UpdateSprint();
        UpdateMovement();
        UpdateGravity();
        UpdateStamina();
        UpdateFootstep();
        ApplyMovement();

        // Camera (after movement so position is final)
        UpdateLook();
        UpdateHeadBob();
        UpdateStrafeTilt();
        UpdateLandingImpact();
        UpdateFootstepShake();
        ApplyCamera();

        PublishMoveEvent();
    }

    public void OnFixedUpdate() { }

    #endregion

    #region Private Methods — Ground

    private void UpdateGroundState()
    {
        bool grounded = controller.isGrounded;

        if (grounded)
        {
            coyoteTimer = config.CoyoteTime;

            // Landing detection
            if (!wasGrounded && verticalVelocity < -config.MinFallSpeedForImpact)
            {
                float fallSpeed = Mathf.Abs(verticalVelocity);
                float impact = fallSpeed * config.LandingImpactMultiplier;
                landingOffset = -Mathf.Clamp(impact, 0f, 0.3f);

                EventBus.Publish(new PlayerLandedEvent { FallSpeed = fallSpeed });
            }
        }
        else
        {
            coyoteTimer -= deltaTime;
        }

        wasGrounded = grounded;
    }

    #endregion

    #region Private Methods — Movement

    private void UpdateMovement()
    {
        Vector2 input = InputManager.Instance.MoveInput;

        if (input.sqrMagnitude < 0.01f)
        {
            targetSpeed = 0f;
        }
        else if (isCrouching)
        {
            targetSpeed = config.CrouchSpeed;
        }
        else if (isSprinting)
        {
            targetSpeed = config.SprintSpeed;
        }
        else
        {
            targetSpeed = config.WalkSpeed;
        }

        // Smooth speed transition for game feel
        currentSpeed = Mathf.SmoothDamp(currentSpeed, targetSpeed, ref speedSmoothVelocity, config.SpeedSmoothTime);

        // Direction relative to player facing
        Vector3 moveDir = playerTransform.right * input.x + playerTransform.forward * input.y;
        velocity = moveDir * currentSpeed;
    }

    private void ApplyMovement()
    {
        Vector3 finalMove = velocity + Vector3.up * verticalVelocity;
        controller.Move(finalMove * deltaTime);
    }

    #endregion

    #region Private Methods — Gravity

    private void UpdateGravity()
    {
        if (IsGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = config.GroundedGravity;
        }
        else
        {
            verticalVelocity += config.Gravity * deltaTime;
        }
    }

    #endregion

    #region Private Methods — Sprint

    private void UpdateSprint()
    {
        bool wantsSprint = InputManager.Instance.SprintHeld
                           && InputManager.Instance.HasMoveInput
                           && !isCrouching
                           && currentStamina > 0f;

        if (wantsSprint != isSprinting)
        {
            isSprinting = wantsSprint;
            EventBus.Publish(new PlayerSprintChangedEvent { IsSprinting = isSprinting });
        }
    }

    #endregion

    #region Private Methods — Crouch

    private void UpdateCrouch()
    {
        if (InputManager.Instance.CrouchPressed)
        {
            isCrouching = !isCrouching;

            if (isCrouching && isSprinting)
            {
                isSprinting = false;
                EventBus.Publish(new PlayerSprintChangedEvent { IsSprinting = false });
            }

            targetHeight = isCrouching ? config.CrouchHeight : config.StandHeight;
            EventBus.Publish(new PlayerCrouchChangedEvent { IsCrouching = isCrouching });
        }

        if (!Mathf.Approximately(currentHeight, targetHeight))
        {
            currentHeight = Mathf.Lerp(currentHeight, targetHeight, deltaTime * config.CrouchTransitionSpeed);
            controller.height = currentHeight;
            controller.center = new Vector3(0f, currentHeight * 0.5f, 0f);
        }
    }

    #endregion

    #region Private Methods — Stamina

    private void UpdateStamina()
    {
        if (isSprinting)
        {
            currentStamina -= config.StaminaDrainRate * deltaTime;
            staminaRegenTimer = config.StaminaRegenDelay;

            if (currentStamina <= 0f)
            {
                currentStamina = 0f;
                isSprinting = false;
                EventBus.Publish(new PlayerSprintChangedEvent { IsSprinting = false });
                EventBus.Publish(new PlayerStaminaDepletedEvent());
            }
        }
        else
        {
            staminaRegenTimer -= deltaTime;

            if (staminaRegenTimer <= 0f && currentStamina < config.MaxStamina)
            {
                currentStamina += config.StaminaRegenRate * deltaTime;
                currentStamina = Mathf.Min(currentStamina, config.MaxStamina);
            }
        }

        float normalized = currentStamina / config.MaxStamina;
        if (Mathf.Abs(normalized - lastStaminaNormalized) > 0.005f)
        {
            lastStaminaNormalized = normalized;
            EventBus.Publish(new PlayerStaminaChangedEvent
            {
                Current = currentStamina,
                Max = config.MaxStamina,
                Normalized = normalized
            });
        }
    }

    #endregion

    #region Private Methods — Footstep

    private void UpdateFootstep()
    {
        if (!IsGrounded) return;
        if (currentSpeed < 0.5f) return;

        float interval = isSprinting ? config.SprintStepInterval
                       : isCrouching ? config.CrouchStepInterval
                       : config.WalkStepInterval;

        footstepTimer -= deltaTime;

        if (footstepTimer <= 0f)
        {
            footstepTimer = interval;

            // Trigger camera shake impulse
            shakeIntensity = isSprinting ? config.SprintShakeIntensity
                           : isCrouching ? config.CrouchShakeIntensity
                           : config.WalkShakeIntensity;

            // Random direction per step for organic feel
            float angle = Random.Range(0f, Mathf.PI * 2f);
            shakeOffsetX = Mathf.Cos(angle) * shakeIntensity;
            shakeOffsetY = Mathf.Sin(angle) * shakeIntensity;

            EventBus.Publish(new PlayerFootstepEvent
            {
                Position = playerTransform.position,
                Speed = currentSpeed,
                IsSprinting = isSprinting,
                IsCrouching = isCrouching
            });
        }
    }

    #endregion

    #region Private Methods — Camera Look

    private void UpdateLook()
    {
        Vector2 lookInput = InputManager.Instance.LookInput;

        targetYRotation += lookInput.x * config.MouseSensitivity;
        targetXRotation -= lookInput.y * config.MouseSensitivity;
        targetXRotation = Mathf.Clamp(targetXRotation, -config.VerticalLookLimit, config.VerticalLookLimit);

        // Smooth look for cinematic horror feel
        xRotation = Mathf.SmoothDamp(xRotation, targetXRotation, ref xRotationVelocity, config.LookSmoothTime);
        yRotation = Mathf.SmoothDamp(yRotation, targetYRotation, ref yRotationVelocity, config.LookSmoothTime);
    }

    #endregion

    #region Private Methods — Camera Effects

    private void UpdateHeadBob()
    {
        bool hasInput = InputManager.Instance.MoveInput.sqrMagnitude > 0.01f;

        float speed = 0f;
        if (hasInput && IsGrounded)
        {
            speed = isCrouching ? config.CrouchBobMultiplier
                  : isSprinting ? config.SprintBobMultiplier
                  : 1f;
        }

        if (speed > 0.01f)
        {
            bobTimer += deltaTime * config.HeadBobFrequency * speed;
            bobOffsetY = Mathf.Sin(bobTimer) * config.HeadBobAmplitude;
            bobOffsetX = Mathf.Cos(bobTimer * 0.5f) * config.HeadBobAmplitude * 0.5f;
        }
        else
        {
            bobTimer = 0f;
            bobOffsetY = Mathf.Lerp(bobOffsetY, 0f, deltaTime * 8f);
            bobOffsetX = Mathf.Lerp(bobOffsetX, 0f, deltaTime * 8f);
        }
    }

    private void UpdateStrafeTilt()
    {
        float moveX = InputManager.Instance.MoveInput.x;
        float targetTiltAngle = -moveX * config.StrafeTiltAngle;
        currentTilt = Mathf.SmoothDamp(currentTilt, targetTiltAngle, ref tiltVelocity, config.TiltSmoothTime);
    }

    private void UpdateLandingImpact()
    {
        if (landingOffset >= 0f) return;

        landingOffset = Mathf.Lerp(landingOffset, 0f, deltaTime * config.LandingRecoverySpeed);

        if (landingOffset > -0.001f)
            landingOffset = 0f;
    }

    private void UpdateFootstepShake()
    {
        // Decay shake offset back to zero
        float decay = deltaTime * config.ShakeDecaySpeed;
        shakeOffsetX = Mathf.Lerp(shakeOffsetX, 0f, decay);
        shakeOffsetY = Mathf.Lerp(shakeOffsetY, 0f, decay);
    }

    #endregion

    #region Private Methods — Camera Apply

    private void ApplyCamera()
    {
        // Yaw rotates the player body — so movement direction follows look
        playerTransform.rotation = Quaternion.Euler(0f, yRotation, 0f);

        // Pitch + tilt + shake rotation on camera
        cameraTransform.localRotation = Quaternion.Euler(xRotation + shakeOffsetY * 10f, shakeOffsetX * 10f, currentTilt);

        // Head bob + landing impact + shake position offset
        float finalY = defaultCamLocalY + bobOffsetY + landingOffset + shakeOffsetY;
        Vector3 localPos = cameraTransform.localPosition;
        localPos.y = finalY;
        localPos.x = bobOffsetX + shakeOffsetX;
        cameraTransform.localPosition = localPos;
    }

    #endregion

    #region Private Methods — Events

    private void PublishMoveEvent()
    {
        EventBus.Publish(new PlayerMovedEvent
        {
            Velocity = velocity,
            Speed = currentSpeed,
            IsGrounded = IsGrounded,
            IsSprinting = isSprinting,
            IsCrouching = isCrouching
        });
    }

    #endregion
}
