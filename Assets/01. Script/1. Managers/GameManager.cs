using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum Difficulty { Practice, Easy, Normal, Hard, Hardcore }

    // DifficultyRun: 기존 난이도 순차 진행 방식. StageSelect: 스테이지 하나씩 골라 플레이하는 신규 모드(M5).
    public enum RunMode { DifficultyRun, StageSelect }
    private RunMode runMode = RunMode.DifficultyRun;
    public RunMode CurrentRunMode => runMode;

    //[Header("--- 난이도 및 기본 설정 ---")]
    public Difficulty currentDifficulty;
    private int multiply;
    private int maxHP;

    // 점프 횟수는 HP/제한시간과 달리 배율 곱셈이 아닌 가산 방식 사용 (장애물이 요구하는 baseJumpTime 자체를 보존하기 위함)
    private static readonly int[] jumpBuffer = { 12, 8, 5, 2, 0 }; // Practice, Easy, Normal, Hard, Hardcore 순

    //[Header("--- 난이도별 스테이지 구성 ---")]
    int[] practiceStages = { 1, 7, 8, 6, 9, 11, 12, 16, 14, 10 };
    int[] easyStages = { 1, 7, 8, 6, 9, 11, 12, 16, 14, 10 };
    int[] normalStages = { 20, 2, 18, 3, 17, 4, 13, 5, 11, 19 };
    int[] hardStages = { 20, 2, 18, 3, 17, 4, 13, 5, 11, 19 };
    int[] hardcoreStages = { 20, 6, 15, 2, 7, 9, 8, 18, 3, 17, 4, 13, 5, 11, 19 };

    [Header("--- 실시간 플레이 데이터 ---")]
    private int currentStageIndex = 0;
    private int maxStageIndex;
    private int currentHP;
    private int stageNumber;
    private int maxItem;
    private int currentItem;
    private int maxJumpTime;
    private int currentJumpTime;
    private int maxTime;
    private int currentTime;
    private float elapsedTime = 0f;
    private bool isTimerRunning = false;
    private float currentStageParTime; // 스테이지 모드 별 등급 판정용 (M5)

    // 난이도 하나를 처음부터 끝까지 클리어하는 데 걸린 총 시간(스테이지별 elapsedTime과 별개, 재시도 포함 누적).
    // 골드 지급/난이도 기록(PlayerDataManager)에 사용됨.
    private float totalRunTime = 0f;
    public float TotalRunTime => totalRunTime;

    public int CurrentHP => currentHP;
    public int StageNumber => stageNumber;
    public int MaxItem => maxItem;
    public int CurrentItem => currentItem;
    public int MaxJumpTime => maxJumpTime;
    public int CurrentJumpTime => currentJumpTime;
    public int MaxHP => maxHP;
    public int CurrentTime => currentTime;
    public int MaxTime => maxTime;
    public bool IsTimerRunning => isTimerRunning;
    public int CurrentStageIndex => currentStageIndex;
    public int MaxStageIndex => maxStageIndex;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private int[] GetCurrentStageList()
    {
        switch (currentDifficulty)
        {
            case Difficulty.Practice: return practiceStages;
            case Difficulty.Easy: return easyStages;
            case Difficulty.Normal: return normalStages;
            case Difficulty.Hard: return hardStages;
            case Difficulty.Hardcore: return hardcoreStages;
            default: return normalStages;
        }
    }

    public void SetDifficultyAndLoadStage(int difficultyIndex)
    {
        runMode = RunMode.DifficultyRun;
        currentDifficulty = (Difficulty)difficultyIndex;

        if (currentDifficulty == Difficulty.Practice) multiply = 4;
        else if (currentDifficulty == Difficulty.Easy) multiply = 3;
        else if (currentDifficulty == Difficulty.Normal) multiply = 3;
        else if (currentDifficulty == Difficulty.Hard) multiply = 2;
        else if (currentDifficulty == Difficulty.Hardcore) multiply = 1;

        maxHP = multiply;
        currentHP = maxHP;
        totalRunTime = 0f;

        currentStageIndex = 0;
        int[] stages = GetCurrentStageList();
        maxStageIndex = stages.Length - 1;
        if (stages != null && stages.Length > 0)
        {
            SceneManager.LoadScene("Stage_" + stages[currentStageIndex].ToString());
        }
        else
        {
            Debug.LogError("[GameManager] 선택한 난이도의 스테이지 배열이 비어있습니다!");
        }
    }

    public void SetupStage(SceneInformation sceneInfo)
    {
        stageNumber = sceneInfo.StageNumber;

        if (stageNumber <= 20 && stageNumber >= 1)
        {
            maxItem = sceneInfo.MaxItem;
            maxTime = 5 * multiply + 10;
            maxJumpTime = sceneInfo.BaseJumpTime + jumpBuffer[(int)currentDifficulty];
            currentJumpTime = maxJumpTime;
            currentItem = 0;
            currentTime = 0;
            currentStageParTime = sceneInfo.ParTime;
            UIReset();
        }
        if (SkyboxController.Instance != null)
        {
            SkyboxController.Instance.CheckAndUpdateSkybox();
        }

    }

    // 스테이지 선택 모드(M5) 진입점. 난이도 런과 무관하게 특정 스테이지 하나만 로드.
    // HP/점프 여유는 Normal 난이도 기준으로 고정(별 등급으로 실력을 가리기 때문에 난이도 선택은 별도로 두지 않음).
    public void LoadSingleStage(int stageNumberToLoad)
    {
        runMode = RunMode.StageSelect;
        currentDifficulty = Difficulty.Normal;
        multiply = 3;
        maxHP = multiply;
        currentHP = maxHP;
        totalRunTime = 0f;

        SceneManager.LoadScene("Stage_" + stageNumberToLoad.ToString());
    }

    private int CalculateStars()
    {
        float jumpEfficiency = maxJumpTime > 0 ? (float)currentJumpTime / maxJumpTime : 1f;
        bool jumpGood = jumpEfficiency >= 0.5f;
        bool timeGood = currentTime <= currentStageParTime;

        if (jumpGood && timeGood) return 3;
        if (jumpGood || timeGood) return 2;
        return 1;
    }

    public void GetItem()
    {
        currentItem++;
    }

    public bool TryJump()
    {
        if (currentJumpTime > 0)
        {
            currentJumpTime--;
            return true;
        }
        return false;
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
    }

    public void MainMenuButtonClick()
    {
        SceneManager.LoadScene("Main");
    }

    public bool IsStageClearable()
    {
        return currentItem == maxItem;
    }

    public void LoadNextStage()
    {
        StopTimer();

        if (runMode == RunMode.StageSelect)
        {
            if (PlayerDataManager.Instance != null)
            {
                int stars = CalculateStars();
                PlayerDataManager.Instance.RegisterStageClear(stageNumber, stars);
            }
            SceneManager.LoadScene("StageSelect");
            return;
        }

        currentStageIndex++;

        int[] stages = GetCurrentStageList();

        if (currentStageIndex >= stages.Length)
        {
            if (PlayerDataManager.Instance != null)
            {
                PlayerDataManager.Instance.RegisterDifficultyClear(currentDifficulty, totalRunTime);
            }
            SceneManager.LoadScene("Clear");
        }
        else
        {
            SceneManager.LoadScene("Stage_" + stages[currentStageIndex].ToString());
        }
    }

    public void OnPlayerDead()
    {
        StopTimer();
        UIReset();

        // 스테이지 모드(M5)는 별 등급으로 실력을 가리는 방식이라 HP 소모 없이 즉시 같은 스테이지를 재시도.
        if (runMode == RunMode.StageSelect)
        {
            SceneManager.LoadScene("Stage_" + stageNumber);
            return;
        }

        currentHP--;

        if (currentHP <= 0)
        {
            SceneManager.LoadScene("Dead");
        }
        else
        {
            int[] stages = GetCurrentStageList();
            SceneManager.LoadScene("Stage_" + stages[currentStageIndex].ToString());
        }
    }

    public void StartTimer()
    {
        elapsedTime = 0f;
        isTimerRunning = true;
    }

    public void StopTimer()
    {
        isTimerRunning = false;
    }

    void Update()
    {
        if (isTimerRunning)
        {
            elapsedTime += Time.deltaTime;
            totalRunTime += Time.deltaTime;
            currentTime = Mathf.FloorToInt(elapsedTime);
            if (HUDController.Instance != null)
                HUDController.Instance.UpdateTime();
            if (currentTime >= maxTime)
            {
                OnPlayerDead();
            }
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        if (SkyboxController.Instance != null)
        {
            SkyboxController.Instance.CheckAndUpdateSkybox();
        }
    }

    private void UIReset()
    {
        if (HUDController.Instance != null)
        {
            HUDController.Instance.UIReset();
        }
    }
}