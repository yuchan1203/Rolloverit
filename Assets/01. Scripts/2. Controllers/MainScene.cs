using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [FormerlySerializedAs("stageSelectButton")]
    [Header("스테이지 선택")]
    [SerializeField] private Button playButton;

    [Header("Phase 2 화면")]
    [SerializeField] private Button shopButton;
    [SerializeField] private Button achievementsButton;

    public void ConfigureButtons(Button play, Button shop, Button achievements)
    {
        if (play != null) playButton = play;
        shopButton = shop;
        achievementsButton = achievements;
    }

    public void ConfigurePhase2Buttons(Button shop, Button achievements)
    {
        ConfigureButtons(playButton, shop, achievements);
    }

    private void Start()
    {
        if (playButton != null)
        {
            playButton.onClick.RemoveAllListeners();
            playButton.onClick.AddListener(OpenStageSelect);
        }

        BindButton(shopButton, OpenShop);
        BindButton(achievementsButton, OpenAchievements);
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
