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

}
#endif
