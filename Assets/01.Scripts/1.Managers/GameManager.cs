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
    private EconomySettings economySettingsCache;
    private bool stageFinalized;
    private bool stageInputBlocked;

    private const string CatalogResourcePath = "StageData/StageCatalog";
    private const string EconomySettingsResourcePath = "Settings/EconomySettings";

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
    public bool IsStageInputBlocked => stageInputBlocked || stageFinalized;
    public StageClearResult LastStageClearResult { get; private set; }

    private StageCatalog Catalog => catalogCache != null ? catalogCache : (catalogCache = Resources.Load<StageCatalog>(CatalogResourcePath));
    private EconomySettings EconomySettings => economySettingsCache != null
        ? economySettingsCache
        : (economySettingsCache = Resources.Load<EconomySettings>(EconomySettingsResourcePath));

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
        stageFinalized = false;
        stageInputBlocked = false;
        LastStageClearResult = null;
        Time.timeScale = 1f;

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
        Time.timeScale = 1f;
        SceneManager.LoadScene(GameSceneNames.Stage);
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
        if (stageFinalized || stageInputBlocked) return;

        stageFinalized = true;
        StopTimer();

        int stars = StageProgression.CalculateStars(stageNumber, elapsedTime, currentStageStarTime);
        StageDefinition definition = Catalog != null ? Catalog.GetDefinition(stageNumber) : null;
        bool isFirstClear = PlayerDataManager.Instance == null || PlayerDataManager.Instance.GetStageStars(stageNumber) == 0;
        int earnedGold = StageRewardCalculator.Calculate(definition, EconomySettings, stars, isFirstClear);
        int firstClearBonus = definition != null
            ? Mathf.Max(0, definition.firstClearBonus)
            : StageRewardCalculator.DefaultFirstClearBonus;

        LastStageClearResult = PlayerDataManager.Instance?.CommitStageClear(
            stageNumber, stars, elapsedTime, earnedGold, isFirstClear, firstClearBonus);

        Time.timeScale = 1f;
        SceneManager.LoadScene(GameSceneNames.Clear);
    }

    public void LoadNextStage()
    {
        CompleteStage();
    }

    public void OnPlayerDead()
    {
        if (stageFinalized || stageInputBlocked) return;
        StopTimer();

        // pendingStageNumber는 이번 스테이지를 불러올 때 이미 설정돼 있으므로 그대로 재조립됨.
        Time.timeScale = 1f;
        SceneManager.LoadScene(GameSceneNames.Stage);
    }

    public void StartTimer()
    {
        if (isTimerRunning || IsStageInputBlocked) return;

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
        Time.timeScale = 1f;
        SceneManager.LoadScene(GameSceneNames.Main);
    }

    public void ReturnToStageSelect()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(GameSceneNames.StageSelect);
    }

    public void AbandonStage()
    {
        if (stageFinalized) return;

        stageFinalized = true;
        stageInputBlocked = true;
        StopTimer();
        LastStageClearResult = null;
        Time.timeScale = 1f;
        SceneManager.LoadScene(GameSceneNames.StageSelect);
    }

    public void SetStageInputBlocked(bool blocked)
    {
        if (stageFinalized) return;
        stageInputBlocked = blocked;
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
