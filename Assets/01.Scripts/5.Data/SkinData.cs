using UnityEngine;

// 실제 스킨 에셋은 에디터에서 Create > Roll Over It > Skin Data로 생성하고
// Assets/Resources/Skins/ 폴더에 두어야 PlayerBall이 자동으로 찾아 적용함.
[CreateAssetMenu(fileName = "SkinData", menuName = "Roll Over It/Skin Data")]
public class SkinData : ScriptableObject
{
    public string skinId;
    public string displayName;
    [TextArea] public string description;
    public int cost;
    public Color baseColor = Color.white;
    public Sprite previewSprite;
    public int sortOrder;
}
