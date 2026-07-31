using UnityEngine;

public class CameraMove : MonoBehaviour
{
    Transform playerTransform;
    Vector3 Offset;
    void Start()
    {
        if (SceneInformation.Instance == null) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        playerTransform = player.transform;

        // 모든 신규 스테이지가 공유하는 기본 카메라 오프셋
        Offset = new Vector3(0f, 3f, -5f);
    }

    void LateUpdate()
    {
        if (playerTransform != null)
        {
            // 플레이어 위치에 고정된 오프셋(0, 3, -5)이 더해져 이동합니다.
            transform.position = playerTransform.position + Offset;
        }
    }
}
