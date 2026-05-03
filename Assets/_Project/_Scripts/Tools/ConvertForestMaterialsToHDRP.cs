#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

/// <summary>
/// Batch converts Built-in RP materials in Forest Asset folder to HDRP/Lit.
/// Also fixes already-converted HDRP materials missing Alpha Clipping.
/// Usage: Tools > Forest Asset > Convert Materials to HDRP
///        Tools > Forest Asset > Fix Alpha Clipping (Foliage)
/// </summary>
public static class ConvertForestMaterialsToHDRP
{
    private const string FOREST_ASSET_PATH = "Assets/Forest Asset";

    #region Convert All Materials

    public static void ConvertAll()
    {
        string[] materialGuids = AssetDatabase.FindAssets("t:Material", new[] { FOREST_ASSET_PATH });

        if (materialGuids.Length == 0)
        {
            EditorUtility.DisplayDialog("Convert Materials", "No materials found in Forest Asset folder.", "OK");
            return;
        }

        int converted = 0;
        int skipped = 0;
        int failed = 0;
        int alphaFixed = 0;

        Shader hdrpLit = Shader.Find("HDRP/Lit");
        if (hdrpLit == null)
        {
            EditorUtility.DisplayDialog("Convert Materials", "HDRP/Lit shader not found! Is HDRP installed?", "OK");
            return;
        }

        try
        {
            for (int i = 0; i < materialGuids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(materialGuids[i]);
                Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);

                if (mat == null)
                {
                    failed++;
                    continue;
                }

                EditorUtility.DisplayProgressBar(
                    "Converting Materials",
                    $"({i + 1}/{materialGuids.Length}) {Path.GetFileName(path)}",
                    (float)i / materialGuids.Length);

                bool isAlreadyHDRP = mat.shader != null &&
                    (mat.shader.name.Contains("HDRP") || mat.shader.name.Contains("HD Render Pipeline"));

                if (isAlreadyHDRP)
                {
                    // Even if already HDRP, check if alpha clipping is needed
                    if (TryFixAlphaClipping(mat))
                    {
                        alphaFixed++;
                        EditorUtility.SetDirty(mat);
                    }
                    else
                    {
                        skipped++;
                    }
                    continue;
                }

                // --- Store original properties before conversion ---
                Color mainColor = GetColor(mat, "_Color", Color.white);
                Texture mainTex = GetTexture(mat, "_MainTex");
                Texture normalMap = GetTexture(mat, "_BumpMap");
                float normalScale = GetFloat(mat, "_BumpScale", 1f);
                Texture metallicMap = GetTexture(mat, "_MetallicGlossMap");
                float metallic = GetFloat(mat, "_Metallic", 0f);
                float smoothness = GetFloat(mat, "_Glossiness", 0.5f);
                Texture occlusionMap = GetTexture(mat, "_OcclusionMap");
                Texture emissionMap = GetTexture(mat, "_EmissionMap");
                Color emissionColor = GetColor(mat, "_EmissionColor", Color.black);
                bool hasEmission = mat.IsKeywordEnabled("_EMISSION");
                float cutoff = GetFloat(mat, "_Cutoff", 0.5f);

                // Detect if material needs alpha clipping
                bool needsAlphaClip = DetectNeedsAlphaClip(mat, mainTex);
                bool isTransparent = DetectIsTransparent(mat);

                // --- Apply HDRP/Lit ---
                mat.shader = hdrpLit;

                // Base color
                if (mainTex != null)
                    mat.SetTexture("_BaseColorMap", mainTex);
                mat.SetColor("_BaseColor", mainColor);

                // Normal
                if (normalMap != null)
                {
                    mat.SetTexture("_NormalMap", normalMap);
                    mat.SetFloat("_NormalScale", normalScale);
                }

                // Metallic / Smoothness
                if (metallicMap != null)
                    mat.SetTexture("_MaskMap", metallicMap);
                mat.SetFloat("_Metallic", metallic);
                mat.SetFloat("_Smoothness", smoothness);

                // Occlusion (goes into MaskMap green channel, but set separately if no MaskMap)
                if (occlusionMap != null && metallicMap == null)
                    mat.SetTexture("_MaskMap", occlusionMap);

                // Emission
                if (hasEmission)
                {
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissiveColor", emissionColor);
                    if (emissionMap != null)
                        mat.SetTexture("_EmissiveColorMap", emissionMap);
                }

                // --- Surface type & Alpha Clipping ---
                if (isTransparent)
                {
                    SetTransparent(mat);
                }
                else if (needsAlphaClip)
                {
                    SetAlphaClipping(mat, cutoff);
                }
                else
                {
                    SetOpaque(mat);
                }

                // Double-sided for foliage (leaves, grass)
                if (needsAlphaClip)
                {
                    SetDoubleSided(mat);
                }

                EditorUtility.SetDirty(mat);
                converted++;
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        string message = $"Done!\n\nConverted: {converted}\nAlpha fixed (already HDRP): {alphaFixed}\nSkipped: {skipped}\nFailed: {failed}";
        EditorUtility.DisplayDialog("Convert Materials", message, "OK");
        Debug.Log($"[ConvertForestMaterials] {message.Replace("\n", " | ")}");
    }

    #endregion

    #region Fix Alpha Clipping Only

    public static void FixAlphaClippingAll()
    {
        string[] materialGuids = AssetDatabase.FindAssets("t:Material", new[] { FOREST_ASSET_PATH });

        if (materialGuids.Length == 0)
        {
            EditorUtility.DisplayDialog("Fix Alpha", "No materials found.", "OK");
            return;
        }

        int fixed_count = 0;
        int scanned = 0;

        try
        {
            for (int i = 0; i < materialGuids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(materialGuids[i]);
                Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);

                if (mat == null) continue;
                scanned++;

                EditorUtility.DisplayProgressBar(
                    "Fixing Alpha Clipping",
                    $"({i + 1}/{materialGuids.Length}) {Path.GetFileName(path)}",
                    (float)i / materialGuids.Length);

                if (TryFixAlphaClipping(mat))
                {
                    EditorUtility.SetDirty(mat);
                    fixed_count++;
                    Debug.Log($"[FixAlpha] Fixed: {path}");
                }
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        string message = $"Scanned: {scanned}\nFixed: {fixed_count}";
        EditorUtility.DisplayDialog("Fix Alpha Clipping", message, "OK");
        Debug.Log($"[FixAlpha] {message.Replace("\n", " | ")}");
    }

    #endregion

    #region Detection Helpers

    private static bool DetectNeedsAlphaClip(Material mat, Texture mainTex)
    {
        if (mat == null) return false;

        string shaderName = mat.shader != null ? mat.shader.name.ToLower() : "";

        // Shader name hints
        if (shaderName.Contains("cutout") || shaderName.Contains("transparentcutout"))
            return true;

        // Built-in Standard shader mode: 1 = Cutout
        if (mat.HasProperty("_Mode") && Mathf.Approximately(GetFloat(mat, "_Mode", 0f), 1f))
            return true;

        // Has _Cutoff property set (common in foliage shaders)
        if (mat.HasProperty("_Cutoff") && mat.GetFloat("_Cutoff") > 0.01f)
            return true;

        // Shader name contains leaf/foliage/grass/branch keywords
        if (shaderName.Contains("leaf") || shaderName.Contains("leaves") ||
            shaderName.Contains("foliage") || shaderName.Contains("grass") ||
            shaderName.Contains("branch") || shaderName.Contains("bark"))
            return true;

        // Material name hints
        string matName = mat.name.ToLower();
        if (matName.Contains("leaf") || matName.Contains("leaves") ||
            matName.Contains("foliage") || matName.Contains("grass") ||
            matName.Contains("branch") || matName.Contains("frond") ||
            matName.Contains("needle") || matName.Contains("bush"))
            return true;

        // Check if main texture has alpha channel
        if (mainTex != null && HasAlphaChannel(mainTex))
            return true;

        // _ALPHATEST keyword enabled
        if (mat.IsKeywordEnabled("_ALPHATEST_ON") || mat.IsKeywordEnabled("_ALPHATEST"))
            return true;

        return false;
    }

    private static bool DetectIsTransparent(Material mat)
    {
        if (mat == null) return false;

        string shaderName = mat.shader != null ? mat.shader.name.ToLower() : "";

        // Transparent but NOT cutout
        if (shaderName.Contains("transparent") && !shaderName.Contains("cutout"))
            return true;

        // Built-in Standard shader mode: 2 = Fade, 3 = Transparent
        if (mat.HasProperty("_Mode") && GetFloat(mat, "_Mode", 0f) >= 2f)
            return true;

        return false;
    }

    private static bool HasAlphaChannel(Texture tex)
    {
        if (tex == null) return false;

        // Check texture path for common alpha-containing formats
        string path = AssetDatabase.GetAssetPath(tex);
        if (string.IsNullOrEmpty(path)) return false;

        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return false;

        return importer.DoesSourceTextureHaveAlpha();
    }

    /// <summary>
    /// For materials already on HDRP — detect if alpha clipping should be on but isn't.
    /// </summary>
    private static bool TryFixAlphaClipping(Material mat)
    {
        if (mat == null) return false;

        // Already has alpha clipping enabled
        if (mat.HasProperty("_AlphaCutoffEnable") && mat.GetFloat("_AlphaCutoffEnable") > 0.5f)
            return false;

        // Check base color map for alpha
        Texture baseMap = GetTexture(mat, "_BaseColorMap");
        bool textureHasAlpha = baseMap != null && HasAlphaChannel(baseMap);

        // Check material name hints
        string matName = mat.name.ToLower();
        bool nameHintsFoliage = matName.Contains("leaf") || matName.Contains("leaves") ||
                                matName.Contains("foliage") || matName.Contains("grass") ||
                                matName.Contains("branch") || matName.Contains("frond") ||
                                matName.Contains("needle") || matName.Contains("bush") ||
                                matName.Contains("fern") || matName.Contains("ivy") ||
                                matName.Contains("vine") || matName.Contains("hedge") ||
                                matName.Contains("weed") || matName.Contains("plant");

        if (!textureHasAlpha && !nameHintsFoliage)
            return false;

        // Fix it
        float cutoff = mat.HasProperty("_AlphaCutoff") ? mat.GetFloat("_AlphaCutoff") : 0f;
        if (cutoff < 0.1f) cutoff = 0.5f;

        SetAlphaClipping(mat, cutoff);
        SetDoubleSided(mat);

        Debug.Log($"[FixAlpha] Enabled alpha clipping on '{mat.name}' (cutoff: {cutoff})");
        return true;
    }

    #endregion

    #region HDRP Material Setup Helpers

    private static void SetAlphaClipping(Material mat, float cutoff)
    {
        mat.SetFloat("_SurfaceType", 0); // Opaque
        mat.SetFloat("_AlphaCutoffEnable", 1);
        mat.SetFloat("_AlphaCutoff", cutoff > 0.01f ? cutoff : 0.5f);

        // Shadow alpha clipping
        mat.SetFloat("_AlphaCutoffShadow", cutoff > 0.01f ? cutoff : 0.5f);
        mat.SetFloat("_UseShadowThreshold", 1);

        mat.EnableKeyword("_ALPHATEST_ON");
        mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
    }

    private static void SetTransparent(Material mat)
    {
        mat.SetFloat("_SurfaceType", 1); // Transparent
        mat.SetFloat("_BlendMode", 0);   // Alpha
        mat.SetFloat("_AlphaCutoffEnable", 0);
        mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
    }

    private static void SetOpaque(Material mat)
    {
        mat.SetFloat("_SurfaceType", 0);
        mat.SetFloat("_AlphaCutoffEnable", 0);
        mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Geometry;
    }

    private static void SetDoubleSided(Material mat)
    {
        mat.SetFloat("_DoubleSidedEnable", 1);
        mat.SetFloat("_CullMode", 0);          // Off
        mat.SetFloat("_CullModeForward", 0);    // Off
        mat.EnableKeyword("_DOUBLESIDED_ON");
        mat.doubleSidedGI = true;
    }

    #endregion

    #region Property Helpers

    private static float GetFloat(Material mat, string prop, float fallback)
    {
        return mat.HasProperty(prop) ? mat.GetFloat(prop) : fallback;
    }

    private static Color GetColor(Material mat, string prop, Color fallback)
    {
        return mat.HasProperty(prop) ? mat.GetColor(prop) : fallback;
    }

    private static Texture GetTexture(Material mat, string prop)
    {
        return mat.HasProperty(prop) ? mat.GetTexture(prop) : null;
    }

    #endregion
}
#endif
