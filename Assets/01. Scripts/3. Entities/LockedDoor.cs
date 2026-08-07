using UnityEngine;

// "Door" 태그가 붙은 트리거 콜라이더에 부착. PlayerBall.OnTriggerEnter가 TryOpen을 호출함.
// 열쇠가 있으면 통과(문 오브젝트 비활성화), 없으면 사망 처리 (Finish/Fire 트리거와 동일한 언어).
public class LockedDoor : MonoBehaviour
{
    [SerializeField] private string requiredKeyId = "key_1";
    [SerializeField] private bool consumeKeyOnOpen = true;

    // 같은 모듈을 한 스테이지에 두 번 이상 쓸 때 StageBuilder가 슬롯별로 호출해 ID 충돌을 막음.
    public void SetIdPrefix(string prefix)
    {
        requiredKeyId = prefix + requiredKeyId;
    }

    public void TryOpen(PlayerBall player)
    {
        if (player.HasKey(requiredKeyId))
        {
            if (consumeKeyOnOpen) player.ConsumeKey(requiredKeyId);
            if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();
            gameObject.SetActive(false);
        }
        else
        {
            player.Die();
        }
    }
}
