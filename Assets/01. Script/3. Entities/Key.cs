using UnityEngine;

// "Key" 태그가 붙은 트리거 콜라이더에 부착. keyId가 같은 LockedDoor만 열 수 있음.
public class Key : MonoBehaviour
{
    [SerializeField] private string keyId = "key_1";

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
