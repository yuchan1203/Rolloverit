using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum Difficulty { Practice, Easy, Normal, Hard, Hardcore }

    //[Header("--- 난이도 및 기본 설정 ---")]
    public Difficulty currentDifficulty;
    private int multiply;
    private int maxHP;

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
        currentDifficulty = (Difficulty)difficultyIndex;

        if (currentDifficulty == Difficulty.Practice) multiply = 4;
        else if (currentDifficulty == Difficulty.Easy) multiply = 3;
        else if (currentDifficulty == Difficulty.Normal) multiply = 3;
        else if (currentDifficulty == Difficulty.Hard) multiply = 2;
        else if (currentDifficulty == Difficulty.Hardcore) multiply = 1;

        maxHP = multiply;
        currentHP = maxHP;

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
            maxJumpTime = sceneInfo.BaseJumpTime * multiply;
            currentJumpTime = maxJumpTime;
            currentItem = 0;
            currentTime = 0;
            UIReset();
        }
        if (SkyboxController.Instance != null)
        {
            SkyboxController.Instance.CheckAndUpdateSkybox();
        }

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
        currentStageIndex++;

        int[] stages = GetCurrentStageList();

        if (currentStageIndex >= stages.Length)
        {
            SceneManager.LoadScene("Clear");
        }
        else
        {
            SceneManager.LoadScene("Stage_" + stages[currentStageIndex].ToString());
        }
    }

    public void OnPlayerDead()
    {
        currentHP--;
        StopTimer();
        UIReset();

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