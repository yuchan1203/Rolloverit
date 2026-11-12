using UnityEngine;
using UnityEngine.Serialization;

public class SkyboxController : MonoBehaviour
{
    public static SkyboxController Instance { get; private set; }

    [Header("10개 스테이지 단위 챕터 스카이박스")]
    [FormerlySerializedAs("practiceSkybox")]
    [SerializeField] private Material chapter1Skybox;
    [FormerlySerializedAs("easySkybox")]
    [SerializeField] private Material chapter2Skybox;
    [FormerlySerializedAs("normalSkybox")]
    [SerializeField] private Material chapter3Skybox;
    [FormerlySerializedAs("hardSkybox")]
    [SerializeField] private Material chapter4Skybox;
    [FormerlySerializedAs("hardcoreSkybox")]
    [SerializeField] private Material chapter5Skybox;
    [FormerlySerializedAs("defaltSkybox")]
    [SerializeField] private Material defaultSkybox;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void CheckAndUpdateSkybox()
    {
        int stageNumber = GameManager.Instance != null ? GameManager.Instance.StageNumber : 0;
        Material targetSkybox = GetSkyboxForStage(stageNumber);

        if (targetSkybox != null && RenderSettings.skybox != targetSkybox)
        {
            RenderSettings.skybox = targetSkybox;
            DynamicGI.UpdateEnvironment();
        }
    }

    private Material GetSkyboxForStage(int stageNumber)
    {
        if (!StageProgression.IsValidStage(stageNumber)) return defaultSkybox;

        return ((stageNumber - 1) / StageProgression.StagesPerTimeTier) switch
        {
            0 => chapter1Skybox,
            1 => chapter2Skybox,
            2 => chapter3Skybox,
            3 => chapter4Skybox,
            _ => chapter5Skybox
        };
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
