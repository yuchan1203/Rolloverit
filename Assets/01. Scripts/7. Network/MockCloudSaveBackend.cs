using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// §5가 비어 있을 때 쓰는 인메모리 백엔드. 사용자별 행을 나눈다.
/// </summary>
public sealed class MockCloudSaveBackend : ICloudSaveBackend
{
    private const string WrongPassword = "wrong";
    private static readonly Dictionary<string, MockRow> Rows = new Dictionary<string, MockRow>();

    private sealed class MockRow
    {
        public string SaveJson;
        public long UpdatedAtUnixMs;
    }

    public IEnumerator Login(string email, string password, CloudOpCallback<CloudSession> done)
    {
        yield return null;
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || password == WrongPassword)
        {
            done(false, null, "이메일 또는 비밀번호가 올바르지 않습니다");
            yield break;
        }

        done(true, MakeSession(email.Trim()), null);
    }

    public IEnumerator Refresh(string refreshToken, CloudOpCallback<CloudSession> done)
    {
        yield return null;
        if (string.IsNullOrWhiteSpace(refreshToken) || !refreshToken.StartsWith("mock-refresh:", StringComparison.Ordinal))
        {
            done(false, null, "다시 로그인하세요");
            yield break;
        }

        string email = refreshToken.Substring("mock-refresh:".Length);
        done(true, MakeSession(email), null);
    }

    public IEnumerator GetSave(string gameId, string accessToken, CloudOpCallback<CloudSaveRow> done)
    {
        yield return null;
        if (!TryUser(accessToken, out string user))
        {
            done(false, null, "다시 로그인하세요");
            yield break;
        }

        if (Rows.TryGetValue(Key(user, gameId), out MockRow row))
        {
            done(true, new CloudSaveRow { SaveJson = row.SaveJson, UpdatedAtUnixMs = row.UpdatedAtUnixMs }, null);
            yield break;
        }

        done(true, null, null);
    }

    public IEnumerator Upsert(string gameId, string accessToken, string saveJson, CloudOpCallback<long> done)
    {
        yield return null;
        if (!TryUser(accessToken, out string user))
        {
            done(false, 0, "다시 로그인하세요");
            yield break;
        }

        long now = SaveProgressRules.NowUtcMs();
        Rows[Key(user, gameId)] = new MockRow { SaveJson = saveJson, UpdatedAtUnixMs = now };
        done(true, now, null);
    }

    public IEnumerator Logout(string accessToken)
    {
        yield return null;
    }

    public static void ClearStoreForTests()
    {
        Rows.Clear();
    }

    private static CloudSession MakeSession(string email)
    {
        return new CloudSession
        {
            AccessToken = "mock-access:" + email,
            RefreshToken = "mock-refresh:" + email,
            ExpiresAtUnixSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 3600,
            Email = email
        };
    }

    private static bool TryUser(string accessToken, out string user)
    {
        user = null;
        if (string.IsNullOrEmpty(accessToken) || !accessToken.StartsWith("mock-access:", StringComparison.Ordinal))
            return false;
        user = accessToken.Substring("mock-access:".Length);
        return user.Length > 0;
    }

    private static string Key(string user, string gameId)
    {
        return user + "\n" + gameId;
    }
}
