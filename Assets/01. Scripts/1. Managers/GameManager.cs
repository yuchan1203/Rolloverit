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
    private int pendingStageNumber = 1;
    private StageCatalog catalogCache;

    private const string StageSceneName = "Stage";
    private const string CatalogResourcePath = "StageData/StageCatalog";

    public int StageNumber => stageNumber;
    public int PendingStageNumber => pendingStageNumber;
    public int MaxItem => maxItem;
    public int CurrentItem => currentItem;
    public int MaxJumpTime => maxJumpTime;
    public int CurrentJumpTime => currentJumpTime;
    public int CurrentTime => Mathf.FloorToInt(elapsedTime);
    public float ElapsedTime => elapsedTime;
    public float CurrentStageStarTime => currentStageStarTime;
    public bool IsTimerRunning => isTimerRunning;

    private StageCatalog Catalog => catalogCache != null ? catalogCache : (catalogCache = Resources.Load<StageCatalog>(CatalogResourcePath));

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

    public void SetupStage(StageSetup setup)
    {
        if (setup == null) return;

        stageNumber = setup.StageNumber;
        maxItem = setup.MaxItem;
        maxJumpTime = Mathf.Max(0, setup.BaseJumpTime);
        currentJumpTime = maxJumpTime;
        currentItem = 0;
        elapsedTime = 0f;
        isTimerRunning = false;
        currentStageStarTime = setup.StarTime;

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

        if (Catalog == null || !Catalog.HasDefinition(stageNumberToLoad))
        {
            Debug.LogWarning($"[GameManager] Stage {stageNumberToLoad}에 대한 StageDefinition이 아직 없습니다.");
            return false;
        }

        pendingStageNumber = stageNumberToLoad;
        SceneManager.LoadScene(StageSceneName);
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

        // 다음 스테이지의 StageDefinition이 아직 없다면 선택 화면으로 돌아갑니다.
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

        // pendingStageNumber는 이번 스테이지를 불러올 때 이미 설정돼 있으므로 그대로 재조립됨.
        SceneManager.LoadScene(StageSceneName);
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
