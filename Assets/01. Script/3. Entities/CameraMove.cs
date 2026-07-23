using UnityEngine;

public class CameraMove : MonoBehaviour
{
    Transform playerTransform;
    Vector3 Offset;
    int stageNumber;

    void Start()
    {
        if (SceneInformation.Instance == null) return;

        stageNumber = SceneInformation.Instance.StageNumber;

        if (stageNumber >= 1 && stageNumber <= 20)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null) return;

            playerTransform = player.transform;

            // [수정] 스테이지별 카메라 위치를 무시하고 무조건 Y+3, Z-5 위치로 오프셋 고정
            Offset = new Vector3(0f, 3f, -5f);
        }
    }

    void LateUpdate()
    {
        if (stageNumber >= 1 && stageNumber <= 20 && playerTransform != null)
        {
            // 플레이어 위치에 고정된 오프셋(0, 3, -5)이 더해져 이동합니다.
            transform.position = playerTransform.position + Offset;
        }
    }
}