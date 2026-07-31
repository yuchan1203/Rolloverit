using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class StageCreationTool
{
    private const string StageFolder = "Assets/05. Scenes/Stage_NEW";
    private const string TemplatePath = StageFolder + "/Stage 1.unity";

    [MenuItem("Roll Over It/Stages/Create Next Stage From Stage 1")]
    private static void CreateNextStage()
    {
        int stageNumber = FindFirstMissingStageNumber();
        if (!StageProgression.IsValidStage(stageNumber))
        {
            EditorUtility.DisplayDialog("Roll Over It", "Stage 1부터 Stage 50까지 모두 존재합니다.", "확인");
            return;
        }

        string destinationPath = $"{StageFolder}/{StageProgression.GetSceneName(stageNumber)}.unity";
        if (!AssetDatabase.CopyAsset(TemplatePath, destinationPath))
        {
            EditorUtility.DisplayDialog("Roll Over It", $"씬을 만들지 못했습니다.\n{destinationPath}", "확인");
            return;
        }

        AssetDatabase.ImportAsset(destinationPath);
        AddToBuildSettings(destinationPath);
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(destinationPath);
        EditorGUIUtility.PingObject(Selection.activeObject);

        Debug.Log($"[StageCreationTool] {destinationPath} 생성 및 Build Settings 등록 완료");
    }

    [MenuItem("Roll Over It/Stages/Create Next Stage From Stage 1", true)]
    private static bool CanCreateNextStage()
    {
        return AssetDatabase.LoadAssetAtPath<SceneAsset>(TemplatePath) != null;
    }

    private static int FindFirstMissingStageNumber()
    {
        for (int stageNumber = 2; stageNumber <= StageProgression.TotalStages; stageNumber++)
        {
            string path = $"{StageFolder}/{StageProgression.GetSceneName(stageNumber)}.unity";
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null) return stageNumber;
        }

        return StageProgression.TotalStages + 1;
    }

    private static void AddToBuildSettings(string scenePath)
    {
        List<EditorBuildSettingsScene> scenes = EditorBuildSettings.scenes.ToList();
        if (scenes.Any(scene => scene.path == scenePath)) return;

        int clearSceneIndex = scenes.FindIndex(scene => scene.path.EndsWith("/Clear.unity"));
        int insertIndex = clearSceneIndex >= 0 ? clearSceneIndex : scenes.Count;
        scenes.Insert(insertIndex, new EditorBuildSettingsScene(scenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
