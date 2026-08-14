using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AchievementCardUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private TMP_Text goldRewardText;

    private AchievementData achievement;

    public void Configure(Image icon, TMP_Text title, TMP_Text description, TMP_Text progress, TMP_Text status, TMP_Text goldReward = null)
    {
        iconImage = icon;
        titleText = title;
        descriptionText = description;
        progressText = progress;
        statusText = status;
        goldRewardText = goldReward;
    }

    public void Bind(AchievementData data)
    {
        achievement = data;
    }

    public bool Refresh(PlayerDataManager dataManager)
    {
        if (achievement == null || dataManager == null) return false;

        bool unlocked = dataManager.Data.unlockedAchievementIds.Contains(achievement.achievementId);
        AchievementProgress progress = AchievementManager.Instance != null
            ? AchievementManager.Instance.GetProgress(achievement)
            : new AchievementProgress(0, achievement.requiredValue);
        bool hidden = achievement.hideUntilUnlocked && !unlocked;
        string goldLabel = achievement.goldReward > 0 ? $"보상 {achievement.goldReward}G" : string.Empty;

        if (iconImage != null)
        {
            iconImage.sprite = achievement.icon;
            iconImage.enabled = achievement.icon != null;
        }
        if (titleText != null) titleText.text = hidden ? "???" : achievement.title;
        if (descriptionText != null)
        {
            if (hidden) descriptionText.text = "비밀 도전과제";
            else if (goldRewardText == null && !string.IsNullOrEmpty(goldLabel))
                descriptionText.text = $"{achievement.description}\n{goldLabel}";
            else descriptionText.text = achievement.description;
        }
        if (goldRewardText != null) goldRewardText.text = hidden ? string.Empty : goldLabel;
        if (progressText != null) progressText.text = hidden ? string.Empty : $"{progress.Current} / {progress.Target}";
        if (statusText != null) statusText.text = unlocked ? "달성" : "미달성";
        return unlocked;
    }
}
