using UnityEngine;

// 기획서(Docs/development_plan_v2.md M4) 제안 기본값: 이동보조형(분수 엘리베이터) 동작으로 구현.
// 일정 주기로 활성/비활성을 반복하며, 활성 상태에서 겹친 플레이어를 위로 밀어 올림.
// 타이밍 통과형(장애물) 동작을 원하면 OnTriggerStay에서 밀어올리는 대신 사망 처리로 바꾸면 됨.
public class WaterPillar : MonoBehaviour
{
    [Header("--- 물기둥 주기 설정 ---")]
    [SerializeField] private float activeDuration = 1.5f;
    [SerializeField] private float inactiveDuration = 1.5f;
    [SerializeField] private float pushForce = 40f;

    [Header("--- 비주얼(선택) ---")]
    [SerializeField] private GameObject visualEffect;

    private bool isActive = false;
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;
        float duration = isActive ? activeDuration : inactiveDuration;
        if (timer < duration) return;

        timer = 0f;
        isActive = !isActive;
        if (visualEffect != null) visualEffect.SetActive(isActive);
    }

    void OnTriggerStay(Collider other)
    {
        if (!isActive) return;
        if (!other.CompareTag("Player")) return;

        Rigidbody rb = other.attachedRigidbody;
        if (rb != null)
        {
            rb.AddForce(Vector3.up * pushForce, ForceMode.Force);
        }
    }
}
