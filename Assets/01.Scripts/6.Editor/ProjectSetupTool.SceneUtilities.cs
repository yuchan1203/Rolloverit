#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem.UI;

public static partial class ProjectSetupTool
{
    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
        string name = Path.GetFileName(path);
        if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }

    private static Transform FindTransform(Scene scene, string objectName)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform transform in root.GetComponentsInChildren<Transform>(true))
            {
                if (transform.name == objectName) return transform;
            }
        }
        return null;
    }

    private static Button FindButton(Scene scene, params string[] objectNames)
    {
        foreach (string objectName in objectNames)
        {
            Transform transform = FindTransform(scene, objectName);
            if (transform == null) continue;
            Button button = transform.GetComponent<Button>();
            if (button != null) return button;
        }

        return null;
    }

    private static void AssignSceneButtonsIfEmpty(
        SceneButtonController controller,
        Button play,
        Button shop,
        Button achievements,
        Button back,
        Button saveLoad = null)
    {
        SerializedObject serialized = new SerializedObject(controller);
        AssignButtonIfEmpty(serialized, "playButton", play);
        AssignButtonIfEmpty(serialized, "shopButton", shop);
        AssignButtonIfEmpty(serialized, "achievementsButton", achievements);
        AssignButtonIfEmpty(serialized, "backButton", back);
        AssignButtonIfEmpty(serialized, "saveLoadButton", saveLoad);
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void AssignButtonIfEmpty(SerializedObject serialized, string propertyName, Button button)
    {
        if (button == null) return;
        SerializedProperty property = serialized.FindProperty(propertyName);
        if (property == null || property.objectReferenceValue != null) return;
        property.objectReferenceValue = button;
    }

    private static T FindInScene<T>(Scene scene) where T : Component
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            T result = root.GetComponentInChildren<T>(true);
            if (result != null) return result;
        }
        return null;
    }

    private static T[] FindAllInScene<T>(Scene scene) where T : Component
    {
        var results = new List<T>();
        foreach (GameObject root in scene.GetRootGameObjects()) results.AddRange(root.GetComponentsInChildren<T>(true));
        return results.ToArray();
    }

    private static int CountInScene<T>(Scene scene) where T : Component
    {
        return FindAllInScene<T>(scene).Length;
    }

}
#endif
