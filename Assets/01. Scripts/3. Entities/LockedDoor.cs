using UnityEngine;

// "Door" 태그가 붙은 트리거 콜라이더에 부착. PlayerBall.OnTriggerEnter가 TryOpen을 호출함.
// 열쇠가 있으면 통과(문 오브젝트 비활성화), 없으면 사망 처리 (Finish/Fire 트리거와 동일한 언어).
public class LockedDoor : MonoBehaviour
{
    [SerializeField] private string requiredKeyId = "key_1";
    [SerializeField] private bool consumeKeyOnOpen = true;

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
