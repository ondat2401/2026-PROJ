#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// Editor utility — hướng dẫn đăng ký PixelationEffect vào HDRP pipeline.
/// Menu: Tools > Post Processing > Register Pixelation Effect
/// 
/// Trong Unity 6, Custom Post Process phải đăng ký thủ công qua Project Settings.
/// Script này mở đúng trang settings và hiện hướng dẫn.
/// </summary>
public static class RegisterPixelationPostProcess
{
    [MenuItem("Tools/Post Processing/Register Pixelation Effect")]
    public static void OpenSettings()
    {
        // Open Project Settings > Graphics (HDRP Global Settings tab)
        SettingsService.OpenProjectSettings("Project/Graphics");

        EditorUtility.DisplayDialog(
            "Register Pixelation Effect",
            "Trong cửa sổ Project Settings vừa mở:\n\n" +
            "1. Chọn tab 'HDRP Global Settings' (hoặc 'Pipeline Specific Settings > HDRP')\n" +
            "2. Scroll xuống mục 'Custom Post Process Orders'\n" +
            "3. Ở dòng 'After Post Process', nhấn nút '+'\n" +
            "4. Chọn 'PixelationEffect'\n\n" +
            "Sau đó thêm override vào Volume Profile:\n" +
            "  Add Override > Post-processing > Custom > Pixelation",
            "OK"
        );
    }
}
#endif
