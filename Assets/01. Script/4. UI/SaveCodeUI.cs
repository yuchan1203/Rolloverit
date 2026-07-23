using UnityEngine;
using TMPro;

// 메인 메뉴 등에 배치할 저장 코드 UI. 버튼 OnClick에 OnGenerateCodeButtonClicked/OnLoadCodeButtonClicked를
// 연결하고, 아래 필드들을 인스펙터에서 해당 TMP 텍스트/입력창에 연결해서 사용.
public class SaveCodeUI : MonoBehaviour
{
    [SerializeField] private TMP_Text saveCodeDisplayText;
    [SerializeField] private TMP_InputField loadCodeInputField;
    [SerializeField] private TMP_Text feedbackText;

    public void OnGenerateCodeButtonClicked()
    {
        if (PlayerDataManager.Instance == null) return;

        string code = PlayerDataManager.Instance.ExportSaveCode();
        if (saveCodeDisplayText != null) saveCodeDisplayText.text = code;
        GUIUtility.systemCopyBuffer = code;

        if (feedbackText != null) feedbackText.text = "저장 코드가 생성되어 클립보드에 복사되었습니다.";
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();
    }

    public void OnLoadCodeButtonClicked()
    {
        if (PlayerDataManager.Instance == null || loadCodeInputField == null) return;

        bool success = PlayerDataManager.Instance.ImportSaveCode(loadCodeInputField.text);
        if (feedbackText != null)
        {
            feedbackText.text = success ? "불러오기 완료." : "잘못된 저장 코드입니다.";
        }
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();
    }
}
