using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("챕터 BGM (10개 스테이지 단위)")]
    public AudioClip[] stageBgmSounds;
    public AudioClip defaultBgmSound;

    [Header("SFX")]
    public AudioClip deadSound;
    public AudioClip nextStageSound;
    public AudioClip itemSound;
    public AudioClip jumpSound;
    public AudioClip superjumpSound;
    public AudioClip clickSound;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateAndPlayBGM(scene.name);
    }

    public void UpdateAndPlayBGM()
    {
        UpdateAndPlayBGM(SceneManager.GetActiveScene().name);
    }

    private void UpdateAndPlayBGM(string sceneName)
    {
        if (bgmSource == null) return;

        AudioClip targetClip = defaultBgmSound;
        int stageNumber = GameManager.Instance != null ? GameManager.Instance.StageNumber : 0;
        if (sceneName == GameSceneNames.Stage
            && StageProgression.IsValidStage(stageNumber)
            && stageBgmSounds != null
            && stageBgmSounds.Length > 0)
        {
            int chapterIndex = Mathf.Clamp(
                (stageNumber - 1) / StageProgression.StagesPerTimeTier,
                0,
                stageBgmSounds.Length - 1);
            targetClip = stageBgmSounds[chapterIndex];
        }

        bgmSource.pitch = 1f;
        if (bgmSource.clip == targetClip) return;

        bgmSource.clip = targetClip;
        bgmSource.loop = true;
        if (targetClip != null) bgmSource.Play();
        else bgmSource.Stop();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null) sfxSource.PlayOneShot(clip);
    }

    public void PlayDeadSound() => PlaySFX(deadSound);
    public void PlayItemSound() => PlaySFX(itemSound);
    public void PlayNextStageSound() => PlaySFX(nextStageSound);
    public void PlayJumpSound() => PlaySFX(jumpSound);
    public void PlaySuperjumpSound() => PlaySFX(superjumpSound);
    public void PlayClickSound() => PlaySFX(clickSound);

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
