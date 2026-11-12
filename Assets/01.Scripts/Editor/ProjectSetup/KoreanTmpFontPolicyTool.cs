#if UNITY_EDITOR
using TMPro;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 프로젝트 UI의 한글 지원 TMP 폰트를 한 곳에서 강제한다.
/// </summary>
public static class KoreanTmpFontPolicyTool
{
    public const string RequiredFontPath = "Assets/ThirdParty/TextMesh Pro/Fonts/BMJUA_ttf SDF 2.asset";
    private const string TmpSettingsPath = "Assets/ThirdParty/TextMesh Pro/Resources/TMP Settings.asset";

    private static readonly string[] UiAssetFolders =
    {
        "Assets/05.Scenes",
        "Assets/08.Prefabs"
    };

    public static TMP_FontAsset RequiredFont
    {
        get
        {
            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(RequiredFontPath);
            if (font == null)
            {
                throw new System.InvalidOperationException("필수 TMP 폰트를 찾을 수 없습니다: " + RequiredFontPath);
            }

            return font;
        }
    }

    [MenuItem("Roll Over It/Typography/Apply BMJUA_ttf SDF 2 To All TMP Text")]
    public static void ApplyRequiredFontToAllUiAssets()
    {
        TMP_FontAsset requiredFont = RequiredFont;
        ValidateRequiredGlyphs(requiredFont);
        int changedTextCount = 0;
        int changedAssetCount = 0;

        SetDefaultFont(requiredFont);

        foreach (string prefabGuid in AssetDatabase.FindAssets("t:Prefab", UiAssetFolders))
        {
            string prefabPath = AssetDatabase.GUIDToAssetPath(prefabGuid);
            GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
            int changedInAsset = ApplyFont(root.GetComponentsInChildren<TMP_Text>(true), requiredFont);
            if (changedInAsset > 0)
            {
                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                changedTextCount += changedInAsset;
                changedAssetCount++;
            }

            PrefabUtility.UnloadPrefabContents(root);
        }

        foreach (string sceneGuid in AssetDatabase.FindAssets("t:Scene", UiAssetFolders))
        {
            string scenePath = AssetDatabase.GUIDToAssetPath(sceneGuid);
            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
            int changedInAsset = ApplyFont(GetSceneTexts(scene), requiredFont);
            if (changedInAsset > 0)
            {
                EditorSceneManager.SaveScene(scene);
                changedTextCount += changedInAsset;
                changedAssetCount++;
            }

            EditorSceneManager.CloseScene(scene, true);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"[Typography] BMJUA_ttf SDF 2 적용 완료: 텍스트 {changedTextCount}개, 에셋 {changedAssetCount}개.");
    }

    [MenuItem("Roll Over It/Typography/Validate BMJUA_ttf SDF 2 Usage")]
    public static void ValidateRequiredFontUsage()
    {
        TMP_FontAsset requiredFont = RequiredFont;
        ValidateRequiredGlyphs(requiredFont);
        int invalidCount = 0;

        foreach (string prefabGuid in AssetDatabase.FindAssets("t:Prefab", UiAssetFolders))
        {
            string prefabPath = AssetDatabase.GUIDToAssetPath(prefabGuid);
            GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
            invalidCount += LogInvalidFonts(prefabPath, root.GetComponentsInChildren<TMP_Text>(true), requiredFont);
            PrefabUtility.UnloadPrefabContents(root);
        }

        foreach (string sceneGuid in AssetDatabase.FindAssets("t:Scene", UiAssetFolders))
        {
            string scenePath = AssetDatabase.GUIDToAssetPath(sceneGuid);
            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
            invalidCount += LogInvalidFonts(scenePath, GetSceneTexts(scene), requiredFont);
            EditorSceneManager.CloseScene(scene, true);
        }

        if (invalidCount > 0)
        {
            throw new System.InvalidOperationException($"[Typography] BMJUA_ttf SDF 2가 아닌 TMP 텍스트 {invalidCount}개를 찾았습니다.");
        }

        Debug.Log("[Typography] 검증 통과: 모든 프로젝트 UI TMP 텍스트가 BMJUA_ttf SDF 2를 사용합니다.");
    }

    public static void ApplyAndValidateForBatch()
    {
        ApplyRequiredFontToAllUiAssets();
        ValidateRequiredFontUsage();
    }

    private static int ApplyFont(TMP_Text[] texts, TMP_FontAsset requiredFont)
    {
        int changed = 0;
        foreach (TMP_Text text in texts)
        {
            if (text.font == requiredFont && text.fontSharedMaterial == requiredFont.material) continue;
            text.font = requiredFont;
            text.fontSharedMaterial = requiredFont.material;
            EditorUtility.SetDirty(text);
            changed++;
        }

        return changed;
    }

    private static void ValidateRequiredGlyphs(TMP_FontAsset requiredFont)
    {
        if (!requiredFont.HasCharacter(' '))
        {
            throw new System.InvalidOperationException(
                "BMJUA_ttf SDF 2에 기본 공백 문자 U+0020이 없습니다. Placeholder를 포함한 한글 UI에서 TMP 경고가 발생합니다.");
        }
    }

    private static TMP_Text[] GetSceneTexts(Scene scene)
    {
        List<TMP_Text> texts = new List<TMP_Text>();
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            texts.AddRange(root.GetComponentsInChildren<TMP_Text>(true));
        }

        return texts.ToArray();
    }

    private static void SetDefaultFont(TMP_FontAsset requiredFont)
    {
        TMP_Settings settings = AssetDatabase.LoadAssetAtPath<TMP_Settings>(TmpSettingsPath);
        if (settings == null)
        {
            throw new System.InvalidOperationException("TMP Settings를 찾을 수 없습니다: " + TmpSettingsPath);
        }

        SerializedObject serializedSettings = new SerializedObject(settings);
        SerializedProperty defaultFont = serializedSettings.FindProperty("m_defaultFontAsset");
        if (defaultFont == null)
        {
            throw new System.InvalidOperationException("TMP Settings의 기본 폰트 필드를 찾을 수 없습니다.");
        }

        if (defaultFont.objectReferenceValue == requiredFont) return;
        defaultFont.objectReferenceValue = requiredFont;
        serializedSettings.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(settings);
    }

    private static int LogInvalidFonts(string assetPath, TMP_Text[] texts, TMP_FontAsset requiredFont)
    {
        int invalidCount = 0;
        foreach (TMP_Text text in texts)
        {
            if (text.font == requiredFont) continue;
            Debug.LogError($"[Typography] {assetPath}의 '{text.name}'이 BMJUA_ttf SDF 2를 사용하지 않습니다.", text);
            invalidCount++;
        }

        return invalidCount;
    }
}
#endif
