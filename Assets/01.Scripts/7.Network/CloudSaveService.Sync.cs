using System;
using System.Collections;
using UnityEngine;

public partial class CloudSaveService : MonoBehaviour
{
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

}
