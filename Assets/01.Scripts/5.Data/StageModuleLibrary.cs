using System;
using UnityEngine;

// 프로젝트에 존재하는 모든 모듈의 레지스트리. StageAssembler/StageBakeTool이 moduleId로 조회함.
[CreateAssetMenu(fileName = "StageModuleLibrary", menuName = "Roll Over It/Stage Module Library")]
public class StageModuleLibrary : ScriptableObject
{
    public StageModuleData[] modules = Array.Empty<StageModuleData>();

    public StageModuleData Get(int moduleId)
    {
        if (modules == null) return null;
        return Array.Find(modules, m => m != null && m.moduleId == moduleId);
    }
}
