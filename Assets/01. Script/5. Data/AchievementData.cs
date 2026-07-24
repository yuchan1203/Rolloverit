using UnityEngine;

public enum AchievementConditionType
{
    TotalGoldAtLeast,
    AnyDifficultyCleared,
    AllDifficultiesCleared,
    SkinCountAtLeast,
    TotalStarsAtLeast
}

// 실제 업적 에셋은 에디터에서 Create > Roll Over It > Achievement Data로 생성하고
// Assets/Resources/Achievements/ 폴더에 두어야 AchievementManager가 자동으로 찾아 검사함.
[CreateAssetMenu(fileName = "AchievementData", menuName = "Roll Over It/Achievement Data")]
public class AchievementData : ScriptableObject
{
    public string achievementId;
    public string title;
    [TextArea] public string description;
    public AchievementConditionType conditionType;

    // conditionType에 따라 의미가 다름: 골드 임계치 / 스킨 보유 개수 / 총 별 개수 등. Any/All 조건에서는 사용되지 않음.
    public int requiredValue;
}
