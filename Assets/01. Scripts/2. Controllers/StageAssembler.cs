using UnityEngine;

// Stage.unity에 배치되는 런타임 조립기. GameManager.PendingStageNumber를 읽어
// StageCatalog에서 정의를 찾고 StageBuilder로 모듈을 이어붙인 뒤 GameManager를 세팅함.
public class StageAssembler : MonoBehaviour
{
    [Header("비워두면 Resources/StageData에서 자동으로 불러옴")]
    [SerializeField] private StageModuleLibrary library;
    [SerializeField] private StageCatalog catalog;

    [Header("마지막 모듈의 Exit 위치에 자동 배치되는 도착 지점")]
    [SerializeField] private GameObject finishPointPrefab;

    [SerializeField, Min(0f)] private float playerSpawnHeight = 2f;

    private const string LibraryResourcePath = "StageData/StageModuleLibrary";
    private const string CatalogResourcePath = "StageData/StageCatalog";

    private void Start()
    {
        BuildStage();
    }

    private void BuildStage()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("[StageAssembler] GameManager.Instance가 없습니다.");
            return;
        }

        StageModuleLibrary activeLibrary = library != null ? library : Resources.Load<StageModuleLibrary>(LibraryResourcePath);
        StageCatalog activeCatalog = catalog != null ? catalog : Resources.Load<StageCatalog>(CatalogResourcePath);

        int stageNumber = GameManager.Instance.PendingStageNumber;
        StageDefinition definition = activeCatalog != null ? activeCatalog.GetDefinition(stageNumber) : null;

        if (definition == null)
        {
            Debug.LogError($"[StageAssembler] Stage {stageNumber}에 대한 StageDefinition을 찾을 수 없습니다.");
            return;
        }

        StageBuilder.Result result = StageBuilder.Build(definition, activeLibrary, transform, InstantiateModule);
        if (!result.Success)
        {
            Debug.LogError($"[StageAssembler] 스테이지 조립 실패: {result.Error}");
            return;
        }

        PlacePlayer(result.EntryPoint);
        PlaceFinishPoint(result.ExitPoint);

        int jumpBudget = result.TotalRecommendedJumps + Mathf.Max(0, definition.jumpBudgetSlack);
        float starTime = definition.threeStarTimeOverride > 0f
            ? definition.threeStarTimeOverride
            : StageProgression.GetDefaultThreeStarTime(stageNumber);

        StageSetup setup = new StageSetup
        {
            StageNumber = stageNumber,
            MaxItem = result.TotalItems,
            BaseJumpTime = jumpBudget,
            StarTime = starTime
        };

        GameManager.Instance.SetupStage(setup);
        AudioManager.Instance?.UpdateAndPlayBGM();
    }

    private GameObject InstantiateModule(GameObject prefab, Transform parentTransform)
    {
        return Instantiate(prefab, parentTransform);
    }

    private void PlacePlayer(Vector3 entryPoint)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        player.transform.position = entryPoint + Vector3.up * playerSpawnHeight;
    }

    private void PlaceFinishPoint(Vector3 exitPoint)
    {
        if (finishPointPrefab == null)
        {
            Debug.LogWarning("[StageAssembler] finishPointPrefab이 연결되지 않았습니다.");
            return;
        }

        // 오래된 씬이나 잘못 저장된 YAML에서 GameObject 필드가 프리팹의 Transform을
        // 가리키는 경우, 제네릭 Instantiate<GameObject> 내부 캐스트가 실패할 수 있습니다.
        // Object 오버로드로 복제한 뒤 실제 반환 타입을 정규화해 두 참조 형태를 모두 처리합니다.
        UnityEngine.Object instance = UnityEngine.Object.Instantiate(
            (UnityEngine.Object)finishPointPrefab,
            transform);

        GameObject finish = instance as GameObject;
        if (finish == null && instance is Component component)
        {
            finish = component.gameObject;
        }

        if (finish == null)
        {
            Debug.LogError(
                $"[StageAssembler] finishPointPrefab 복제 결과가 GameObject/Component가 아닙니다: " +
                $"{instance?.GetType().FullName ?? "null"}");
            if (instance != null) Destroy(instance);
            return;
        }

        finish.transform.position = exitPoint;
    }
}
