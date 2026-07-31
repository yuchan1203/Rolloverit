using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager Instance { get; private set; }

    public SaveData Data { get; private set; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;
        new GameObject("PlayerDataManager").AddComponent<PlayerDataManager>();
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Data = new SaveData();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool IsSkinOwned(string skinId)
    {
        return string.IsNullOrEmpty(skinId) || Data.ownedSkinIds.Contains(skinId);
    }

    public bool TryBuySkin(SkinData skin)
    {
        if (skin == null) return false;
        if (IsSkinOwned(skin.skinId)) return true;
        if (Data.gold < skin.cost) return false;

        Data.gold -= skin.cost;
        Data.ownedSkinIds.Add(skin.skinId);
        AchievementManager.Instance?.CheckAll();
        return true;
    }

    public void SelectSkin(string skinId)
    {
        if (IsSkinOwned(skinId)) Data.selectedSkinId = skinId;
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

    public void RegisterStageClear(int stageNumber, int stars, float clearTime)
    {
        if (!StageProgression.IsValidStage(stageNumber)) return;

        StageStarRecord record = FindStageRecord(stageNumber);
        if (record == null)
        {
            record = new StageStarRecord { stageNumber = stageNumber };
            Data.stageStars.Add(record);
        }

        record.stars = Mathf.Max(record.stars, Mathf.Clamp(stars, 1, 3));
        record.bestTime = Mathf.Min(record.bestTime, Mathf.Max(0f, clearTime));
        AchievementManager.Instance?.CheckAll();
    }

    public int GetTotalStars()
    {
        int total = 0;
        foreach (StageStarRecord record in Data.stageStars) total += record.stars;
        return total;
    }

    public int GetClearedStageCount()
    {
        int count = 0;
        foreach (StageStarRecord record in Data.stageStars)
        {
            if (record.stars > 0) count++;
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
        if (string.IsNullOrWhiteSpace(code)) return false;

        try
        {
            string json = Encoding.UTF8.GetString(Convert.FromBase64String(code.Trim()));
            SaveData loaded = JsonUtility.FromJson<SaveData>(json);
            if (loaded == null) return false;

            loaded.ownedSkinIds ??= new List<string>();
            loaded.stageStars ??= new List<StageStarRecord>();
            loaded.unlockedAchievementIds ??= new List<string>();
            loaded.selectedSkinId ??= "";
            foreach (StageStarRecord record in loaded.stageStars)
            {
                // 버전 1 저장 코드에는 bestTime 필드가 없으므로 첫 신규 기록으로 교체할 수 있게 보정합니다.
                if (record.bestTime <= 0f) record.bestTime = float.MaxValue;
            }
            loaded.version = 2;
            Data = loaded;
            AchievementManager.Instance?.CheckAll();
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private StageStarRecord FindStageRecord(int stageNumber)
    {
        return Data.stageStars.Find(record => record.stageNumber == stageNumber);
    }
}
