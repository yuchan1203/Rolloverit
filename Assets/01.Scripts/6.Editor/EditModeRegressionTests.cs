#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

// Test asmdef를 도입하지 않은 기존 프로젝트에서도 Unity 배치 모드로 실행되는 경량 Edit Mode 검증입니다.
public static class EditModeRegressionTests
{
    [MenuItem("Roll Over It/Tests/Run Edit Mode Regression Tests")]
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
            TestStageInputBlock();
            TestCurrentContentIds();
            TestCloudConflictResolver();
            TestDefaultProgressAndTieWindow();
            TestSupabasePublicHeaders();
            TestSupabaseConfigUsesPublicApiKey();
            TestCloudTransferGate();
            TestUploadAuthRetryPolicy();
            TestStageClearRequiresEveryItem();
            TestFallRuleIsIndependentFromRendering();
            TestStageBuilderCleansPartialBuild();
            Debug.Log("[Edit Mode Regression Tests] 통과: 16개 검증.");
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

        Require(data.GetStageStars(1) == 3, "재클리어가 최고 별 기록을 낮췄습니다.");
        Require(Mathf.Approximately(data.GetStageBestTime(1), 12f), "재클리어가 최고 기록을 높였습니다.");
        Require(data.Data.gold == 40 && data.Data.lifetimeGoldEarned == 40, "재클리어 골드 트랜잭션이 올바르지 않습니다.");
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

        Require(!data.ImportSaveCode(invalidCode), "음수 골드 저장 코드가 허용되었습니다.");
        Require(ReferenceEquals(before, data.Data), "실패한 불러오기가 현재 SaveData를 교체했습니다.");
        Require(data.Data.gold == 25 && data.GetStageStars(1) == 2, "실패한 불러오기가 현재 진행을 손상시켰습니다.");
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

    private static void TestStageInputBlock()
    {
        GameObject gameManagerObject = new GameObject("GameManager Test");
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
            Require(achievement != null && !string.IsNullOrWhiteSpace(achievement.achievementId) && achievementIds.Add(achievement.achievementId), "현재 AchievementData ID가 비어 있거나 중복되었습니다.");

        StageCatalog catalog = Resources.Load<StageCatalog>("StageData/StageCatalog");
        Require(catalog != null, "StageCatalog을 불러올 수 없습니다.");
        var stageNumbers = new HashSet<int>();
        foreach (StageDefinition definition in catalog.definitions)
            Require(definition != null && StageProgression.IsValidStage(definition.stageNumber) && stageNumbers.Add(definition.stageNumber), "현재 StageCatalog에 비어 있거나 중복된 정의가 있습니다.");
    }

    private static void TestCloudConflictResolver()
    {
        Require(CloudConflictResolver.Resolve(true, 0, null) == CloudConflictDecision.NoOp, "기본값 로컬은 클라우드 행이 없으면 업로드하지 않아야 합니다.");
        Require(CloudConflictResolver.Resolve(false, 1000, null) == CloudConflictDecision.UploadLocal, "실데이터 로컬은 클라우드 행이 없으면 업로드해야 합니다.");

        var cloud = new CloudSaveRow { SaveJson = "{}", UpdatedAtUnixMs = 5_000 };
        Require(CloudConflictResolver.Resolve(true, 0, cloud) == CloudConflictDecision.ApplyCloud, "로컬 기본값이면 클라우드로 기기를 덮어야 합니다.");
        Require(CloudConflictResolver.Resolve(false, 7_000, cloud) == CloudConflictDecision.UploadLocal, "로컬이 더 새로우면 업로드해야 합니다.");
        Require(CloudConflictResolver.Resolve(false, 3_000, cloud) == CloudConflictDecision.ApplyCloud, "클라우드가 더 새로우면 기기를 덮어야 합니다.");
        Require(CloudConflictResolver.Resolve(false, 5_500, cloud) == CloudConflictDecision.NoOp, "1초 이내 차이는 동점이어야 합니다.");
        Require(CloudGameIds.RollOverIt2 == "roll_over_it_2", "game_id 문자열이 계약과 다릅니다.");
    }

