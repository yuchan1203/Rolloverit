using System.Text;
using UnityEditor;
using UnityEngine;

// Project 창에서 모듈 프리팹을 선택하고 실행하면 Entry/Exit, 바닥 콜라이더, 아이템/열쇠 구성을 점검해줌.
public static class StageModuleValidator
{
    [MenuItem("Roll Over It/Modules/Validate Selected Module")]
    private static void ValidateSelected()
    {
        GameObject[] selected = Selection.gameObjects;
        if (selected == null || selected.Length == 0)
        {
            EditorUtility.DisplayDialog("Roll Over It", "Project 창에서 검사할 모듈 프리팹을 선택하세요.", "확인");
            return;
        }

        foreach (GameObject prefab in selected)
        {
            Debug.Log(BuildReport(prefab));
        }
    }

    private static string BuildReport(GameObject prefab)
    {
        StringBuilder report = new StringBuilder();
        bool ok = true;

        report.AppendLine($"=== {prefab.name} 검증 결과 ===");

        StageModule module = prefab.GetComponent<StageModule>();
        if (module == null)
        {
            report.AppendLine("[실패] StageModule 컴포넌트가 없습니다.");
            ok = false;
        }
        else
        {
            if (module.Entry == null)
            {
                report.AppendLine("[실패] Entry 앵커가 연결되지 않았습니다.");
                ok = false;
            }

            if (module.Exit == null)
            {
                report.AppendLine("[실패] Exit 앵커가 연결되지 않았습니다.");
                ok = false;
            }

            if (module.Entry != null && module.Exit != null)
            {
                Vector3 delta = module.Exit.localPosition - module.Entry.localPosition;
                float horizontalLength = new Vector2(delta.x, delta.z).magnitude;
                report.AppendLine($"길이(수평): {horizontalLength:0.0}m, 높이 변화: {delta.y:0.0}m");
            }
        }

        bool hasFloor = false;
        foreach (Collider col in prefab.GetComponentsInChildren<Collider>(true))
        {
            if (!col.isTrigger && col.gameObject.CompareTag("Floor")) hasFloor = true;
        }
        if (!hasFloor)
        {
            report.AppendLine("[실패] Floor 태그가 붙은 충돌용(비-트리거) 콜라이더가 없습니다.");
            ok = false;
        }

        int itemCount = prefab.GetComponentsInChildren<Item>(true).Length;
        report.AppendLine($"아이템 개수: {itemCount} (StageBuilder가 조립 시 자동 집계함)");

        int keyCount = prefab.GetComponentsInChildren<Key>(true).Length;
        int doorCount = prefab.GetComponentsInChildren<LockedDoor>(true).Length;
        if (keyCount > 0 || doorCount > 0)
        {
            report.AppendLine($"열쇠 {keyCount}개, 문 {doorCount}개 " +
                               "(스테이지 조립 시 슬롯별 접두사가 자동으로 붙어 다른 모듈과 충돌하지 않습니다)");
        }

        report.AppendLine(ok ? "결과: 통과" : "결과: 실패 - 위 항목을 수정하세요.");
        return report.ToString();
    }
}
