#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

/// <summary>
/// Editor tool — tạo Volume Profile với tone tối kiểu Static Dread.
/// Menu: Tools > Post Processing > Create Horror Volume Profile
/// 
/// Tạo sẵn các override HDRP built-in:
/// - Color Adjustments (desaturate, dark exposure)
/// - Vignette
/// - Film Grain
/// - Bloom (subtle glow)
/// - Chromatic Aberration (subtle)
/// </summary>
public static class HorrorVolumeSetup
{
    [MenuItem("Tools/Post Processing/Create Horror Volume Profile")]
    public static void CreateHorrorProfile()
    {
        // Tạo Volume Profile asset
        var profile = ScriptableObject.CreateInstance<VolumeProfile>();

        // === Color Adjustments — tone tối, desaturated ===
        var colorAdj = profile.Add<ColorAdjustments>(true);
        colorAdj.postExposure.Override(-0.8f);           // Tối hơn
        colorAdj.contrast.Override(15f);                  // Tăng contrast nhẹ
        colorAdj.saturation.Override(-30f);               // Desaturate — washed-out feel
        colorAdj.colorFilter.Override(new Color(0.85f, 0.9f, 1f)); // Hơi xanh lạnh

        // === Vignette — tối viền, thu hẹp tầm nhìn ===
        var vignette = profile.Add<Vignette>(true);
        vignette.intensity.Override(0.4f);
        vignette.smoothness.Override(0.4f);
        vignette.roundness.Override(1f);

        // === Film Grain — analog noise ===
        var filmGrain = profile.Add<FilmGrain>(true);
        filmGrain.type.Override(FilmGrainLookup.Medium3);
        filmGrain.intensity.Override(0.3f);
        filmGrain.response.Override(0.6f);

        // === Bloom — subtle glow cho light sources ===
        var bloom = profile.Add<Bloom>(true);
        bloom.intensity.Override(0.15f);
        bloom.scatter.Override(0.6f);
        bloom.threshold.Override(1.2f);                   // Chỉ bloom vùng sáng

        // === Chromatic Aberration — subtle lens distortion ===
        var chromaticAb = profile.Add<ChromaticAberration>(true);
        chromaticAb.intensity.Override(0.08f);

        // === White Balance — cool tone ===
        var whiteBalance = profile.Add<WhiteBalance>(true);
        whiteBalance.temperature.Override(-10f);          // Lạnh hơn
        whiteBalance.tint.Override(0f);

        // Save asset
        string path = "Assets/_Project/VFX/PostProcessing/HorrorVolumeProfile.asset";
        AssetDatabase.CreateAsset(profile, path);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // Select in Project window
        Selection.activeObject = profile;
        EditorGUIUtility.PingObject(profile);

        EditorUtility.DisplayDialog(
            "Horror Volume Profile Created",
            "Profile đã tạo tại:\n" + path + "\n\n" +
            "Cách dùng:\n" +
            "1. Tạo GameObject > Volume > Global Volume\n" +
            "2. Kéo profile này vào field 'Profile'\n" +
            "3. Chỉnh giá trị theo ý muốn\n\n" +
            "Nhớ thêm cả Pixelation và Color Quantization override!",
            "OK"
        );
    }
}
#endif
