using Nobi.UiRoundedCorners;
using UnityEngine;
using UnityEngine.UI;

public static class UiCornerStyle
{
    public const float PanelRadius = 40f;
    public const float ControlRadius = 10f;

    public static ImageWithRoundedCorners Apply(GameObject target, float radius)
    {
        if (target == null) return null;
        if (target.GetComponent<Image>() == null) return null;
        if (!target.TryGetComponent(out ImageWithRoundedCorners rounded))
            rounded = target.AddComponent<ImageWithRoundedCorners>();
        rounded.radius = radius;
        rounded.Validate();
        rounded.Refresh();
        return rounded;
    }

    public static ImageWithRoundedCorners Apply(Component target, float radius)
    {
        return target != null ? Apply(target.gameObject, radius) : null;
    }
}
