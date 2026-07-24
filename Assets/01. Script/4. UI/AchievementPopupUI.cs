using System.Collections;
using UnityEngine;
using TMPro;

// AchievementManager.OnAchievementUnlocked를 구독해 짧게 팝업을 띄우는 최소 구현.
// DontDestroyOnLoad 오브젝트(예: HUD 캔버스)에 붙여야 씬 전환 중에도 알림을 놓치지 않음.
public class AchievementPopupUI : MonoBehaviour
{
    [SerializeField] private GameObject popupRoot;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private float displayDuration = 3f;

    private Coroutine hideRoutine;

    void OnEnable()
    {
        if (AchievementManager.Instance != null)
            AchievementManager.Instance.OnAchievementUnlocked += ShowPopup;
    }

    void OnDisable()
    {
        if (AchievementManager.Instance != null)
            AchievementManager.Instance.OnAchievementUnlocked -= ShowPopup;
    }

    private void ShowPopup(AchievementData achievement)
    {
        if (popupRoot == null) return;

        if (titleText != null) titleText.text = achievement.title;
        if (descriptionText != null) descriptionText.text = achievement.description;
        popupRoot.SetActive(true);

        if (hideRoutine != null) StopCoroutine(hideRoutine);
        hideRoutine = StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(displayDuration);
        if (popupRoot != null) popupRoot.SetActive(false);
    }
}
