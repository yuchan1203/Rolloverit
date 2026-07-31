using TMPro;
using UnityEngine;

public class ClearSceneUI : MonoBehaviour
{
    [SerializeField] private TMP_Text earnedGoldText;
    [SerializeField] private TMP_Text totalGoldText;

    private void Start()
    {
        if (earnedGoldText != null)
        {
            earnedGoldText.text = "누리가 집에 도착했어요!";
            earnedGoldText.color = GameTheme.Accent;
        }

        if (totalGoldText != null && PlayerDataManager.Instance != null)
        {
            int totalStars = PlayerDataManager.Instance.GetTotalStars();
            totalGoldText.text = $"획득한 별 : {totalStars} / {StageProgression.TotalStages * 3}";
            totalGoldText.color = GameTheme.Primary;
        }
    }

    public void OnMainMenuButtonClicked()
    {
        AudioManager.Instance?.PlayClickSound();
        GameManager.Instance?.MainMenuButtonClick();
    }
}
