#if UNITY_EDITOR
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

        // 착지할 수 있는 면은 Floor뿐 아니라 Pad(점프대)도 포함됩니다. PlayerBall이 두 태그를 동일하게
        // 착지로 처리하므로, 점프대만 있는 상승 모듈도 정상입니다.
        // 아예 아무것도 없는 빈 모듈(낙하 구간, 간격 띄우기용)도 의도적으로 쓸 수 있으므로 실패가 아닌 주의로만 알립니다.
        bool hasLandingSurface = false;
        foreach (Collider col in prefab.GetComponentsInChildren<Collider>(true))
        {
            if (col.isTrigger) continue;
            if (col.gameObject.CompareTag("Floor") || col.gameObject.CompareTag("Pad"))
            {
                hasLandingSurface = true;
                break;
            }
        }
        if (!hasLandingSurface)
        {
            report.AppendLine("[주의] Floor/Pad 태그가 붙은 착지 가능한 콜라이더가 없습니다. " +
                              "낙하 구간이나 빈 연결용 모듈로 의도한 것이라면 무시해도 됩니다.");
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
#endif
