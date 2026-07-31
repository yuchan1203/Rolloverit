using UnityEngine;
using TMPro;

// Resources/Achievements 폴더의 모든 AchievementData를 순서대로 나열해 달성 여부를 표시.
// achievementTexts 배열 크기가 실제 업적 개수 이상이어야 전부 표시됨(부족하면 앞쪽 항목만 표시).
public class AchievementListUI : MonoBehaviour
{
    [SerializeField] private TMP_Text[] achievementTexts;

    void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (PlayerDataManager.Instance == null || achievementTexts == null) return;

        AchievementData[] all = Resources.LoadAll<AchievementData>("Achievements");
        int count = Mathf.Min(all.Length, achievementTexts.Length);

        for (int i = 0; i < count; i++)
        {
            if (achievementTexts[i] == null) continue;

            AchievementData achievement = all[i];
            bool unlocked = PlayerDataManager.Instance.Data.unlockedAchievementIds.Contains(achievement.achievementId);

            achievementTexts[i].text = unlocked
                ? $"[달성] {achievement.title} - {achievement.description}"
                : "[미달성] ???";
        }
    }
}
