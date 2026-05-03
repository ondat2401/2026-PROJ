#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

/// <summary>
/// Converts Terrain texture-based grass details to GPU Instanced mesh details for HDRP.
/// HDRP does not properly render non-instanced Grass/VertexLit details.
/// GPU Instanced details use the prefab's own material → HDRP/Lit alpha clipping works.
///
/// Usage: Tools > Forest Asset > Convert Terrain Grass to Mesh
///        Tools > Forest Asset > Reconvert Terrain Grass (Force Recreate)
/// </summary>
public static class TerrainGrassToMeshConverter
{
    private const string OUTPUT_FOLDER = "Assets/_Project/Prefabs/Gameplay/Environment/GeneratedGrass";
    private const float DEFAULT_ALPHA_CUTOFF = 0.35f;

    public static void ConvertAll()
    {
        DoConvert(forceRecreate: false);
    }

    public static void ForceReconvert()
    {
        DoConvert(forceRecreate: true);
    }

    private static void DoConvert(bool forceRecreate)
    {
        Terrain[] terrains = Object.FindObjectsByType<Terrain>(FindObjectsSortMode.None);

        if (terrains.Length == 0)
        {
            EditorUtility.DisplayDialog("Grass Converter",
                "No Terrain found in the current scene.\nOpen the scene with terrain first.", "OK");
            return;
        }

        EnsureFolder(OUTPUT_FOLDER);

        int totalConverted = 0;
        int totalSkipped = 0;

        for (int t = 0; t < terrains.Length; t++)
        {
            Terrain terrain = terrains[t];
            TerrainData data = terrain.terrainData;
            if (data == null) continue;

            DetailPrototype[] details = data.detailPrototypes;
            if (details == null || details.Length == 0) continue;

            bool changed = false;

            for (int i = 0; i < details.Length; i++)
            {
                DetailPrototype detail = details[i];

                // Case 1: Texture-based billboard grass → convert to GPU instanced mesh
                bool isTextureBased = detail.prototypeTexture != null && !detail.useInstancing;

                // Case 2: Non-instanced mesh detail (Grass/VertexLit render mode) → upgrade to instanced
                bool isNonInstancedMesh = detail.usePrototypeMesh && !detail.useInstancing;

                // Case 3: Force recreate previously converted prefabs
                bool isOurPrefab = false;
                if (forceRecreate && detail.usePrototypeMesh && detail.prototype != null)
                {
                    string prefabPath = AssetDatabase.GetAssetPath(detail.prototype);
                    isOurPrefab = !string.IsNullOrEmpty(prefabPath) && prefabPath.StartsWith(OUTPUT_FOLDER);
                }

                if (!isTextureBased && !isNonInstancedMesh && !isOurPrefab)
                {
                    totalSkipped++;
                    continue;
                }

                EditorUtility.DisplayProgressBar(
                    "Converting Grass",
                    $"Terrain '{terrain.name}' — Detail {i}",
                    (float)i / details.Length);

                if (isTextureBased && detail.prototypeTexture != null)
                {
                    // Convert texture billboard → GPU instanced mesh
                    Texture2D grassTex = detail.prototypeTexture;
                    string safeName = SanitizeFileName(grassTex.name);

                    EnsureTextureAlpha(grassTex);

                    Material grassMat = CreateOrGetGrassMaterial(grassTex, safeName, forceRecreate);
                    if (grassMat == null) continue;

                    Mesh quadMesh = CreateOrGetGrassQuadMesh(safeName, forceRecreate);
                    GameObject grassPrefab = CreateOrGetGrassPrefab(quadMesh, grassMat, safeName, forceRecreate);
                    if (grassPrefab == null) continue;

                    // Key change: GPU Instanced detail mesh
                    detail.usePrototypeMesh = true;
                    detail.prototype = grassPrefab;
                    detail.prototypeTexture = null;
                    detail.useInstancing = true;  // GPU Instancing — uses prefab material
                    detail.renderMode = DetailRenderMode.VertexLit; // ignored when useInstancing=true

                    details[i] = detail;
                    changed = true;
                    totalConverted++;

                    Debug.Log($"[GrassConverter] Converted texture '{grassTex.name}' → GPU Instanced mesh");
                }
                else if ((isNonInstancedMesh || isOurPrefab) && detail.prototype != null)
                {
                    // Upgrade existing non-instanced mesh to GPU instanced
                    if (isOurPrefab)
                    {
                        // Fix material on our previously generated prefab
                        FixPrefabMaterial(detail.prototype, forceRecreate);
                    }

                    detail.useInstancing = true;
                    detail.renderMode = DetailRenderMode.VertexLit;

                    details[i] = detail;
                    changed = true;
                    totalConverted++;

                    Debug.Log($"[GrassConverter] Upgraded '{detail.prototype.name}' to GPU Instanced");
                }
            }

            if (changed)
            {
                data.detailPrototypes = details;
                EditorUtility.SetDirty(data);
                EditorUtility.SetDirty(terrain);
            }
        }

        EditorUtility.ClearProgressBar();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        string message = $"Done!\n\nConverted/Fixed: {totalConverted}\nSkipped: {totalSkipped}\nTerrains: {terrains.Length}";
        EditorUtility.DisplayDialog("Grass Converter", message, "OK");
        Debug.Log($"[GrassConverter] {message.Replace("\n", " | ")}");
    }

