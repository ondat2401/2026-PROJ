using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

/// <summary>
/// Pixelation post-process volume component.
/// Add to a Volume Profile to control pixelation intensity.
/// Style reference: Static Dread analog horror aesthetic.
/// </summary>
[Serializable, VolumeComponentMenu("Post-processing/Custom/Pixelation")]
public sealed class PixelationEffect : CustomPostProcessVolumeComponent, IPostProcessComponent
{
    [Header("Pixelation Settings")]
    [Tooltip("Pixel block size in screen pixels. Higher = more pixelated.")]
    public ClampedFloatParameter pixelSize = new ClampedFloatParameter(1f, 1f, 32f);

    [Tooltip("Overall effect intensity. 0 = original, 1 = full pixelation.")]
    public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f);

    private Material material;
    private static readonly int PixelSizeId = Shader.PropertyToID("_PixelSize");
    private static readonly int InputTextureId = Shader.PropertyToID("_InputTexture");

    private const string ShaderName = "Hidden/PostProcess/Pixelation";

    public bool IsActive() => material != null && intensity.value > 0f && pixelSize.value > 1f;

    public override CustomPostProcessInjectionPoint injectionPoint =>
        CustomPostProcessInjectionPoint.AfterPostProcess;

    public override void Setup()
    {
        // Shader.Find + warm up ngay trong Setup để tránh tối frame đầu
        Shader shader = Shader.Find(ShaderName);
        if (shader == null)
        {
            SDebug.LogError("[PixelationEffect] Shader not found: " + ShaderName);
            return;
        }

        material = CoreUtils.CreateEngineMaterial(shader);
    }

    public override void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination)
    {
        if (material == null) return;

        material.SetFloat(PixelSizeId, Mathf.Lerp(1f, pixelSize.value, intensity.value));
        material.SetTexture(InputTextureId, source);

        HDUtils.DrawFullScreen(cmd, material, destination, shaderPassId: 0);
    }

    public override void Cleanup()
    {
        CoreUtils.Destroy(material);
    }
}
