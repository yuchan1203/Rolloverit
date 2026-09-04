using System;
using System.Collections.Generic;
using UnityEngine;

// 런타임(StageAssembler)과 에디터(StageBakeTool)가 공유하는 모듈 조립 로직.
// instantiateFn만 주입받아 두 환경에서 동일한 배치 결과를 보장함(Object.Instantiate vs PrefabUtility.InstantiatePrefab).
public static class StageBuilder
{
    public class Result
    {
        public bool Success;
        public string Error;
        public List<GameObject> ModuleRoots = new List<GameObject>();
        public int TotalItems;
        public int TotalRecommendedJumps;
        public Vector3 EntryPoint;
        public Vector3 ExitPoint;
    }

    public static Result Build(
        StageDefinition definition,
        StageModuleLibrary library,
        Transform parent,
        Func<GameObject, Transform, GameObject> instantiateFn)
    {
        Result result = new Result();

        if (definition == null || definition.moduleIds == null || definition.moduleIds.Length == 0)
        {
            result.Error = "StageDefinition에 연결된 모듈이 없습니다.";
            return result;
        }

        if (library == null)
        {
            result.Error = "StageModuleLibrary가 연결되지 않았습니다.";
            return result;
        }

        Vector3 cursor = parent != null ? parent.position : Vector3.zero;
        result.EntryPoint = cursor;

        for (int i = 0; i < definition.moduleIds.Length; i++)
        {
            int moduleId = definition.moduleIds[i];
            StageModuleData data = library.Get(moduleId);
            if (data == null || data.prefab == null)
            {
                return Fail(result, $"모듈 ID {moduleId}를 찾을 수 없거나 프리팹이 연결되지 않았습니다. (슬롯 {i})");
            }

            GameObject instance = instantiateFn(data.prefab, parent);
            if (instance == null)
            {
                return Fail(result, $"'{data.displayName}' 모듈을 생성하지 못했습니다. (슬롯 {i})");
            }

            result.ModuleRoots.Add(instance);
            instance.name = $"{i:00}_{data.displayName}";

            StageModule module = instance.GetComponent<StageModule>();
            if (module == null || module.Entry == null || module.Exit == null)
            {
                return Fail(result, $"'{data.displayName}' 프리팹에 StageModule 컴포넌트 또는 Entry/Exit 앵커가 없습니다. (슬롯 {i})");
            }

            Vector3 delta = cursor - module.Entry.position;
            instance.transform.position += delta;

            ApplyIdPrefix(instance, $"s{i}_");

            result.TotalItems += instance.GetComponentsInChildren<Item>(true).Length;
            result.TotalRecommendedJumps += data.recommendedJumps;

            cursor = module.Exit.position;
        }

        result.ExitPoint = cursor;
        result.Success = true;
        return result;
    }

    private static Result Fail(Result result, string error)
    {
        result.Error = error;

        foreach (GameObject moduleRoot in result.ModuleRoots)
        {
            if (moduleRoot == null) continue;
            moduleRoot.SetActive(false);
            if (Application.isPlaying) UnityEngine.Object.Destroy(moduleRoot);
            else UnityEngine.Object.DestroyImmediate(moduleRoot);
        }

        result.ModuleRoots.Clear();
        result.TotalItems = 0;
        result.TotalRecommendedJumps = 0;
        result.ExitPoint = result.EntryPoint;
        return result;
    }

    // 같은 모듈을 한 스테이지에 두 번 이상 쓸 때 Key/LockedDoor의 keyId가 서로 충돌하지 않도록 슬롯별 접두사를 붙임.
    private static void ApplyIdPrefix(GameObject instance, string prefix)
    {
        foreach (Key key in instance.GetComponentsInChildren<Key>(true))
        {
            key.SetIdPrefix(prefix);
        }

        foreach (LockedDoor door in instance.GetComponentsInChildren<LockedDoor>(true))
        {
            door.SetIdPrefix(prefix);
        }
    }
}
