using TMPro;
using UnityEngine;

public class SaveCodeUI : MonoBehaviour
{
    [SerializeField] private TMP_InputField saveCodeOutputInput;
    [SerializeField] private TMP_InputField loadCodeInput;
    [SerializeField] private GameObject loadConfirmPanel;
    [SerializeField] private TMP_Text feedbackText;

    public bool IsLoadConfirmPanelActive => loadConfirmPanel != null && loadConfirmPanel.activeSelf;
    public static SaveCodeUI Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (saveCodeOutputInput != null) saveCodeOutputInput.readOnly = true;
        if (loadConfirmPanel != null) loadConfirmPanel.SetActive(false);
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
