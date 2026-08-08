using UnityEngine;

// 스테이지 1개 = 모듈 ID의 순서 목록. 예: moduleIds = [1, 3, 7] 이면
// 모듈 1번 뒤에 3번, 3번 뒤에 7번이 이어붙고 마지막 모듈 뒤에 FinishPoint가 자동으로 배치됨.
[CreateAssetMenu(fileName = "StageDefinition", menuName = "Roll Over It/Stage Definition")]
public class StageDefinition : ScriptableObject
{
    public int stageNumber;
    public int[] moduleIds;

    [Header("0이면 StageProgression의 10단위 구간 기본값(10/20/30/40/50초)을 사용")]
    [Min(0f)] public float threeStarTimeOverride;

    [Header("모듈 recommendedJumps 합계에 더할 여유 점프 수")]
    [Min(0)] public int jumpBudgetSlack = 2;

    [Header("클리어 보상")]
    [Min(0)] public int baseGoldReward = 10;
    [Min(0)] public int firstClearBonus = 10;
}
