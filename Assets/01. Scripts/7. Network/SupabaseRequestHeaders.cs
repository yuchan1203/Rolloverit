using UnityEngine.Networking;

/// <summary>
/// Supabase publishable-key and user-session header rules shared by Auth and
/// PostgREST requests. A publishable key is an app identifier, not a JWT.
/// </summary>
public static class SupabaseRequestHeaders
{
    public static void ApplyPublicApiKey(UnityWebRequest request, string publicApiKey)
    {
        request.SetRequestHeader("apikey", publicApiKey ?? string.Empty);
    }

    public static void ApplyUserAccessToken(UnityWebRequest request, string accessToken)
    {
        request.SetRequestHeader("Authorization", "Bearer " + (accessToken ?? string.Empty));
    }
}
