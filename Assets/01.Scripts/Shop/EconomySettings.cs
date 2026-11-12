using UnityEngine;

[CreateAssetMenu(fileName = "EconomySettings", menuName = "Roll Over It/Economy Settings")]
public class EconomySettings : ScriptableObject
{
    [Min(0)] public int oneStarBonus;
    [Min(0)] public int twoStarBonus = 5;
    [Min(0)] public int threeStarBonus = 10;

    public int GetStarBonus(int stars)
    {
        switch (Mathf.Clamp(stars, 1, 3))
        {
            case 1: return oneStarBonus;
            case 2: return twoStarBonus;
            default: return threeStarBonus;
        }
    }
}