    #region Texture Import

    private static void EnsureTextureAlpha(Texture2D tex)
    {
        if (tex == null) return;

        string path = AssetDatabase.GetAssetPath(tex);
        if (string.IsNullOrEmpty(path)) return;

        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;

        bool needsReimport = false;

        if (importer.alphaSource != TextureImporterAlphaSource.FromInput)
        {
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            needsReimport = true;
        }

        if (!importer.alphaIsTransparency)
        {
            importer.alphaIsTransparency = true;
            needsReimport = true;
        }

        if (needsReimport)
        {
            importer.SaveAndReimport();
            Debug.Log($"[GrassConverter] Fixed texture import: {path}");
        }
    }

    #endregion

    #region Create Assets

    private static Material CreateOrGetGrassMaterial(Texture2D grassTex, string safeName, bool forceRecreate)
    {
        string matPath = $"{OUTPUT_FOLDER}/{safeName}_GrassMat.mat";

        if (forceRecreate)
        {
            AssetDatabase.DeleteAsset(matPath);
        }
        else
        {
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (existing != null) return existing;
        }

        Shader hdrpLit = Shader.Find("HDRP/Lit");
        if (hdrpLit == null)
        {
            Debug.LogError("[GrassConverter] HDRP/Lit shader not found!");
            return null;
        }

        Material mat = new Material(hdrpLit);
        mat.name = $"{safeName}_GrassMat";

        ApplyGrassMaterialSettings(mat, grassTex);

        AssetDatabase.CreateAsset(mat, matPath);
        EditorUtility.SetDirty(mat);

        return mat;
    }

    private static void ApplyGrassMaterialSettings(Material mat, Texture tex)
    {
        // Base color
        mat.SetTexture("_BaseColorMap", tex);
        mat.SetColor("_BaseColor", Color.white);

        // Surface: Opaque
        mat.SetFloat("_SurfaceType", 0);

        // Alpha Clipping
        mat.SetFloat("_AlphaCutoffEnable", 1);
        mat.SetFloat("_AlphaCutoff", DEFAULT_ALPHA_CUTOFF);
        mat.SetFloat("_AlphaCutoffShadow", DEFAULT_ALPHA_CUTOFF);
        mat.SetFloat("_AlphaCutoffPostpass", DEFAULT_ALPHA_CUTOFF);
        mat.SetFloat("_AlphaCutoffPrepass", DEFAULT_ALPHA_CUTOFF);
        mat.SetFloat("_UseShadowThreshold", 0);

        mat.EnableKeyword("_ALPHATEST_ON");
        mat.SetOverrideTag("RenderType", "TransparentCutout");
        mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;

        // Double Sided
        mat.SetFloat("_DoubleSidedEnable", 1);
        mat.SetFloat("_DoubleSidedNormalMode", 1); // Mirror
        mat.SetFloat("_CullMode", 0);
        mat.SetFloat("_CullModeForward", 0);
        mat.EnableKeyword("_DOUBLESIDED_ON");
        mat.doubleSidedGI = true;

        // PBR: natural grass
        mat.SetFloat("_Metallic", 0f);
        mat.SetFloat("_Smoothness", 0.15f);

        // Enable GPU Instancing on material
        mat.enableInstancing = true;

        // Enable required shader passes
        mat.SetShaderPassEnabled("ShadowCaster", true);
        mat.SetShaderPassEnabled("DepthOnly", true);
        mat.SetShaderPassEnabled("GBuffer", true);
        mat.SetShaderPassEnabled("Forward", true);
    }

