using UnityEngine;

// 모바일 플랫폼(또는 터치 지원 기기)에서만 자식 UI를 표시. 모바일 조작 UI의 최상위 부모에 부착할 것.
public class MobileControlsVisibility : MonoBehaviour
{
    void Awake()
    {
        bool showMobileControls = Application.isMobilePlatform || Input.touchSupported;
        gameObject.SetActive(showMobileControls);
    }
}
