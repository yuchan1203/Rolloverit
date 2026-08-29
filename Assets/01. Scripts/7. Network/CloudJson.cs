using System;
using System.Globalization;
using System.Text;
using UnityEngine;

public static class CloudJson
{
    [Serializable]
    private class ArrayWrapper<T>
    {
        public T[] items;
    }

    public static T[] ParseArray<T>(string json)
    {
        if (string.IsNullOrWhiteSpace(json) || json == "[]")
            return Array.Empty<T>();

        string wrapped = "{\"items\":" + json + "}";
        ArrayWrapper<T> wrapper = JsonUtility.FromJson<ArrayWrapper<T>>(wrapped);
        return wrapper?.items ?? Array.Empty<T>();
    }

    public static bool TryParseUtcMs(string iso, out long unixMs)
    {
        unixMs = 0;
        if (string.IsNullOrWhiteSpace(iso)) return false;
        if (!DateTimeOffset.TryParse(iso, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTimeOffset parsed))
            return false;
        unixMs = parsed.ToUnixTimeMilliseconds();
        return true;
    }

    public static byte[] Utf8(string text)
    {
        return Encoding.UTF8.GetBytes(text ?? string.Empty);
    }
}
