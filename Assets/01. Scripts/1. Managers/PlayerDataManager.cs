using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class PlayerDataManager : MonoBehaviour
{
    public const string LocalSavePrefsKey = "roi2.save.json";

    public static PlayerDataManager Instance { get; private set; }

    public SaveData Data { get; private set; }
    public event Action OnDataChanged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;
        new GameObject("PlayerDataManager").AddComponent<PlayerDataManager>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        EnsureInitialized();
    }

    public void EnsureInitialized()
    {
        if (Data != null) return;

        if (Instance == null) Instance = this;
        Data = LoadLocalOrNew();
        EnsureDefaultSkinOwnership(Data);
        if (Application.isPlaying)
            MigrateClientUpdatedAtIfNeeded();
    }

    public bool IsSkinOwned(string skinId)
    {
        return string.IsNullOrEmpty(skinId)
            || (Data != null && Data.ownedSkinIds != null && Data.ownedSkinIds.Contains(skinId));
    }

    public bool TryBuySkin(SkinData skin)
    {
        if (skin == null || string.IsNullOrWhiteSpace(skin.skinId) || skin.cost < 0)
        {
            Debug.LogError("[PlayerDataManager] 구매할 수 없는 SkinData입니다.");
            return false;
        }

        if (!HasUniqueSkinId(skin.skinId))
        {
            Debug.LogError($"[PlayerDataManager] 중복되었거나 카탈로그에 없는 skinId입니다: {skin.skinId}");
            return false;
        }

        if (IsSkinOwned(skin.skinId)) return true;
        if (Data.gold < skin.cost) return false;

        Data.gold -= skin.cost;
        Data.ownedSkinIds.Add(skin.skinId);
        PersistAfterLocalChange();
        return true;
    }

    public bool SelectSkin(string skinId)
    {
        if (!IsSkinOwned(skinId)) return false;

        if (Data.selectedSkinId == skinId) return true;
        Data.selectedSkinId = skinId;
        PersistAfterLocalChange();
        return true;
    }

    public int GetStageStars(int stageNumber)
    {
        StageStarRecord record = FindStageRecord(stageNumber);
        return record != null ? record.stars : 0;
    }

    public float GetStageBestTime(int stageNumber)
    {
        StageStarRecord record = FindStageRecord(stageNumber);
        return record != null ? record.bestTime : float.MaxValue;
    }

    public StageClearResult CommitStageClear(int stageNumber, int stars, float clearTime, int earnedGold, bool isFirstClear, int firstClearBonus)
    {
        if (!StageProgression.IsValidStage(stageNumber))
        {
            Debug.LogError($"[PlayerDataManager] 유효하지 않은 스테이지 번호입니다: {stageNumber}");
            return null;
        }

        int clampedStars = Mathf.Clamp(stars, 1, 3);
        float normalizedTime = Mathf.Max(0f, clearTime);
        StageStarRecord record = FindStageRecord(stageNumber);
        int previousBestStars = record != null ? record.stars : 0;

        if (record == null)
        {
            record = new StageStarRecord { stageNumber = stageNumber, stars = 0 };
            Data.stageStars.Add(record);
        }

        record.stars = Mathf.Max(record.stars, clampedStars);
        record.bestTime = Mathf.Min(record.bestTime, normalizedTime);

        int safeEarnedGold = Mathf.Max(0, earnedGold);
        Data.gold += safeEarnedGold;
        Data.lifetimeGoldEarned += safeEarnedGold;

        var result = new StageClearResult
        {
            stageNumber = stageNumber,
            earnedStars = clampedStars,
            previousBestStars = previousBestStars,
            newBestStars = record.stars,
            elapsedTime = normalizedTime,
            earnedGold = safeEarnedGold,
            totalGold = Data.gold,
            isFirstClear = isFirstClear,
            firstClearBonus = isFirstClear ? Mathf.Max(0, firstClearBonus) : 0
        };

        PersistAfterLocalChange();
        return result;
    }

    // 기존 호출부와의 호환을 위해 남겨 둔 무보상 기록 API입니다. 새 클리어 흐름은 CommitStageClear만 사용합니다.
    public void RegisterStageClear(int stageNumber, int stars, float clearTime)
    {
        bool isFirstClear = GetStageStars(stageNumber) == 0;
        CommitStageClear(stageNumber, stars, clearTime, 0, isFirstClear, 0);
    }

    public int GetTotalStars()
    {
        int total = 0;
        foreach (StageStarRecord record in Data.stageStars)
        {
            if (record != null) total += record.stars;
        }
        return total;
    }

    public int GetClearedStageCount()
    {
        int count = 0;
        foreach (StageStarRecord record in Data.stageStars)
        {
            if (record != null && record.stars > 0) count++;
        }
        return count;
    }

    public bool IsStageUnlocked(int stageNumber)
    {
        if (!StageProgression.IsValidStage(stageNumber)) return false;
        return stageNumber == 1 || GetStageStars(stageNumber - 1) > 0;
    }

    public string ExportSaveCode()
    {
        string json = JsonUtility.ToJson(Data);
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
    }

    public bool ImportSaveCode(string code)
    {
        if (!TryPrepareImport(code, out SaveData candidate, out string error))
        {
            Debug.LogWarning($"[PlayerDataManager] 저장 코드 불러오기 실패: {error}");
            return false;
        }

        // 여기까지 실패할 수 있는 모든 작업을 끝냈습니다. 이제 한 번에 교체합니다.
        Data = candidate;
        PersistAfterLocalChange();
        return true;
    }

    public bool TryPrepareImport(string code, out SaveData candidate, out string error)
    {
        candidate = null;
        error = null;
        if (string.IsNullOrWhiteSpace(code))
        {
            error = "저장 코드가 비어 있습니다.";
            return false;
        }

        try
        {
            string json = Encoding.UTF8.GetString(Convert.FromBase64String(code.Trim()));
            SaveData loaded = JsonUtility.FromJson<SaveData>(json);
            if (!SaveDataValidator.TryMigrateAndValidate(loaded, out candidate, out error)) return false;

            EnsureDefaultSkinOwnership(candidate);
            return true;
        }
        catch (Exception exception)
        {
            error = exception is FormatException ? "Base64 형식이 아닙니다." : "저장 코드 JSON을 읽을 수 없습니다.";
            return false;
        }
    }

    public void NotifyDataChanged()
    {
        OnDataChanged?.Invoke();
    }

    private void RefreshAchievementsAndNotify()
    {
        AchievementManager.Instance?.CheckAll(false);
        NotifyDataChanged();
    }

    private StageStarRecord FindStageRecord(int stageNumber)
    {
        return Data.stageStars.Find(record => record != null && record.stageNumber == stageNumber);
    }

    private static bool HasUniqueSkinId(string skinId)
    {
        SkinData[] allSkins = Resources.LoadAll<SkinData>("Skins");
        int matches = 0;
        foreach (SkinData entry in allSkins)
        {
            if (entry != null && entry.skinId == skinId) matches++;
        }
        return matches == 1;
    }

    private static void EnsureDefaultSkinOwnership(SaveData data)
    {
        if (data == null) return;
        data.ownedSkinIds ??= new List<string>();
        data.selectedSkinId ??= string.Empty;

        string defaultSkinId = GetDefaultSkinId();
        if (string.IsNullOrEmpty(defaultSkinId)) return;

        if (!data.ownedSkinIds.Contains(defaultSkinId)) data.ownedSkinIds.Insert(0, defaultSkinId);
        if (!data.ownedSkinIds.Contains(data.selectedSkinId)) data.selectedSkinId = defaultSkinId;
    }

    private static string GetDefaultSkinId()
    {
        SkinData[] allSkins = Resources.LoadAll<SkinData>("Skins");
        Array.Sort(allSkins, CompareSkins);
        foreach (SkinData skin in allSkins)
        {
            if (skin != null && !string.IsNullOrWhiteSpace(skin.skinId) && skin.cost == 0) return skin.skinId;
        }
        return string.Empty;
    }

    private static int CompareSkins(SkinData left, SkinData right)
    {
        if (left == right) return 0;
        if (left == null) return 1;
        if (right == null) return -1;
        int byOrder = left.sortOrder.CompareTo(right.sortOrder);
        return byOrder != 0 ? byOrder : string.CompareOrdinal(left.skinId, right.skinId);
    }

    public bool TryApplyCloudJson(string json, long cloudUpdatedAtUnixMs, out string error)
    {
        error = null;
        SaveData loaded = JsonUtility.FromJson<SaveData>(json);
        if (!SaveDataValidator.TryMigrateAndValidate(loaded, out SaveData candidate, out error))
            return false;

        EnsureDefaultSkinOwnership(candidate);
        candidate.clientUpdatedAt = Math.Max(0, cloudUpdatedAtUnixMs);
        Data = candidate;
        WriteLocalPrefs();
        RefreshAchievementsAndNotify();
        return true;
    }

    public void ApplyCloudTimestamp(long cloudUpdatedAtUnixMs)
    {
        if (Data == null) return;
        Data.clientUpdatedAt = Math.Max(0, cloudUpdatedAtUnixMs);
        WriteLocalPrefs();
    }

    private void PersistAfterLocalChange()
    {
        if (CloudSaveService.Instance != null && CloudSaveService.Instance.IsApplyingRemote)
        {
            RefreshAchievementsAndNotify();
            return;
        }

        if (Application.isPlaying && Data != null)
        {
            if (!SaveProgressRules.IsDefaultProgress(Data))
                Data.clientUpdatedAt = SaveProgressRules.NowUtcMs();
            WriteLocalPrefs();
        }

        RefreshAchievementsAndNotify();
        if (Application.isPlaying)
            CloudSaveService.Instance?.NotifyLocalProgressSaved();
    }

    private void MigrateClientUpdatedAtIfNeeded()
    {
        if (Data == null || Data.clientUpdatedAt != 0) return;
        if (SaveProgressRules.IsDefaultProgress(Data)) return;
        Data.clientUpdatedAt = SaveProgressRules.NowUtcMs();
        WriteLocalPrefs();
    }

    private SaveData LoadLocalOrNew()
    {
        if (!Application.isPlaying || !PlayerPrefs.HasKey(LocalSavePrefsKey))
            return new SaveData();

        string json = PlayerPrefs.GetString(LocalSavePrefsKey, string.Empty);
        if (string.IsNullOrWhiteSpace(json))
            return new SaveData();

        try
        {
            SaveData loaded = JsonUtility.FromJson<SaveData>(json);
            if (SaveDataValidator.TryMigrateAndValidate(loaded, out SaveData candidate, out _))
                return candidate;
        }
        catch (Exception)
        {
        }

        return new SaveData();
    }

    private void WriteLocalPrefs()
    {
        if (!Application.isPlaying || Data == null) return;
        PlayerPrefs.SetString(LocalSavePrefsKey, JsonUtility.ToJson(Data));
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
