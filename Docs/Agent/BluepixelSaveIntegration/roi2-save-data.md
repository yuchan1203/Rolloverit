# Roll Over It 2 `save_data` 스키마

`game_id`는 계약서대로 `roll_over_it_2`다. 테이블·newer-wins·`clientUpdatedAt`은 [`api-contract.md`](api-contract.md)가 우선한다.

bluepixel은 이 JSON을 해석하지 않는다.

## JSON (Unity `JsonUtility`)

버전 필드는 기존 `SaveData.version`을 **3으로 유지**한다. `clientUpdatedAt`만 추가한다. 구버전 코드를 파싱하면 해당 필드는 0이다.

```json
{
  "version": 3,
  "clientUpdatedAt": 0,
  "gold": 0,
  "lifetimeGoldEarned": 0,
  "ownedSkinIds": [],
  "selectedSkinId": "",
  "stageStars": [],
  "unlockedAchievementIds": []
}
```

`stageStars` 원소:

```json
{ "stageNumber": 1, "stars": 3, "bestTime": 12.5 }
```

기록 없음의 `bestTime`은 `float.MaxValue`다.

## 기본값 (§4.1에 해당)

아래를 **모두** 만족할 때만 로컬 기본값이다 (`SaveProgressRules.IsDefaultProgress`).

- `clientUpdatedAt == 0`
- `gold == 0` 이고 `lifetimeGoldEarned == 0`
- 별이 있는 스테이지 기록이 없음
- 해금된 도전과제가 없음
- 보유/선택 스킨이 없거나 기본 무료 스킨뿐

## 넣지 않는 것

한 판 도중의 위치, HP, 타이머, 시드. 포기 확인창 상태.

## 로컬 키

- 세이브 JSON: PlayerPrefs `roi2.save.json`
- 세션: `roi2.auth.accessToken` / `refreshToken` / `expiresUnix` / `email`

## 실연동

[`api-contract.md`](api-contract.md) §5가 채워지고 `game_saves` RLS가 끝나기 전에는 Mock만 쓴다. URL/publishable public API key는 `Assets/Resources/Settings/SupabaseConfig.asset`(gitignore)에만 둔다.
