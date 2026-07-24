using System;
using System.Collections.Generic;

[Serializable]
public class DifficultyRecord
{
    public bool cleared;
    public float bestTime = float.MaxValue;
}

[Serializable]
public class StageStarRecord
{
    public int stageNumber;
    public int stars;
}

// JsonUtility로 직렬화해 저장 코드(Base64) 문자열을 만들기 위한 순수 데이터 모델.
// 필드를 추가할 때는 하위 호환을 위해 version을 올리고 PlayerDataManager의 로드 쪽에서 마이그레이션을 고려할 것.
[Serializable]
public class SaveData
{
    public int version = 1;
    public int gold;
    public DifficultyRecord[] difficultyRecords;
    public List<string> ownedSkinIds;
    public string selectedSkinId = "";
    public List<StageStarRecord> stageStars;
    public List<string> unlockedAchievementIds;

    public SaveData()
    {
        difficultyRecords = new DifficultyRecord[5];
        for (int i = 0; i < difficultyRecords.Length; i++)
        {
            difficultyRecords[i] = new DifficultyRecord();
        }
        ownedSkinIds = new List<string>();
        stageStars = new List<StageStarRecord>();
        unlockedAchievementIds = new List<string>();
    }
}
