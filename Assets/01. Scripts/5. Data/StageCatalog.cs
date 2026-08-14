using System;
using UnityEngine;

// 1~20번 스테이지 정의 모음. GameManager/StageSelectUI/StageAssembler가 이 자산 하나로 씬 존재 여부를 판단함.
[CreateAssetMenu(fileName = "StageCatalog", menuName = "Roll Over It/Stage Catalog")]
public class StageCatalog : ScriptableObject
{
    public StageDefinition[] definitions = Array.Empty<StageDefinition>();

    public StageDefinition GetDefinition(int stageNumber)
    {
        if (definitions == null) return null;
        return Array.Find(definitions, d => d != null && d.stageNumber == stageNumber);
    }

    public bool HasDefinition(int stageNumber)
    {
        return GetDefinition(stageNumber) != null;
    }
}
