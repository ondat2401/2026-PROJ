#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

/// <summary>
/// Scans terrain trees for non-HDRP (transparent/invisible) materials and provides
/// options to remove broken tree prototypes or convert their materials.
/// Usage: Tools > Forest Asset > Scan Broken Trees
///        Tools > Forest Asset > Remove Broken Trees
/// </summary>
public static class TerrainTreeCleaner
{
    #region Menu Items

    public static void ScanBrokenTrees()
    {
        List<BrokenTreeInfo> brokenTrees = FindBrokenTrees();

        if (brokenTrees.Count == 0)
        {
            EditorUtility.DisplayDialog("Tree Cleaner", "No broken trees found. All tree materials are HDRP-compatible.", "OK");
            return;
        }

        string report = BuildReport(brokenTrees);
        Debug.Log($"[TerrainTreeCleaner] Scan Report:\n{report}");
        EditorUtility.DisplayDialog(
            "Tree Cleaner",
            $"Found {brokenTrees.Count} broken tree prototype(s) with non-HDRP shaders.\nCheck Console for full report.\n\nUse 'Tools > Forest Asset > Remove Broken Trees' to remove them.",
            "OK");
    }

    public static void RemoveBrokenTrees()
    {
        List<BrokenTreeInfo> brokenTrees = FindBrokenTrees();

        if (brokenTrees.Count == 0)
        {
            EditorUtility.DisplayDialog("Tree Cleaner", "No broken trees to remove.", "OK");
            return;
        }

        string summary = BuildReport(brokenTrees);
        Debug.Log($"[TerrainTreeCleaner] Trees to remove:\n{summary}");

        bool confirm = EditorUtility.DisplayDialog(
            "Remove Broken Trees",
            $"This will remove {brokenTrees.Count} broken tree prototype(s) and ALL placed instances of those trees from terrain.\n\nThis cannot be undone easily. Make sure to backup your scene/terrain first.\n\nProceed?",
            "Remove", "Cancel");

        if (!confirm) return;

        RemoveBrokenTreesFromTerrains(brokenTrees);
    }

    #endregion

    #region Core Logic

    private static List<BrokenTreeInfo> FindBrokenTrees()
    {
        List<BrokenTreeInfo> result = new List<BrokenTreeInfo>();
        Terrain[] terrains = Object.FindObjectsByType<Terrain>(FindObjectsSortMode.None);

        for (int t = 0; t < terrains.Length; t++)
        {
            Terrain terrain = terrains[t];
            TerrainData data = terrain.terrainData;
            if (data == null) continue;

            TreePrototype[] trees = data.treePrototypes;
            if (trees == null) continue;

            for (int i = 0; i < trees.Length; i++)
            {
                if (trees[i].prefab == null)
                {
                    result.Add(new BrokenTreeInfo
                    {
                        terrain = terrain,
                        prototypeIndex = i,
                        prefabName = "(null prefab)",
                        reason = "Missing prefab reference"
                    });
                    continue;
                }

                string brokenReason = CheckTreeMaterials(trees[i].prefab);
                if (!string.IsNullOrEmpty(brokenReason))
                {
                    result.Add(new BrokenTreeInfo
                    {
                        terrain = terrain,
                        prototypeIndex = i,
                        prefabName = trees[i].prefab.name,
                        prefab = trees[i].prefab,
                        reason = brokenReason
                    });
                }
            }
        }

        return result;
    }

    private static string CheckTreeMaterials(GameObject prefab)
    {
        Renderer[] renderers = prefab.GetComponentsInChildren<Renderer>(true);
        List<string> issues = new List<string>();

        for (int r = 0; r < renderers.Length; r++)
        {
            Material[] mats = renderers[r].sharedMaterials;
            for (int m = 0; m < mats.Length; m++)
            {
                if (mats[m] == null)
                {
                    issues.Add($"NULL material on '{renderers[r].name}' slot {m}");
                    continue;
                }

                if (!IsHDRPCompatible(mats[m].shader))
                {
                    issues.Add($"Non-HDRP shader '{mats[m].shader.name}' on material '{mats[m].name}'");
                }
            }
        }

        return issues.Count > 0 ? string.Join("; ", issues) : null;
    }

    private static bool IsHDRPCompatible(Shader shader)
    {
        if (shader == null) return false;
        string name = shader.name;
        return name.Contains("HDRP") ||
               name.Contains("HD Render Pipeline") ||
               name.Contains("Shader Graphs/") ||
               name.Contains("Hidden/");
    }

