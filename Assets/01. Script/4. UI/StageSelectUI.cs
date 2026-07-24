using UnityEngine;
using UnityEngine.UI;
using TMPro;

// MainMenuController와 동일한 방식으로 배열 인덱스를 스테이지 번호(i+1)에 수동 매칭.
// stageButtons[i] / stageLabels[i]는 스테이지 번호 (i+1)에 대응.
public class StageSelectUI : MonoBehaviour
{
    [SerializeField] private Button[] stageButtons;
    [SerializeField] private TMP_Text[] stageLabels;

    void Start()
    {
        for (int i = 0; i < stageButtons.Length; i++)
        {
            if (stageButtons[i] == null) continue;
            int stageNumber = i + 1; // 람다 클로저 캡처용
            stageButtons[i].onClick.RemoveAllListeners();
            stageButtons[i].onClick.AddListener(() => OnStageButtonClicked(stageNumber));
        }
        RefreshUI();
    }

    private void OnStageButtonClicked(int stageNumber)
    {
        if (PlayerDataManager.Instance == null || GameManager.Instance == null) return;
        if (!PlayerDataManager.Instance.IsStageUnlocked(stageNumber)) return;

        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();
        GameManager.Instance.LoadSingleStage(stageNumber);
    }

    public void RefreshUI()
    {
        if (PlayerDataManager.Instance == null) return;

        for (int i = 0; i < stageButtons.Length; i++)
        {
            int stageNumber = i + 1;
            bool unlocked = PlayerDataManager.Instance.IsStageUnlocked(stageNumber);
            int stars = PlayerDataManager.Instance.GetStageStars(stageNumber);

            if (stageButtons[i] != null) stageButtons[i].interactable = unlocked;

            if (i < stageLabels.Length && stageLabels[i] != null)
            {
                stageLabels[i].text = unlocked
                    ? stageNumber + "\n" + new string('*', stars) + new string('-', 3 - stars)
                    : stageNumber + "\n(잠김)";
            }
        }
    }

    public void OnMainMenuButtonClicked()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();
        if (GameManager.Instance != null) GameManager.Instance.MainMenuButtonClick();
    }
}
