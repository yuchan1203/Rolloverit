using System;
using System.Collections.Generic;

[Serializable]
public class StageStarRecord
{
    public int stageNumber;
    public int stars;
    public float bestTime = float.MaxValue;
}

[Serializable]
public class SaveData
{
    public const int CurrentVersion = 3;

    public int version = CurrentVersion;
    public int gold;
    public int lifetimeGoldEarned;
    public List<string> ownedSkinIds;
    public string selectedSkinId = "";
    public List<StageStarRecord> stageStars;
    public List<string> unlockedAchievementIds;

    public SaveData()
    {
        ownedSkinIds = new List<string>();
        stageStars = new List<StageStarRecord>();
        unlockedAchievementIds = new List<string>();
    }
}
