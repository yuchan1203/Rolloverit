using System.Collections.Generic;

/// <summary>
/// 클라우드 newer-wins용 로컬 기본값 판정. api-contract §4.1을 Roll Over It 2 필드에 맞춘다.
/// </summary>
public static class SaveProgressRules
{
    public const long TieWindowMs = 1000;

    public static long NowUtcMs()
    {
        return System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    }

    public static bool IsDefaultProgress(SaveData data)
    {
        if (data == null) return true;
        if (data.clientUpdatedAt != 0) return false;
        if (data.gold != 0 || data.lifetimeGoldEarned != 0) return false;
        if (HasUnlockedAchievements(data)) return false;
        if (HasStageProgress(data)) return false;
        return HasOnlyDefaultSkins(data);
    }

    private static bool HasUnlockedAchievements(SaveData data)
    {
        return data.unlockedAchievementIds != null && data.unlockedAchievementIds.Count > 0;
    }

    private static bool HasStageProgress(SaveData data)
    {
        if (data.stageStars == null) return false;
        foreach (StageStarRecord record in data.stageStars)
        {
            if (record != null && record.stars > 0) return true;
        }

        return false;
    }

    private static bool HasOnlyDefaultSkins(SaveData data)
    {
        string defaultSkinId = FindDefaultSkinId();
        var owned = data.ownedSkinIds ?? new List<string>();
        foreach (string id in owned)
        {
            if (string.IsNullOrEmpty(id)) continue;
            if (string.IsNullOrEmpty(defaultSkinId) || id != defaultSkinId) return false;
        }

        if (string.IsNullOrEmpty(data.selectedSkinId)) return true;
        return !string.IsNullOrEmpty(defaultSkinId) && data.selectedSkinId == defaultSkinId;
    }

    private static string FindDefaultSkinId()
    {
        SkinData[] allSkins = UnityEngine.Resources.LoadAll<SkinData>("Skins");
        System.Array.Sort(allSkins, CompareSkins);
        foreach (SkinData skin in allSkins)
        {
            if (skin != null && !string.IsNullOrWhiteSpace(skin.skinId) && skin.cost == 0)
                return skin.skinId;
        }

        return string.Empty;
    }

    private static int CompareSkins(SkinData left, SkinData right)
    {
        if (left == right) return 0;
        if (left == null) return 1;
        if (right == null) return -1;
        int byOrder = left.sortOrder.CompareTo(right.sortOrder);
        return byOrder != 0 ? byOrder : string.CompareOrdinal(left.skinId, right.skinId);
    }
}
