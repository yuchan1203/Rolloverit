using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    public static HUDController Instance { get; private set; }

    private TMP_Text itemText;
    private TMP_Text jumpText;
    private TMP_Text hpText;
    private TMP_Text timeText;
    private TMP_Text stageText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        FindHudElements();
        ApplyTheme();
    }

    private void OnDestroy()
    {
        if (Instance != this) return;

        SceneManager.sceneLoaded -= OnSceneLoaded;
        Instance = null;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FindHudElements();
        ApplyTheme();
    }

    private void FindHudElements()
    {
        itemText = FindTextWithTag("ItemText");
        jumpText = FindTextWithTag("JumpText");
        hpText = FindTextWithTag("HPText");
        timeText = FindTextWithTag("TimeText");
        stageText = FindTextWithTag("StageText");

        // 난이도별 목숨 시스템은 제거되었으므로 기존 프리팹의 목숨 영역을 숨깁니다.
        if (hpText != null)
        {
            SetSectionActive(hpText, false);
        }
    }

    private static TMP_Text FindTextWithTag(string tag)
    {
        GameObject target = GameObject.FindGameObjectWithTag(tag);
        return target != null ? target.GetComponent<TMP_Text>() : null;
    }

    private void ApplyTheme()
    {
        SetColor(itemText, GameTheme.Primary);
        SetColor(jumpText, GameTheme.Primary);
        SetColor(stageText, GameTheme.Primary);
        SetColor(timeText, GameTheme.Accent);

        SetBackgroundColor(itemText, GameTheme.Background);
        SetBackgroundColor(jumpText, GameTheme.Background);
        SetBackgroundColor(stageText, GameTheme.Secondary);
        SetBackgroundColor(timeText, GameTheme.Background);
    }

    private static void SetColor(TMP_Text text, Color color)
    {
        if (text != null) text.color = color;
    }

    private static void SetBackgroundColor(TMP_Text text, Color color)
    {
        if (text == null || text.transform.parent == null) return;
        Graphic background = text.transform.parent.GetComponent<Graphic>();
        if (background != null) background.color = color;
    }

    private static void SetSectionActive(TMP_Text text, bool active)
    {
        if (text == null) return;
        GameObject section = text.transform.parent != null
            ? text.transform.parent.gameObject
            : text.gameObject;
        section.SetActive(active);
    }

    public void UIReset()
    {
        if (GameManager.Instance == null) return;

        int currentItem = GameManager.Instance.CurrentItem;
        int maxItem = GameManager.Instance.MaxItem;
        int currentJump = GameManager.Instance.CurrentJumpTime;
        int maxJump = GameManager.Instance.MaxJumpTime;

        if (itemText != null)
        {
            itemText.text = $"아이템 : {currentItem} / {maxItem}";
            SetSectionActive(itemText, maxItem > 0);
        }

        if (jumpText != null)
        {
            jumpText.text = $"점프 : {currentJump} / {maxJump}";
            SetSectionActive(jumpText, maxJump > 0);
        }

        if (stageText != null)
            stageText.text = $"Stage {GameManager.Instance.StageNumber}";

        UpdateTime();
    }

    public void UpdateTime()
    {
        if (timeText == null || GameManager.Instance == null) return;
        timeText.text = $"시간 : {GameManager.Instance.ElapsedTime:0.0}s";
    }
}
