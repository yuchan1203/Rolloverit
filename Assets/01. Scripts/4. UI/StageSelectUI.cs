using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StageSelectUI : MonoBehaviour
{
    [SerializeField] private Button[] stageButtons;
    [SerializeField] private TMP_Text[] stageLabels;
    [SerializeField] private StageCatalog catalog;

    private const string CatalogResourcePath = "StageData/StageCatalog";

    private StageCatalog Catalog => catalog != null ? catalog : (catalog = Resources.Load<StageCatalog>(CatalogResourcePath));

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
            bool definitionExists = Catalog != null && Catalog.HasDefinition(stageNumber);
            int stars = PlayerDataManager.Instance.GetStageStars(stageNumber);

            if (stageButtons[i] != null)
                stageButtons[i].interactable = unlocked && definitionExists;

            if (i >= stageLabels.Length || stageLabels[i] == null) continue;

            if (!definitionExists)
                stageLabels[i].text = $"{stageNumber}\n(준비 중)";
            else if (!unlocked)
                stageLabels[i].text = $"{stageNumber}\n(잠김)";
            else
                stageLabels[i].text = $"{stageNumber}\n{new string('★', stars)}{new string('☆', 3 - stars)}";

            stageLabels[i].color = unlocked && definitionExists ? GameTheme.Primary : GameTheme.Secondary;
        }
    }

    public void OnMainMenuButtonClicked()
    {
        AudioManager.Instance?.PlayClickSound();
        GameManager.Instance?.MainMenuButtonClick();
    }
}
