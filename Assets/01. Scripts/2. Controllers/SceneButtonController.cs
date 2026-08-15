using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

/// <summary>
/// 씬 이동 버튼을 인스펙터에서 골라 연결한다. 비어 있는 칸은 무시한다.
/// </summary>
public class SceneButtonController : MonoBehaviour
{
    [Header("씬 이동 버튼 (비우면 무시)")]
    [Tooltip("StageSelect 씬으로 이동합니다.")]
    [FormerlySerializedAs("stageSelectButton")]
    [SerializeField] private Button playButton;

    [Tooltip("Shop 씬으로 이동합니다.")]
    [SerializeField] private Button shopButton;

    [Tooltip("Achievements 씬으로 이동합니다.")]
    [SerializeField] private Button achievementsButton;

    [Tooltip("Main 씬으로 돌아갑니다.")]
    [FormerlySerializedAs("mainMenuButton")]
    [SerializeField] private Button backButton;

    [Tooltip("저장/로드 팝업을 표시하거나 숨깁니다.")]
    [FormerlySerializedAs("saveLoadButton")]
    [SerializeField] private Button saveLoadButton;

    private void Start()
    {
        Bind(playButton, GameSceneNames.StageSelect);
        Bind(shopButton, GameSceneNames.Shop);
        Bind(achievementsButton, GameSceneNames.Achievements);
        Bind(backButton, GameSceneNames.Main);
        Toggle(saveLoadButton);
    }

    private void Toggle(Button button)
    {
        if (button == null) return;
        button.gameObject.SetActive(SaveCodeUI.Instance != null && SaveCodeUI.Instance.IsLoadConfirmPanelActive);
    }

    private static void Bind(Button button, string sceneName)
    {
        if (button == null) return;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => OpenScene(sceneName));
    }

    private static void OpenScene(string sceneName)
    {
        AudioManager.Instance?.PlayClickSound();
        SceneManager.LoadScene(sceneName);
    }
}