    private static void RemoveBrokenTreesFromTerrains(List<BrokenTreeInfo> brokenTrees)
    {
        // Group by terrain
        Dictionary<Terrain, List<int>> terrainToIndices = new Dictionary<Terrain, List<int>>();
        for (int i = 0; i < brokenTrees.Count; i++)
        {
            if (!terrainToIndices.TryGetValue(brokenTrees[i].terrain, out List<int> indices))
            {
                indices = new List<int>();
                terrainToIndices[brokenTrees[i].terrain] = indices;
            }
            indices.Add(brokenTrees[i].prototypeIndex);
        }

        int totalInstancesRemoved = 0;
        int totalPrototypesRemoved = 0;

        foreach (KeyValuePair<Terrain, List<int>> kvp in terrainToIndices)
        {
            Terrain terrain = kvp.Key;
            List<int> brokenIndices = kvp.Value;
            TerrainData data = terrain.terrainData;

            brokenIndices.Sort();

            // Record undo
            Undo.RegisterCompleteObjectUndo(data, "Remove Broken Trees");

            // Count instances to remove
            TreeInstance[] allInstances = data.treeInstances;
            HashSet<int> brokenSet = new HashSet<int>(brokenIndices);

            // Build new tree instance list, excluding broken prototypes
            List<TreeInstance> cleanInstances = new List<TreeInstance>(allInstances.Length);

            // Build index remap: old index → new index (-1 if removed)
            int[] indexRemap = new int[data.treePrototypes.Length];
            int newIndex = 0;
            for (int i = 0; i < indexRemap.Length; i++)
            {
                if (brokenSet.Contains(i))
                {
                    indexRemap[i] = -1;
                }
                else
                {
                    indexRemap[i] = newIndex;
                    newIndex++;
                }
            }

            // Filter instances and remap prototype indices
            for (int i = 0; i < allInstances.Length; i++)
            {
                int oldIdx = allInstances[i].prototypeIndex;
                int remapped = indexRemap[oldIdx];
                if (remapped >= 0)
                {
                    TreeInstance inst = allInstances[i];
                    inst.prototypeIndex = remapped;
                    cleanInstances.Add(inst);
                }
            }

            int removedInstances = allInstances.Length - cleanInstances.Count;
            totalInstancesRemoved += removedInstances;
            totalPrototypesRemoved += brokenIndices.Count;

            // Build new prototype list
            TreePrototype[] oldPrototypes = data.treePrototypes;
            List<TreePrototype> cleanPrototypes = new List<TreePrototype>(oldPrototypes.Length);
            for (int i = 0; i < oldPrototypes.Length; i++)
            {
                if (!brokenSet.Contains(i))
                {
                    cleanPrototypes.Add(oldPrototypes[i]);
                }
            }

            // Apply — instances first (clear), then prototypes, then instances again
            data.treeInstances = new TreeInstance[0];
            data.treePrototypes = cleanPrototypes.ToArray();
            data.treeInstances = cleanInstances.ToArray();

            // Mark dirty
            EditorUtility.SetDirty(data);

            Debug.Log($"[TerrainTreeCleaner] Terrain '{terrain.name}': removed {brokenIndices.Count} prototype(s), {removedInstances} instance(s)");
        }

        AssetDatabase.SaveAssets();

        EditorUtility.DisplayDialog(
            "Tree Cleaner — Done",
            $"Removed {totalPrototypesRemoved} broken prototype(s) and {totalInstancesRemoved} tree instance(s).\n\nSave your scene to keep changes.",
            "OK");
    }

    #endregion

    #region Helpers

    private static string BuildReport(List<BrokenTreeInfo> brokenTrees)
    {
        List<string> lines = new List<string>(brokenTrees.Count + 2);
        lines.Add($"Found {brokenTrees.Count} broken tree prototype(s):");
        lines.Add("");

        for (int i = 0; i < brokenTrees.Count; i++)
        {
            BrokenTreeInfo info = brokenTrees[i];
            string prefabPath = info.prefab != null ? AssetDatabase.GetAssetPath(info.prefab) : "(none)";
            lines.Add($"  [{i}] Terrain: '{info.terrain.name}' | Prototype #{info.prototypeIndex} | Prefab: '{info.prefabName}'");
            lines.Add($"       Path: {prefabPath}");
            lines.Add($"       Reason: {info.reason}");
        }

        return string.Join("\n", lines);
    }

    #endregion

    #region Data

    private struct BrokenTreeInfo
    {
        public Terrain terrain;
        public int prototypeIndex;
        public string prefabName;
        public GameObject prefab;
        public string reason;
    }

    #endregion
}
#endif
