using UnityEngine;

public class SkyboxController : MonoBehaviour
{
    public static SkyboxController Instance { get; private set; }

    [Header("--- 난이도별 스카이박스 머티리얼 ---")]
    [SerializeField] private Material practiceSkybox;  // 연습
    [SerializeField] private Material easySkybox;      // 쉬움
    [SerializeField] private Material normalSkybox;    // 보통
    [SerializeField] private Material hardSkybox;      // 어려움
    [SerializeField] private Material hardcoreSkybox;  // 하드코어
    [SerializeField] private Material defaltSkybox;  // 나머지

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 씬이 바뀌어도 파괴되지 않음
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    // GameManager가 씬을 로드할 때마다 호출하는 메서드
    public void CheckAndUpdateSkybox()
    {
        if (GameManager.Instance == null) return;

        int stageNumber = GameManager.Instance.StageNumber;

        Material targetSkybox = null;

        if (stageNumber == 22) targetSkybox = hardcoreSkybox;
        else if (stageNumber < 1 || stageNumber > 20) targetSkybox = defaltSkybox; 
        else
        {
            GameManager.Difficulty difficulty = GameManager.Instance.currentDifficulty;

            switch (difficulty)
            {
                case GameManager.Difficulty.Practice: targetSkybox = practiceSkybox; break;
                case GameManager.Difficulty.Easy: targetSkybox = easySkybox; break;
                case GameManager.Difficulty.Normal: targetSkybox = normalSkybox; break;
                case GameManager.Difficulty.Hard: targetSkybox = hardSkybox; break;
                case GameManager.Difficulty.Hardcore: targetSkybox = hardcoreSkybox; break;
            }
        }

        if (targetSkybox != null && RenderSettings.skybox != targetSkybox)
        {
            RenderSettings.skybox = targetSkybox;
            DynamicGI.UpdateEnvironment();
        }

    }

}