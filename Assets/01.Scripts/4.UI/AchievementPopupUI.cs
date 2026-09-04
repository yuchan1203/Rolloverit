using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// AchievementManager.OnAchievementUnlocked를 구독해 짧게 팝업을 띄우는 최소 구현.
// MasterManager(DontDestroyOnLoad) 아래 두어 씬 전환 중에도 알림을 놓치지 않는다.
public class AchievementPopupUI : MonoBehaviour
{
    public static AchievementPopupUI Instance { get; private set; }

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

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            enabled = false;
            return;
        }

        Instance = this;
    }

    void OnEnable()
    {
        Subscribe();
    }

    void Start()
    {
        Subscribe();
        HideVisuals();
    }

    void OnDestroy()
    {
        Unsubscribe();
        if (Instance == this) Instance = null;
    }

    private void Subscribe()
    {
        if (!enabled || subscribed || AchievementManager.Instance == null) return;
        AchievementManager.Instance.OnAchievementUnlocked += ShowPopup;
        subscribed = true;
    }

    private void Unsubscribe()
    {
        if (!subscribed) return;
        if (AchievementManager.Instance != null)
            AchievementManager.Instance.OnAchievementUnlocked -= ShowPopup;
        subscribed = false;
    }

    private void ShowPopup(AchievementData achievement)
    {
        if (achievement == null || popupRoot == null) return;

        if (!gameObject.activeSelf)
            gameObject.SetActive(true);

        if (titleText != null) titleText.text = achievement.title;
        if (descriptionText != null) descriptionText.text = achievement.description;
        popupRoot.SetActive(true);
        SetRaycasterEnabled(true);

        if (hideRoutine != null) StopCoroutine(hideRoutine);
        hideRoutine = StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(displayDuration);
        HideVisuals();
    }

    private void HideVisuals()
    {
        if (popupRoot != null) popupRoot.SetActive(false);
        SetRaycasterEnabled(false);
        if (gameObject.activeSelf)
            gameObject.SetActive(false);
    }

    private void SetRaycasterEnabled(bool raycastsEnabled)
    {
        GraphicRaycaster raycaster = GetComponent<GraphicRaycaster>();
        if (raycaster != null) raycaster.enabled = raycastsEnabled;
    }
}
