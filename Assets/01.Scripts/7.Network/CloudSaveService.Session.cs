using System;
using System.Collections;
using UnityEngine;

public partial class CloudSaveService : MonoBehaviour
{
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

}
