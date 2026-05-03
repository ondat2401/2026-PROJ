using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

/// <summary>
/// Color Quantization post-process — giới hạn số bậc màu mỗi channel.
/// Kết hợp Bayer dithering để giảm banding.
/// Style reference: Static Dread washed-out analog palette.
/// </summary>
[Serializable, VolumeComponentMenu("Post-processing/Custom/Color Quantization")]
public sealed class ColorQuantizationEffect : CustomPostProcessVolumeComponent, IPostProcessComponent
{
    [Header("Color Quantization")]
    [Tooltip("Number of color levels per channel. Lower = more retro. 8-16 for subtle, 4-6 for heavy retro.")]
    public ClampedIntParameter colorLevels = new ClampedIntParameter(256, 2, 256);

    [Tooltip("Bayer dither strength. Reduces color banding. 0 = no dither, 1 = full dither.")]
    public ClampedFloatParameter ditherStrength = new ClampedFloatParameter(0f, 0f, 1f);

    [Tooltip("Overall effect intensity. 0 = original, 1 = full quantization.")]
    public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f);

    private Material material;
    private static readonly int ColorLevelsId = Shader.PropertyToID("_ColorLevels");
    private static readonly int DitherStrengthId = Shader.PropertyToID("_DitherStrength");
    private static readonly int InputTextureId = Shader.PropertyToID("_InputTexture");

    private const string ShaderName = "Hidden/PostProcess/ColorQuantization";

    public bool IsActive() => material != null && intensity.value > 0f && colorLevels.value < 256;

    public override CustomPostProcessInjectionPoint injectionPoint =>
        CustomPostProcessInjectionPoint.AfterPostProcess;

    public override void Setup()
    {
        Shader shader = Shader.Find(ShaderName);
        if (shader == null)
        {
            SDebug.LogError("[ColorQuantizationEffect] Shader not found: " + ShaderName);
            return;
        }

        material = CoreUtils.CreateEngineMaterial(shader);
    }

    public override void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination)
    {
        if (material == null) return;

        float effectiveLevels = Mathf.Lerp(256f, colorLevels.value, intensity.value);
        material.SetFloat(ColorLevelsId, effectiveLevels);
        material.SetFloat(DitherStrengthId, ditherStrength.value);
        material.SetTexture(InputTextureId, source);

        HDUtils.DrawFullScreen(cmd, material, destination, shaderPassId: 0);
    }

    public override void Cleanup()
    {
        CoreUtils.Destroy(material);
    }
}
