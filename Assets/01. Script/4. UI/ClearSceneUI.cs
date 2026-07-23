using UnityEngine;
using TMPro;

public class ClearSceneUI : MonoBehaviour
{
    [SerializeField] private TMP_Text earnedGoldText;
    [SerializeField] private TMP_Text totalGoldText;

    private void Start()
    {
        if (PlayerDataManager.Instance == null) return;

        if (earnedGoldText != null)
            earnedGoldText.text = "+" + PlayerDataManager.Instance.LastClearGoldEarned;
        if (totalGoldText != null)
            totalGoldText.text = PlayerDataManager.Instance.Data.gold.ToString();
    }

    public void OnMainMenuButtonClicked()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();
        if (GameManager.Instance != null) GameManager.Instance.MainMenuButtonClick();
    }
}