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

    private AchievementData achievement;

    public void Configure(Image icon, TMP_Text title, TMP_Text description, TMP_Text progress, TMP_Text status)
    {
        iconImage = icon;
        titleText = title;
        descriptionText = description;
        progressText = progress;
        statusText = status;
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

        if (iconImage != null)
        {
            iconImage.sprite = achievement.icon;
            iconImage.enabled = achievement.icon != null;
        }
        if (titleText != null) titleText.text = hidden ? "???" : achievement.title;
        if (descriptionText != null) descriptionText.text = hidden ? "비밀 도전과제" : achievement.description;
        if (progressText != null) progressText.text = hidden ? string.Empty : $"{progress.Current} / {progress.Target}";
        if (statusText != null) statusText.text = unlocked ? "달성" : "미달성";
        return unlocked;
    }
}
