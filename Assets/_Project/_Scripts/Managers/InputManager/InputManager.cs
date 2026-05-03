using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Centralized input reading via Unity Input System.
/// Reads raw input values each frame — other systems query via properties.
/// No EventBus spam per frame; systems read directly from InputManager.Instance.
/// </summary>
public class InputManager : SingletonMonoDontDestroy<InputManager>
{
    #region Serialized Fields

    [Header("Input")]
    [SerializeField] private InputActionAsset inputActionAsset;

    #endregion

    #region Private Fields

    // Cached action references
    private InputAction moveAction;
    private InputAction lookAction;
    private InputAction sprintAction;
    private InputAction crouchAction;
    private InputAction jumpAction;
    private InputAction interactAction;
    private InputAction attackAction;

    // Cached input values — updated every frame
    private Vector2 moveInput;
    private Vector2 lookInput;
    private bool sprintHeld;
    private bool crouchPressed;
    private bool jumpPressed;
    private bool interactPressed;
    private bool attackPressed;

    #endregion

    #region Properties

    public Vector2 MoveInput => moveInput;
    public Vector2 LookInput => lookInput;
    public bool SprintHeld => sprintHeld;
    public bool CrouchPressed => crouchPressed;
    public bool JumpPressed => jumpPressed;
    public bool InteractPressed => interactPressed;
    public bool AttackPressed => attackPressed;

    /// <summary>
    /// True when any gameplay input is being received.
    /// </summary>
    public bool HasMoveInput => moveInput.sqrMagnitude > 0.01f;

    #endregion

    #region Unity Lifecycle

    protected override void Awake()
    {
        base.Awake();
        CacheActions();
    }

    private void OnEnable()
    {
        if (inputActionAsset == null) return;
        inputActionAsset.FindActionMap("Player")?.Enable();
    }

    private void OnDisable()
    {
        if (inputActionAsset == null) return;
        inputActionAsset.FindActionMap("Player")?.Disable();
    }

    private void Update()
    {
        ReadInput();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Lock cursor for gameplay.
    /// </summary>
    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    /// <summary>
    /// Unlock cursor for UI.
    /// </summary>
    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    /// <summary>
    /// Enable/disable player input map.
    /// </summary>
    public void SetPlayerInputEnabled(bool enabled)
    {
        var playerMap = inputActionAsset?.FindActionMap("Player");
        if (playerMap == null) return;

        if (enabled)
            playerMap.Enable();
        else
            playerMap.Disable();
    }

    #endregion

    #region Private Methods

    private void CacheActions()
    {
        if (inputActionAsset == null)
        {
            SDebug.LogError("[InputManager] InputActionAsset is not assigned!");
            return;
        }

        var playerMap = inputActionAsset.FindActionMap("Player");
        if (playerMap == null)
        {
            SDebug.LogError("[InputManager] 'Player' action map not found in InputActionAsset!");
            return;
        }

        moveAction = playerMap.FindAction("Move");
        lookAction = playerMap.FindAction("Look");
        sprintAction = playerMap.FindAction("Sprint");
        crouchAction = playerMap.FindAction("Crouch");
        jumpAction = playerMap.FindAction("Jump");
        interactAction = playerMap.FindAction("Interact");
        attackAction = playerMap.FindAction("Attack");

        SDebug.Log("[InputManager] Actions cached");
    }

    private void ReadInput()
    {
        if (moveAction == null) return;

        moveInput = moveAction.ReadValue<Vector2>();
        lookInput = lookAction.ReadValue<Vector2>();
        sprintHeld = sprintAction.IsPressed();
        crouchPressed = crouchAction.WasPressedThisFrame();
        jumpPressed = jumpAction.WasPressedThisFrame();
        interactPressed = interactAction.WasPressedThisFrame();
        attackPressed = attackAction.WasPressedThisFrame();
    }

    #endregion
}
