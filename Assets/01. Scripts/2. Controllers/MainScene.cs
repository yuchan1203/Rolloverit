using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    
    [FormerlySerializedAs("stageSelectButton")]
    [Header("스테이지 선택")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button shopButton;
    [SerializeField] private Button achievementsButton;
    [SerializeField] private Button mainMenuButton;

    public void ConfigureButtons(Button play, Button shop, Button achievements, Button mainMenu)
    {
        playButton = play;
        shopButton = shop;
        achievementsButton = achievements;
        mainMenuButton = mainMenu;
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
        BindButton(mainMenuButton, OpenMainMenu);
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
    private void OpenMainMenu()
    {
        AudioManager.Instance?.PlayClickSound();
        SceneManager.LoadScene(GameSceneNames.Main);
    }

    private static void BindButton(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button == null) return;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(action);
    }
}
