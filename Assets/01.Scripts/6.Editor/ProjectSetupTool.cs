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
    private const string ScenesFolder = "Assets/05.Scenes";
    private const string UiPrefabFolder = "Assets/08.Prefabs/UI";
    private const string SkinCardPath = UiPrefabFolder + "/SkinCard.prefab";
    private const string AchievementCardPath = UiPrefabFolder + "/AchievementCard.prefab";
    private const string EconomySettingsPath = "Assets/Resources/Settings/EconomySettings.asset";

    private static readonly string[] RequiredScenePaths =
    {
        ScenesFolder + "/Main.unity",
        ScenesFolder + "/StageSelect.unity",
        ScenesFolder + "/Stage.unity",
        ScenesFolder + "/Clear.unity",
        ScenesFolder + "/Shop.unity",
        ScenesFolder + "/Achievements.unity"
    };

    [MenuItem("Roll Over It/Setup/Create Missing UI Assets")]
    public static void CreateMissingUIAssets()
    {
        EnsureFolder("Assets/Resources/Settings");
        EnsureFolder(UiPrefabFolder);
        EnsureEconomySettings();
        SkinCardUI skinCard = EnsureSkinCardPrefab();
        AchievementCardUI achievementCard = EnsureAchievementCardPrefab();

        if (!File.Exists(ScenesFolder + "/Shop.unity")) CreateShopScene(skinCard);
        if (!File.Exists(ScenesFolder + "/Achievements.unity")) CreateAchievementsScene(achievementCard);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[Project Setup] 누락된 EconomySettings, 카드 프리팹, Shop/Achievements 씬을 생성했습니다. 기존 씬과 프리팹은 덮어쓰지 않았습니다.");
    }

    // 명시적으로 실행할 때만 기존 씬의 누락된 UI 연결을 보완합니다.
    [MenuItem("Roll Over It/Setup/Install UI Into Existing Scenes")]
    public static void InstallUIIntoExistingScenes()
    {
        CreateMissingUIAssets();
        ConfigureExistingScene(ScenesFolder + "/Main.unity", ConfigureMainScene);
        ConfigureExistingScene(ScenesFolder + "/Stage.unity", ConfigureStageScene);
        ConfigureExistingScene(ScenesFolder + "/Clear.unity", ConfigureClearScene);
        RemoveClearSceneUI(ScenesFolder + "/Main.unity");
        RemoveClearSceneUI(ScenesFolder + "/StageSelect.unity");
        RemoveEmptyStageCatalogEntries();
        EnsureAchievementPopupInMasterPrefab();
        ConfigureBuildSettings();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[Project Setup] 기존 씬에 UI를 추가하고 Build Settings를 갱신했습니다.");
    }

    // CI/배치 모드에서 전체 생성과 연결을 한 번에 재현하기 위한 진입점입니다.
    public static void RunFullSetupForBatch()
    {
        InstallUIIntoExistingScenes();
        ValidateProjectSetup();
    }

    [MenuItem("Roll Over It/Setup/Validate Project Setup")]
    public static void ValidateProjectSetup()
    {
        int errors = 0;
        int warnings = 0;
        Action<string> error = message =>
        {
            errors++;
            Debug.LogError("[Project Setup Validation] " + message);
        };
        Action<string> warning = message =>
        {
            warnings++;
            Debug.LogWarning("[Project Setup Validation] " + message);
        };

        foreach (string path in RequiredScenePaths)
        {
            if (!File.Exists(path))
            {
                error($"필수 씬이 없습니다: {path}");
                continue;
            }

            Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            int eventSystemCount = CountInScene<EventSystem>(scene);
            if (eventSystemCount != 1) error($"{path}: EventSystem은 정확히 하나여야 합니다. 현재 {eventSystemCount}개입니다.");

            if (path.EndsWith("Shop.unity", StringComparison.Ordinal))
            {
                ValidateObjectReference(scene, "SkinShopUI", "skinCardPrefab", error);
                ValidateCanvasHasOnlyRectTransformChildren(scene, path, "ShopCanvas", error);
            }
            if (path.EndsWith("Achievements.unity", StringComparison.Ordinal))
            {
                ValidateObjectReference(scene, "AchievementListUI", "achievementCardPrefab", error);
                ValidateCanvasHasOnlyRectTransformChildren(scene, path, "AchievementsCanvas", error);
            }
            if (path.EndsWith("Main.unity", StringComparison.Ordinal))
                ValidateMainSaveLoadToggle(scene, path, error);
            if (path.EndsWith("Clear.unity", StringComparison.Ordinal))
            {
                ValidateObjectReference(scene, "ClearSceneUI", "stageTitleText", error);
                ValidateObjectReference(scene, "ClearSceneUI", "earnedGoldText", error);
                ValidateObjectReference(scene, "ClearSceneUI", "totalGoldText", error);
                ValidateObjectReference(scene, "ClearSceneUI", "stageSelectButton", error);
            }
            if (path.EndsWith("Stage.unity", StringComparison.Ordinal))
            {
                ValidateObjectReference(scene, "StageExitUI", "giveUpButton", error);
                ValidateObjectReference(scene, "StageExitUI", "giveUpConfirmPanel", error);
            }

            if (SceneManager.sceneCount > 1) EditorSceneManager.CloseScene(scene, true);
        }

        ValidateEconomySettings(error);
        ValidateContentData(error, warning);
        ValidateBuildSettings(error);
        ValidateMasterManager(error);

        if (errors == 0) Debug.Log($"[Project Setup Validation] 완료: 오류 0개, 경고 {warnings}개.");
        else Debug.LogError($"[Project Setup Validation] 실패: 오류 {errors}개, 경고 {warnings}개. 위의 에셋 경로와 필드를 수정하세요.");
    }

}
#endif
