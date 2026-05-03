using UnityEngine;

/// <summary>
/// MonoBehaviour placed on the Player GameObject.
/// Wires up PlayerCore (ICore) with CharacterController + Camera references and registers it.
/// This is the ONLY MonoBehaviour on the player for movement — all logic lives in PlayerCore.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerSetup : MonoBehaviour
{
    #region Serialized Fields

    [Header("Config")]
    [SerializeField] private PlayerConfig playerConfig;

    [Header("References")]
    [SerializeField] private Transform cameraTransform;

    [Header("Registration")]
    [Tooltip("Core priority. Lower = earlier update.")]
    [SerializeField] private int corePriority = 0;

    #endregion

    #region Private Fields

    private PlayerCore playerCore;

    #endregion

    #region Unity Lifecycle

    private void Start()
    {
        if (playerConfig == null)
        {
            SDebug.LogError("[PlayerSetup] PlayerConfig is not assigned!");
            enabled = false;
            return;
        }

        if (cameraTransform == null)
        {
            SDebug.LogError("[PlayerSetup] Camera Transform is not assigned!");
            enabled = false;
            return;
        }

        if (!CoreManager.IsInstanceValid())
        {
            SDebug.LogError("[PlayerSetup] CoreManager not found! Ensure it exists in the scene.");
            enabled = false;
            return;
        }

        CharacterController cc = GetComponent<CharacterController>();
        playerCore = new PlayerCore(cc, cameraTransform, playerConfig);
        CoreManager.Instance.Register(playerCore, corePriority);

        SDebug.Log("[PlayerSetup] PlayerCore registered");
    }

    private void OnDestroy()
    {
        if (playerCore != null && CoreManager.IsInstanceValid())
        {
            CoreManager.Instance.Unregister(playerCore);
            SDebug.Log("[PlayerSetup] PlayerCore unregistered");
        }
    }

    #endregion
}
