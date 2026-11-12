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
