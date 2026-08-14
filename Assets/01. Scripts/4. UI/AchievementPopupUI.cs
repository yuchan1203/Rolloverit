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
    private bool subscribed;

    public void Configure(GameObject root, TMP_Text title, TMP_Text description)
    {
        popupRoot = root;
        titleText = title;
        descriptionText = description;
    }

    void OnEnable()
    {
        Subscribe();
    }

    void Start()
    {
        Subscribe();
    }

    void OnDisable()
    {
        if (subscribed && AchievementManager.Instance != null)
            AchievementManager.Instance.OnAchievementUnlocked -= ShowPopup;
        subscribed = false;
    }

    private void Subscribe()
    {
        if (subscribed || AchievementManager.Instance == null) return;
        AchievementManager.Instance.OnAchievementUnlocked += ShowPopup;
        subscribed = true;
    }

    private void ShowPopup(AchievementData achievement)
    {
        if (popupRoot == null) return;

        if (titleText != null) titleText.text = achievement.title;
        if (descriptionText != null)
        {
            string body = achievement.description ?? string.Empty;
            if (achievement.goldReward > 0)
                body = string.IsNullOrEmpty(body)
                    ? $"+{achievement.goldReward}G"
                    : $"{body}  (+{achievement.goldReward}G)";
            descriptionText.text = body;
        }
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
