using UnityEditor;
using UnityEditor.Build;

[InitializeOnLoad]
public static class SetAppIcon
{
    static SetAppIcon()
    {
        EditorApplication.delayCall += Apply;
    }

    [MenuItem("Tools/Set App Icon")]
    public static void Apply()
    {
        var icon = AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>("Assets/AppIcon.png");
        if (icon == null)
        {
            UnityEngine.Debug.LogWarning("[SetAppIcon] Assets/AppIcon.png tidak ditemukan.");
            return;
        }

        SetForTarget(NamedBuildTarget.Android, icon);
        SetForTarget(NamedBuildTarget.Standalone, icon);

        AssetDatabase.SaveAssets();
        UnityEngine.Debug.Log("[SetAppIcon] Icon berhasil di-set.");
    }

    static void SetForTarget(NamedBuildTarget target, UnityEngine.Texture2D icon)
    {
        // Ambil slot yang sudah ada, kalau kosong buat 1 slot
        var icons = PlayerSettings.GetIcons(target, IconKind.Application);
        if (icons == null || icons.Length == 0)
            icons = new UnityEngine.Texture2D[1];
        for (int i = 0; i < icons.Length; i++)
            icons[i] = icon;
        PlayerSettings.SetIcons(target, icons, IconKind.Application);
    }
}
