using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private int stageNumber;
    private int maxItem;
    private int currentItem;
    private int maxJumpTime;
    private int currentJumpTime;
    private float elapsedTime;
    private bool isTimerRunning;
    private float currentStageStarTime;

    public int StageNumber => stageNumber;
    public int MaxItem => maxItem;
    public int CurrentItem => currentItem;
    public int MaxJumpTime => maxJumpTime;
    public int CurrentJumpTime => currentJumpTime;
    public int CurrentTime => Mathf.FloorToInt(elapsedTime);
    public float ElapsedTime => elapsedTime;
    public float CurrentStageStarTime => currentStageStarTime;
    public bool IsTimerRunning => isTimerRunning;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetupStage(SceneInformation sceneInfo)
    {
        if (sceneInfo == null) return;

        stageNumber = sceneInfo.StageNumber;
        maxItem = sceneInfo.MaxItem;
        maxJumpTime = Mathf.Max(0, sceneInfo.BaseJumpTime);
        currentJumpTime = maxJumpTime;
        currentItem = 0;
        elapsedTime = 0f;
        isTimerRunning = false;
        currentStageStarTime = sceneInfo.StarTime;

        if (!StageProgression.IsValidStage(stageNumber))
        {
            Debug.LogError($"[GameManager] 유효하지 않은 스테이지 번호입니다: {stageNumber}");
        }

        HUDController.Instance?.UIReset();
        SkyboxController.Instance?.CheckAndUpdateSkybox();
    }

    public bool LoadStage(int stageNumberToLoad)
    {
        if (!StageProgression.IsValidStage(stageNumberToLoad))
        {
            Debug.LogError($"[GameManager] 스테이지 번호는 1~{StageProgression.TotalStages} 범위여야 합니다.");
            return false;
        }

        string sceneName = StageProgression.GetSceneName(stageNumberToLoad);
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogWarning($"[GameManager] '{sceneName}' 씬이 아직 없거나 Build Settings에 등록되지 않았습니다.");
            return false;
        }

        SceneManager.LoadScene(sceneName);
        return true;
    }

    // 기존 UI와의 연결을 안전하게 유지하는 호환 진입점입니다.
    public void LoadSingleStage(int stageNumberToLoad)
    {
        LoadStage(stageNumberToLoad);
    }

    public void GetItem()
    {
        currentItem++;
    }

    public bool TryJump()
    {
        if (currentJumpTime <= 0) return false;

        currentJumpTime--;
        return true;
    }

    public bool IsStageClearable()
    {
        return currentItem >= maxItem;
    }

    public void CompleteStage()
    {
        StopTimer();

        int stars = StageProgression.CalculateStars(stageNumber, elapsedTime, currentStageStarTime);
        PlayerDataManager.Instance?.RegisterStageClear(stageNumber, stars, elapsedTime);

        if (stageNumber >= StageProgression.TotalStages)
        {
            SceneManager.LoadScene("Clear");
            return;
        }

        // 다음 씬이 아직 제작되지 않았다면 선택 화면으로 돌아가므로 Stage 1만 있는 동안에도 안전합니다.
        if (!LoadStage(stageNumber + 1))
        {
            SceneManager.LoadScene("StageSelect");
        }
    }

    public void LoadNextStage()
    {
        CompleteStage();
    }

    public void OnPlayerDead()
    {
        StopTimer();

        string activeSceneName = SceneManager.GetActiveScene().name;
        if (StageProgression.TryGetStageNumber(activeSceneName, out _))
        {
            SceneManager.LoadScene(activeSceneName);
        }
        else if (StageProgression.IsValidStage(stageNumber))
        {
            LoadStage(stageNumber);
        }
    }

    public void StartTimer()
    {
        if (isTimerRunning) return;

        elapsedTime = 0f;
        isTimerRunning = true;
        HUDController.Instance?.UpdateTime();
    }

    public void StopTimer()
    {
        isTimerRunning = false;
    }

    public void MainMenuButtonClick()
    {
        SceneManager.LoadScene("Main");
    }

    private void Update()
    {
        if (!isTimerRunning) return;

        elapsedTime += Time.deltaTime;
        HUDController.Instance?.UpdateTime();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
