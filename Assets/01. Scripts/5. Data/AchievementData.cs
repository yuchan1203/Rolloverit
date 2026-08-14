using UnityEngine;

public enum AchievementConditionType
{
    TotalGoldAtLeast,
    AnyStageCleared,
    AllStagesCleared,
    SkinCountAtLeast,
    TotalStarsAtLeast
}

[CreateAssetMenu(fileName = "AchievementData", menuName = "Roll Over It/Achievement Data")]
public class AchievementData : ScriptableObject
{
    public string achievementId;
    public string title;
    [TextArea] public string description;
    public AchievementConditionType conditionType;
    public int requiredValue;
    public int goldReward;
    public Sprite icon;
    public int sortOrder;
    public bool hideUntilUnlocked;
}
