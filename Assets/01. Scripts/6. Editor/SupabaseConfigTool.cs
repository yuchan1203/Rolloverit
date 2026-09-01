#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class SupabaseConfigTool
{
    private const string AssetPath = "Assets/Resources/Settings/SupabaseConfig.asset";

    [MenuItem("Roll Over It/Account/Create Local Supabase Config")]
    public static void CreateLocalConfig()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");
        if (!AssetDatabase.IsValidFolder("Assets/Resources/Settings"))
            AssetDatabase.CreateFolder("Assets/Resources", "Settings");

        SupabaseConfig existing = AssetDatabase.LoadAssetAtPath<SupabaseConfig>(AssetPath);
        if (existing != null)
        {
            Selection.activeObject = existing;
            Debug.Log("[Account] 로컬 SupabaseConfig가 이미 있습니다. gitignore 대상이며 키를 커밋하지 마세요.");
            return;
        }

        SupabaseConfig config = ScriptableObject.CreateInstance<SupabaseConfig>();
        AssetDatabase.CreateAsset(config, AssetPath);
        AssetDatabase.SaveAssets();
        Selection.activeObject = config;
        Debug.Log("[Account] 빈 SupabaseConfig를 만들었습니다. URL과 publishable/public API key는 비밀 채널로만 채우세요. 이 에셋은 gitignore입니다.");
    }
}
#endif
