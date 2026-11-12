#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem.UI;

public static partial class ProjectSetupTool
{
    private static void ValidateObjectReference(Scene scene, string componentName, string propertyName, Action<string> error)
    {
        Type type = Type.GetType(componentName + ", Assembly-CSharp");
        if (type == null)
        {
            error($"{scene.path}: {componentName} 스크립트를 찾을 수 없습니다.");
            return;
        }

        Component component = null;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            component = root.GetComponentInChildren(type, true);
            if (component != null) break;
        }
        if (component == null)
        {
            error($"{scene.path}: {componentName} 컴포넌트가 없습니다.");
            return;
        }

        SerializedProperty property = new SerializedObject(component).FindProperty(propertyName);
        if (property == null || property.objectReferenceValue == null)
            error($"{scene.path}: {componentName}.{propertyName} 참조가 비어 있습니다.");
    }

    private static void ValidateEconomySettings(Action<string> error)
    {
        EconomySettings settings = AssetDatabase.LoadAssetAtPath<EconomySettings>(EconomySettingsPath);
        if (settings == null)
        {
            error($"EconomySettings가 없습니다: {EconomySettingsPath}");
            return;
        }
        if (settings.oneStarBonus < 0 || settings.twoStarBonus < 0 || settings.threeStarBonus < 0)
            error($"{EconomySettingsPath}: 별 보너스는 음수일 수 없습니다.");
    }

    private static void ValidateContentData(Action<string> error, Action<string> warning)
    {
        var skinIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (SkinData skin in Resources.LoadAll<SkinData>("Skins"))
        {
            if (skin == null || string.IsNullOrWhiteSpace(skin.skinId) || !skinIds.Add(skin.skinId))
                error($"Assets/Resources/Skins: skinId가 비어 있거나 중복되었습니다 ({(skin != null ? skin.name : "null")}).");
            else if (skin.cost < 0) error($"Assets/Resources/Skins/{skin.name}.asset: cost는 0 이상이어야 합니다.");
        }

        var achievementIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (AchievementData achievement in Resources.LoadAll<AchievementData>("Achievements"))
        {
            if (achievement == null || string.IsNullOrWhiteSpace(achievement.achievementId) || !achievementIds.Add(achievement.achievementId))
                error($"Assets/Resources/Achievements: achievementId가 비어 있거나 중복되었습니다 ({(achievement != null ? achievement.name : "null")}).");
            else if (achievement.requiredValue < 0) error($"Assets/Resources/Achievements/{achievement.name}.asset: requiredValue는 0 이상이어야 합니다.");
        }

        StageCatalog catalog = Resources.Load<StageCatalog>("StageData/StageCatalog");
        var stageNumbers = new HashSet<int>();
        if (catalog == null)
        {
            error("Assets/Resources/StageData/StageCatalog.asset이 없습니다.");
        }
        else if (catalog.definitions == null)
        {
            error("StageCatalog.definitions가 비어 있습니다.");
        }
        else
        {
            foreach (StageDefinition definition in catalog.definitions)
            {
                if (definition == null || !StageProgression.IsValidStage(definition.stageNumber) || !stageNumbers.Add(definition.stageNumber))
                    error("Assets/Resources/StageData/StageCatalog.asset: stageNumber가 비어 있거나 중복되었습니다.");
                else if (definition.baseGoldReward < 0 || definition.firstClearBonus < 0)
                    error($"Assets/Resources/StageData/{definition.name}.asset: 보상은 음수일 수 없습니다.");
            }
            if (catalog.definitions.Length < 50) warning("StageCatalog에 50개보다 적은 정의가 있습니다.");
        }
    }

    private static void ValidateBuildSettings(Action<string> error)
    {
        if (EditorBuildSettings.scenes.Length != RequiredScenePaths.Length)
        {
            error($"Build Settings는 정확히 6개 씬만 포함해야 합니다. 현재 {EditorBuildSettings.scenes.Length}개입니다.");
            return;
        }
        for (int index = 0; index < RequiredScenePaths.Length; index++)
        {
            EditorBuildSettingsScene scene = EditorBuildSettings.scenes[index];
            if (!scene.enabled || scene.path != RequiredScenePaths[index])
                error($"Build Settings {index + 1}번째 씬은 {RequiredScenePaths[index]} 이어야 합니다.");
        }
    }

    private static void ValidateMasterManager(Action<string> error)
    {
        string[] results = AssetDatabase.FindAssets("MasterManager t:Prefab");
        if (results.Length != 1)
        {
            error("MasterManager.prefab을 하나만 찾을 수 없습니다.");
            return;
        }

        string path = AssetDatabase.GUIDToAssetPath(results[0]);
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            if (root.GetComponent<MasterManager>() == null
                || root.GetComponentInChildren<GameManager>(true) == null
                || root.GetComponentInChildren<AudioManager>(true) == null
                || root.GetComponentInChildren<HUDController>(true) == null
                || root.GetComponentInChildren<SkyboxController>(true) == null)
                error($"{path}: MasterManager의 기존 네 공용 매니저 구성이 보존되지 않았습니다.");

            AchievementPopupUI popup = root.GetComponentInChildren<AchievementPopupUI>(true);
            if (popup == null)
            {
                error($"{path}: AchievementPopupUI가 없습니다.");
                return;
            }

            Canvas popupCanvas = popup.GetComponent<Canvas>();
            if (popupCanvas == null)
            {
                error($"{path}: AchievementPopupCanvas에 Canvas가 없습니다.");
                return;
            }

            if (popupCanvas.sortingOrder < 100)
                error($"{path}: 도전과제 팝업 Canvas sortingOrder가 너무 낮습니다 ({popupCanvas.sortingOrder}).");
            if ((popupCanvas.additionalShaderChannels & AdditionalCanvasShaderChannels.TexCoord1) == 0)
                error($"{path}: 도전과제 팝업 Canvas에 TMP용 Additional Shader Channels가 없습니다.");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static bool ApplyAchievementPopupCanvas(Canvas canvas)
    {
        bool changed = false;
        if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            changed = true;
        }

        if (!canvas.overrideSorting)
        {
            canvas.overrideSorting = true;
            changed = true;
        }

        if (canvas.sortingOrder < 200)
        {
            canvas.sortingOrder = 200;
            changed = true;
        }

        AdditionalCanvasShaderChannels channels = AdditionalCanvasShaderChannels.TexCoord1
            | AdditionalCanvasShaderChannels.Normal
            | AdditionalCanvasShaderChannels.Tangent;
        if (canvas.additionalShaderChannels != channels)
        {
            canvas.additionalShaderChannels = channels;
            changed = true;
        }

        return changed;
    }

    private static void ValidateCanvasHasOnlyRectTransformChildren(Scene scene, string path, string canvasName, Action<string> error)
    {
        Transform canvas = FindTransform(scene, canvasName);
        if (canvas == null)
        {
            error($"{path}: {canvasName}가 없습니다.");
            return;
        }

        foreach (Transform child in canvas)
        {
            if (child is RectTransform) continue;
            error($"{path}: {canvasName} 아래 '{child.name}'이 RectTransform이 아닙니다. 캔버스가 통째로 안 보일 수 있습니다.");
        }
    }

    private static void ValidateMainSaveLoadToggle(Scene scene, string path, Action<string> error)
    {
        SceneButtonController controller = FindInScene<SceneButtonController>(scene);
        if (controller == null)
        {
            error($"{path}: SceneButtonController가 없습니다.");
            return;
        }

        SerializedObject serialized = new SerializedObject(controller);
        SerializedProperty saveLoad = serialized.FindProperty("saveLoadButton");
        if (saveLoad == null || saveLoad.objectReferenceValue == null)
            error($"{path}: SceneButtonController.saveLoadButton이 비어 있습니다. Main의 SaveButton을 연결하세요.");

        Transform savePanel = FindTransform(scene, "SavePanel");
        if (savePanel == null)
        {
            error($"{path}: SavePanel이 없습니다.");
            return;
        }

        if (savePanel.gameObject.activeSelf)
            error($"{path}: SavePanel 기본 상태는 숨김이어야 합니다.");
        if (savePanel.GetComponent<SaveCodeUI>() == null)
            error($"{path}: SavePanel에 SaveCodeUI가 없습니다.");
    }
}
#endif
