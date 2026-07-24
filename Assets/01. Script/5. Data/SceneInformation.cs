using UnityEngine;

public class SceneInformation : MonoBehaviour
{
    public static SceneInformation Instance { get; private set; }

    [Header("--- 스테이지 고유 설정 (인스펙터 지정) ---")]
    [SerializeField] private int stageNumber;       // 현재 스테이지 번호
    [SerializeField] private int maxItem;         // 현재 스테이지의 총 아이템 수
    [SerializeField] private int baseJumpTime;      // 현재 스테이지의 기본 최대 점프 횟수
    [SerializeField] private float parTime = 30f;   // 스테이지 모드 3성 판정 기준 시간(초)

    // GameManager가 읽어갈 수 있도록 프로퍼티(Getter) 제공
    public int StageNumber => stageNumber;
    public int MaxItem => maxItem;
    public int BaseJumpTime => baseJumpTime;
    public float ParTime => parTime;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        // 씬이 시작되면 싱글톤인 GameManager에게 이 씬의 정보를 넘겨줍니다.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetupStage(this);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
