using UnityEngine;

public class SpecialPlatform : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        PlayerBall player = collision.gameObject.GetComponent<PlayerBall>();
        if (player != null) player.isSpecialState = true;
    }

    void OnCollisionExit(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        PlayerBall player = collision.gameObject.GetComponent<PlayerBall>();
        if (player != null) player.isSpecialState = false;
    }
}
