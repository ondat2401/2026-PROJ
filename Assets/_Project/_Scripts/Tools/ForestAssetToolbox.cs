#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>
/// Unified EditorWindow for all Forest Asset tools.
/// Replaces individual menu items with a single dashboard.
/// Usage: Tools > Forest Asset > Toolbox
/// </summary>
public class ForestAssetToolbox : EditorWindow
{
    #region Constants

    private const string WINDOW_TITLE = "Forest Asset Toolbox";
    private const float SECTION_SPACING = 12f;
    private const float BUTTON_HEIGHT = 28f;

    #endregion

    #region Private Fields

    private Vector2 scrollPos;

    #endregion

    #region Menu Item

    [MenuItem("Tools/Forest Asset/Toolbox", priority = 0)]
    public static void ShowWindow()
    {
        ForestAssetToolbox window = GetWindow<ForestAssetToolbox>(WINDOW_TITLE);
        window.minSize = new Vector2(320f, 400f);
        window.Show();
    }

    #endregion

    #region GUI

    private void OnGUI()
    {
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

        DrawHeader();

        GUILayout.Space(SECTION_SPACING);
        DrawMaterialSection();

        GUILayout.Space(SECTION_SPACING);
        DrawTreeSection();

        GUILayout.Space(SECTION_SPACING);
        DrawGrassSection();

        GUILayout.Space(SECTION_SPACING);
        DrawScanSection();

        EditorGUILayout.EndScrollView();
    }

    #endregion

    #region Draw Sections

    private void DrawHeader()
    {
        EditorGUILayout.LabelField(WINDOW_TITLE, EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "All Forest Asset tools in one place.\nOpen the scene with terrain before running tools.",
            MessageType.Info);
    }

    private void DrawMaterialSection()
    {
        EditorGUILayout.LabelField("Materials", EditorStyles.boldLabel);
        DrawSeparator();

        EditorGUILayout.LabelField("Convert Built-in materials to HDRP/Lit.", EditorStyles.miniLabel);

        if (GUILayout.Button("Convert Materials to HDRP", GUILayout.Height(BUTTON_HEIGHT)))
        {
            ConvertForestMaterialsToHDRP.ConvertAll();
        }

        if (GUILayout.Button("Fix Alpha Clipping (Foliage)", GUILayout.Height(BUTTON_HEIGHT)))
        {
            ConvertForestMaterialsToHDRP.FixAlphaClippingAll();
        }
    }

    private void DrawTreeSection()
    {
        EditorGUILayout.LabelField("Terrain Trees", EditorStyles.boldLabel);
        DrawSeparator();

        EditorGUILayout.LabelField("Find and remove trees with non-HDRP shaders (invisible trees).", EditorStyles.miniLabel);

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Scan Broken Trees", GUILayout.Height(BUTTON_HEIGHT)))
        {
            TerrainTreeCleaner.ScanBrokenTrees();
        }

        GUI.backgroundColor = new Color(1f, 0.6f, 0.6f);
        if (GUILayout.Button("Remove Broken Trees", GUILayout.Height(BUTTON_HEIGHT)))
        {
            TerrainTreeCleaner.RemoveBrokenTrees();
        }
        GUI.backgroundColor = Color.white;

        EditorGUILayout.EndHorizontal();
    }

    private void DrawGrassSection()
    {
        EditorGUILayout.LabelField("Terrain Grass", EditorStyles.boldLabel);
        DrawSeparator();

        EditorGUILayout.LabelField("Convert texture-based grass to GPU Instanced mesh for HDRP.", EditorStyles.miniLabel);

        if (GUILayout.Button("Convert Grass to Mesh", GUILayout.Height(BUTTON_HEIGHT)))
        {
            TerrainGrassToMeshConverter.ConvertAll();
        }

        if (GUILayout.Button("Reconvert Grass (Force Recreate)", GUILayout.Height(BUTTON_HEIGHT)))
        {
            TerrainGrassToMeshConverter.ForceReconvert();
        }
    }

    private void DrawScanSection()
    {
        EditorGUILayout.LabelField("Diagnostics", EditorStyles.boldLabel);
        DrawSeparator();

        EditorGUILayout.LabelField("Scan all TerrainData for material issues.", EditorStyles.miniLabel);

        if (GUILayout.Button("Scan Terrain Materials", GUILayout.Height(BUTTON_HEIGHT)))
        {
            TerrainMaterialScanner.ScanAll();
        }
    }

    #endregion

    #region Helpers

    private static void DrawSeparator()
    {
        Rect rect = EditorGUILayout.GetControlRect(false, 1f);
        EditorGUI.DrawRect(rect, new Color(0.5f, 0.5f, 0.5f, 0.3f));
        GUILayout.Space(4f);
    }

    #endregion
}
#endif
