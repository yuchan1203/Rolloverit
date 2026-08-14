public static class StageProgression
{
    public const int TotalStages = 20;
    public const int StagesPerTimeTier = 10;
    public const float SecondsPerTimeTier = 10f;

    public static bool IsValidStage(int stageNumber)
    {
        return stageNumber >= 1 && stageNumber <= TotalStages;
    }

    public static float GetDefaultThreeStarTime(int stageNumber)
    {
        if (!IsValidStage(stageNumber)) return SecondsPerTimeTier;
        int tier = ((stageNumber - 1) / StagesPerTimeTier) + 1;
        return tier * SecondsPerTimeTier;
    }

    public static int CalculateStars(int stageNumber, float elapsedTime, float threeStarTimeOverride = 0f)
    {
        float threeStarTime = threeStarTimeOverride > 0f
            ? threeStarTimeOverride
            : GetDefaultThreeStarTime(stageNumber);

        if (elapsedTime <= threeStarTime) return 3;
        if (elapsedTime <= threeStarTime * 1.5f) return 2;
        return 1;
    }
}
