using System;
using System.Collections;
using UnityEngine;

public class CloudSaveService : MonoBehaviour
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

    private IEnumerator SyncNowInternal(bool allowAuthRetry)
    {
        if (!IsLoggedIn) yield break;
        yield return EnsureFreshToken(force: false);
        if (!IsLoggedIn) yield break;

        bool done = false;
        bool ok = false;
        CloudSaveRow row = null;
        string error = null;
        yield return backend.GetSave(CloudGameIds.RollOverIt2, session.AccessToken, (success, value, message) =>
        {
            ok = success;
            row = value;
            error = message;
            done = true;
        });
        while (!done) yield return null;

        if (!ok)
        {
            if (allowAuthRetry && error == "다시 로그인하세요")
            {
                yield return EnsureFreshToken(force: true);
                if (IsLoggedIn)
                    yield return SyncNowInternal(allowAuthRetry: false);
                yield break;
            }

            SetStatus(error);
            yield break;
        }

        SaveData local = PlayerDataManager.Instance != null ? PlayerDataManager.Instance.Data : null;
        CloudConflictDecision decision = CloudConflictResolver.Resolve(
            SaveProgressRules.IsDefaultProgress(local),
            local != null ? local.clientUpdatedAt : 0,
            row);

        switch (decision)
        {
            case CloudConflictDecision.ApplyCloud:
                uploadQueued = false;
                ApplyCloud(row);
                break;
            case CloudConflictDecision.UploadLocal:
                QueueUpload();
                break;
        }

        cloudBaselineResolved = true;
    }

    internal bool IsApplyingRemote => applyingRemote;

    private IEnumerator RestoreSessionAndSync()
    {
        if (restoring) yield break;
        restoring = true;
        LoadSessionFromPrefs();
        if (IsLoggedIn)
        {
            yield return EnsureFreshToken(force: false);
            if (IsLoggedIn)
            {
                SetStatus("로그인됨: " + SignedInEmail);
                yield return SyncNow();
            }
        }

        restoring = false;
        OnStatusChanged?.Invoke();
    }

    private IEnumerator EnsureFreshToken(bool force)
    {
        if (!IsLoggedIn) yield break;
        long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        if (!force && session.ExpiresAtUnixSeconds - 60 > now) yield break;
        if (string.IsNullOrEmpty(session.RefreshToken))
        {
            ClearSession();
            SetStatus("다시 로그인하세요");
            yield break;
        }

        bool done = false;
        bool ok = false;
        CloudSession next = null;
        string error = null;
        yield return backend.Refresh(session.RefreshToken, (success, value, message) =>
        {
            ok = success;
            next = value;
            error = message;
            done = true;
        });
        while (!done) yield return null;

        if (!ok || next == null)
        {
            ClearSession();
            SetStatus(string.IsNullOrEmpty(error) ? "다시 로그인하세요" : error);
            yield break;
        }

        StoreSession(next, RememberLogin);
    }

    private void QueueUpload()
    {
        uploadQueued = true;
        TryStartUpload();
    }

    private void TryStartUpload()
    {
        if (CloudTransferRules.CanStartUpload(
                cloudBaselineResolved,
                syncInFlight,
                uploading,
                uploadQueued,
                IsLoggedIn,
                gameObject.activeInHierarchy))
        {
            StartCoroutine(UploadLoop());
        }
    }

    private IEnumerator UploadLoop()
    {
        uploading = true;
        bool keepQueuedForLater = false;
        while (uploadQueued)
        {
            uploadQueued = false;

            PlayerDataManager data = PlayerDataManager.Instance;
            if (data == null || data.Data == null) break;
            string json = JsonUtility.ToJson(data.Data);

            bool uploaded = false;
            long updatedAt = 0;
            for (int attempt = 0; attempt < 2; attempt++)
            {
                yield return EnsureFreshToken(force: attempt > 0);
                if (!IsLoggedIn) break;

                bool done = false;
                bool ok = false;
                string error = null;
                yield return backend.Upsert(CloudGameIds.RollOverIt2, session.AccessToken, json, (success, value, message) =>
                {
                    ok = success;
                    updatedAt = value;
                    error = message;
                    done = true;
                });
                while (!done) yield return null;

                if (ok)
                {
                    uploaded = true;
                    break;
                }

                if (CloudTransferRules.ShouldRetryAuthentication(attempt, error))
                {
                    continue;
                }

                SetStatus(error);
                if (error == CloudTransferRules.ReauthenticationMessage)
                {
                    ClearSession();
                }
                else
                {
                    keepQueuedForLater = IsLoggedIn;
                }
                break;
            }

            if (!uploaded) break;
            data.ApplyCloudTimestamp(updatedAt);
        }

        uploadQueued |= keepQueuedForLater;
        uploading = false;
    }

    private void ApplyCloud(CloudSaveRow row)
    {
        if (row == null || string.IsNullOrEmpty(row.SaveJson)) return;
        PlayerDataManager data = PlayerDataManager.Instance;
        if (data == null) return;

        applyingRemote = true;
        try
        {
            if (!data.TryApplyCloudJson(row.SaveJson, row.UpdatedAtUnixMs, out string error))
                SetStatus(string.IsNullOrEmpty(error) ? "클라우드에 연결하지 못했습니다" : error);
        }
        finally
        {
            applyingRemote = false;
        }
    }

    private void StoreSession(CloudSession next, bool rememberLogin)
    {
        session = next;
        RememberLogin = rememberLogin;
        ClearPersistedSession();
        if (rememberLogin)
        {
            PlayerPrefs.SetString(PrefsAccess, next.AccessToken ?? string.Empty);
            PlayerPrefs.SetString(PrefsRefresh, next.RefreshToken ?? string.Empty);
            PlayerPrefs.SetString(PrefsExpires, next.ExpiresAtUnixSeconds.ToString());
            PlayerPrefs.SetString(PrefsEmail, next.Email ?? string.Empty);
            PlayerPrefs.SetInt(PrefsRemember, 1);
        }

        PlayerPrefs.Save();
        OnStatusChanged?.Invoke();
    }

    private void LoadSessionFromPrefs()
    {
        RememberLogin = PlayerPrefs.GetInt(PrefsRemember, 0) == 1;
        if (!RememberLogin)
        {
            session = null;
            ClearPersistedSession();
            PlayerPrefs.Save();
            return;
        }

        string access = PlayerPrefs.GetString(PrefsAccess, string.Empty);
        if (string.IsNullOrEmpty(access))
        {
            session = null;
            RememberLogin = false;
            ClearPersistedSession();
            PlayerPrefs.Save();
            return;
        }

        long.TryParse(PlayerPrefs.GetString(PrefsExpires, "0"), out long expires);
        session = new CloudSession
        {
            AccessToken = access,
            RefreshToken = PlayerPrefs.GetString(PrefsRefresh, string.Empty),
            ExpiresAtUnixSeconds = expires,
            Email = PlayerPrefs.GetString(PrefsEmail, string.Empty)
        };
    }

    private void ClearSession()
    {
        session = null;
        cloudBaselineResolved = false;
        uploadQueued = false;
        RememberLogin = false;
        ClearPersistedSession();
        PlayerPrefs.Save();
        OnStatusChanged?.Invoke();
    }

    private static void ClearPersistedSession()
    {
        PlayerPrefs.DeleteKey(PrefsAccess);
        PlayerPrefs.DeleteKey(PrefsRefresh);
        PlayerPrefs.DeleteKey(PrefsExpires);
        PlayerPrefs.DeleteKey(PrefsEmail);
        PlayerPrefs.DeleteKey(PrefsRemember);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}

public static class CloudTransferRules
{
    public const string ReauthenticationMessage = "다시 로그인하세요";

    public static bool CanStartUpload(
        bool cloudBaselineResolved,
        bool syncInFlight,
        bool uploading,
        bool uploadQueued,
        bool isLoggedIn,
        bool activeInHierarchy)
    {
        return cloudBaselineResolved && !syncInFlight && !uploading && uploadQueued &&
               isLoggedIn && activeInHierarchy;
    }

    public static bool ShouldRetryAuthentication(int completedAttempt, string userMessage)
    {
        return completedAttempt == 0 && userMessage == ReauthenticationMessage;
    }
}
