using UnityEngine;

// Player가 씬마다 새로 배치되는 오브젝트라 씬별로 참조를 연결할 필요 없이 "Player" 태그로 자동 탐색함.
// 이 스크립트를 점프 버튼에 붙이고, Button의 OnClick에 OnJumpButtonPressed를 연결할 것.
public class MobileJumpButton : MonoBehaviour
{
    private PlayerBall targetPlayer;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) targetPlayer = playerObj.GetComponent<PlayerBall>();
    }

    public void OnJumpButtonPressed()
    {
        if (targetPlayer != null) targetPlayer.RequestJump();
    }
}
