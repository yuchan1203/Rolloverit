using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("난이도 버튼들")]
    [SerializeField] private Button practiceButton;
    [SerializeField] private Button easyButton;
    [SerializeField] private Button normalButton;
    [SerializeField] private Button hardButton;
    [SerializeField] private Button hardcoreButton;

    [Header("스테이지 선택 모드 (M5)")]
    [SerializeField] private Button stageSelectButton;

    void Start()
    {
        if (stageSelectButton != null)
        {
            stageSelectButton.onClick.RemoveAllListeners();
            stageSelectButton.onClick.AddListener(OnStageSelectButtonClicked);
        }
        if (practiceButton != null)
        {
            practiceButton.onClick.RemoveAllListeners();
            practiceButton.onClick.AddListener(() => OnDifficultyButtonClicked(0));
        }
        if (easyButton != null)
        {
            easyButton.onClick.RemoveAllListeners();
            easyButton.onClick.AddListener(() => OnDifficultyButtonClicked(1));
        }
        if (normalButton != null)
        {
            normalButton.onClick.RemoveAllListeners();
            normalButton.onClick.AddListener(() => OnDifficultyButtonClicked(2));
        }
        if (hardButton != null)
        {
            hardButton.onClick.RemoveAllListeners();
            hardButton.onClick.AddListener(() => OnDifficultyButtonClicked(3));
        }
        if (hardcoreButton != null)
        {
            hardcoreButton.onClick.RemoveAllListeners();
            hardcoreButton.onClick.AddListener(() => OnDifficultyButtonClicked(4));
        }
    }

    private void OnDifficultyButtonClicked(int difficultyLevel)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();
        if (GameManager.Instance != null) GameManager.Instance.SetDifficultyAndLoadStage(difficultyLevel);
    }

    private void OnStageSelectButtonClicked()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();
        SceneManager.LoadScene("StageSelect");
    }
}