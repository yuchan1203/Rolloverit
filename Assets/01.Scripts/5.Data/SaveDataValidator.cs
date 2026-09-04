using System;
using System.Collections.Generic;
using UnityEngine;

public static class SaveDataValidator
{
    public static bool TryMigrateAndValidate(SaveData source, out SaveData normalized, out string error)
    {
        normalized = null;
        error = null;
        if (source == null)
        {
            error = "저장 데이터가 비어 있습니다.";
            return false;
        }

        if (source.version < 1 || source.version > SaveData.CurrentVersion)
        {
            error = $"지원하지 않는 저장 데이터 버전입니다: {source.version}";
            return false;
        }

        // 입력 인스턴스를 직접 변경하지 않아 실패 시 호출자가 보유한 데이터를 보호합니다.
        SaveData candidate = Clone(source);
        if (candidate == null)
        {
            error = "저장 데이터를 복제하지 못했습니다.";
            return false;
        }

        if (candidate.gold < 0)
        {
            error = "골드는 음수일 수 없습니다.";
            return false;
        }

        if (candidate.version < SaveData.CurrentVersion)
        {
            // v1/v2에는 누적 골드 정보가 없었습니다. 과거 지출액은 복구할 수 없으므로 보유 골드를 기준으로 이관합니다.
            candidate.lifetimeGoldEarned = Mathf.Max(0, candidate.gold);
        }

        if (candidate.lifetimeGoldEarned < 0)
        {
            error = "누적 골드는 음수일 수 없습니다.";
            return false;
        }

        candidate.ownedSkinIds = DistinctNonEmpty(candidate.ownedSkinIds);
        candidate.unlockedAchievementIds = DistinctNonEmpty(candidate.unlockedAchievementIds);
        candidate.stageStars ??= new List<StageStarRecord>();
        candidate.selectedSkinId ??= string.Empty;
        if (candidate.clientUpdatedAt < 0) candidate.clientUpdatedAt = 0;

        var stageNumbers = new HashSet<int>();
        foreach (StageStarRecord record in candidate.stageStars)
        {
            if (record == null)
            {
                error = "비어 있는 스테이지 기록이 있습니다.";
                return false;
            }

            if (!StageProgression.IsValidStage(record.stageNumber))
            {
                error = $"유효하지 않은 스테이지 번호입니다: {record.stageNumber}";
                return false;
            }

            if (!stageNumbers.Add(record.stageNumber))
            {
                error = $"중복된 스테이지 기록입니다: {record.stageNumber}";
                return false;
            }

            if (record.stars < 1 || record.stars > 3)
            {
                error = $"별 수는 1~3이어야 합니다: Stage {record.stageNumber}";
                return false;
            }

            if (float.IsNaN(record.bestTime) || float.IsInfinity(record.bestTime))
            {
                error = $"잘못된 최고 기록입니다: Stage {record.stageNumber}";
                return false;
            }

            // v1에는 최고 기록이 없었으므로 0 이하 값은 아직 기록 없음으로 보정합니다.
            if (record.bestTime <= 0f) record.bestTime = float.MaxValue;
        }

        candidate.version = SaveData.CurrentVersion;
        normalized = candidate;
        return true;
    }

    private static SaveData Clone(SaveData source)
    {
        string json = JsonUtility.ToJson(source);
        return JsonUtility.FromJson<SaveData>(json);
    }

    private static List<string> DistinctNonEmpty(List<string> values)
    {
        var result = new List<string>();
        if (values == null) return result;

        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (string value in values)
        {
            if (!string.IsNullOrWhiteSpace(value) && seen.Add(value)) result.Add(value);
        }
        return result;
    }
}
