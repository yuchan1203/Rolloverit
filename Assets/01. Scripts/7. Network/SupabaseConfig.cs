using UnityEngine;

[CreateAssetMenu(fileName = "SupabaseConfig", menuName = "Roll Over It/Supabase Config")]
public class SupabaseConfig : ScriptableObject
{
    [Tooltip("https://xxxx.supabase.co 형태. git에 커밋하지 않는 로컬 에셋에만 둔다.")]
    public string projectUrl;

    [Tooltip("anon public key. 원문을 로그·git에 남기지 않는다.")]
    public string anonKey;

    public bool HasCredentials =>
        !string.IsNullOrWhiteSpace(projectUrl) && !string.IsNullOrWhiteSpace(anonKey);
}
