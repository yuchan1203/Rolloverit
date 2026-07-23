using UnityEngine;
using UnityEngine.SceneManagement; // 씬 관리를 위해 필수 추가!
using static GameManager;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("--- Audio Sources ---")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("--- Audio Clips ---")]
    public AudioClip[] stageBgmSounds;
    public AudioClip defaultBgmSound;

    public AudioClip deadSound;
    public AudioClip nextStageSound;
    public AudioClip itemSound;
    public AudioClip jumpSound;
    public AudioClip notimeSound;
    public AudioClip superjumpSound;
    public AudioClip clickSound;

    public GameManager.Difficulty currentDifficulty;
    int stage;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateAndPlayBGM();
    }

    public void UpdateAndPlayBGM()
    {
        if (bgmSource == null) return;

        // 1. 현재 싱글톤 객체들로부터 최신 정보 가져오기
        if (GameManager.Instance != null)
        {
            currentDifficulty = GameManager.Instance.currentDifficulty;
        }

        if (SceneInformation.Instance != null)
        {
            stage = SceneInformation.Instance.StageNumber;
        }

        // 2. 스테이지에 맞는 배경음악(AudioClip) 결정하기
        AudioClip targetClip = defaultBgmSound;

        if (stage == 0)
        {
            targetClip = stageBgmSounds[0];
            bgmSource.pitch = 1.0f;
        }
        else if (stage == 21)
        {
            targetClip = stageBgmSounds[2];
            bgmSource.pitch = 1.0f;
        }
        else if (stage == 22)
        {
            targetClip = stageBgmSounds[3];
            bgmSource.pitch = 1.0f;
        }
        else
        {
            targetClip = stageBgmSounds[1];
            
            switch (currentDifficulty)
            {
                case GameManager.Difficulty.Practice:
                    bgmSource.pitch = 0.8f;
                    break;
                case GameManager.Difficulty.Easy:
                    bgmSource.pitch = 0.9f;
                    break;
                case GameManager.Difficulty.Normal:
                    bgmSource.pitch = 1.0f;
                    break;
                case GameManager.Difficulty.Hard:
                    bgmSource.pitch = 1.1f;
                    break;
                case GameManager.Difficulty.Hardcore:
                    bgmSource.pitch = 1.2f;
                    break;
                default:
                    Debug.LogWarning("Unknown difficulty level. Setting pitch to default.");
                    bgmSource.pitch = 1.0f;
                    break;
            }
        }

        if (bgmSource.clip != targetClip)
        {
            bgmSource.clip = targetClip;
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip);
    }

    public void PlayDeadSound() { PlaySFX(deadSound); }
    public void PlayItemSound() { PlaySFX(itemSound); }
    public void PlayNextStageSound() { PlaySFX(nextStageSound); }
    public void PlayJumpSound() { PlaySFX(jumpSound); }
    public void PlayNotimeSound() { PlaySFX(notimeSound); }
    public void PlaySuperjumpSound() { PlaySFX(superjumpSound); }
    public void PlayClickSound() { PlaySFX(clickSound); }

}
