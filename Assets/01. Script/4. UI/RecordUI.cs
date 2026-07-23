using UnityEngine;
using TMPro;

// 난이도별(Practice~Hardcore) 클리어 여부/최고 기록 조회 화면.
// difficultyRecordTexts는 GameManager.Difficulty 순서(Practice, Easy, Normal, Hard, Hardcore)와 같은 인덱스로 5개 연결.
public class RecordUI : MonoBehaviour
{
    private static readonly string[] difficultyNames = { "연습", "쉬움", "보통", "어려움", "하드코어" };

    [SerializeField] private TMP_Text[] difficultyRecordTexts;

    void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (PlayerDataManager.Instance == null || difficultyRecordTexts == null) return;

        DifficultyRecord[] records = PlayerDataManager.Instance.Data.difficultyRecords;
        int count = Mathf.Min(difficultyRecordTexts.Length, records.Length, difficultyNames.Length);

        for (int i = 0; i < count; i++)
        {
            if (difficultyRecordTexts[i] == null) continue;

            DifficultyRecord record = records[i];
            string status = record.cleared ? FormatTime(record.bestTime) : "미클리어";
            difficultyRecordTexts[i].text = $"{difficultyNames[i]} : {status}";
        }
    }

    private string FormatTime(float seconds)
    {
        int totalSeconds = Mathf.FloorToInt(seconds);
        int minutes = totalSeconds / 60;
        int secs = totalSeconds % 60;
        return $"{minutes:00}:{secs:00}";
    }
}