    private static void FixPrefabMaterial(GameObject prefab, bool forceRecreate)
    {
        if (prefab == null) return;

        MeshRenderer mr = prefab.GetComponentInChildren<MeshRenderer>(true);
        if (mr == null || mr.sharedMaterial == null) return;

        Material mat = mr.sharedMaterial;

        Texture baseTex = mat.HasProperty("_BaseColorMap") ? mat.GetTexture("_BaseColorMap") : null;
        if (baseTex is Texture2D tex2D)
        {
            EnsureTextureAlpha(tex2D);
        }

        ApplyGrassMaterialSettings(mat, baseTex);
        EditorUtility.SetDirty(mat);

        Debug.Log($"[GrassConverter] Fixed material on: {prefab.name}");
    }

    private static Mesh CreateOrGetGrassQuadMesh(string safeName, bool forceRecreate)
    {
        string meshPath = $"{OUTPUT_FOLDER}/{safeName}_GrassQuad.asset";

        if (forceRecreate)
        {
            AssetDatabase.DeleteAsset(meshPath);
        }
        else
        {
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            if (existing != null) return existing;
        }

        Mesh mesh = new Mesh();
        mesh.name = $"{safeName}_GrassQuad";

        float hw = 0.5f;
        float h = 1f;

        // Cross-quad: 2 quads at 90 degrees for volume
        mesh.vertices = new Vector3[]
        {
            // Quad 1 (XY plane)
            new Vector3(-hw, 0f, 0f),
            new Vector3( hw, 0f, 0f),
            new Vector3( hw, h,  0f),
            new Vector3(-hw, h,  0f),
            // Quad 2 (ZY plane)
            new Vector3(0f, 0f, -hw),
            new Vector3(0f, 0f,  hw),
            new Vector3(0f, h,   hw),
            new Vector3(0f, h,  -hw)
        };

        mesh.uv = new Vector2[]
        {
            new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1),
            new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1)
        };

        // Double-sided triangles (front + back for each quad)
        mesh.triangles = new int[]
        {
            0, 2, 1,  0, 3, 2,  // Quad 1 front
            0, 1, 2,  0, 2, 3,  // Quad 1 back
            4, 6, 5,  4, 7, 6,  // Quad 2 front
            4, 5, 6,  4, 6, 7   // Quad 2 back
        };

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        AssetDatabase.CreateAsset(mesh, meshPath);
        return mesh;
    }

    private static GameObject CreateOrGetGrassPrefab(Mesh mesh, Material mat, string safeName, bool forceRecreate)
    {
        string prefabPath = $"{OUTPUT_FOLDER}/{safeName}_Grass.prefab";

        if (forceRecreate)
        {
            AssetDatabase.DeleteAsset(prefabPath);
        }
        else
        {
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (existing != null) return existing;
        }

        GameObject go = new GameObject($"{safeName}_Grass");

        MeshFilter mf = go.AddComponent<MeshFilter>();
        mf.sharedMesh = mesh;

        MeshRenderer mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        mr.receiveShadows = true;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
        Object.DestroyImmediate(go);

        return prefab;
    }

    #endregion

    #region Utility

    private static void EnsureFolder(string folderPath)
    {
        if (AssetDatabase.IsValidFolder(folderPath)) return;

        string[] parts = folderPath.Split('/');
        string current = parts[0];

        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
            {
                AssetDatabase.CreateFolder(current, parts[i]);
            }
            current = next;
        }
    }

    private static string SanitizeFileName(string name)
    {
        char[] invalid = Path.GetInvalidFileNameChars();
        string result = name;
        for (int i = 0; i < invalid.Length; i++)
        {
            result = result.Replace(invalid[i], '_');
        }
        return result.Replace(' ', '_');
    }

    #endregion
}
#endif
