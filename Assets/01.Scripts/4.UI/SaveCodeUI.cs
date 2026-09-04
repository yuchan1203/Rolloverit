using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SaveCodeUI : MonoBehaviour
{
    [SerializeField] private TMP_InputField saveCodeOutputInput;
    [SerializeField] private TMP_InputField loadCodeInput;
    [SerializeField] private GameObject loadConfirmPanel;
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private GameObject panelRoot;

    public const string PersistentOverlayName = "PersistentOverlayCanvas";

    public bool IsLoadConfirmPanelActive => loadConfirmPanel != null && loadConfirmPanel.activeSelf;
    public bool IsPanelVisible => PanelRoot.activeInHierarchy;
    public static SaveCodeUI Instance { get; private set; }

    private GameObject PanelRoot => panelRoot != null ? panelRoot : gameObject;
    private bool attachedToPersistentHost;
    private bool subscribedToSceneLoaded;

    public static SaveCodeUI Resolve()
    {
        if (Instance != null) return Instance;
        return FindFirstObjectByType<SaveCodeUI>(FindObjectsInactive.Include);
    }

    public void TogglePanel()
    {
        GameObject root = PanelRoot;
        bool show = !root.activeSelf;
        if (!show)
        {
            HidePanel();
            return;
        }

        root.SetActive(true);
        AttachToPersistentHost();
        GetComponent<AccountPanelUI>()?.EnsureBuilt();
        if (loadConfirmPanel != null) loadConfirmPanel.SetActive(false);
    }

    public void HidePanel()
    {
        if (loadConfirmPanel != null) loadConfirmPanel.SetActive(false);
        PanelRoot.SetActive(false);
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        if (GetComponent<AccountPanelUI>() == null)
            gameObject.AddComponent<AccountPanelUI>();
    }

    private void Start()
    {
        if (GetComponent<AccountPanelUI>() == null)
            gameObject.AddComponent<AccountPanelUI>();

        AttachToPersistentHost();
        if (saveCodeOutputInput != null) saveCodeOutputInput.readOnly = true;
        if (loadConfirmPanel != null) loadConfirmPanel.SetActive(false);
        if (feedbackText != null && feedbackText.text.Contains("게임을 닫으면"))
            feedbackText.text = "진행은 이 기기에 저장됩니다. 클라우드는 로그인 후 사용합니다.";
        if (PlayerDataManager.Instance != null) PlayerDataManager.Instance.OnDataChanged += Refresh;
        Refresh();
    }

    public void Configure(TMP_InputField output, TMP_InputField loadInput, GameObject confirmPanel, TMP_Text feedback)
    {
        saveCodeOutputInput = output;
        loadCodeInput = loadInput;
        loadConfirmPanel = confirmPanel;
        feedbackText = feedback;
    }

    private void OnDestroy()
    {
        if (PlayerDataManager.Instance != null) PlayerDataManager.Instance.OnDataChanged -= Refresh;
        if (subscribedToSceneLoaded)
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            subscribedToSceneLoaded = false;
        }
        if (Instance == this) Instance = null;
    }

    private void AttachToPersistentHost()
    {
        if (attachedToPersistentHost) return;

        Canvas host = FindOrCreatePersistentOverlay();
        if (host == null)
        {
            transform.SetParent(null, true);
            EnsureStandaloneCanvas();
            DontDestroyOnLoad(gameObject);
            if (loadConfirmPanel != null)
                loadConfirmPanel.transform.SetParent(transform, false);
            attachedToPersistentHost = true;
            SubscribeSceneLoaded();
            return;
        }

        if (transform.parent != host.transform)
            transform.SetParent(host.transform, false);

        if (loadConfirmPanel != null && loadConfirmPanel.transform.parent != host.transform)
            loadConfirmPanel.transform.SetParent(host.transform, false);

        attachedToPersistentHost = true;
        SubscribeSceneLoaded();
    }

    private void SubscribeSceneLoaded()
    {
        if (subscribedToSceneLoaded) return;
        SceneManager.sceneLoaded += HandleSceneLoaded;
        subscribedToSceneLoaded = true;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == GameSceneNames.Main) return;
        HidePanel();
    }

    // AchievementPopupCanvas는 평소 꺼져 있으므로 저장 호스트로 쓰지 않는다.
    private static Canvas FindOrCreatePersistentOverlay()
    {
        if (MasterManager.Instance == null) return null;

        Transform existing = MasterManager.Instance.transform.Find(PersistentOverlayName);
        if (existing != null)
        {
            Canvas found = existing.GetComponent<Canvas>();
            if (found != null)
            {
                if (!existing.gameObject.activeSelf)
                    existing.gameObject.SetActive(true);
                return found;
            }
        }

        GameObject go = new GameObject(PersistentOverlayName, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.transform.SetParent(MasterManager.Instance.transform, false);

        Canvas canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        canvas.sortingOrder = 150;
        canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1
            | AdditionalCanvasShaderChannels.Normal
            | AdditionalCanvasShaderChannels.Tangent;

        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        return canvas;
    }

    private void EnsureStandaloneCanvas()
    {
        if (GetComponentInParent<Canvas>() != null) return;

        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        canvas.sortingOrder = 150;
        canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1
            | AdditionalCanvasShaderChannels.Normal
            | AdditionalCanvasShaderChannels.Tangent;

        CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;

        if (GetComponent<GraphicRaycaster>() == null)
            gameObject.AddComponent<GraphicRaycaster>();
    }

    public void OnGenerateCodeButtonClicked()
    {
        if (PlayerDataManager.Instance == null) return;

        string code = PlayerDataManager.Instance.ExportSaveCode();
        if (saveCodeOutputInput != null) saveCodeOutputInput.text = code;

        try
        {
            GUIUtility.systemCopyBuffer = code;
            SetFeedback("저장 코드가 생성되어 클립보드에 복사되었습니다.");
        }
        catch (System.Exception)
        {
            SetFeedback("저장 코드가 생성되었습니다. 출력창에서 직접 선택해 복사하세요.");
        }

        AudioManager.Instance?.PlayClickSound();
    }

    public void OnCopyCodeButtonClicked()
    {
        string code = saveCodeOutputInput != null ? saveCodeOutputInput.text : string.Empty;
        if (string.IsNullOrWhiteSpace(code))
        {
            SetFeedback("먼저 저장 코드를 만드세요.");
            return;
        }

        try
        {
            GUIUtility.systemCopyBuffer = code;
            SetFeedback("저장 코드가 클립보드에 복사되었습니다.");
        }
        catch (System.Exception)
        {
            SetFeedback("자동 복사에 실패했습니다. 출력창에서 직접 선택해 복사하세요.");
        }
        AudioManager.Instance?.PlayClickSound();
    }

    public void OnLoadCodeButtonClicked()
    {
        if (loadCodeInput == null || string.IsNullOrWhiteSpace(loadCodeInput.text))
        {
            SetFeedback("불러올 저장 코드를 입력하세요.");
            return;
        }

        if (loadConfirmPanel != null) loadConfirmPanel.SetActive(true);
        else ConfirmLoad();
        AudioManager.Instance?.PlayClickSound();
    }

    public void ConfirmLoad()
    {
        if (PlayerDataManager.Instance == null || loadCodeInput == null) return;

        bool success = PlayerDataManager.Instance.ImportSaveCode(loadCodeInput.text);
        if (success)
        {
            SetFeedback("불러오기 완료. 현재 세션 데이터가 교체되었습니다.");
            if (loadConfirmPanel != null) loadConfirmPanel.SetActive(false);
        }
        else
        {
            SetFeedback("저장 코드가 올바르지 않습니다. 기존 데이터는 변경되지 않았습니다.");
        }
        AudioManager.Instance?.PlayClickSound();
    }

    public void CancelLoad()
    {
        if (loadConfirmPanel != null) loadConfirmPanel.SetActive(false);
        SetFeedback("불러오기를 취소했습니다.");
        AudioManager.Instance?.PlayClickSound();
    }

    private void Refresh()
    {
        // 상태 변경 뒤에도 생성된 코드는 그대로 남겨 사용자가 새 코드가 필요한 시점을 분명히 알 수 있게 합니다.
    }

    private void SetFeedback(string message)
    {
        if (feedbackText != null) feedbackText.text = message;
    }
}
