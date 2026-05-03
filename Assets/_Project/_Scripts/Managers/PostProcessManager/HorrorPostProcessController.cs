using System;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Runtime controller — điều khiển tất cả custom post-process effects theo gameplay.
/// Gắn vào GameObject có Volume component.
/// 
/// Cách dùng:
/// 1. Gắn script này lên cùng GameObject với Volume
/// 2. Volume profile phải có: PixelationEffect, ColorQuantizationEffect, StaticNoiseEffect
/// 3. Gọi SetTension(0-1) từ HorrorCore hoặc EventBus để thay đổi visual
/// 4. Gọi TriggerGlitch() khi có scare event
/// </summary>
public class HorrorPostProcessController : MonoBehaviour
{
    #region Serialized Fields

    [Header("References")]
    [SerializeField] private Volume volume;

    [Header("Tension Mapping — Static Noise")]
    [Tooltip("Noise intensity at max tension.")]
    [SerializeField] private float maxNoiseIntensity = 0.15f;

    [Tooltip("Scanline intensity at max tension.")]
    [SerializeField] private float maxScanlineIntensity = 0.3f;

    [Tooltip("VHS distortion frequency at max tension.")]
    [SerializeField] private float maxDistortionFrequency = 0.4f;

    [Tooltip("VHS distortion strength at max tension.")]
    [SerializeField] private float maxDistortionStrength = 0.02f;

    [Header("Tension Mapping — Color")]
    [Tooltip("Extra desaturation at max tension (added to base).")]
    [SerializeField] private float maxTensionDesaturation = -20f;

    [Header("Glitch Settings")]
    [Tooltip("Noise intensity during glitch burst.")]
    [SerializeField] private float glitchNoiseIntensity = 0.6f;

    [Tooltip("Distortion strength during glitch burst.")]
    [SerializeField] private float glitchDistortionStrength = 0.04f;

    [Tooltip("Glitch duration in seconds.")]
    [SerializeField] private float glitchDuration = 0.3f;

    [Header("Smoothing")]
    [Tooltip("How fast effects lerp to target values.")]
    [SerializeField] private float lerpSpeed = 3f;

    #endregion

    #region Private Fields

    private StaticNoiseEffect staticNoise;
    private PixelationEffect pixelation;
    private ColorQuantizationEffect colorQuantization;

    private float currentTension;
    private float targetTension;
    private float glitchTimer;
    private float glitchTotalDuration;
    private bool isGlitching;
    private bool tensionDirty = true;

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        if (volume == null)
        {
            volume = GetComponent<Volume>();
        }

        if (volume == null || volume.profile == null)
        {
            SDebug.LogError("[HorrorPostProcess] Volume or Profile not found");
            enabled = false;
            return;
        }

        // Cache effect references
        volume.profile.TryGet(out staticNoise);
        volume.profile.TryGet(out pixelation);
        volume.profile.TryGet(out colorQuantization);

        if (staticNoise == null)
        {
            SDebug.LogWarning("[HorrorPostProcess] StaticNoiseEffect not found in Volume Profile");
        }
    }

    private void Update()
    {
        UpdateGlitch();
        UpdateTension();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Set tension level (0 = calm, 1 = max fear).
    /// Gọi từ HorrorCore hoặc EventBus handler.
    /// </summary>
    public void SetTension(float tension)
    {
        float clamped = Mathf.Clamp01(tension);
        if (Mathf.Approximately(targetTension, clamped)) return;
        targetTension = clamped;
        tensionDirty = true;
    }

    /// <summary>
    /// Trigger a short glitch burst — dùng cho jump scare, sự kiện kinh dị.
    /// </summary>
    public void TriggerGlitch()
    {
        glitchTotalDuration = glitchDuration;
        glitchTimer = glitchDuration;
        isGlitching = true;
    }

    /// <summary>
    /// Trigger glitch with custom duration.
    /// </summary>
    public void TriggerGlitch(float duration)
    {
        glitchTotalDuration = duration;
        glitchTimer = duration;
        isGlitching = true;
    }

    #endregion

    #region Private Methods

    private void UpdateTension()
    {
        float prevTension = currentTension;
        currentTension = Mathf.Lerp(currentTension, targetTension, Time.deltaTime * lerpSpeed);

        // Skip Override calls if tension hasn't changed meaningfully
        if (Mathf.Abs(currentTension - prevTension) < 0.001f && !tensionDirty) return;
        tensionDirty = false;

        if (staticNoise == null) return;
        if (isGlitching) return;

        staticNoise.noiseIntensity.Override(currentTension * maxNoiseIntensity);
        staticNoise.scanlineIntensity.Override(currentTension * maxScanlineIntensity);
        staticNoise.distortionFrequency.Override(currentTension * maxDistortionFrequency);
        staticNoise.distortionStrength.Override(currentTension * maxDistortionStrength);
    }

    private void UpdateGlitch()
    {
        if (!isGlitching) return;

        glitchTimer -= Time.deltaTime;

        if (glitchTimer <= 0f)
        {
            isGlitching = false;
            tensionDirty = true; // Force tension update to restore values
            return;
        }

        if (staticNoise == null) return;

        float t = (glitchTotalDuration > 0f) ? glitchTimer / glitchTotalDuration : 0f;
        staticNoise.noiseIntensity.Override(glitchNoiseIntensity * t);
        staticNoise.distortionStrength.Override(glitchDistortionStrength * t);
        staticNoise.distortionFrequency.Override(1f);
        staticNoise.scanlineIntensity.Override(0.5f * t);
    }

    #endregion

    #region Debug

#if UNITY_EDITOR
    [ContextMenu("Test — Set Tension 0.5")]
    private void DebugTensionHalf() => SetTension(0.5f);

    [ContextMenu("Test — Set Tension 1.0")]
    private void DebugTensionMax() => SetTension(1f);

    [ContextMenu("Test — Set Tension 0")]
    private void DebugTensionZero() => SetTension(0f);

    [ContextMenu("Test — Trigger Glitch")]
    private void DebugGlitch() => TriggerGlitch();
#endif

    #endregion
}
