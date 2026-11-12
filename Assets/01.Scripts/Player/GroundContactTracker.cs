using System.Collections.Generic;
using UnityEngine;

public sealed class GroundContactTracker
{
    private readonly HashSet<Collider> contacts = new HashSet<Collider>();

    public bool IsGrounded
    {
        get
        {
            // 비활성화·파괴된 바닥은 Exit 콜백 없이 사라질 수 있으므로 조회 시 정리함.
            contacts.RemoveWhere(c => c == null || !c.enabled || !c.gameObject.activeInHierarchy);
            return contacts.Count > 0;
        }
    }

    public void Enter(Collider collider)
    {
        if (collider != null) contacts.Add(collider);
    }

    public void Exit(Collider collider)
    {
        contacts.Remove(collider);
    }
}
