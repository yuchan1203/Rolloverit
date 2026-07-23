using UnityEngine;
using UnityEngine.SceneManagement;

public class DeadZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && SceneInformation.Instance != null)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayDeadSound();
            SceneManager.LoadScene("Stage_" + SceneInformation.Instance.StageNumber);
        }
    }
}
