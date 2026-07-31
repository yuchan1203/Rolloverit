using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("구 난이도 버튼 (새 구조에서는 자동으로 숨김)")]
    [SerializeField] private Button practiceButton;
    [SerializeField] private Button easyButton;
    [SerializeField] private Button normalButton;
    [SerializeField] private Button hardButton;
    [SerializeField] private Button hardcoreButton;

    [FormerlySerializedAs("stageSelectButton")]
    [Header("스테이지 선택")]
    [SerializeField] private Button playButton;

    private void Start()
    {
        HideLegacyDifficultyButtons();

        if (playButton != null)
        {
            playButton.onClick.RemoveAllListeners();
            playButton.onClick.AddListener(OpenStageSelect);
        }
    }

    private void HideLegacyDifficultyButtons()
    {
        Button[] legacyButtons =
        {
            practiceButton, easyButton, normalButton, hardButton, hardcoreButton
        };

        foreach (Button button in legacyButtons)
        {
            if (button != null) button.gameObject.SetActive(false);
        }
    }

    private void OpenStageSelect()
    {
        AudioManager.Instance?.PlayClickSound();
        SceneManager.LoadScene("StageSelect");
    }
}
