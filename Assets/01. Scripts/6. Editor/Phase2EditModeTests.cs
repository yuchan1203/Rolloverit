using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Test asmdef를 도입하지 않은 기존 프로젝트에서도 Unity 배치 모드로 실행되는 경량 Edit Mode 검증입니다.
public static class Phase2EditModeTests
{
    [MenuItem("Roll Over It/Phase 2/Run Phase 2 Edit Mode Tests")]
    public static void RunAll()
    {
        DestroySingleton(PlayerDataManager.Instance);
        DestroySingleton(AchievementManager.Instance);
        DestroySingleton(GameManager.Instance);
        try
        {
            TestRewardFormula();
            TestCommitPreservesBestRecord();
            TestV2Migration();
            TestInvalidImportIsAtomic();
            TestLifetimeGoldAchievementProgress();
            TestAchievementGoldGrant();
            TestStageInputBlock();
            TestCurrentContentIds();
            Debug.Log("[Phase 2 Tests] 통과: 8개 Edit Mode 검증.");
        }
        finally
        {
            DestroySingleton(PlayerDataManager.Instance);
            DestroySingleton(AchievementManager.Instance);
            DestroySingleton(GameManager.Instance);
        }
    }

    public static void RunAllForBatch()
    {
        RunAll();
    }

    private static void TestRewardFormula()
    {
        StageDefinition definition = ScriptableObject.CreateInstance<StageDefinition>();
        EconomySettings economy = ScriptableObject.CreateInstance<EconomySettings>();
        definition.baseGoldReward = 10;
        definition.firstClearBonus = 10;
        economy.oneStarBonus = 0;
        economy.twoStarBonus = 5;
        economy.threeStarBonus = 10;

        Require(StageRewardCalculator.Calculate(definition, economy, 1, true) == 20, "첫 1성 보상 공식이 다릅니다.");
        Require(StageRewardCalculator.Calculate(definition, economy, 2, true) == 25, "첫 2성 보상 공식이 다릅니다.");
        Require(StageRewardCalculator.Calculate(definition, economy, 3, true) == 30, "첫 3성 보상 공식이 다릅니다.");
        Require(StageRewardCalculator.Calculate(definition, economy, 1, false) == 10, "재클리어 1성 보상 공식이 다릅니다.");
        Require(StageRewardCalculator.Calculate(definition, economy, 2, false) == 15, "재클리어 2성 보상 공식이 다릅니다.");
        Require(StageRewardCalculator.Calculate(definition, economy, 3, false) == 20, "재클리어 3성 보상 공식이 다릅니다.");
        UnityEngine.Object.DestroyImmediate(definition);
        UnityEngine.Object.DestroyImmediate(economy);
    }

    private static void TestCommitPreservesBestRecord()
    {
        PlayerDataManager data = CreatePlayerDataManager();
        data.CommitStageClear(1, 3, 12f, 30, true, 10);
        StageClearResult repeat = data.CommitStageClear(1, 1, 20f, 10, false, 0);
        int firstClearGold = SumGoldRewards(AchievementConditionType.AnyStageCleared);

        Require(data.GetStageStars(1) == 3, "재클리어가 최고 별 기록을 낮췄습니다.");
        Require(Mathf.Approximately(data.GetStageBestTime(1), 12f), "재클리어가 최고 기록을 높였습니다.");
        Require(data.Data.gold == 40 + firstClearGold && data.Data.lifetimeGoldEarned == 40 + firstClearGold, "재클리어 골드 트랜잭션이 올바르지 않습니다.");
        Require(repeat.earnedStars == 1 && repeat.newBestStars == 3, "이번 결과와 최고 기록이 분리되지 않았습니다.");
        DestroySingleton(data);
    }

    private static void TestV2Migration()
    {
        var v2 = new SaveData
        {
            version = 2,
            gold = 73,
            lifetimeGoldEarned = 0,
            ownedSkinIds = null,
            unlockedAchievementIds = null,
            stageStars = null
        };
        Require(SaveDataValidator.TryMigrateAndValidate(v2, out SaveData migrated, out string error), error);
        Require(migrated.version == SaveData.CurrentVersion && migrated.lifetimeGoldEarned == 73, "v2 저장 이관이 올바르지 않습니다.");
        Require(v2.version == 2 && v2.ownedSkinIds == null, "저장 이관이 원본을 변경했습니다.");
    }

    private static void TestInvalidImportIsAtomic()
    {
        PlayerDataManager data = CreatePlayerDataManager();
        data.CommitStageClear(1, 2, 15f, 25, true, 10);
        SaveData before = data.Data;
        string invalidCode = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(
            JsonUtility.ToJson(new SaveData { version = SaveData.CurrentVersion, gold = -1 })));
        int firstClearGold = SumGoldRewards(AchievementConditionType.AnyStageCleared);

