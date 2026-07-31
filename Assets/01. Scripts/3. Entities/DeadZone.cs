using UnityEngine;

public class DeadZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        AudioManager.Instance?.PlayDeadSound();
        GameManager.Instance?.OnPlayerDead();
    }
}
