using System;

public static class StageProgression
{
    public const int TotalStages = 50;
    public const int StagesPerTimeTier = 10;
    public const float SecondsPerTimeTier = 10f;

    public static bool IsValidStage(int stageNumber)
    {
        return stageNumber >= 1 && stageNumber <= TotalStages;
    }

    public static string GetSceneName(int stageNumber)
    {
        return $"Stage {stageNumber}";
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

    public static bool TryGetStageNumber(string sceneName, out int stageNumber)
    {
        stageNumber = 0;
        const string prefix = "Stage ";
        if (string.IsNullOrWhiteSpace(sceneName) || !sceneName.StartsWith(prefix, StringComparison.Ordinal))
            return false;

        return int.TryParse(sceneName.Substring(prefix.Length), out stageNumber)
            && IsValidStage(stageNumber);
    }
}
