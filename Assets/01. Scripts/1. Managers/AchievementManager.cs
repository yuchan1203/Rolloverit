using System;
using UnityEngine;

public class AchievementManager : MonoBehaviour
{
    public static AchievementManager Instance { get; private set; }

    // AchievementPopupUI 등 구독자가 달성 알림을 받을 수 있도록 하는 이벤트.
    public event Action<AchievementData> OnAchievementUnlocked;

    // PlayerDataManager와 동일하게 씬 배치 없이 스스로 생성됨.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;
        GameObject go = new GameObject("AchievementManager");
        go.AddComponent<AchievementManager>();
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void CheckAll()
    {
        if (PlayerDataManager.Instance == null) return;

        AchievementData[] all = Resources.LoadAll<AchievementData>("Achievements");
        foreach (AchievementData achievement in all)
        {
            if (PlayerDataManager.Instance.Data.unlockedAchievementIds.Contains(achievement.achievementId))
                continue;

            if (IsConditionMet(achievement)) Unlock(achievement);
        }
    }

    private bool IsConditionMet(AchievementData achievement)
    {
        SaveData data = PlayerDataManager.Instance.Data;

        switch (achievement.conditionType)
        {
            case AchievementConditionType.TotalGoldAtLeast:
                return data.gold >= achievement.requiredValue;
            case AchievementConditionType.AnyStageCleared:
                return PlayerDataManager.Instance.GetClearedStageCount() > 0;
            case AchievementConditionType.AllStagesCleared:
                return PlayerDataManager.Instance.GetClearedStageCount() >= StageProgression.TotalStages;
            case AchievementConditionType.SkinCountAtLeast:
                return data.ownedSkinIds.Count >= achievement.requiredValue;
            case AchievementConditionType.TotalStarsAtLeast:
                return PlayerDataManager.Instance.GetTotalStars() >= achievement.requiredValue;
            default:
                return false;
        }
    }

    private void Unlock(AchievementData achievement)
    {
        PlayerDataManager.Instance.Data.unlockedAchievementIds.Add(achievement.achievementId);
        OnAchievementUnlocked?.Invoke(achievement);
    }
}
