using System;

public enum CloudConflictDecision
{
    NoOp,
    UploadLocal,
    ApplyCloud
}

public sealed class CloudSaveRow
{
    public string SaveJson;
    public long UpdatedAtUnixMs;
}

/// <summary>
/// 순수 함수. api-contract §4.3. EditMode에서 백엔드 없이 검증한다.
/// </summary>
public static class CloudConflictResolver
{
    public static CloudConflictDecision Resolve(
        bool localIsDefault,
        long localClientUpdatedAtMs,
        CloudSaveRow cloud)
    {
        if (cloud == null)
            return localIsDefault ? CloudConflictDecision.NoOp : CloudConflictDecision.UploadLocal;

        if (localIsDefault)
            return CloudConflictDecision.ApplyCloud;

        long delta = localClientUpdatedAtMs - cloud.UpdatedAtUnixMs;
        if (Math.Abs(delta) <= SaveProgressRules.TieWindowMs)
            return CloudConflictDecision.NoOp;

        return delta > 0 ? CloudConflictDecision.UploadLocal : CloudConflictDecision.ApplyCloud;
    }
}
