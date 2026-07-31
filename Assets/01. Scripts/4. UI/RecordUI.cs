using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class RecordUI : MonoBehaviour
{
    [FormerlySerializedAs("difficultyRecordTexts")]
    [SerializeField] private TMP_Text[] stageRecordTexts;

    private void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (PlayerDataManager.Instance == null || stageRecordTexts == null) return;

        for (int i = 0; i < stageRecordTexts.Length; i++)
        {
            if (stageRecordTexts[i] == null) continue;

            int stageNumber = i + 1;
            int stars = PlayerDataManager.Instance.GetStageStars(stageNumber);
            float bestTime = PlayerDataManager.Instance.GetStageBestTime(stageNumber);
            string status = stars <= 0
                ? "미클리어"
                : bestTime < float.MaxValue
                    ? $"{FormatTime(bestTime)} / {stars}★"
                    : $"기록 없음 / {stars}★";
            stageRecordTexts[i].text = $"Stage {stageNumber} : {status}";
        }
    }

    private static string FormatTime(float seconds)
    {
        int minutes = Mathf.FloorToInt(seconds / 60f);
        float remainingSeconds = seconds - minutes * 60f;
        return $"{minutes:00}:{remainingSeconds:00.0}";
    }
}
