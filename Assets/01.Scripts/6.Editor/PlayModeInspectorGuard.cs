#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// Play 진입 때 인스펙터가 파괴되는 RectTransform을 붙잡고
/// SerializedObjectNotCreatableException을 내는 경우를 줄인다.
/// UnityEditor 내장 RectTransformEditor는 수정하지 않는다.
/// </summary>
[InitializeOnLoad]
static class PlayModeInspectorGuard
{
    static PlayModeInspectorGuard()
    {
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.ExitingEditMode) return;
        Selection.objects = new Object[0];
    }
}
#endif
