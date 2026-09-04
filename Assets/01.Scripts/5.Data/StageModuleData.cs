using UnityEngine;

// 모듈 1개의 메타데이터. 실제 지형/장식은 prefab에 연결된 프리팹(StageModule 컴포넌트 보유)이 담당함.
// itemCount는 프리팹 안의 Item 컴포넌트 수를 StageBuilder가 조립 시점에 자동으로 세므로 여기 저장하지 않음.
[CreateAssetMenu(fileName = "Module", menuName = "Roll Over It/Stage Module Data")]
public class StageModuleData : ScriptableObject
{
    public int moduleId;
    public string displayName;
    public StageModuleCategory category;
    [Range(1, 5)] public int difficultyRating = 1;

    [Header("이 모듈을 통과하는 데 권장되는 점프 횟수 (스테이지 점프 예산 계산에 합산됨)")]
    [Min(0)] public int recommendedJumps;

    [Header("StageModule 컴포넌트가 붙은 모듈 프리팹 (에디터에서 제작 후 연결)")]
    public GameObject prefab;
}
