using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager Instance { get; private set; }

    public SaveData Data { get; private set; }
    public int LastClearGoldEarned { get; private set; }

    // 난이도(Practice~Hardcore) 순서에 맞춰 인덱싱. Docs/development_plan_v2.md M2 참고 - 밸런스 조정 가능한 임시값.
    private static readonly int[] baseGoldByDifficulty = { 10, 20, 30, 50, 80 };
    private static readonly float[] parTimeByDifficulty = { 180f, 150f, 120f, 100f, 90f };

    // 다른 매니저들과 달리 씬에 수동으로 배치할 필요 없이 게임 시작 시 스스로 생성됨.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;
        GameObject go = new GameObject("PlayerDataManager");
        go.AddComponent<PlayerDataManager>();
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

    public void RegisterDifficultyClear(GameManager.Difficulty difficulty, float clearTime)
    {
        int index = (int)difficulty;
        DifficultyRecord record = Data.difficultyRecords[index];
        bool isFirstClear = !record.cleared;

        LastClearGoldEarned = CalculateClearGold(index, clearTime, isFirstClear);
        Data.gold += LastClearGoldEarned;

        record.cleared = true;
        if (clearTime < record.bestTime) record.bestTime = clearTime;

        if (AchievementManager.Instance != null) AchievementManager.Instance.CheckAll();
    }

    private int CalculateClearGold(int difficultyIndex, float clearTime, bool isFirstClear)
    {
        int baseGold = baseGoldByDifficulty[difficultyIndex];
        int firstClearBonus = isFirstClear ? baseGold : 0;
        float parTime = parTimeByDifficulty[difficultyIndex];
        int timeBonus = clearTime <= parTime ? 20 : (clearTime <= parTime * 1.5f ? 10 : 0);
        return baseGold + firstClearBonus + timeBonus;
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

        if (AchievementManager.Instance != null) AchievementManager.Instance.CheckAll();
        return true;
    }

    public void SelectSkin(string skinId)
    {
        if (!IsSkinOwned(skinId)) return;
        Data.selectedSkinId = skinId;
    }

    public int GetStageStars(int stageNumber)
    {
        StageStarRecord record = Data.stageStars.Find(r => r.stageNumber == stageNumber);
        return record != null ? record.stars : 0;
    }

    public void RegisterStageClear(int stageNumber, int stars)
    {
        StageStarRecord record = Data.stageStars.Find(r => r.stageNumber == stageNumber);
        if (record == null)
        {
            Data.stageStars.Add(new StageStarRecord { stageNumber = stageNumber, stars = stars });
        }
        else if (stars > record.stars)
        {
            record.stars = stars;
        }

        if (AchievementManager.Instance != null) AchievementManager.Instance.CheckAll();
    }

    public int GetTotalStars()
    {
        int total = 0;
        foreach (StageStarRecord record in Data.stageStars) total += record.stars;
        return total;
    }

    // 스테이지를 stagesPerGroup개씩 그룹으로 묶어, 이전 그룹에서 평균 starsPerStageToUnlockNext개의 별을
    // 모아야 다음 그룹이 열리는 방식(밸런스 조정 가능한 임시값). 그룹 0(첫 묶음)은 항상 해금.
    private const int stagesPerGroup = 5;
    private const int starsPerStageToUnlockNext = 2;

    public bool IsStageUnlocked(int stageNumber)
    {
        int groupIndex = (stageNumber - 1) / stagesPerGroup;
        if (groupIndex <= 0) return true;

        int requiredStars = groupIndex * stagesPerGroup * starsPerStageToUnlockNext;
        return GetTotalStars() >= requiredStars;
    }

    public string ExportSaveCode()
    {
        string json = JsonUtility.ToJson(Data);
        byte[] bytes = Encoding.UTF8.GetBytes(json);
        return Convert.ToBase64String(bytes);
    }

    public bool ImportSaveCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return false;

        try
        {
            byte[] bytes = Convert.FromBase64String(code.Trim());
            string json = Encoding.UTF8.GetString(bytes);
            SaveData loaded = JsonUtility.FromJson<SaveData>(json);

            if (loaded?.difficultyRecords == null || loaded.difficultyRecords.Length != 5)
                return false;

            Data = loaded;
            if (AchievementManager.Instance != null) AchievementManager.Instance.CheckAll();
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
