using System;
using UnityEngine;

public partial class PlayerDataManager
{
    public bool TryApplyCloudJson(string json, long cloudUpdatedAtUnixMs, out string error)
    {
        error = null;
        SaveData loaded = JsonUtility.FromJson<SaveData>(json);
        if (!SaveDataValidator.TryMigrateAndValidate(loaded, out SaveData candidate, out error))
            return false;

        EnsureDefaultSkinOwnership(candidate);
        candidate.clientUpdatedAt = Math.Max(0, cloudUpdatedAtUnixMs);
        Data = candidate;
        WriteLocalPrefs();
        RefreshAchievementsAndNotify();
        return true;
    }

    public void ApplyCloudTimestamp(long cloudUpdatedAtUnixMs)
    {
        if (Data == null) return;
        Data.clientUpdatedAt = Math.Max(0, cloudUpdatedAtUnixMs);
        WriteLocalPrefs();
    }

    private void PersistAfterLocalChange()
    {
        if (CloudSaveService.Instance != null && CloudSaveService.Instance.IsApplyingRemote)
        {
            RefreshAchievementsAndNotify();
            return;
        }

        if (Application.isPlaying && Data != null)
        {
            if (!SaveProgressRules.IsDefaultProgress(Data))
                Data.clientUpdatedAt = SaveProgressRules.NowUtcMs();
            WriteLocalPrefs();
        }

        RefreshAchievementsAndNotify();
        if (Application.isPlaying)
            CloudSaveService.Instance?.NotifyLocalProgressSaved();
    }

}
