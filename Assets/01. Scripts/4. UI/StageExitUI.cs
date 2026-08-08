using UnityEngine;
using UnityEngine.UI;

public class StageExitUI : MonoBehaviour
{
    [SerializeField] private Button giveUpButton;
    [SerializeField] private GameObject giveUpConfirmPanel;
    [SerializeField] private Button confirmGiveUpButton;
    [SerializeField] private Button cancelGiveUpButton;

    private bool isConfirming;

    private void Start()
    {
        if (giveUpButton != null) giveUpButton.onClick.AddListener(OpenConfirmation);
        if (confirmGiveUpButton != null) confirmGiveUpButton.onClick.AddListener(ConfirmGiveUp);
        if (cancelGiveUpButton != null) cancelGiveUpButton.onClick.AddListener(CancelGiveUp);
        SetConfirmationVisible(false);
    }

    public void Configure(Button giveUp, GameObject confirmPanel, Button confirm, Button cancel)
    {
        giveUpButton = giveUp;
        giveUpConfirmPanel = confirmPanel;
        confirmGiveUpButton = confirm;
        cancelGiveUpButton = cancel;
    }

    public void OpenConfirmation()
    {
        if (isConfirming || GameManager.Instance == null || GameManager.Instance.IsStageInputBlocked) return;

        AudioManager.Instance?.PlayClickSound();
        isConfirming = true;
        GameManager.Instance.SetStageInputBlocked(true);
        Time.timeScale = 0f;
        SetConfirmationVisible(true);
    }

    public void CancelGiveUp()
    {
        if (!isConfirming) return;

        AudioManager.Instance?.PlayClickSound();
        isConfirming = false;
        SetConfirmationVisible(false);
        Time.timeScale = 1f;
        GameManager.Instance?.SetStageInputBlocked(false);
    }

    public void ConfirmGiveUp()
    {
        if (!isConfirming) return;

        AudioManager.Instance?.PlayClickSound();
        isConfirming = false;
        SetConfirmationVisible(false);
        Time.timeScale = 1f;
        GameManager.Instance?.AbandonStage();
    }

    private void OnDisable()
    {
        ResumeIfNeeded();
    }

    private void OnDestroy()
    {
        ResumeIfNeeded();
    }

    private void ResumeIfNeeded()
    {
        if (!isConfirming) return;

        isConfirming = false;
        Time.timeScale = 1f;
        GameManager.Instance?.SetStageInputBlocked(false);
    }

    private void SetConfirmationVisible(bool visible)
    {
        if (giveUpConfirmPanel != null) giveUpConfirmPanel.SetActive(visible);
    }
}
