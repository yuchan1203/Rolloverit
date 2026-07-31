using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class SceneInformation : MonoBehaviour
{
    public static SceneInformation Instance { get; private set; }

    [Header("스테이지 고유 설정")]
    [SerializeField] private int stageNumber = 1;
    [SerializeField, Min(0)] private int maxItem;
    [SerializeField, Min(0)] private int baseJumpTime = 1;

    [Header("0이면 스테이지 구간 기본값을 사용")]
    [FormerlySerializedAs("parTime")]
    [SerializeField, Min(0f)] private float threeStarTimeOverride;

    public int StageNumber => stageNumber;
    public int MaxItem => maxItem;
    public int BaseJumpTime => baseJumpTime;
    public float StarTime => threeStarTimeOverride > 0f
        ? threeStarTimeOverride
        : StageProgression.GetDefaultThreeStarTime(stageNumber);

    private void Awake()
    {
        if (!SyncStageNumberWithSceneName()) return;

        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (StageProgression.TryGetStageNumber(gameObject.scene.name, out _))
        {
            GameManager.Instance?.SetupStage(this);
        }
    }

    private void OnValidate()
    {
        SyncStageNumberWithSceneName();
        maxItem = Mathf.Max(0, maxItem);
        baseJumpTime = Mathf.Max(0, baseJumpTime);
        threeStarTimeOverride = Mathf.Max(0f, threeStarTimeOverride);
    }

    private bool SyncStageNumberWithSceneName()
    {
        string sceneName = gameObject.scene.IsValid()
            ? gameObject.scene.name
            : SceneManager.GetActiveScene().name;

        if (StageProgression.TryGetStageNumber(sceneName, out int parsedStageNumber))
        {
            stageNumber = parsedStageNumber;
            return true;
        }

        return false;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
