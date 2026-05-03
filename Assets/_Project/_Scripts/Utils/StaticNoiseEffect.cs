using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

/// <summary>
/// Static Noise post-process — TV static, scanlines, VHS distortion.
/// Dùng khi sanity thấp, gặp sự kiện kinh dị, hoặc radio interference.
/// Style reference: Static Dread analog horror aesthetic.
/// </summary>
[Serializable, VolumeComponentMenu("Post-processing/Custom/Static Noise")]
public sealed class StaticNoiseEffect : CustomPostProcessVolumeComponent, IPostProcessComponent
{
    [Header("Static Noise")]
    [Tooltip("TV static noise intensity. 0 = clean, 1 = full static.")]
    public ClampedFloatParameter noiseIntensity = new ClampedFloatParameter(0f, 0f, 1f);

    [Header("Scanlines")]
    [Tooltip("Horizontal scanline darkness. 0 = none, 1 = heavy.")]
    public ClampedFloatParameter scanlineIntensity = new ClampedFloatParameter(0f, 0f, 1f);

    [Tooltip("Scanline scroll speed.")]
    public ClampedFloatParameter scanlineSpeed = new ClampedFloatParameter(5f, 0f, 50f);

    [Header("VHS Distortion")]
    [Tooltip("Horizontal line distortion strength. Simulates VHS tracking error.")]
    public ClampedFloatParameter distortionStrength = new ClampedFloatParameter(0f, 0f, 0.05f);

    [Tooltip("How often distortion appears. 0 = rare, 1 = constant.")]
    public ClampedFloatParameter distortionFrequency = new ClampedFloatParameter(0.3f, 0f, 1f);

    [Tooltip("How fast distortion pulses trigger per second.")]
    public ClampedFloatParameter distortionRate = new ClampedFloatParameter(8f, 1f, 30f);

    private Material material;
    private static readonly int NoiseIntensityId = Shader.PropertyToID("_NoiseIntensity");
    private static readonly int ScanlineIntensityId = Shader.PropertyToID("_ScanlineIntensity");
    private static readonly int ScanlineSpeedId = Shader.PropertyToID("_ScanlineSpeed");
    private static readonly int DistortionStrengthId = Shader.PropertyToID("_DistortionStrength");
    private static readonly int DistortionFrequencyId = Shader.PropertyToID("_DistortionFrequency");
    private static readonly int DistortionRateId = Shader.PropertyToID("_DistortionRate");
    private static readonly int Time2Id = Shader.PropertyToID("_Time2");
    private static readonly int InputTextureId = Shader.PropertyToID("_InputTexture");

    private const string ShaderName = "Hidden/PostProcess/StaticNoise";

    public bool IsActive() => material != null &&
        (noiseIntensity.value > 0f || scanlineIntensity.value > 0f || distortionStrength.value > 0f);

    public override CustomPostProcessInjectionPoint injectionPoint =>
        CustomPostProcessInjectionPoint.AfterPostProcess;

    public override void Setup()
    {
        Shader shader = Shader.Find(ShaderName);
        if (shader == null)
        {
            SDebug.LogError("[StaticNoiseEffect] Shader not found: " + ShaderName);
            return;
        }

        material = CoreUtils.CreateEngineMaterial(shader);
    }

    public override void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination)
    {
        if (material == null) return;

        material.SetFloat(NoiseIntensityId, noiseIntensity.value);
        material.SetFloat(ScanlineIntensityId, scanlineIntensity.value);
        material.SetFloat(ScanlineSpeedId, scanlineSpeed.value);
        material.SetFloat(DistortionStrengthId, distortionStrength.value);
        material.SetFloat(DistortionFrequencyId, distortionFrequency.value);
        material.SetFloat(DistortionRateId, distortionRate.value);
        material.SetFloat(Time2Id, (float)Time.realtimeSinceStartupAsDouble);
        material.SetTexture(InputTextureId, source);

        HDUtils.DrawFullScreen(cmd, material, destination, shaderPassId: 0);
    }

    public override void Cleanup()
    {
        CoreUtils.Destroy(material);
    }
}
