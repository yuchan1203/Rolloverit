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
    private static void ConfigureExistingScene(string path, Action<Scene> configure)
    {
        if (!File.Exists(path))
        {
            Debug.LogError($"[Project Setup] 수정할 씬이 없습니다: {path}");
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

        Debug.LogError("[Project Setup] 현재 무제 씬에 미저장 작업이 있어 새 씬을 안전하게 만들 수 없습니다. 먼저 씬을 저장하거나 닫으세요.");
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

        if (FindTransform(scene, "MainNavigation") == null)
        {
            GameObject navigation = CreateUiObject("MainNavigation", canvas.transform);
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
        Transform existing = FindTransform(scene, "ClearResultPanel");
        if (existing != null) UnityEngine.Object.DestroyImmediate(existing.gameObject);

        GameObject root = CreateUiObject("ClearResultPanel", canvas.transform);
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
            else Debug.LogError($"[Project Setup] Build Settings에 넣을 씬이 없습니다: {path}");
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
        Debug.Log("[Project Setup] StageCatalog의 비어 있는 정의 슬롯을 제거했습니다.");
    }

    private static void EnsureAchievementPopupInMasterPrefab()
    {
        string[] results = AssetDatabase.FindAssets("MasterManager t:Prefab");
        if (results.Length != 1)
        {
            Debug.LogError("[Project Setup] MasterManager.prefab을 하나만 찾을 수 없습니다.");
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
            Debug.LogError("[Project Setup] Shop/Achievements에 넣을 MasterManager.prefab을 하나만 찾을 수 없습니다.");
            return;
        }
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(results[0]));
        PrefabUtility.InstantiatePrefab(prefab, scene);
    }

}
#endif
