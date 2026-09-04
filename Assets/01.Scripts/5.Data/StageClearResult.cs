using System;

[Serializable]
public class StageClearResult
{
    public int stageNumber;
    public int earnedStars;
    public int previousBestStars;
    public int newBestStars;
    public float elapsedTime;
    public int earnedGold;
    public int totalGold;
    public bool isFirstClear;
    public int firstClearBonus;
}
