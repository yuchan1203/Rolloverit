using UnityEngine;

public static class PlayerMoveRules
{
    // 수직 속도(점프·낙하)는 그대로 두고 수평 속도만 maxSpeed로 제한함.
    public static Vector3 ClampHorizontal(Vector3 velocity, float maxSpeed)
    {
        Vector2 horizontal = new Vector2(velocity.x, velocity.z);
        if (maxSpeed <= 0f || horizontal.sqrMagnitude <= maxSpeed * maxSpeed) return velocity;

        horizontal = horizontal.normalized * maxSpeed;
        return new Vector3(horizontal.x, velocity.y, horizontal.y);
    }
}