        Require(!data.ImportSaveCode(invalidCode), "음수 골드 저장 코드가 허용되었습니다.");
        Require(ReferenceEquals(before, data.Data), "실패한 불러오기가 현재 SaveData를 교체했습니다.");
        Require(data.Data.gold == 25 + firstClearGold && data.GetStageStars(1) == 2, "실패한 불러오기가 현재 진행을 손상시켰습니다.");
        DestroySingleton(data);
    }

    private static void TestLifetimeGoldAchievementProgress()
    {
        PlayerDataManager data = CreatePlayerDataManager();
        data.Data.gold = 10;
        data.Data.lifetimeGoldEarned = 100;
        AchievementManager achievements = CreateAchievementManager();
        AchievementData achievement = ScriptableObject.CreateInstance<AchievementData>();
        achievement.conditionType = AchievementConditionType.TotalGoldAtLeast;
        achievement.requiredValue = 100;

        AchievementProgress progress = achievements.GetProgress(achievement);
        Require(progress.Current == 100 && progress.IsComplete, "도전과제 누적 골드가 보유 골드로 판정됩니다.");
        UnityEngine.Object.DestroyImmediate(achievement);
        DestroySingleton(achievements);
        DestroySingleton(data);
    }

    private static void TestAchievementGoldGrant()
    {
        PlayerDataManager data = CreatePlayerDataManager();
        AchievementManager achievements = CreateAchievementManager();
        data.Data.gold = 10;
        data.Data.lifetimeGoldEarned = 10;

        AchievementData first = ScriptableObject.CreateInstance<AchievementData>();
        first.achievementId = "test_gold_threshold";
        first.conditionType = AchievementConditionType.TotalGoldAtLeast;
        first.requiredValue = 10;
        first.goldReward = 20;

        AchievementData second = ScriptableObject.CreateInstance<AchievementData>();
        second.achievementId = "test_gold_cascade";
        second.conditionType = AchievementConditionType.TotalGoldAtLeast;
        second.requiredValue = 25;
        second.goldReward = 5;

        Require(achievements.UnlockEligibleAchievements(new[] { first, second }), "달성 가능한 도전과제 골드가 지급되지 않았습니다.");
        Require(data.Data.unlockedAchievementIds.Contains("test_gold_threshold"), "첫 도전과제가 해금되지 않았습니다.");
        Require(data.Data.unlockedAchievementIds.Contains("test_gold_cascade"), "골드 보상이 다음 도전과제를 연쇄 해금하지 않았습니다.");
        Require(data.Data.gold == 35 && data.Data.lifetimeGoldEarned == 35, "도전과제 골드가 보유/누적 골드에 반영되지 않았습니다.");

        Require(!achievements.UnlockEligibleAchievements(new[] { first, second }), "이미 해금된 도전과제가 골드를 다시 지급했습니다.");
        Require(data.Data.gold == 35 && data.Data.lifetimeGoldEarned == 35, "재지급 방지 뒤 골드가 변했습니다.");

        UnityEngine.Object.DestroyImmediate(first);
        UnityEngine.Object.DestroyImmediate(second);
        DestroySingleton(achievements);
        DestroySingleton(data);
    }

    private static void TestStageInputBlock()
    {
        GameObject gameManagerObject = new GameObject("Phase2 GameManager Test");
        GameManager gameManager = gameManagerObject.AddComponent<GameManager>();
        gameManager.SetupStage(new StageSetup { StageNumber = 1, StarTime = 10f });
        gameManager.SetStageInputBlocked(true);
        gameManager.StartTimer();
        Require(!gameManager.IsTimerRunning, "포기 확인 중 타이머가 시작되었습니다.");
        gameManager.SetStageInputBlocked(false);
        gameManager.StartTimer();
        Require(gameManager.IsTimerRunning, "포기 취소 뒤 타이머가 재개되지 않습니다.");
        DestroySingleton(gameManager);
    }

    private static void TestCurrentContentIds()
    {
        var skinIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (SkinData skin in Resources.LoadAll<SkinData>("Skins"))
            Require(skin != null && !string.IsNullOrWhiteSpace(skin.skinId) && skinIds.Add(skin.skinId), "현재 SkinData ID가 비어 있거나 중복되었습니다.");

        var achievementIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (AchievementData achievement in Resources.LoadAll<AchievementData>("Achievements"))
        {
            Require(achievement != null && !string.IsNullOrWhiteSpace(achievement.achievementId) && achievementIds.Add(achievement.achievementId), "현재 AchievementData ID가 비어 있거나 중복되었습니다.");
            Require(achievement.goldReward >= 0, $"도전과제 골드 보상이 음수입니다: {achievement.achievementId}");
        }

        StageCatalog catalog = Resources.Load<StageCatalog>("StageData/StageCatalog");
        Require(catalog != null, "StageCatalog을 불러올 수 없습니다.");
        var stageNumbers = new HashSet<int>();
        foreach (StageDefinition definition in catalog.definitions)
            Require(definition != null && StageProgression.IsValidStage(definition.stageNumber) && stageNumbers.Add(definition.stageNumber), "현재 StageCatalog에 비어 있거나 중복된 정의가 있습니다.");
    }

    private static int SumGoldRewards(AchievementConditionType conditionType)
    {
        int total = 0;
        foreach (AchievementData achievement in Resources.LoadAll<AchievementData>("Achievements"))
        {
            if (achievement != null && achievement.conditionType == conditionType)
                total += Mathf.Max(0, achievement.goldReward);
        }
        return total;
    }

    private static PlayerDataManager CreatePlayerDataManager()
    {
        DestroySingleton(PlayerDataManager.Instance);
        PlayerDataManager manager = new GameObject("Phase2 PlayerData Test").AddComponent<PlayerDataManager>();
        manager.EnsureInitialized();
        return manager;
    }

    private static AchievementManager CreateAchievementManager()
    {
        DestroySingleton(AchievementManager.Instance);
        AchievementManager manager = new GameObject("Phase2 Achievement Test").AddComponent<AchievementManager>();
        manager.EnsureInitialized();
        return manager;
    }

    private static void DestroySingleton(Component component)
    {
        if (component != null) UnityEngine.Object.DestroyImmediate(component.gameObject);
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException("[Phase 2 Tests] " + message);
    }
}
