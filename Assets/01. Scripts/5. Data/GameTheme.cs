using UnityEngine;

public static class GameTheme
{
    public static readonly Color Primary = FromHex("#8FA28A");
    public static readonly Color Secondary = FromHex("#C7D3C0");
    public static readonly Color Background = FromHex("#F7F4ED");
    public static readonly Color Accent = FromHex("#C8A96B");

    private static Color FromHex(string hex)
    {
        return ColorUtility.TryParseHtmlString(hex, out Color color) ? color : Color.white;
    }
}
