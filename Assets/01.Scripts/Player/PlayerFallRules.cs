public static class PlayerFallRules
{
    public const float FatalDistance = 10f;

    public static bool IsFatal(float currentY, float lastGroundedY)
    {
        return currentY < lastGroundedY - FatalDistance;
    }
}
