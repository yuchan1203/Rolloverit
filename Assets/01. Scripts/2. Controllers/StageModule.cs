using UnityEngine;

// 모든 모듈 프리팹의 루트에 부착. StageBuilder가 Entry/Exit 앵커를 기준으로 모듈을 이어붙임.
// Entry는 이전 모듈의 Exit와 맞춰지고, Exit는 다음 모듈의 시작점이 됨(마지막 모듈이면 FinishPoint 위치).
public class StageModule : MonoBehaviour
{
    [Header("이전 모듈의 Exit와 맞춰지는 진입 앵커")]
    [SerializeField] private Transform entry;

    [Header("다음 모듈의 Entry와 맞춰지는 진출 앵커 (마지막 모듈이면 FinishPoint 위치)")]
    [SerializeField] private Transform exit;

    public Transform Entry => entry;
    public Transform Exit => exit;
}
