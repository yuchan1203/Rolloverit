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

    [Tooltip("저장/로드 패널을 표시하거나 숨깁니다. 연결된 씬에서만 동작합니다.")]
    [FormerlySerializedAs("saveLoadButton")]
    [SerializeField] private Button saveLoadButton;

    private void Start()
    {
        Bind(playButton, GameSceneNames.StageSelect);
        Bind(shopButton, GameSceneNames.Shop);
        Bind(achievementsButton, GameSceneNames.Achievements);
        Bind(backButton, GameSceneNames.Main);
        BindSaveLoad(saveLoadButton);
    }

    private static void BindSaveLoad(Button button)
    {
        if (button == null) return;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(ToggleSavePanel);
    }

    private static void ToggleSavePanel()
    {
        AudioManager.Instance?.PlayClickSound();
        SaveCodeUI ui = SaveCodeUI.Resolve();
        if (ui == null)
        {
            Debug.LogWarning("[SceneButtonController] 저장/로드 패널(SaveCodeUI)을 찾지 못했습니다.");
            return;
        }

        ui.TogglePanel();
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
        SaveCodeUI.Resolve()?.HidePanel();
        SceneManager.LoadScene(sceneName);
    }
}
