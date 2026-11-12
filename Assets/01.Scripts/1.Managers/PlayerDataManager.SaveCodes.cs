using System;
using System.Text;
using UnityEngine;

public partial class PlayerDataManager
{
    public string ExportSaveCode()
    {
        string json = JsonUtility.ToJson(Data);
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
    }

    public bool ImportSaveCode(string code)
    {
        if (!TryPrepareImport(code, out SaveData candidate, out string error))
        {
            Debug.LogWarning($"[PlayerDataManager] 저장 코드 불러오기 실패: {error}");
            return false;
        }

        // 여기까지 실패할 수 있는 모든 작업을 끝냈습니다. 이제 한 번에 교체합니다.
        Data = candidate;
        PersistAfterLocalChange();
        return true;
    }

    public bool TryPrepareImport(string code, out SaveData candidate, out string error)
    {
        candidate = null;
        error = null;
        if (string.IsNullOrWhiteSpace(code))
        {
            error = "저장 코드가 비어 있습니다.";
            return false;
        }

        try
        {
            string json = Encoding.UTF8.GetString(Convert.FromBase64String(code.Trim()));
            SaveData loaded = JsonUtility.FromJson<SaveData>(json);
            if (!SaveDataValidator.TryMigrateAndValidate(loaded, out candidate, out error)) return false;

            EnsureDefaultSkinOwnership(candidate);
            return true;
        }
        catch (Exception exception)
        {
            error = exception is FormatException ? "Base64 형식이 아닙니다." : "저장 코드 JSON을 읽을 수 없습니다.";
            return false;
        }
    }

}
