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

public static class Phase2UISetupTool
{
    private const string ScenesFolder = "Assets/05. Scenes";
    private const string UiPrefabFolder = "Assets/08. Prefabs/UI";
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

    [MenuItem("Roll Over It/Phase 2/Create Missing UI Assets")]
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
        Debug.Log("[Phase 2] 누락된 EconomySettings, 카드 프리팹, Shop/Achievements 씬을 생성했습니다. 기존 씬과 프리팹은 덮어쓰지 않았습니다.");
    }

    // 명시적으로 실행할 때만 기존 씬의 빈 Phase 2 연결을 보완합니다.
    [MenuItem("Roll Over It/Phase 2/Install Phase 2 UI Into Existing Scenes")]
    public static void InstallPhase2UIIntoExistingScenes()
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
        Debug.Log("[Phase 2] 기존 씬에 Phase 2 UI를 추가하고 Build Settings를 갱신했습니다.");
    }

    // CI/배치 모드에서 전체 생성과 연결을 한 번에 재현하기 위한 진입점입니다.
    public static void RunFullSetupForBatch()
    {
        InstallPhase2UIIntoExistingScenes();
        ValidatePhase2Setup();
    }

    [MenuItem("Roll Over It/Phase 2/Validate Phase 2 Setup")]
    public static void ValidatePhase2Setup()
    {
        int errors = 0;
        int warnings = 0;
        Action<string> error = message =>
        {
            errors++;
            Debug.LogError("[Phase 2 Validation] " + message);
        };
        Action<string> warning = message =>
        {
            warnings++;
            Debug.LogWarning("[Phase 2 Validation] " + message);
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

        if (errors == 0) Debug.Log($"[Phase 2 Validation] 완료: 오류 0개, 경고 {warnings}개.");
        else Debug.LogError($"[Phase 2 Validation] 실패: 오류 {errors}개, 경고 {warnings}개. 위의 에셋 경로와 필드를 수정하세요.");
    }

    private static void EnsureEconomySettings()
    {
        if (AssetDatabase.LoadAssetAtPath<EconomySettings>(EconomySettingsPath) != null) return;

        EconomySettings settings = ScriptableObject.CreateInstance<EconomySettings>();
        settings.oneStarBonus = 0;
        settings.twoStarBonus = 5;
        settings.threeStarBonus = 10;
        AssetDatabase.CreateAsset(settings, EconomySettingsPath);
    }

    private static SkinCardUI EnsureSkinCardPrefab()
    {
        SkinCardUI existing = AssetDatabase.LoadAssetAtPath<SkinCardUI>(SkinCardPath);
        if (existing != null) return existing;

        GameObject root = CreateUiObject("SkinCard", null);
        root.AddComponent<Image>().color = GameTheme.Background;
        UiCornerStyle.Apply(root, UiCornerStyle.PanelRadius);
        LayoutElement layout = root.AddComponent<LayoutElement>();
        layout.preferredHeight = 150f;
        SkinCardUI card = root.AddComponent<SkinCardUI>();

        Image preview = CreateImage(root.transform, "Preview Image", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(65f, 0f), new Vector2(100f, 100f));
        TMP_Text title = CreateText(root.transform, "Name Text", "스킨", 26, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(140f, -35f), new Vector2(270f, 35f));
        TMP_Text description = CreateText(root.transform, "Description Text", "설명", 17, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(140f, -82f), new Vector2(330f, 50f));
        TMP_Text price = CreateText(root.transform, "Price State Text", "0 G 구매", 19, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-115f, 20f), new Vector2(180f, 30f));
        Button action = CreateButton(root.transform, "Action Button", "구매/장착", new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-105f, -35f), new Vector2(180f, 45f));
        card.Configure(preview, title, description, price, action);

        PrefabUtility.SaveAsPrefabAsset(root, SkinCardPath);
        UnityEngine.Object.DestroyImmediate(root);
        return AssetDatabase.LoadAssetAtPath<SkinCardUI>(SkinCardPath);
    }

    private static AchievementCardUI EnsureAchievementCardPrefab()
    {
        AchievementCardUI existing = AssetDatabase.LoadAssetAtPath<AchievementCardUI>(AchievementCardPath);
        if (existing != null) return existing;

        GameObject root = CreateUiObject("AchievementCard", null);
        root.AddComponent<Image>().color = GameTheme.Background;
        UiCornerStyle.Apply(root, UiCornerStyle.PanelRadius);
        LayoutElement layout = root.AddComponent<LayoutElement>();
        layout.preferredHeight = 150f;
        AchievementCardUI card = root.AddComponent<AchievementCardUI>();

        Image icon = CreateImage(root.transform, "Icon Image", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(65f, 0f), new Vector2(90f, 90f));
        TMP_Text title = CreateText(root.transform, "Title Text", "도전과제", 25, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(130f, -30f), new Vector2(300f, 35f));
        TMP_Text description = CreateText(root.transform, "Description Text", "설명", 17, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(130f, -78f), new Vector2(390f, 55f));
        TMP_Text progress = CreateText(root.transform, "Progress Text", "0 / 1", 18, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-110f, 18f), new Vector2(190f, 30f));
        TMP_Text status = CreateText(root.transform, "Status Text", "미달성", 19, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-110f, -30f), new Vector2(190f, 30f));
        card.Configure(icon, title, description, progress, status);

        PrefabUtility.SaveAsPrefabAsset(root, AchievementCardPath);
        UnityEngine.Object.DestroyImmediate(root);
        return AssetDatabase.LoadAssetAtPath<AchievementCardUI>(AchievementCardPath);
    }

    private static void CreateShopScene(SkinCardUI skinCard)
    {
        Scene scene = CreateNewSceneWithoutReplacingUserWork();
        if (!scene.IsValid()) return;
        CreateMasterManagerInstance(scene);
        Canvas canvas = CreateCanvas("ShopCanvas", scene);
        EnsureEventSystem(scene);

        TMP_Text title = CreateText(canvas.transform, "Title", "스킨 상점", 42, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -55f), new Vector2(600f, 60f));
        TMP_Text gold = CreateText(canvas.transform, "Gold Text", "보유 골드 0 G", 25, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-170f, -55f), new Vector2(300f, 45f));
        ScrollRect scroll = CreateScrollView(canvas.transform, "Skin Scroll View", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(860f, 720f));
        scroll.content.name = "SkinCardContainer";
        TMP_Text feedback = CreateText(canvas.transform, "Feedback Text", string.Empty, 20, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 65f), new Vector2(700f, 35f));
        Button main = CreateButton(canvas.transform, "Main Button", "메인으로", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 25f), new Vector2(180f, 48f));

        SkinShopUI ui = new GameObject("SkinShopUI", typeof(RectTransform)).AddComponent<SkinShopUI>();
        ui.transform.SetParent(canvas.transform, false);
        ui.Configure(skinCard, scroll.content, gold, feedback);
        UnityEventTools.AddPersistentListener(main.onClick, ui.OnMainMenuButtonClicked);

        EditorSceneManager.SaveScene(scene, ScenesFolder + "/Shop.unity");
        CloseCreatedSceneIfAdditive(scene);
    }

    private static void CreateAchievementsScene(AchievementCardUI achievementCard)
    {
        Scene scene = CreateNewSceneWithoutReplacingUserWork();
        if (!scene.IsValid()) return;
        CreateMasterManagerInstance(scene);
        Canvas canvas = CreateCanvas("AchievementsCanvas", scene);
        EnsureEventSystem(scene);

        CreateText(canvas.transform, "Title", "도전과제", 42, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -55f), new Vector2(600f, 60f));
        Button all = CreateButton(canvas.transform, "All Filter Button", "전체", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-190f, -115f), new Vector2(130f, 42f));
        Button unlocked = CreateButton(canvas.transform, "Unlocked Filter Button", "달성", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -115f), new Vector2(130f, 42f));
        Button locked = CreateButton(canvas.transform, "Locked Filter Button", "미달성", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(190f, -115f), new Vector2(130f, 42f));
        ScrollRect scroll = CreateScrollView(canvas.transform, "Achievement Scroll View", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -35f), new Vector2(860f, 620f));
        scroll.content.name = "AchievementCardContainer";
        TMP_Text feedback = CreateText(canvas.transform, "Feedback Text", string.Empty, 20, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 65f), new Vector2(700f, 35f));
        Button main = CreateButton(canvas.transform, "Main Button", "메인으로", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 25f), new Vector2(180f, 48f));

        AchievementListUI ui = new GameObject("AchievementListUI", typeof(RectTransform)).AddComponent<AchievementListUI>();
        ui.transform.SetParent(canvas.transform, false);
        ui.Configure(achievementCard, scroll.content, feedback);
        UnityEventTools.AddPersistentListener(all.onClick, ui.ShowAll);
        UnityEventTools.AddPersistentListener(unlocked.onClick, ui.ShowUnlocked);
        UnityEventTools.AddPersistentListener(locked.onClick, ui.ShowLocked);
        UnityEventTools.AddPersistentListener(main.onClick, ui.OnMainMenuButtonClicked);

        EditorSceneManager.SaveScene(scene, ScenesFolder + "/Achievements.unity");
        CloseCreatedSceneIfAdditive(scene);
    }

    private static void ConfigureExistingScene(string path, Action<Scene> configure)
    {
        if (!File.Exists(path))
        {
            Debug.LogError($"[Phase 2] 수정할 씬이 없습니다: {path}");
            return;
        }

        Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
        configure(scene);
        EditorSceneManager.SaveScene(scene);
        EditorSceneManager.CloseScene(scene, true);
    }

    private static Scene CreateNewSceneWithoutReplacingUserWork()
    {
        Scene active = SceneManager.GetActiveScene();
        if (!string.IsNullOrEmpty(active.path))
            return EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);

        // Unity 배치 모드는 빈 무제 씬에서 시작한다. 오브젝트와 미저장 변경이 없는 경우에만 그 빈 셸을 사용한다.
        if (active.IsValid() && active.rootCount == 0 && !active.isDirty)
            return EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Debug.LogError("[Phase 2] 현재 무제 씬에 미저장 작업이 있어 새 씬을 안전하게 만들 수 없습니다. 먼저 씬을 저장하거나 닫으세요.");
        return default;
    }

    private static void CloseCreatedSceneIfAdditive(Scene scene)
    {
        if (SceneManager.sceneCount > 1) EditorSceneManager.CloseScene(scene, true);
    }

    private static void ConfigureMainScene(Scene scene)
    {
        Canvas canvas = FindInScene<Canvas>(scene);
        if (canvas == null) canvas = CreateCanvas("MainCanvas", scene);
        EnsureEventSystem(scene);
        RemoveEmptyLegacySaveCodeUI(scene);

        if (FindTransform(scene, "SavePanel") == null)
        {
            GameObject panel = CreateUiObject("SavePanel", canvas.transform);
            panel.AddComponent<Image>().color = new Color(GameTheme.Background.r, GameTheme.Background.g, GameTheme.Background.b, 0.94f);
            SetRect(panel.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(260f, 230f), new Vector2(500f, 390f));
            UiCornerStyle.Apply(panel, UiCornerStyle.PanelRadius);
            CreateText(panel.transform, "Save Title", "수동 저장", 27, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(400f, 35f));
            TMP_InputField output = CreateInput(panel.transform, "SaveCodeOutputInput", true, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -90f), new Vector2(440f, 75f));
            TMP_InputField input = CreateInput(panel.transform, "LoadCodeInput", false, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -175f), new Vector2(440f, 75f));
            Button generate = CreateButton(panel.transform, "GenerateSaveCodeButton", "저장 코드 만들기", new Vector2(0.25f, 0f), new Vector2(0.25f, 0f), new Vector2(0f, 80f), new Vector2(190f, 42f));
            Button copy = CreateButton(panel.transform, "CopySaveCodeButton", "코드 복사", new Vector2(0.75f, 0f), new Vector2(0.75f, 0f), new Vector2(0f, 80f), new Vector2(150f, 42f));
            Button load = CreateButton(panel.transform, "LoadSaveCodeButton", "저장 코드 불러오기", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(230f, 42f));
            TMP_Text feedback = CreateText(panel.transform, "FeedbackText", "게임을 닫으면 저장 코드를 만들지 않은 변경은 사라집니다.", 14, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, -2f), new Vector2(450f, 35f));
            feedback.alignment = TextAlignmentOptions.Center;
            GameObject confirmPanel = CreateLoadConfirmPanel(canvas.transform, out Button confirm, out Button cancel);
            SaveCodeUI ui = panel.AddComponent<SaveCodeUI>();
            ui.Configure(output, input, confirmPanel, feedback);
            UnityEventTools.AddPersistentListener(generate.onClick, ui.OnGenerateCodeButtonClicked);
            UnityEventTools.AddPersistentListener(copy.onClick, ui.OnCopyCodeButtonClicked);
            UnityEventTools.AddPersistentListener(load.onClick, ui.OnLoadCodeButtonClicked);
            UnityEventTools.AddPersistentListener(confirm.onClick, ui.ConfirmLoad);
            UnityEventTools.AddPersistentListener(cancel.onClick, ui.CancelLoad);
            confirmPanel.SetActive(false);
            panel.SetActive(false);
        }

        SceneButtonController sceneButtons = FindInScene<SceneButtonController>(scene);
        if (sceneButtons == null) return;

        Button play = FindButton(scene, "Stage Select Button", "PlayButton", "StageSelectButton");
        Button shop = FindButton(scene, "ShopButton");
        Button achievements = FindButton(scene, "AchievementsButton");
        Button back = FindButton(scene, "BackButton", "MainMenuButton");
        Button saveLoad = FindButton(scene, "SaveButton", "SaveLoadButton");

        if (FindTransform(scene, "Phase2Navigation") == null)
        {
            GameObject navigation = CreateUiObject("Phase2Navigation", canvas.transform);
            SetRect(navigation.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-220f, 125f), new Vector2(260f, 130f));
            shop = CreateButton(navigation.transform, "ShopButton", "상점", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(220f, 45f));
            achievements = CreateButton(navigation.transform, "AchievementsButton", "도전과제", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(220f, 45f));
        }

        AssignSceneButtonsIfEmpty(sceneButtons, play, shop, achievements, back, saveLoad);
    }

    private static void ConfigureStageScene(Scene scene)
    {
        if (FindTransform(scene, "StageExitCanvas") != null) return;
        EnsureEventSystem(scene);

        Canvas canvas = CreateCanvas("StageExitCanvas", scene);
        Button giveUp = CreateButton(canvas.transform, "GiveUpButton", "포기", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-85f, -45f), new Vector2(120f, 45f));
        GameObject confirmPanel = CreateGiveUpConfirmPanel(canvas.transform, out Button confirm, out Button cancel);
        StageExitUI ui = canvas.gameObject.AddComponent<StageExitUI>();
        ui.Configure(giveUp, confirmPanel, confirm, cancel);
        confirmPanel.SetActive(false);
    }

    private static void ConfigureClearScene(Scene scene)
    {
        Canvas canvas = FindInScene<Canvas>(scene);
        if (canvas == null) canvas = CreateCanvas("ClearCanvas", scene);
        EnsureEventSystem(scene);

        foreach (ClearSceneUI old in FindAllInScene<ClearSceneUI>(scene)) UnityEngine.Object.DestroyImmediate(old);
        Transform existing = FindTransform(scene, "Phase2ClearResult");
        if (existing != null) UnityEngine.Object.DestroyImmediate(existing.gameObject);

        GameObject root = CreateUiObject("Phase2ClearResult", canvas.transform);
        root.AddComponent<Image>().color = new Color(GameTheme.Background.r, GameTheme.Background.g, GameTheme.Background.b, 0.95f);
        SetRect(root.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(620f, 430f));
        UiCornerStyle.Apply(root, UiCornerStyle.PanelRadius);
        ClearSceneUI ui = root.AddComponent<ClearSceneUI>();
        TMP_Text title = CreateText(root.transform, "StageTitleText", "Stage N 클리어!", 42, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -55f), new Vector2(550f, 60f));
        TMP_Text earned = CreateText(root.transform, "EarnedGoldText", "+0 G", 32, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -130f), new Vector2(400f, 45f));
        Image[] stars = new Image[3];
        for (int i = 0; i < stars.Length; i++)
        {
            stars[i] = CreateImage(root.transform, "StarDisplay" + (i + 1), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2((i - 1) * 75f, 10f), new Vector2(55f, 55f));
            stars[i].color = GameTheme.Accent;
        }
        TMP_Text total = CreateText(root.transform, "TotalGoldText", "보유 골드 0 G", 25, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -70f), new Vector2(400f, 40f));
        TMP_Text first = CreateText(root.transform, "FirstClearBonusText", string.Empty, 19, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -115f), new Vector2(420f, 35f));
        Button stageSelect = CreateButton(root.transform, "StageSelectButton", "스테이지 선택", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 45f), new Vector2(240f, 50f));
        ui.Configure(title, earned, total, stars, first, stageSelect);
    }

    private static void RemoveClearSceneUI(string path)
    {
        ConfigureExistingScene(path, scene =>
        {
            foreach (ClearSceneUI ui in FindAllInScene<ClearSceneUI>(scene)) UnityEngine.Object.DestroyImmediate(ui);
        });
    }

    private static void RemoveEmptyLegacySaveCodeUI(Scene scene)
    {
        foreach (SaveCodeUI ui in FindAllInScene<SaveCodeUI>(scene))
        {
            if (ui.gameObject.name == "SavePanel") continue;
            SerializedObject serialized = new SerializedObject(ui);
            bool hasAnyReference = serialized.FindProperty("saveCodeOutputInput").objectReferenceValue != null
                || serialized.FindProperty("loadCodeInput").objectReferenceValue != null
                || serialized.FindProperty("loadConfirmPanel").objectReferenceValue != null
                || serialized.FindProperty("feedbackText").objectReferenceValue != null;
            if (!hasAnyReference) UnityEngine.Object.DestroyImmediate(ui);
        }
    }

    private static void ConfigureBuildSettings()
    {
        var scenes = new List<EditorBuildSettingsScene>();
        foreach (string path in RequiredScenePaths)
        {
            if (File.Exists(path)) scenes.Add(new EditorBuildSettingsScene(path, true));
            else Debug.LogError($"[Phase 2] Build Settings에 넣을 씬이 없습니다: {path}");
        }
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    private static void RemoveEmptyStageCatalogEntries()
    {
        StageCatalog catalog = Resources.Load<StageCatalog>("StageData/StageCatalog");
        if (catalog == null || catalog.definitions == null) return;

        var validDefinitions = new List<StageDefinition>();
        foreach (StageDefinition definition in catalog.definitions)
        {
            if (definition != null) validDefinitions.Add(definition);
        }
        if (validDefinitions.Count == catalog.definitions.Length) return;

        catalog.definitions = validDefinitions.ToArray();
        EditorUtility.SetDirty(catalog);
        Debug.Log("[Phase 2] StageCatalog의 비어 있는 정의 슬롯을 제거했습니다.");
    }

    private static void EnsureAchievementPopupInMasterPrefab()
    {
        string[] results = AssetDatabase.FindAssets("MasterManager t:Prefab");
        if (results.Length != 1)
        {
            Debug.LogError("[Phase 2] MasterManager.prefab을 하나만 찾을 수 없습니다.");
            return;
        }

        string path = AssetDatabase.GUIDToAssetPath(results[0]);
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            AchievementPopupUI existingPopup = root.GetComponentInChildren<AchievementPopupUI>(true);
            if (existingPopup != null)
            {
                Canvas existingCanvas = existingPopup.GetComponent<Canvas>();
                if (existingCanvas != null && ApplyAchievementPopupCanvas(existingCanvas))
                    PrefabUtility.SaveAsPrefabAsset(root, path);
                return;
            }

            GameObject canvasRoot = CreateUiObject("AchievementPopupCanvas", root.transform);
            Canvas canvas = canvasRoot.AddComponent<Canvas>();
            ApplyAchievementPopupCanvas(canvas);
            CanvasScaler scaler = canvasRoot.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasRoot.AddComponent<GraphicRaycaster>();
            AchievementPopupUI ui = canvasRoot.AddComponent<AchievementPopupUI>();

            GameObject popup = CreateUiObject("PopupRoot", canvasRoot.transform);
            popup.AddComponent<Image>().color = GameTheme.Background;
            SetRect(popup.GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -120f), new Vector2(500f, 130f));
            TMP_Text title = CreateText(popup.transform, "TitleText", "도전과제 달성!", 25, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -35f), new Vector2(450f, 35f));
            TMP_Text description = CreateText(popup.transform, "DescriptionText", string.Empty, 17, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 28f), new Vector2(450f, 45f));
            ui.Configure(popup, title, description);
            popup.SetActive(false);
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static void CreateMasterManagerInstance(Scene scene)
    {
        string[] results = AssetDatabase.FindAssets("MasterManager t:Prefab");
        if (results.Length != 1)
        {
            Debug.LogError("[Phase 2] Shop/Achievements에 넣을 MasterManager.prefab을 하나만 찾을 수 없습니다.");
            return;
        }
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(results[0]));
        PrefabUtility.InstantiatePrefab(prefab, scene);
    }

    private static Canvas CreateCanvas(string name, Scene scene)
    {
        GameObject root = CreateUiObject(name, null);
        SceneManager.MoveGameObjectToScene(root, scene);
        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1
            | AdditionalCanvasShaderChannels.Normal
            | AdditionalCanvasShaderChannels.Tangent;
        CanvasScaler scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        root.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    private static void EnsureEventSystem(Scene scene)
    {
        if (CountInScene<EventSystem>(scene) > 0) return;
        GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        SceneManager.MoveGameObjectToScene(eventSystem, scene);
    }

    private static ScrollRect CreateScrollView(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
    {
        GameObject root = CreateUiObject(name, parent);
        root.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0.15f);
        ScrollRect scroll = root.AddComponent<ScrollRect>();
        SetRect(root.GetComponent<RectTransform>(), anchorMin, anchorMax, position, size);

        GameObject viewport = CreateUiObject("Viewport", root.transform);
        Image viewportImage = viewport.AddComponent<Image>();
        viewportImage.color = Color.clear;
        viewport.AddComponent<RectMask2D>();
        SetStretch(viewport.GetComponent<RectTransform>(), Vector2.zero);

        GameObject content = CreateUiObject("Content", viewport.transform);
        RectTransform contentRect = content.GetComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0f, 1f);
        contentRect.anchorMax = new Vector2(1f, 1f);
        contentRect.pivot = new Vector2(0.5f, 1f);
        contentRect.anchoredPosition = Vector2.zero;
        VerticalLayoutGroup layout = content.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(15, 15, 15, 15);
        layout.spacing = 12f;
        layout.childControlWidth = true;
        layout.childForceExpandWidth = true;
        ContentSizeFitter fitter = content.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.viewport = viewport.GetComponent<RectTransform>();
        scroll.content = contentRect;
        scroll.horizontal = false;
        return scroll;
    }

    private static GameObject CreateLoadConfirmPanel(Transform parent, out Button confirm, out Button cancel)
    {
        GameObject panel = CreateUiObject("LoadConfirmPanel", parent);
        panel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.78f);
        SetStretch(panel.GetComponent<RectTransform>(), Vector2.zero);
        GameObject box = CreateUiObject("ConfirmBox", panel.transform);
        box.AddComponent<Image>().color = GameTheme.Background;
        SetRect(box.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(560f, 260f));
        UiCornerStyle.Apply(box, UiCornerStyle.PanelRadius);
        CreateText(box.transform, "Message", "현재 세션 진행 상황을 저장 코드로 교체할까요?", 24, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 45f), new Vector2(500f, 90f));
        confirm = CreateButton(box.transform, "ConfirmLoadButton", "불러오기", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-120f, 40f), new Vector2(180f, 45f));
        cancel = CreateButton(box.transform, "CancelLoadButton", "취소", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(120f, 40f), new Vector2(180f, 45f));
        return panel;
    }

    private static GameObject CreateGiveUpConfirmPanel(Transform parent, out Button confirm, out Button cancel)
    {
        GameObject panel = CreateUiObject("GiveUpConfirmPanel", parent);
        panel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.78f);
        SetStretch(panel.GetComponent<RectTransform>(), Vector2.zero);
        GameObject box = CreateUiObject("ConfirmBox", panel.transform);
        box.AddComponent<Image>().color = GameTheme.Background;
        SetRect(box.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520f, 250f));
        UiCornerStyle.Apply(box, UiCornerStyle.PanelRadius);
        CreateText(box.transform, "Message", "스테이지를 포기할까요?\n보상과 기록은 지급되지 않습니다.", 24, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(480f, 100f));
        confirm = CreateButton(box.transform, "ConfirmGiveUpButton", "포기하기", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-115f, 40f), new Vector2(180f, 45f));
        cancel = CreateButton(box.transform, "CancelGiveUpButton", "계속하기", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(115f, 40f), new Vector2(180f, 45f));
        return panel;
    }

    private static TMP_InputField CreateInput(Transform parent, string name, bool readOnly, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
    {
        GameObject root = CreateUiObject(name, parent);
        root.AddComponent<Image>().color = Color.white;
        TMP_InputField input = root.AddComponent<TMP_InputField>();
        input.lineType = TMP_InputField.LineType.MultiLineNewline;
        input.readOnly = readOnly;
        SetRect(root.GetComponent<RectTransform>(), anchorMin, anchorMax, position, size);
        UiCornerStyle.Apply(root, UiCornerStyle.ControlRadius);

        GameObject textArea = CreateUiObject("Text Area", root.transform);
        SetStretch(textArea.GetComponent<RectTransform>(), new Vector2(10f, 8f));
        TMP_Text text = CreateText(textArea.transform, "Text", string.Empty, 16, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        SetStretch(text.rectTransform, new Vector2(2f, 2f));
        text.alignment = TextAlignmentOptions.TopLeft;
        TMP_Text placeholder = CreateText(textArea.transform, "Placeholder", readOnly ? "저장 코드가 여기에 표시됩니다" : "저장 코드를 붙여넣으세요", 16, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        SetStretch(placeholder.rectTransform, new Vector2(2f, 2f));
        placeholder.color = Color.gray;
        input.textViewport = textArea.GetComponent<RectTransform>();
        input.textComponent = text;
        input.placeholder = placeholder;
        return input;
    }

    private static Button CreateButton(Transform parent, string name, string label, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
    {
        GameObject root = CreateUiObject(name, parent);
        Image image = root.AddComponent<Image>();
        image.color = GameTheme.Primary;
        Button button = root.AddComponent<Button>();
        button.targetGraphic = image;
        SetRect(root.GetComponent<RectTransform>(), anchorMin, anchorMax, position, size);
        UiCornerStyle.Apply(root, UiCornerStyle.ControlRadius);
        TMP_Text text = CreateText(root.transform, "Text", label, 18, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        text.alignment = TextAlignmentOptions.Center;
        SetStretch(text.rectTransform, Vector2.zero);
        return button;
    }

    private static Image CreateImage(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
    {
        GameObject root = CreateUiObject(name, parent);
        Image image = root.AddComponent<Image>();
        SetRect(root.GetComponent<RectTransform>(), anchorMin, anchorMax, position, size);
        return image;
    }

    private static TMP_Text CreateText(Transform parent, string name, string value, float fontSize, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
    {
        GameObject root = CreateUiObject(name, parent);
        TextMeshProUGUI text = root.AddComponent<TextMeshProUGUI>();
        text.font = KoreanTmpFontPolicyTool.RequiredFont;
        text.fontSharedMaterial = text.font.material;
        text.text = value;
        text.fontSize = fontSize;
        text.color = GameTheme.Primary;
        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.textWrappingMode = TextWrappingModes.Normal;
        SetRect(text.rectTransform, anchorMin, anchorMax, position, size);
        return text;
    }

    private static GameObject CreateUiObject(string name, Transform parent)
    {
        GameObject root = new GameObject(name, typeof(RectTransform));
        if (parent != null) root.transform.SetParent(parent, false);
        return root;
    }

    private static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static void SetStretch(RectTransform rect, Vector2 offset)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = offset;
        rect.offsetMax = -offset;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
        string name = Path.GetFileName(path);
        if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }

    private static Transform FindTransform(Scene scene, string objectName)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform transform in root.GetComponentsInChildren<Transform>(true))
            {
                if (transform.name == objectName) return transform;
            }
        }
        return null;
    }

    private static Button FindButton(Scene scene, params string[] objectNames)
    {
        foreach (string objectName in objectNames)
        {
            Transform transform = FindTransform(scene, objectName);
            if (transform == null) continue;
            Button button = transform.GetComponent<Button>();
            if (button != null) return button;
        }

        return null;
    }

    private static void AssignSceneButtonsIfEmpty(
        SceneButtonController controller,
        Button play,
        Button shop,
        Button achievements,
        Button back,
        Button saveLoad = null)
    {
        SerializedObject serialized = new SerializedObject(controller);
        AssignButtonIfEmpty(serialized, "playButton", play);
        AssignButtonIfEmpty(serialized, "shopButton", shop);
        AssignButtonIfEmpty(serialized, "achievementsButton", achievements);
        AssignButtonIfEmpty(serialized, "backButton", back);
        AssignButtonIfEmpty(serialized, "saveLoadButton", saveLoad);
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void AssignButtonIfEmpty(SerializedObject serialized, string propertyName, Button button)
    {
        if (button == null) return;
        SerializedProperty property = serialized.FindProperty(propertyName);
        if (property == null || property.objectReferenceValue != null) return;
        property.objectReferenceValue = button;
    }

    private static T FindInScene<T>(Scene scene) where T : Component
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            T result = root.GetComponentInChildren<T>(true);
            if (result != null) return result;
        }
        return null;
    }

    private static T[] FindAllInScene<T>(Scene scene) where T : Component
    {
        var results = new List<T>();
        foreach (GameObject root in scene.GetRootGameObjects()) results.AddRange(root.GetComponentsInChildren<T>(true));
        return results.ToArray();
    }

    private static int CountInScene<T>(Scene scene) where T : Component
    {
        return FindAllInScene<T>(scene).Length;
    }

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
            if (catalog.definitions.Length < 50) warning("StageCatalog에 50개보다 적은 정의가 있습니다. Phase 2 범위상 4~50 제작은 제외되어 현재는 경고입니다.");
        }
    }

    private static void ValidateBuildSettings(Action<string> error)
    {
        if (EditorBuildSettings.scenes.Length != RequiredScenePaths.Length)
        {
            error($"Build Settings는 Phase 2의 6개 씬만 포함해야 합니다. 현재 {EditorBuildSettings.scenes.Length}개입니다.");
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
