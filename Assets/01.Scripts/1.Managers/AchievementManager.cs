using System;
using UnityEngine;

public readonly struct AchievementProgress
{
    public readonly int Current;
    public readonly int Target;

    public AchievementProgress(int current, int target)
    {
        Current = Mathf.Max(0, current);
        Target = Mathf.Max(0, target);
    }

    public bool IsComplete => Current >= Target;
}

public class AchievementManager : MonoBehaviour
{
    public static AchievementManager Instance { get; private set; }

    public event Action<AchievementData> OnAchievementUnlocked;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;
        new GameObject("AchievementManager").AddComponent<AchievementManager>();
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
    }

    public void EnsureInitialized()
    {
        if (Instance == null) Instance = this;
    }

    public void CheckAll(bool notifyDataChanged = true)
    {
        if (PlayerDataManager.Instance == null || PlayerDataManager.Instance.Data == null) return;

        bool changed = false;
        AchievementData[] all = Resources.LoadAll<AchievementData>("Achievements");
        foreach (AchievementData achievement in all)
        {
            if (achievement == null || string.IsNullOrWhiteSpace(achievement.achievementId)) continue;
            if (PlayerDataManager.Instance.Data.unlockedAchievementIds.Contains(achievement.achievementId)) continue;

            if (IsConditionMet(achievement))
            {
                PlayerDataManager.Instance.Data.unlockedAchievementIds.Add(achievement.achievementId);
                OnAchievementUnlocked?.Invoke(achievement);
                changed = true;
            }
        }

        if (changed && notifyDataChanged) PlayerDataManager.Instance.NotifyDataChanged();
    }

    public bool IsConditionMet(AchievementData achievement)
    {
        return achievement != null && GetProgress(achievement).IsComplete;
    }

    public AchievementProgress GetProgress(AchievementData achievement)
    {
        if (achievement == null || PlayerDataManager.Instance == null || PlayerDataManager.Instance.Data == null)
            return new AchievementProgress(0, 1);

        SaveData data = PlayerDataManager.Instance.Data;
        switch (achievement.conditionType)
        {
            case AchievementConditionType.TotalGoldAtLeast:
                return new AchievementProgress(data.lifetimeGoldEarned, achievement.requiredValue);
            case AchievementConditionType.AnyStageCleared:
                return new AchievementProgress(PlayerDataManager.Instance.GetClearedStageCount(), 1);
            case AchievementConditionType.AllStagesCleared:
                return new AchievementProgress(PlayerDataManager.Instance.GetClearedStageCount(), StageProgression.TotalStages);
            case AchievementConditionType.SkinCountAtLeast:
                return new AchievementProgress(data.ownedSkinIds.Count, achievement.requiredValue);
            case AchievementConditionType.TotalStarsAtLeast:
                return new AchievementProgress(PlayerDataManager.Instance.GetTotalStars(), achievement.requiredValue);
            default:
                return new AchievementProgress(0, 1);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
