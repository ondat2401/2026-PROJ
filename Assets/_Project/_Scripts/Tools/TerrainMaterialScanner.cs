#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

/// <summary>
/// Scans all Terrains in the project for non-HDRP materials on trees and details.
/// Usage: Tools > Forest Asset > Scan Terrain Materials
/// </summary>
public static class TerrainMaterialScanner
{
    public static void ScanAll()
    {
        string[] terrainGuids = AssetDatabase.FindAssets("t:TerrainData");

        if (terrainGuids.Length == 0)
        {
            EditorUtility.DisplayDialog("Terrain Scanner", "No TerrainData found in project.", "OK");
            return;
        }

        List<string> issues = new List<string>();

        for (int i = 0; i < terrainGuids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(terrainGuids[i]);
            TerrainData data = AssetDatabase.LoadAssetAtPath<TerrainData>(path);

            if (data == null) continue;

            issues.Add($"=== TerrainData: {path} ===");

            // Check Terrain Layers
            ScanTerrainLayers(data, issues);

            // Check Tree Prototypes
            ScanTreePrototypes(data, issues);

            // Check Detail Prototypes
            ScanDetailPrototypes(data, issues);
        }

        if (issues.Count <= terrainGuids.Length)
        {
            EditorUtility.DisplayDialog("Terrain Scanner", "All terrain materials look good!", "OK");
            return;
        }

        string report = string.Join("\n", issues);
        Debug.Log($"[TerrainMaterialScanner] Report:\n{report}");
        EditorUtility.DisplayDialog(
            "Terrain Scanner",
            $"Found issues! Check Console for full report.\n\nSummary: {issues.Count - terrainGuids.Length} issues across {terrainGuids.Length} terrain(s).",
            "OK");
    }

    private static void ScanTerrainLayers(TerrainData data, List<string> issues)
    {
        TerrainLayer[] layers = data.terrainLayers;
        if (layers == null || layers.Length == 0) return;

        for (int i = 0; i < layers.Length; i++)
        {
            if (layers[i] == null) continue;

            // TerrainLayers in HDRP should work automatically if HDRP is set up
            // But check if diffuse texture is assigned
            if (layers[i].diffuseTexture == null)
            {
                issues.Add($"  [Layer {i}] '{layers[i].name}' — Missing diffuse texture");
            }
        }
    }

    private static void ScanTreePrototypes(TerrainData data, List<string> issues)
    {
        TreePrototype[] trees = data.treePrototypes;
        if (trees == null || trees.Length == 0) return;

        for (int i = 0; i < trees.Length; i++)
        {
            if (trees[i].prefab == null)
            {
                issues.Add($"  [Tree {i}] Missing prefab!");
                continue;
            }

            string prefabPath = AssetDatabase.GetAssetPath(trees[i].prefab);
            Renderer[] renderers = trees[i].prefab.GetComponentsInChildren<Renderer>(true);

            for (int r = 0; r < renderers.Length; r++)
            {
                Material[] mats = renderers[r].sharedMaterials;
                for (int m = 0; m < mats.Length; m++)
                {
                    if (mats[m] == null)
                    {
                        issues.Add($"  [Tree {i}] '{trees[i].prefab.name}' → Renderer '{renderers[r].name}' — NULL material at slot {m}");
                        continue;
                    }

                    if (!IsHDRPShader(mats[m].shader))
                    {
                        string matPath = AssetDatabase.GetAssetPath(mats[m]);
                        issues.Add($"  [Tree {i}] '{trees[i].prefab.name}' → Material '{mats[m].name}' — Non-HDRP shader: {mats[m].shader.name}\n    Material path: {matPath}\n    Prefab path: {prefabPath}");
                    }
                }
            }
        }
    }

    private static void ScanDetailPrototypes(TerrainData data, List<string> issues)
    {
        DetailPrototype[] details = data.detailPrototypes;
        if (details == null || details.Length == 0) return;

        for (int i = 0; i < details.Length; i++)
        {
            // Check if it's a texture-based detail (billboard grass)
            if (details[i].usePrototypeMesh == false || details[i].prototype == null)
            {
                if (details[i].prototypeTexture != null)
                {
                    issues.Add($"  [Detail {i}] Texture-based detail '{details[i].prototypeTexture.name}' — HDRP does not support billboard grass. Convert to Detail Mesh with alpha cutout material.");
                }
                else
                {
                    issues.Add($"  [Detail {i}] Empty detail prototype — no mesh or texture assigned");
                }
                continue;
            }

            // Mesh-based detail
            Renderer[] renderers = details[i].prototype.GetComponentsInChildren<Renderer>(true);
            for (int r = 0; r < renderers.Length; r++)
            {
                Material[] mats = renderers[r].sharedMaterials;
                for (int m = 0; m < mats.Length; m++)
                {
                    if (mats[m] == null)
                    {
                        issues.Add($"  [Detail {i}] '{details[i].prototype.name}' → NULL material at slot {m}");
                        continue;
                    }

                    if (!IsHDRPShader(mats[m].shader))
                    {
                        string matPath = AssetDatabase.GetAssetPath(mats[m]);
                        issues.Add($"  [Detail {i}] '{details[i].prototype.name}' → Material '{mats[m].name}' — Non-HDRP shader: {mats[m].shader.name}\n    Material path: {matPath}");
                    }
                }
            }
        }
    }

    private static bool IsHDRPShader(Shader shader)
    {
        if (shader == null) return false;
        string name = shader.name;
        return name.Contains("HDRP") ||
               name.Contains("HD Render Pipeline") ||
               name.Contains("Hidden/") ||
               name.Contains("Shader Graphs/");
    }
}
#endif
