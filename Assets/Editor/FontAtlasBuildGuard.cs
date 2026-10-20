using TMPro;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

// TMP 3.0.6 attempts Texture2D.Resize(0, 0) when clearing dynamic atlases for a build.
// Unity 2023 rejects that size. Keep a valid empty atlas and let TMP populate it normally.
public sealed class FontAtlasBuildGuard : IPreprocessBuildWithReport
{
    public int callbackOrder => -100;
    public void OnPreprocessBuild(BuildReport report)
    {
        foreach (string guid in AssetDatabase.FindAssets("t:TMP_FontAsset"))
        {
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guid));
            if (font == null || font.atlasPopulationMode != AtlasPopulationMode.Dynamic) continue;
            bool changed = false;
            if (font.atlasTexture != null && (font.atlasTexture.width == 0 || font.atlasTexture.height == 0))
            {
                font.ClearFontAssetData(false);
                changed = true;
            }
            var settings = new SerializedObject(font);
            var clearOnBuild = settings.FindProperty("m_ClearDynamicDataOnBuild");
            if (clearOnBuild.boolValue)
            {
                clearOnBuild.boolValue = false;
                settings.ApplyModifiedPropertiesWithoutUndo();
                changed = true;
            }
            if (changed) EditorUtility.SetDirty(font);
            if (font.atlasTexture == null || font.atlasTexture.width <= 0 || font.atlasTexture.height <= 0)
                throw new BuildFailedException("Invalid font atlas: " + font.name);
        }
        AssetDatabase.SaveAssets();
    }
}
