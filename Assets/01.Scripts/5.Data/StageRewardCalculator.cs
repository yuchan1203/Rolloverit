using UnityEngine;

public static class StageRewardCalculator
{
    public const int DefaultBaseGoldReward = 10;
    public const int DefaultFirstClearBonus = 10;

    public static int Calculate(StageDefinition definition, EconomySettings settings, int stars, bool isFirstClear)
    {
        int baseReward = definition != null ? definition.baseGoldReward : DefaultBaseGoldReward;
        int firstClearBonus = definition != null ? definition.firstClearBonus : DefaultFirstClearBonus;
        int starBonus = settings != null ? settings.GetStarBonus(stars) : DefaultStarBonus(stars);

        return Mathf.Max(0, baseReward) + Mathf.Max(0, starBonus)
            + (isFirstClear ? Mathf.Max(0, firstClearBonus) : 0);
    }

    public static int DefaultStarBonus(int stars)
    {
        switch (Mathf.Clamp(stars, 1, 3))
        {
            case 1: return 0;
            case 2: return 5;
            default: return 10;
        }
    }
}
