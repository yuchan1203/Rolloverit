using System.Collections;

public sealed class CloudSession
{
    public string AccessToken;
    public string RefreshToken;
    public long ExpiresAtUnixSeconds;
    public string Email;
}

public delegate void CloudOpCallback<T>(bool ok, T value, string userMessage);

public interface ICloudSaveBackend
{
    IEnumerator Login(string email, string password, CloudOpCallback<CloudSession> done);

    IEnumerator Refresh(string refreshToken, CloudOpCallback<CloudSession> done);

    IEnumerator GetSave(string gameId, string accessToken, CloudOpCallback<CloudSaveRow> done);

    IEnumerator Upsert(string gameId, string accessToken, string saveJson, CloudOpCallback<long> done);

    IEnumerator Logout(string accessToken);
}
