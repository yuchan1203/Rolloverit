using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StageSelectUI : MonoBehaviour
{
    [SerializeField] private Button[] stageButtons;
    [SerializeField] private TMP_Text[] stageLabels;

    private void Start()
    {
        int visibleCount = Mathf.Min(stageButtons.Length, StageProgression.TotalStages);
        for (int i = 0; i < visibleCount; i++)
        {
            if (stageButtons[i] == null) continue;

            int stageNumber = i + 1;
            stageButtons[i].onClick.RemoveAllListeners();
            stageButtons[i].onClick.AddListener(() => OnStageButtonClicked(stageNumber));
        }

        RefreshUI();
    }

    private void OnStageButtonClicked(int stageNumber)
    {
        if (PlayerDataManager.Instance == null || GameManager.Instance == null) return;
        if (!PlayerDataManager.Instance.IsStageUnlocked(stageNumber)) return;

        AudioManager.Instance?.PlayClickSound();
        GameManager.Instance.LoadStage(stageNumber);
    }

    public void RefreshUI()
    {
        if (PlayerDataManager.Instance == null) return;

        int visibleCount = Mathf.Min(stageButtons.Length, StageProgression.TotalStages);
        for (int i = 0; i < visibleCount; i++)
        {
            int stageNumber = i + 1;
            bool unlocked = PlayerDataManager.Instance.IsStageUnlocked(stageNumber);
            bool sceneExists = Application.CanStreamedLevelBeLoaded(StageProgression.GetSceneName(stageNumber));
            int stars = PlayerDataManager.Instance.GetStageStars(stageNumber);

            if (stageButtons[i] != null)
                stageButtons[i].interactable = unlocked && sceneExists;

            if (i >= stageLabels.Length || stageLabels[i] == null) continue;

            if (!sceneExists)
                stageLabels[i].text = $"{stageNumber}\n(준비 중)";
            else if (!unlocked)
                stageLabels[i].text = $"{stageNumber}\n(잠김)";
            else
                stageLabels[i].text = $"{stageNumber}\n{new string('★', stars)}{new string('☆', 3 - stars)}";

            stageLabels[i].color = unlocked && sceneExists ? GameTheme.Primary : GameTheme.Secondary;
        }
    }

    public void OnMainMenuButtonClicked()
    {
        AudioManager.Instance?.PlayClickSound();
        GameManager.Instance?.MainMenuButtonClick();
    }
}
