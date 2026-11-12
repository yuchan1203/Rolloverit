using System;
using System.Collections;
using UnityEngine;

public partial class CloudSaveService : MonoBehaviour
{
    public const string PrefsAccess = "roi2.auth.accessToken";
    public const string PrefsRefresh = "roi2.auth.refreshToken";
    public const string PrefsExpires = "roi2.auth.expiresUnix";
    public const string PrefsEmail = "roi2.auth.email";
    public const string PrefsRemember = "roi2.auth.remember";

    public static CloudSaveService Instance { get; private set; }

    public event Action OnStatusChanged;

    public bool IsLoggedIn => session != null && !string.IsNullOrEmpty(session.AccessToken);
    public string SignedInEmail => session != null ? session.Email : string.Empty;
    public string StatusMessage { get; private set; } = string.Empty;
    public bool UsingMockBackend { get; private set; }
    public bool RememberLogin { get; private set; }

    private ICloudSaveBackend backend;
    private CloudSession session;
    private bool applyingRemote;
    private bool uploading;
    private bool uploadQueued;
    private bool restoring;
    private bool syncInFlight;
    private bool cloudBaselineResolved;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;
        new GameObject("CloudSaveService").AddComponent<CloudSaveService>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        backend = CreateBackend();
        UsingMockBackend = backend is MockCloudSaveBackend;
        if (UsingMockBackend)
            StatusMessage = "목 클라우드입니다. bluepixel URL/키가 아직 없습니다";
    }

    private IEnumerator Start()
    {
        if (!Application.isPlaying) yield break;
        yield return RestoreSessionAndSync();
    }

    public static ICloudSaveBackend CreateBackend()
    {
        SupabaseConfig config = Resources.Load<SupabaseConfig>("Settings/SupabaseConfig");
        if (config != null && config.HasCredentials)
            return new SupabaseCloudSaveBackend(config);
        return new MockCloudSaveBackend();
    }

    public void SetStatus(string message)
    {
        StatusMessage = message ?? string.Empty;
        OnStatusChanged?.Invoke();
    }

    public IEnumerator Login(string email, string password, bool rememberLogin = false)
    {
        bool done = false;
        bool ok = false;
        CloudSession next = null;
        string error = null;
        yield return backend.Login(email, password, (success, value, message) =>
        {
            ok = success;
            next = value;
            error = message;
            done = true;
        });
        while (!done) yield return null;

        if (!ok || next == null)
        {
            SetStatus(string.IsNullOrEmpty(error) ? "이메일 또는 비밀번호가 올바르지 않습니다" : error);
            yield break;
        }

        StoreSession(next, rememberLogin);
        SetStatus("로그인했습니다");
        cloudBaselineResolved = false;
        yield return SyncNow();
    }

    public IEnumerator Logout()
    {
        string token = session != null ? session.AccessToken : null;
        ClearSession();
        if (!string.IsNullOrEmpty(token))
            yield return backend.Logout(token);
        SetStatus("로그아웃했습니다. 이 기기 진행은 남아 있습니다");
    }

    public void NotifyLocalProgressSaved()
    {
        if (!Application.isPlaying || applyingRemote || !IsLoggedIn) return;
        SaveData data = PlayerDataManager.Instance != null ? PlayerDataManager.Instance.Data : null;
        if (SaveProgressRules.IsDefaultProgress(data)) return;
        QueueUpload();
    }

    public IEnumerator SyncNow()
    {
        if (!IsLoggedIn || syncInFlight || uploading) yield break;

        syncInFlight = true;
        cloudBaselineResolved = false;
        yield return SyncNowInternal(allowAuthRetry: true);
        syncInFlight = false;
        TryStartUpload();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
