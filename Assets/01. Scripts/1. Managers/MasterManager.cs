using UnityEngine;

public class MasterManager : MonoBehaviour
{
    public static MasterManager Instance { get; private set; }
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            // 프리팹에서 팝업 캔버스가 꺼져 있으면 Awake/구독이 안 돈다. 켠 뒤 Start에서 다시 숨긴다.
            AchievementPopupUI popup = GetComponentInChildren<AchievementPopupUI>(true);
            if (popup != null && !popup.gameObject.activeSelf)
                popup.gameObject.SetActive(true);
        }
        else
        {
            // Destroy는 프레임 끝에 실행되므로, 그 전에 꺼 두면
            // 복제 AchievementPopupCanvas의 OnEnable/구독과 RectTransform 인스펙터 예외를 막는다.
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }
}
