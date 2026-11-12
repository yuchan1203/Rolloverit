using System;
using UnityEngine;

public partial class PlayerDataManager
{
    private void MigrateClientUpdatedAtIfNeeded()
    {
        if (Data == null || Data.clientUpdatedAt != 0) return;
        if (SaveProgressRules.IsDefaultProgress(Data)) return;
        Data.clientUpdatedAt = SaveProgressRules.NowUtcMs();
        WriteLocalPrefs();
    }

    private SaveData LoadLocalOrNew()
    {
        if (!Application.isPlaying || !PlayerPrefs.HasKey(LocalSavePrefsKey))
            return new SaveData();

        string json = PlayerPrefs.GetString(LocalSavePrefsKey, string.Empty);
        if (string.IsNullOrWhiteSpace(json))
            return new SaveData();

        try
        {
            SaveData loaded = JsonUtility.FromJson<SaveData>(json);
            if (SaveDataValidator.TryMigrateAndValidate(loaded, out SaveData candidate, out _))
                return candidate;
        }
        catch (Exception)
        {
        }

        return new SaveData();
    }

    private void WriteLocalPrefs()
    {
        if (!Application.isPlaying || Data == null) return;
        PlayerPrefs.SetString(LocalSavePrefsKey, JsonUtility.ToJson(Data));
        PlayerPrefs.Save();
    }

}
