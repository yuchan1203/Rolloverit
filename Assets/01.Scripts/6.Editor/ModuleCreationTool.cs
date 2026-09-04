#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

// 모듈 프리팹의 뼈대(Entry/Exit 앵커, Collision, Visual/Decor 컨테이너)를 자동으로 만들어주는 도구.
// 생성 후 Visual 안에 MegaCity 메시를 채우고 Collision 크기를 지형에 맞게 조정하면 됨.
public static class ModuleCreationTool
{
    private const string DefaultFolder = "Assets/08. Prefabs/3. Stage Modules";

    [MenuItem("Roll Over It/Modules/Create New Module Template")]
    private static void CreateModuleTemplate()
    {
        string path = EditorUtility.SaveFilePanelInProject(
            "새 모듈 프리팹 만들기",
            "New Module",
            "prefab",
            "모듈 프리팹을 저장할 위치와 이름을 정하세요.",
            DefaultFolder);

        if (string.IsNullOrEmpty(path)) return;

        string moduleName = System.IO.Path.GetFileNameWithoutExtension(path);

        GameObject root = new GameObject(moduleName);
        StageModule module = root.AddComponent<StageModule>();

        Transform entry = CreateAnchor("Entry", root.transform, Vector3.zero);
        Transform exit = CreateAnchor("Exit", root.transform, new Vector3(0f, 0f, 10f));

        CreateCollisionBox(root.transform);
        CreateContainer("Visual", root.transform);
        CreateContainer("Decor", root.transform);

        SerializedObject serializedModule = new SerializedObject(module);
        serializedModule.FindProperty("entry").objectReferenceValue = entry;
        serializedModule.FindProperty("exit").objectReferenceValue = exit;
        serializedModule.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);

        AssetDatabase.Refresh();
        GameObject savedPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        Selection.activeObject = savedPrefab;
        EditorGUIUtility.PingObject(savedPrefab);

        Debug.Log($"[ModuleCreationTool] {path} 생성 완료. Visual 안에 MegaCity 메시를 채우고, " +
                  "Collision 크기/Exit 위치를 지형에 맞게 조정한 뒤 StageModuleData 에셋의 Prefab 필드에 연결하세요.");
    }

    private static Transform CreateAnchor(string name, Transform parent, Vector3 localPosition)
    {
        GameObject anchor = new GameObject(name);
        anchor.transform.SetParent(parent, false);
        anchor.transform.localPosition = localPosition;
        return anchor.transform;
    }

    private static void CreateContainer(string name, Transform parent)
    {
        GameObject container = new GameObject(name);
        container.transform.SetParent(parent, false);
    }

    private static void CreateCollisionBox(Transform parent)
    {
        GameObject collision = new GameObject("Collision");
        collision.transform.SetParent(parent, false);
        collision.transform.localPosition = new Vector3(0f, 0f, 5f);
        collision.tag = "Floor";

        BoxCollider box = collision.AddComponent<BoxCollider>();
        box.size = new Vector3(4f, 1f, 10f);
        box.center = Vector3.zero;
    }
}
#endif
