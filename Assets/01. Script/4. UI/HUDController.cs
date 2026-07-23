using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HUDController : MonoBehaviour
{
    public static HUDController Instance { get; private set; }

    private TMP_Text itemText;
    private TMP_Text jumpText;
    private TMP_Text HPText;
    private TMP_Text TimeText;
    private TMP_Text StageText;

    bool timer1 = true;
    bool timer5 = true;
    bool timer10 = true;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        itemText = GameObject.FindGameObjectWithTag("ItemText")?.GetComponent<TMP_Text>();
        jumpText = GameObject.FindGameObjectWithTag("JumpText")?.GetComponent<TMP_Text>();
        HPText = GameObject.FindGameObjectWithTag("HPText")?.GetComponent<TMP_Text>();
        TimeText = GameObject.FindGameObjectWithTag("TimeText")?.GetComponent<TMP_Text>();
        StageText = GameObject.FindGameObjectWithTag("StageText")?.GetComponent<TMP_Text>();
        
    }

    // UI 갱신 함수 (GameManager의 최신 실시간 데이터를 반영)
    public void UIReset()
    {
        if (GameManager.Instance == null) return;

        int stageNumber = GameManager.Instance.StageNumber;

        // Debug.Log("[HUDController] UIReset() 호출 - 현재 스테이지 번호: " + stageNumber);

        if (stageNumber >= 1 && stageNumber <= 20)
        {
            int currentItem = GameManager.Instance.CurrentItem;
            int currentJumpTime = GameManager.Instance.CurrentJumpTime;
            int currentHP = GameManager.Instance.CurrentHP;
            int currentStageIndex = GameManager.Instance.CurrentStageIndex;

            int maxItem = GameManager.Instance.MaxItem;
            int maxJumpTime = GameManager.Instance.MaxJumpTime;
            int maxHP = GameManager.Instance.MaxHP;
            int maxStageIndex = GameManager.Instance.MaxStageIndex;
            bool isTimerRunning = GameManager.Instance.IsTimerRunning;

            // 1. 아이템 텍스트 (삼항 연산자로 단 한 줄 처리)
            itemText.text = (currentItem == maxItem)
                ? $"아이템 : <color=#0000ff>{currentItem}개 / {maxItem}개</color>"
                : $"아이템 : {currentItem}개 / {maxItem}개";

            // 2. 점프 텍스트 (Switch 표현식 활용)
            string jumpColor = currentJumpTime switch
            {
                0 => "#ff0000",   // 빨강
                1 => "#ffa500",   // 주황
                2 => "#ffff00",   // 노랑
                _ => null         // 기본 색상
            };
            jumpText.text = FormatHUDText("점프", currentJumpTime, maxJumpTime, "회", jumpColor);

            // 3. 목숨 텍스트 (Switch 표현식 활용)
            string hpColor = currentHP switch
            {
                1 => "#ff0000",
                2 => "#ffa500",
                3 => "#ffff00",
                _ => null
            };
            HPText.text = FormatHUDText("목숨", currentHP, maxHP, "개", hpColor);

            // 4. 일반 텍스트 (Switch 표현식 활용)
            string stageColor = null;
            StageText.text = FormatHUDText("스테이지", currentStageIndex+1, maxStageIndex+1, "", stageColor);

            // 4. 타이머 정지 상태일 때 초기화
            if (!isTimerRunning && TimeText != null)
            {
                int maxSeconds = GameManager.Instance.MaxTime;
                TimeText.text = $"시간 : 0s / {maxSeconds}s";
            }
        }
    }

    public void UpdateTime()
    {
        if (TimeText == null || GameManager.Instance == null) return;

        int seconds = GameManager.Instance.CurrentTime;
        int maxSeconds = GameManager.Instance.MaxTime;

        // 마감 직전 남은 초(Second) 계산
        int remainingSeconds = maxSeconds - seconds;

        // 5. 남은 시간에 따른 색상 조건 판별 (관계형 패턴 매칭 활용)
        string timeColor = remainingSeconds switch
        {
            <= 1 => "#ff0000",
            <= 5 => "#ffa500",
            <= 9 => "#ffff00",
            _ => null
        };

        if (timeColor == "#ff0000" && timer1)
        {
            timer1 = false;
            AudioManager.Instance.PlayNotimeSound();
        }
        else if (timeColor == "#ffa500" && timer5)
        {
            timer5 = false;
            AudioManager.Instance.PlayNotimeSound();
        }
        else if (timeColor == "#ffff00" && timer10)
        {
            timer10 = false;
            AudioManager.Instance.PlayNotimeSound();
        }

        TimeText.text = FormatHUDText("시간", seconds, maxSeconds, "s", timeColor);
    }

    /// <summary>
    /// HUD 텍스트의 공통 서식을 지정하고 컬러 태그를 입혀주는 헬퍼 메서드
    /// </summary>
    private string FormatHUDText(string label, int current, int max, string unit, string hexColor)
    {
        string currentStr = string.IsNullOrEmpty(hexColor)
            ? $"{current}"
            : $"<color={hexColor}>{current}</color>";

        return $"{label} : {currentStr}{unit} / {max}{unit}";
    }
}