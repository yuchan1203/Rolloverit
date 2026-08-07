using UnityEngine;

// "Key" 태그가 붙은 트리거 콜라이더에 부착. keyId가 같은 LockedDoor만 열 수 있음.
public class Key : MonoBehaviour
{
    [SerializeField] private string keyId = "key_1";

    // 같은 모듈을 한 스테이지에 두 번 이상 쓸 때 StageBuilder가 슬롯별로 호출해 ID 충돌을 막음.
    public void SetIdPrefix(string prefix)
    {
        keyId = prefix + keyId;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerBall player = other.GetComponent<PlayerBall>();
        if (player == null) return;

        player.AddKey(keyId);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayItemSound();
        gameObject.SetActive(false);
    }
}