    private static void TestDefaultProgressAndTieWindow()
    {
        var empty = new SaveData();
        Require(SaveProgressRules.IsDefaultProgress(empty), "빈 SaveData는 기본값이어야 합니다.");
        empty.gold = 1;
        Require(!SaveProgressRules.IsDefaultProgress(empty), "골드가 있으면 기본값이 아닙니다.");
        Require(SaveProgressRules.TieWindowMs == 1000, "동점 창은 1000ms여야 합니다.");
        Require(CloudJson.TryParseUtcMs("2026-08-29T00:00:00Z", out long ms), "updated_at 파싱에 실패했습니다.");
        Require(ms == new DateTimeOffset(2026, 8, 29, 0, 0, 0, TimeSpan.Zero).ToUnixTimeMilliseconds(), "updated_at UTC 밀리초 변환이 올바르지 않습니다.");
    }

    private static void TestSupabasePublicHeaders()
    {
        using (UnityWebRequest auth = UnityWebRequest.Get("https://example.invalid/auth/v1/token"))
        {
            SupabaseRequestHeaders.ApplyPublicApiKey(auth, "sb_publishable_test");
            Require(auth.GetRequestHeader("apikey") == "sb_publishable_test", "Auth 요청에 publishable key가 apikey로 들어가야 합니다.");
            Require(string.IsNullOrEmpty(auth.GetRequestHeader("Authorization")), "Auth token grant에 publishable key를 Bearer로 보내면 안 됩니다.");
        }

        using (UnityWebRequest data = UnityWebRequest.Get("https://example.invalid/rest/v1/game_saves"))
        {
            SupabaseRequestHeaders.ApplyPublicApiKey(data, "sb_publishable_test");
            SupabaseRequestHeaders.ApplyUserAccessToken(data, "user-jwt-test");
            Require(data.GetRequestHeader("apikey") == "sb_publishable_test", "Data 요청에 publishable key가 apikey로 들어가야 합니다.");
            Require(data.GetRequestHeader("Authorization") == "Bearer user-jwt-test", "Data 요청에 사용자 access token만 Bearer로 들어가야 합니다.");
        }
    }

    private static void TestSupabaseConfigUsesPublicApiKey()
    {
        SupabaseConfig config = ScriptableObject.CreateInstance<SupabaseConfig>();
        config.projectUrl = "https://example.invalid";
        config.publicApiKey = "sb_publishable_test";
        Require(config.HasCredentials, "publishable/public API key 설정이 유효한 자격 증명으로 인식되어야 합니다.");
        UnityEngine.Object.DestroyImmediate(config);
    }

    private static void TestCloudTransferGate()
    {
        Require(!CloudTransferRules.CanStartUpload(false, true, false, true, true, true),
            "최초 cloud sync 중에는 queued upload를 시작하면 안 됩니다.");
        Require(!CloudTransferRules.CanStartUpload(true, false, true, true, true, true),
            "이미 upload 중이면 두 번째 upload loop를 시작하면 안 됩니다.");
        Require(CloudTransferRules.CanStartUpload(true, false, false, true, true, true),
            "cloud 기준선을 확인한 로그인 사용자의 queued upload는 시작해야 합니다.");
    }

    private static void TestUploadAuthRetryPolicy()
    {
        Require(CloudTransferRules.ShouldRetryAuthentication(0, "다시 로그인하세요"),
            "첫 401 계열 실패는 token refresh 뒤 한 번 재시도해야 합니다.");
        Require(!CloudTransferRules.ShouldRetryAuthentication(1, "다시 로그인하세요"),
            "두 번째 인증 실패를 반복 재시도하면 안 됩니다.");
        Require(!CloudTransferRules.ShouldRetryAuthentication(0, "클라우드에 저장하지 못했습니다"),
            "일반 server 실패를 인증 재시도로 오인하면 안 됩니다.");
    }

