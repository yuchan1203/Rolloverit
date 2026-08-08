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

    [Header("Phase 2 화면")]
    [SerializeField] private Button shopButton;
    [SerializeField] private Button achievementsButton;

    public void ConfigurePhase2Buttons(Button shop, Button achievements)
    {
        shopButton = shop;
        achievementsButton = achievements;
    }

    private void Start()
    {
        HideLegacyDifficultyButtons();

        if (playButton != null)
        {
            playButton.onClick.RemoveAllListeners();
            playButton.onClick.AddListener(OpenStageSelect);
        }

        BindButton(shopButton, OpenShop);
        BindButton(achievementsButton, OpenAchievements);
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
        SceneManager.LoadScene(GameSceneNames.StageSelect);
    }

    private void OpenShop()
    {
        AudioManager.Instance?.PlayClickSound();
        SceneManager.LoadScene(GameSceneNames.Shop);
    }

    private void OpenAchievements()
    {
        AudioManager.Instance?.PlayClickSound();
        SceneManager.LoadScene(GameSceneNames.Achievements);
    }

    private static void BindButton(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button == null) return;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(action);
    }
}
