using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public sealed class SupabaseCloudSaveBackend : ICloudSaveBackend
{
    private const int TimeoutSeconds = 15;
    private readonly SupabaseConfig config;

    public SupabaseCloudSaveBackend(SupabaseConfig config)
    {
        this.config = config;
    }

    public IEnumerator Login(string email, string password, CloudOpCallback<CloudSession> done)
    {
        string body = JsonUtility.ToJson(new PasswordGrant { email = email, password = password });
        yield return SendAuth("grant_type=password", body, config.anonKey, done, mapInvalidAsLogin: true);
    }

    public IEnumerator Refresh(string refreshToken, CloudOpCallback<CloudSession> done)
    {
        string body = JsonUtility.ToJson(new RefreshGrant { refresh_token = refreshToken });
        yield return SendAuth("grant_type=refresh_token", body, config.anonKey, done, mapInvalidAsLogin: false);
    }

    public IEnumerator GetSave(string gameId, string accessToken, CloudOpCallback<CloudSaveRow> done)
    {
        string url = TrimUrl(config.projectUrl) + "/rest/v1/game_saves?select=*&game_id=eq." + UnityWebRequest.EscapeURL(gameId);
        using UnityWebRequest request = CreateRequest(url, "GET", null, accessToken);
        yield return request.SendWebRequest();
        if (!TryFinish(request, out string error, loginStyle: false))
        {
            done(false, null, error);
            yield break;
        }

        GameSaveDto[] rows = CloudJson.ParseArray<GameSaveDto>(request.downloadHandler.text);
        if (rows == null || rows.Length == 0)
        {
            done(true, null, null);
            yield break;
        }

        if (!CloudJson.TryParseUtcMs(rows[0].updated_at, out long updatedAt))
        {
            done(false, null, "클라우드에 연결하지 못했습니다");
            yield break;
        }

        done(true, new CloudSaveRow
        {
            SaveJson = JsonUtility.ToJson(rows[0].save_data),
            UpdatedAtUnixMs = updatedAt
        }, null);
    }

    public IEnumerator Upsert(string gameId, string accessToken, string saveJson, CloudOpCallback<long> done)
    {
        SaveData blob = JsonUtility.FromJson<SaveData>(saveJson);
        string body = JsonUtility.ToJson(new UpsertBody { game_id = gameId, save_data = blob });
        string url = TrimUrl(config.projectUrl) + "/rest/v1/game_saves?on_conflict=user_id,game_id";
        using UnityWebRequest request = CreateRequest(url, "POST", body, accessToken);
        request.SetRequestHeader("Prefer", "resolution=merge-duplicates,return=representation");
        yield return request.SendWebRequest();
        if (!TryFinish(request, out string error, loginStyle: false))
        {
            done(false, 0, error);
            yield break;
        }

        GameSaveDto[] rows = CloudJson.ParseArray<GameSaveDto>(request.downloadHandler.text);
        if (rows == null || rows.Length == 0 || !CloudJson.TryParseUtcMs(rows[0].updated_at, out long updatedAt))
        {
            done(false, 0, "클라우드에 저장하지 못했습니다");
            yield break;
        }

        done(true, updatedAt, null);
    }

    public IEnumerator Logout(string accessToken)
    {
        string url = TrimUrl(config.projectUrl) + "/auth/v1/logout";
        using UnityWebRequest request = CreateRequest(url, "POST", "{}", accessToken);
        yield return request.SendWebRequest();
    }

    private IEnumerator SendAuth(
        string grantQuery,
        string body,
        string bearer,
        CloudOpCallback<CloudSession> done,
        bool mapInvalidAsLogin)
    {
        string url = TrimUrl(config.projectUrl) + "/auth/v1/token?" + grantQuery;
        using UnityWebRequest request = CreateRequest(url, "POST", body, bearer);
        yield return request.SendWebRequest();
        if (!TryFinish(request, out string error, loginStyle: mapInvalidAsLogin))
        {
            done(false, null, error);
            yield break;
        }

        TokenResponse token = JsonUtility.FromJson<TokenResponse>(request.downloadHandler.text);
        if (token == null || string.IsNullOrEmpty(token.access_token))
        {
            done(false, null, mapInvalidAsLogin ? "이메일 또는 비밀번호가 올바르지 않습니다" : "다시 로그인하세요");
            yield break;
        }

        done(true, new CloudSession
        {
            AccessToken = token.access_token,
            RefreshToken = token.refresh_token,
            ExpiresAtUnixSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + Math.Max(60, token.expires_in),
            Email = token.user != null ? token.user.email : string.Empty
        }, null);
    }

    private UnityWebRequest CreateRequest(string url, string method, string body, string bearer)
    {
        UnityWebRequest request = new UnityWebRequest(url, method);
        request.downloadHandler = new DownloadHandlerBuffer();
        if (body != null)
            request.uploadHandler = new UploadHandlerRaw(CloudJson.Utf8(body));
        request.timeout = TimeoutSeconds;
        request.SetRequestHeader("apikey", config.anonKey);
        request.SetRequestHeader("Authorization", "Bearer " + bearer);
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("Accept", "application/json");
        return request;
    }

    private static bool TryFinish(UnityWebRequest request, out string userMessage, bool loginStyle)
    {
        userMessage = null;
        if (request.result == UnityWebRequest.Result.Success)
            return true;

        long code = request.responseCode;
        if (request.result == UnityWebRequest.Result.ConnectionError)
        {
            userMessage = "클라우드에 연결하지 못했습니다";
            return false;
        }

        if (request.result == UnityWebRequest.Result.ProtocolError && code == 0)
        {
            userMessage = "클라우드에 연결하지 못했습니다";
            return false;
        }

        if (request.error != null && request.error.IndexOf("timeout", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            userMessage = "클라우드 응답이 늦습니다. 로컬 진행은 저장됐습니다";
            return false;
        }

        if (code is 400 or 401 or 403 or 422)
        {
            userMessage = loginStyle ? "이메일 또는 비밀번호가 올바르지 않습니다" : "다시 로그인하세요";
            return false;
        }

        if (code >= 500)
        {
            userMessage = "클라우드에 저장하지 못했습니다";
            return false;
        }

        userMessage = "클라우드에 연결하지 못했습니다";
        return false;
    }

    private static string TrimUrl(string url)
    {
        return (url ?? string.Empty).Trim().TrimEnd('/');
    }

    [Serializable]
    private class PasswordGrant
    {
        public string email;
        public string password;
    }

    [Serializable]
    private class RefreshGrant
    {
        public string refresh_token;
    }

    [Serializable]
    private class TokenResponse
    {
        public string access_token;
        public string refresh_token;
        public int expires_in;
        public TokenUser user;
    }

    [Serializable]
    private class TokenUser
    {
        public string email;
    }

    [Serializable]
    private class UpsertBody
    {
        public string game_id;
        public SaveData save_data;
    }

    [Serializable]
    private class GameSaveDto
    {
        public SaveData save_data;
        public string updated_at;
    }
}