    private static void TestStageClearRequiresEveryItem()
    {
        GameObject gameManagerObject = new GameObject("Stage Clear Rule Test");
        GameManager gameManager = gameManagerObject.AddComponent<GameManager>();
        gameManager.SetupStage(new StageSetup { StageNumber = 1, MaxItem = 2, StarTime = 10f });

        Require(!gameManager.IsStageClearable(), "아이템을 하나도 모으지 않았는데 스테이지를 클리어할 수 있습니다.");
        gameManager.GetItem();
        Require(!gameManager.IsStageClearable(), "일부 아이템만 모았는데 스테이지를 클리어할 수 있습니다.");
        gameManager.GetItem();
        Require(gameManager.IsStageClearable(), "모든 아이템을 모아도 스테이지를 클리어할 수 없습니다.");
        DestroySingleton(gameManager);
    }

    private static void TestFallRuleIsIndependentFromRendering()
    {
        Require(!PlayerFallRules.IsFatal(5f, 15f), "낙하 경계값에서 너무 일찍 사망합니다.");
        Require(PlayerFallRules.IsFatal(4.99f, 15f), "바닥 기준 10m를 넘게 떨어져도 사망하지 않습니다.");
    }

    private static void TestStageBuilderCleansPartialBuild()
    {
        StageDefinition definition = ScriptableObject.CreateInstance<StageDefinition>();
        StageModuleLibrary library = ScriptableObject.CreateInstance<StageModuleLibrary>();
        StageModuleData validData = ScriptableObject.CreateInstance<StageModuleData>();
        GameObject prefab = new GameObject("Valid Module Prefab");
        StageModule module = prefab.AddComponent<StageModule>();
        Transform entry = new GameObject("Entry").transform;
        Transform exit = new GameObject("Exit").transform;
        entry.SetParent(prefab.transform);
        exit.SetParent(prefab.transform);
        SetPrivateField(module, "entry", entry);
        SetPrivateField(module, "exit", exit);
        validData.moduleId = 1;
        validData.displayName = "Valid";
        validData.prefab = prefab;
        definition.moduleIds = new[] { 1, 999 };
        library.modules = new[] { validData };
        var created = new List<GameObject>();

        StageBuilder.Result result = StageBuilder.Build(definition, library, null, (source, parent) =>
        {
            GameObject instance = UnityEngine.Object.Instantiate(source, parent);
            created.Add(instance);
            return instance;
        });

        Require(!result.Success, "없는 두 번째 모듈을 포함한 스테이지 조립이 성공했습니다.");
        Require(result.ModuleRoots.Count == 0, "실패 결과에 부분 생성 모듈 참조가 남았습니다.");
        Require(created.Count == 1 && created[0] == null, "조립 실패 전에 생성한 모듈이 정리되지 않았습니다.");
        UnityEngine.Object.DestroyImmediate(prefab);
        UnityEngine.Object.DestroyImmediate(validData);
        UnityEngine.Object.DestroyImmediate(library);
        UnityEngine.Object.DestroyImmediate(definition);
    }

    private static void SetPrivateField(object target, string fieldName, object value)
    {
        System.Reflection.FieldInfo field = target.GetType().GetField(
            fieldName,
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        Require(field != null, $"테스트용 필드 '{fieldName}'를 찾을 수 없습니다.");
        field.SetValue(target, value);
    }

    private static PlayerDataManager CreatePlayerDataManager()
    {
        DestroySingleton(PlayerDataManager.Instance);
        PlayerDataManager manager = new GameObject("PlayerData Test").AddComponent<PlayerDataManager>();
        manager.EnsureInitialized();
        return manager;
    }

    private static AchievementManager CreateAchievementManager()
    {
        DestroySingleton(AchievementManager.Instance);
        AchievementManager manager = new GameObject("AchievementManager Test").AddComponent<AchievementManager>();
        manager.EnsureInitialized();
        return manager;
    }

    private static void DestroySingleton(Component component)
    {
        if (component != null) UnityEngine.Object.DestroyImmediate(component.gameObject);
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException("[Edit Mode Regression Tests] " + message);
    }
}
#endif
