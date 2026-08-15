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
