#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// 선택한 StageDefinition을 새 미리보기 씬에 조립해줌. Play 모드 없이 Scene 뷰에서 모듈 이음새/간격을
// 육안으로 확인하기 위한 용도이며, 실제 플레이는 항상 Stage.unity에서 런타임으로 조립됨(이 씬은 참고용).
public static class StageBakeTool
{
    private const string PreviewFolder = "Assets/05. Scenes/Stage_Preview";
    private const string LibraryPath = "Assets/Resources/StageData/StageModuleLibrary.asset";

    [MenuItem("Roll Over It/Stages/Bake Selected StageDefinition To Preview Scene")]
    private static void BakeSelected()
    {
        StageDefinition definition = Selection.activeObject as StageDefinition;
        if (definition == null)
        {
            EditorUtility.DisplayDialog("Roll Over It", "Project 창에서 StageDefinition 에셋을 선택하세요.", "확인");
            return;
        }

        StageModuleLibrary library = AssetDatabase.LoadAssetAtPath<StageModuleLibrary>(LibraryPath);
        if (library == null)
        {
            EditorUtility.DisplayDialog("Roll Over It", $"StageModuleLibrary를 찾을 수 없습니다.\n{LibraryPath}", "확인");
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        Scene previewScene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        GameObject root = new GameObject($"StagePreview_{definition.stageNumber}");
        StageBuilder.Result result = StageBuilder.Build(definition, library, root.transform, InstantiateInEditor);

        if (!result.Success)
        {
            EditorUtility.DisplayDialog("Roll Over It", $"베이크 실패:\n{result.Error}", "확인");
            return;
        }

        if (!AssetDatabase.IsValidFolder(PreviewFolder))
        {
            AssetDatabase.CreateFolder("Assets/05. Scenes", "Stage_Preview");
        }

        string scenePath = $"{PreviewFolder}/Stage {definition.stageNumber} (Preview).unity";
        EditorSceneManager.SaveScene(previewScene, scenePath);
        AssetDatabase.Refresh();

        Debug.Log($"[StageBakeTool] Stage {definition.stageNumber} 미리보기 완료 → {scenePath}\n" +
                  $"아이템 {result.TotalItems}개, 권장 점프 합계 {result.TotalRecommendedJumps}회. " +
                  "이 씬은 미리보기/수동 조정 참고용이며, 여기서 수정해도 실제 플레이(Stage.unity)에는 반영되지 않습니다.");
    }

    private static GameObject InstantiateInEditor(GameObject prefab, Transform parent)
    {
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        instance.transform.SetParent(parent, false);
        return instance;
    }
}
#endif
