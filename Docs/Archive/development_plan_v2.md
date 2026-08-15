# Roll Over It 2 — 버전 2 개발 계획서 (구 구조 기록)

> 이 문서는 난이도별 `Stage_숫자` 구조의 과거 계획을 보관한 아카이브입니다. 신규 스테이지는 현재 모듈+Catalog 방식을 사용한다. 이 문서와 `stage_creation_workflow.md`를 실행 기준으로 쓰지 않는다. 현황은 `Docs/Agent/phase_3_status_report.md`.

> 이 문서는 다음 작업 세션에서 바로 착수할 수 있도록 만든 실행용 스펙입니다.
> 사용자가 제시한 12개 항목을 \*\*선행 의존성 · 개발 규모 · 다른 기능에 미치는 영향\*\*을 기준으로 8개 마일스톤으로 재배열했습니다. 항목을 뺀 것은 없고, 순서와 범위만 조정했습니다.

\---

## 0\. 진행 방식

* 마일스톤 순서대로 진행하되, **M1(버그 수정)과 M2(저장/골드 코어)는 다른 모든 기능의 전제 조건**이므로 반드시 먼저 끝냅니다.
* M8(신규 스테이지 30개)은 코드 작업이 아니라 콘텐츠 제작이라 전체 기간에 걸쳐 병행 진행하는 것을 권장합니다 (한 마일스톤이 끝날 때마다 5\~10개씩).
* 각 마일스톤 하단의 "확인 필요"는 제가 임의로 설계 가정을 세운 부분입니다. 다음 세션 시작 전에 답을 주시면 바로 그 스펙대로 구현하고, 답이 없으면 제안된 기본값으로 진행합니다.

\---

## 1\. 현재 구조 요약 (참고용)

* **씬 구조**: 스테이지 1개 = 씬 1개 (`Stage\_1` \~ `Stage\_20`). `Main` → 스테이지들 → `Clear`/`Dead`. 각 씬에 `SceneInformation` 컴포넌트(`stageNumber`, `maxItem`, `baseJumpTime`)가 있고 `GameManager.SetupStage()`가 이를 읽어 런타임 상태를 세팅.
* **난이도**: `GameManager.Difficulty { Practice, Easy, Normal, Hard, Hardcore }` — 5개 난이도는 각각 하드코딩된 스테이지 번호 배열(`practiceStages` 등)을 순서대로 플레이하는 방식이며, `multiply` 값(4/3/3/2/1)으로 HP·점프 횟수·제한시간을 스케일링.
* **저장/재화/업적**: 전무. 모든 상태는 `DontDestroyOnLoad` 싱글톤 메모리에만 존재, 앱 재시작 시 초기화됨. → **완전히 새로 설계 가능한 빈 상태.**
* **입력**: 새 Input System (`PlayerControls.inputactions`), 현재 키보드 바인딩만 존재 (WASD/방향키 + Space + R). 터치 바인딩 없음.
* **알려진 버그 2건** (아래 M1 참고).

\---

## 2\. 로드맵 개요

|순서|마일스톤|사용자 요청 항목|규모|
|-|-|-|-|
|M1|버그 수정|4단 점프 오류, 발판 색변경 오류|소|
|M2|저장 시스템 \& 골드 코어|골드 지급, 저장 문자열 생성/로드|중|
|M3|스킨 상점 \& 기록 조회 UI|스킨 구매, 난이도별 기록 조회|중|
|M4|신규 상호작용 요소|열쇠/문, 물기둥|중|
|M5|스테이지 선택 모드 (별 시스템)|스테이지별 모드, 별 획득/해금|대|
|M6|업적 시스템|업적 추가|중|
|M7|모바일 조작|모바일 조작 추가|중|
|M8 (병행)|신규 스테이지 30개|스테이지 추가|대 (지속)|

\---

## 3\. 마일스톤별 상세 설계

### M1. 버그 수정 — ✅ 구현 완료 (에디터 확인 대기)

**1-1. 4단 점프 장애물 점프 횟수 오류**

* 원인: `GameManager.SetupStage()`에서 `maxJumpTime = sceneInfo.BaseJumpTime \* multiply`. `multiply`는 난이도별 4/3/3/2/1. `baseJumpTime=4`인 Stage\_4/5는 **Hardcore(×1)에서만 실제로 4번**이고 Normal/Easy는 12번, Practice는 16번까지 늘어남 — 장애물 설계 의도와 어긋남.
* 수정안(제안): 점프 횟수는 **난이도 배율의 곱셈 대상에서 제외**하고, 난이도별로 "여유 점프" 개수를 더하는 가산 방식으로 변경.

```
  maxJumpTime = baseJumpTime + jumpBuffer\[difficulty]
  jumpBuffer = { Practice: 12, Easy: 8, Normal: 5, Hard: 2, Hardcore: 0 }
  ```

  → Hardcore는 정확히 설계된 개수(4번)만 허용, 낮은 난이도일수록 여유를 더 줌. HP/제한시간의 `multiply` 곱셈 방식은 그대로 유지(점프 횟수만 분리).

* 수정 파일: `Assets/01. Script/1. Managers/GameManager.cs` (`SetupStage`, `multiply` 관련 로직 분리).
* 완료 기준: Stage\_4/5를 5개 난이도 모두에서 플레이 시 HUD 점프 카운트가 `baseJumpTime + jumpBuffer\[난이도]`와 일치.
* **구현 결과**: `jumpBuffer = {12, 8, 5, 2, 0}` (Practice\~Hardcore) 적용 완료. 유니티 에디터에서 Stage\_4/5를 각 난이도로 직접 플레이해 HUD 점프 카운트가 의도대로 나오는지 최종 확인 필요(코드 레벨 리뷰만 진행, 플레이 테스트는 미실시).

**1-2. 발판에 닿아도 공이 변하지 않는 오류**

* 원인: `PlayerBall.cs`에 렌더링 로직(`isSpecialState`, `specialAlpha`, `specialEmission` 램프 처리)은 완성돼 있으나, 이 플래그를 `true`로 세팅하는 코드가 프로젝트 어디에도 없음(트리거/충돌 핸들러 미구현).
* 수정안: 새 컴포넌트 `SpecialPlatform.cs`를 발판 프리팹에 추가. 플레이어와 겹치는 동안 `OnTriggerEnter`에서 `isSpecialState = true`, `OnTriggerExit`에서 `false`. 발판 콜라이더는 트리거로 별도 추가(기존 충돌용 콜라이더와 분리)하거나 `PlayerBall.OnCollisionEnter`에 새 태그 분기 추가.
* 신규 파일: `Assets/01. Script/3. Entities/SpecialPlatform.cs`.
* 완료 기준: 지정된 발판에 진입 시 공이 반투명+발광 상태로 전환되고, 벗어나면 원상복귀.
* **구현 결과**: `SpecialPlatform.cs` 작성 완료(`OnCollisionEnter`/`OnCollisionExit`로 `isSpecialState` 토글, `Player` 태그 확인). **에디터에서 원하는 발판 프리팹/오브젝트에 이 컴포넌트를 직접 붙여야** 실제 씬에서 동작합니다(어떤 발판을 "특수 발판"으로 쓸지는 콘텐츠 배치 결정이라 코드만으로 자동 반영되지 않음).

\---

### M2. 저장 시스템 \& 골드 코어 (기반 시스템) — ✅ 구현 완료 (UI 배선 대기)

다른 모든 신규 기능(스킨, 기록, 별, 업적)이 이 데이터 계층에 의존하므로 최우선으로 구축합니다.

**데이터 모델** — `Assets/01. Script/5. Data/SaveData.cs` (신규, `\[Serializable]`)

```csharp
\[Serializable]
public class SaveData {
    public int version = 1;
    public int gold;
    public List<string> ownedSkinIds;
    public string selectedSkinId;
    public DifficultyRecord\[] difficultyRecords; // 5개, 난이도별
    public List<StageStarRecord> stageStars; // 스테이지 모드용 (M5), Dictionary는 JsonUtility 미지원이라 List로 대체
    public List<string> unlockedAchievementIds; // M6
}
\[Serializable] public class DifficultyRecord { public bool cleared; public float bestTime; }
\[Serializable] public class StageStarRecord { public int stageNumber; public int stars; }
```

* `Dictionary`는 `JsonUtility`가 직렬화 못하므로 실제 구현은 `List<T>` + 런타임 조회용 캐시로 처리.

**PlayerDataManager.cs** (신규, `Assets/01. Script/1. Managers/`) — 싱글톤, `DontDestroyOnLoad`, 앱 시작 시 메모리에 `SaveData` 보관(자동 저장은 없음 — 명시적 문자열 저장/로드만 요청되었으므로).

**골드 지급 로직**

* 클리어 시점(`GameManager` Clear 씬 진입 직전 또는 `ClearSceneUI`)에서 계산.
* 제안 공식:

```
  baseGold = { Practice:10, Easy:20, Normal:30, Hard:50, Hardcore:80 }\[difficulty]
  firstClearBonus = isFirstClear ? baseGold : 0   // 최초 클리어 시 2배
  timeBonus = clearTime <= parTime ? 20 : (clearTime <= parTime\*1.5 ? 10 : 0)
  totalGold = baseGold + firstClearBonus + timeBonus
  ```

  `parTime`은 난이도별 `maxTime` 값을 기준으로 산출(예: `maxTime \* 0.6`).

* "클리어 시간"은 이미 존재하는 `GameManager.currentTime`(경과 시간)을 그대로 사용.

**저장 문자열 생성/로드**

* `SaveData` → `JsonUtility.ToJson()` → Base64 인코딩 → 사용자에게 보여줄 "저장 코드" 문자열. (단순 Base64만 사용, 별도 암호화는 하지 않음 — 필요 시 후순위로 XOR 난독화 추가 가능)
* 로드 시 Base64 디코딩 → `JsonUtility.FromJson<SaveData>()`. `version` 필드로 향후 포맷 변경 대비. 파싱 실패 시 사용자에게 "잘못된 코드" 안내(예외로 앱 크래시 방지).
* UI: 설정/메인메뉴에 "저장 코드 보기"(복사), "코드로 불러오기"(입력창+확인) 버튼 필요 — M2 범위에 포함.

**완료 기준**: 클리어 시 골드가 계산·누적되고, "저장 코드 생성" 버튼으로 문자열을 얻은 뒤 새로 코드를 초기화하고 그 문자열을 다시 입력하면 골드/상태가 동일하게 복원됨.

**확인 필요**: 골드 수치·시간 보너스 기준은 제안값이며 밸런스 조정 가능. 저장 코드는 "사용자가 수동으로 복사/붙여넣기 하는 백업 코드" 방식으로 이해했는데(클라우드 자동 저장이 아님), 맞는지 확인 부탁드립니다.

**구현 결과**:

* `Assets/01. Script/5. Data/SaveData.cs` (`SaveData`, `DifficultyRecord`), `Assets/01. Script/1. Managers/PlayerDataManager.cs` 신규 작성.
* `PlayerDataManager`는 다른 매니저들처럼 씬에 수동 배치할 필요 없이 `\[RuntimeInitializeOnLoadMethod]`로 게임 시작 시 스스로 생성되는 방식 채택(에디터 접근 없이 스크립트만으로 완결시키기 위함). Main 씬에 아무것도 추가할 필요 없음.
* `GameManager`에 `totalRunTime`(난이도 하나를 끝까지 클리어하는 데 걸린 누적 시간, 재시도 포함) 필드를 추가하고 `LoadNextStage()`에서 배열을 다 돌면 `PlayerDataManager.RegisterDifficultyClear(currentDifficulty, totalRunTime)`를 호출하도록 연결.
* 골드 공식은 제안값 그대로 적용: `baseGold = {10,20,30,50,80}`, `parTime = {180,150,120,100,90}`(초), 최초클리어 보너스=baseGold, 시간보너스 20/10/0.
* `ClearSceneUI.cs`에 획득 골드/누적 골드 표시용 `TMP\_Text` 필드 2개 추가(옵션, 미연결 시 무시됨).
* `SaveCodeUI.cs` 신규 작성 — 저장 코드 생성(클립보드 복사)/불러오기 버튼용 컴포넌트. **에디터에서 버튼 OnClick과 TMP 텍스트/입력창을 직접 연결해야** 실제 UI로 동작합니다(현재 Main 씬에 해당 UI 요소 자체가 없어 새로 만들어야 함).

\---

### M3. 스킨 상점 \& 기록 조회 UI — ✅ 구현 완료 (UI 배선 대기)

**스킨 데이터** — `SkinData.cs` (ScriptableObject): `id`, `displayName`, `cost`, `Material skinMaterial`(또는 `Color baseColor`).

* `PlayerBall.cs`에 `ApplySkin(SkinData)` 추가 — 기존 `normalEmission`/`normalAlpha` 대신 스킨의 베이스 색을 렌더러에 적용. `isSpecialState` 오버레이 로직(M1-2)은 스킨 위에 그대로 얹혀서 동작(발판 특수효과는 스킨과 무관하게 유지).
* 상점 UI(신규 씬 또는 메인메뉴 서브패널): 스킨 목록 표시, 보유 골드 확인 후 구매(`PlayerDataManager.ownedSkinIds`에 추가, 골드 차감), 보유 스킨 중 선택 장착.

**기록 조회 UI**

* 난이도 5개 각각의 `cleared`/`bestTime`을 `PlayerDataManager.SaveData.difficultyRecords`에서 읽어 리스트로 표시하는 화면(신규 `RecordUI.cs` + 씬/패널).
* 클리어 시점에 `bestTime` 갱신 로직 필요(`clearTime < bestTime`이면 갱신, 최초 클리어면 `cleared=true`).

**완료 기준**: 골드로 스킨 구매/장착이 실제 3D 렌더링에 반영되고, 기록 화면에서 5개 난이도의 클리어 여부·최고 기록이 정확히 표시됨.

**구현 결과**:

* `SaveData`에 `ownedSkinIds`(`List<string>`), `selectedSkinId` 추가. `PlayerDataManager`에 `IsSkinOwned`/`TryBuySkin`/`SelectSkin` 추가.
* `Assets/01. Script/5. Data/SkinData.cs` 신규 작성(`skinId`, `displayName`, `cost`, `baseColor`). **에디터에서 `Create > Roll Over It > Skin Data`로 실제 스킨 애셋을 만들고 `Assets/Resources/Skins/` 폴더에 넣어야** `PlayerBall`이 `Resources.LoadAll<SkinData>("Skins")`로 자동 인식합니다(스킨별 이름/색/가격은 콘텐츠 결정이라 제가 임의로 만들지 않았습니다).
* `PlayerBall.Start()`에서 저장된 `selectedSkinId`를 찾아 `ApplySkin()` 자동 적용 — 씬 배선 불필요.
* `SkinShopUI.cs`, `RecordUI.cs` 신규 작성(`Assets/01. Script/4. UI/`). 기존 `MainMenuController`와 동일하게 **배열 인덱스로 버튼/텍스트를 수동 매칭**하는 방식이라, 에디터에서 스킨 개수만큼 버튼을 만들어 `skins\[i]`/`skinButtons\[i]`/`skinButtonLabels\[i]`에 순서대로 연결해야 동작합니다. `RecordUI`도 난이도 5개용 `TMP\_Text` 5개를 순서대로(Practice\~Hardcore) 연결 필요.

\---

### M4. 신규 상호작용 요소 — ✅ 구현 완료 (에디터 배치 대기)

**열쇠 \& 잠긴 문**

* `Key.cs` (신규, `Item.cs`와 유사 구조): 트리거 픽업 시 `PlayerBall`(또는 스테이지 런타임 상태)에 `hasKey = true` 설정(스테이지 내 휘발성 상태 — 저장 시스템과 무관, 스테이지 재시작 시 리셋).
* `LockedDoor.cs` (신규): 콜라이더로 길을 막고 있다가, 플레이어가 `hasKey == true` 상태로 접촉하면 문이 열림(비활성화 또는 애니메이션)+ 열쇠 소모.
* 새 태그 `Key`, `Door` 추가 필요.

**물기둥**

* 제안 동작: 일정 주기로 상승(플레이어를 위로 밀어 올리는 지속 힘)과 하강(안전한 통로)을 반복하는 기믹. `WaterPillar.cs`가 타이머로 활성/비활성 전환, 활성 중 겹친 플레이어에게 `AddForce(Vector3.up \* pushPower)`를 지속 적용(또는 일정 임팩트 후 낙하). 비주얼은 파티클/이펙트로 표시.
* 이 설계는 제 추측입니다 — 사용자가 의도한 "물기둥"이 (a) 타이밍 맞춰 통과해야 하는 장애물인지 (b) 플레이어를 밀어올려주는 이동 기믹(분수 엘리베이터)인지에 따라 세부 구현이 달라지므로 **다음 세션 시작 전 확인 필요**.

**완료 기준**: 열쇠/문/물기둥 프리팹이 만들어지고 최소 1개의 테스트 스테이지에서 정상 동작 확인.

**확인 필요**: 물기둥의 정확한 동작(장애물형 vs 이동보조형), 열쇠가 스테이지당 1개인지 여러 개(문마다 다른 열쇠)인지.

**구현 결과**:

* `ProjectSettings/TagManager.asset`에 `Key`, `Door` 태그 추가.
* `Key.cs`, `LockedDoor.cs` 신규 작성(`Assets/01. Script/3. Entities/`). `PlayerBall`에 `heldKeys`(스테이지 한정, 저장 안 됨), `AddKey`/`HasKey`/`ConsumeKey`, 외부에서 사망을 유발할 수 있는 공개 진입점 `Die()` 추가. `PlayerBall.OnTriggerEnter`에 `Door` 태그 분기 추가(`LockedDoor.TryOpen(this)` 호출).
* `WaterPillar.cs` 신규 작성 — **답변받지 못한 확인사항이라 계획서의 기본 제안(이동보조형/분수 엘리베이터)으로 구현**했습니다. 타이밍 통과형(장애물)을 원하시면 말씀해주세요 — `OnTriggerStay`에서 밀어올리는 대신 `player.Die()` 호출로 바꾸면 됩니다.
* 열쇠-문 관계는 `requiredKeyId` 문자열 매칭 방식이라 **스테이지당 열쇠-문 다중 조합이 이미 가능**합니다(열쇠/문 오브젝트에 같은 id 문자열만 넣으면 됨).
* 세 요소 모두 **에디터에서 실제 프리팹(모양/콜라이더/트리거 설정)을 만들고 컴포넌트를 붙여야** 스테이지에 배치할 수 있습니다(M1-2 SpecialPlatform과 동일한 패턴).

\---

### M5. 스테이지 선택 모드 (별 시스템) — ✅ 구현 완료 (에디터 작업 필요, `Docs/editor\_tasks\_M5\_M7.md` 참고)

기존 "난이도 선택 → 순차 진행" 방식과 별개로, **개별 스테이지를 자유롭게 선택해 플레이**하는 신규 모드를 추가합니다.

* `GameManager`에 진행 모드 개념 추가: `enum RunMode { DifficultyRun, StageSelect }`. 기존 로직은 `DifficultyRun`으로 유지(하위 호환), `StageSelect`는 클리어 후 자동으로 다음 스테이지로 넘어가지 않고 스테이지 선택 화면으로 복귀.
* 별 등급 기준(제안): 점프 횟수 효율과 클리어 시간을 조합.

```
  3성: 점프 소모 없이 클리어(TryJump 실패 0회) AND 클리어시간 ≤ parTime
  2성: 점프 실패 0회 OR 클리어시간 ≤ parTime (둘 중 하나만 충족)
  1성: 클리어만 함
  ```

  `SceneInformation`에 `parTime` 필드 추가 필요.

* 해금 구조: 스테이지 그룹(예: 5개 단위)마다 "필요 별 개수" 설정, `PlayerDataManager.SaveData.stageStars` 총합이 기준을 넘으면 다음 그룹 해금. 스테이지 선택 UI에서 잠긴 스테이지는 비활성/자물쇠 아이콘 표시.
* 신규 UI: 스테이지 선택 그리드(별 개수 표시 포함).

**완료 기준**: 스테이지 선택 화면에서 스테이지를 개별 클리어하면 별이 저장되고, 그룹 해금 기준 별 개수를 채우면 다음 그룹이 열림.

**확인 필요**: 별 획득 기준(위 제안 vs 다른 기준), 그룹당 스테이지 개수 및 해금에 필요한 별 개수.

**구현 결과**: 답변받지 못해 제안값 그대로 구현. 별 기준을 "점프 소모 없이 클리어"가 아니라 **"허용 점프의 50% 이상을 남기고 클리어"** (jumpEfficiency ≥ 0.5)로 조정했습니다 — 원래 제안한 "점프 실패 0회"는 점프 실패=즉시 사망이라 클리어했다면 항상 참이 되어버려 등급 구분에 쓸 수 없었기 때문입니다. 그룹은 5개 단위, 해금 기준은 "그룹 번호 × 5 × 2"(그룹당 평균 별 2개)로 자동 확장되는 공식으로 구현(하드코딩 배열 대신)해 M8에서 스테이지가 늘어나도 그대로 적용됩니다. `GameManager.RunMode`(DifficultyRun/StageSelect) 신규 추가, `LoadSingleStage()`로 개별 스테이지 진입, 스테이지 모드는 HP 소모 없이 무제한 재도전(별 등급으로만 실력을 가리는 방식이 더 적합하다고 판단). 상세 에디터 작업은 `Docs/editor\_tasks\_M5\_M7.md` 참고.

\---

### M6. 업적 시스템

* `AchievementData.cs` (ScriptableObject 리스트): `id`, `title`, `description`, `conditionType`(enum: `TotalGold`, `AllStagesCleared`, `PerfectClear`(점프 미소모 클리어), `SkinCount`, `DifficultyCleared` 등).
* `AchievementManager.cs` (신규 싱글톤): 골드 변경/클리어/스킨 구매 등 주요 이벤트 발생 시점마다 조건 체크 → 달성 시 `PlayerDataManager.SaveData.unlockedAchievementIds`에 추가 + 팝업 알림 UI.
* M2(골드), M3(스킨), M5(별/클리어) 완료 후 착수해야 실제 이벤트 훅이 존재함 — 반드시 이 순서로 진행.

**완료 기준**: 최소 5\~8개 업적 정의, 조건 달성 시 팝업이 뜨고 저장 데이터에 반영됨.

**구현 결과**: `AchievementManager`도 `PlayerDataManager`처럼 씬 배치 없이 스스로 생성됩니다. 조건 체크는 골드/스킨/스테이지 클리어가 바뀌는 `PlayerDataManager`의 각 메서드 끝에서 자동 호출되도록 연결(별도로 이벤트를 여기저기 흩뿌리지 않고 한 곳에 모음). 실제 업적 항목(제목/설명/조건 수치)은 콘텐츠 결정이라 제가 임의로 만들지 않았고, 예시 6개만 체크리스트에 제안해뒀습니다. 상세 에디터 작업은 `Docs/editor\_tasks\_M5\_M7.md` 참고.

\---

### M7. 모바일 조작

* Unity Input System의 **On-Screen Stick / On-Screen Button** 컴포넌트를 사용해 기존 `PlayerControls.inputactions`의 `Move`/`Jump` 액션에 바인딩(코드 변경 최소화, `PlayerBall.OnMove`/`OnJump`는 그대로 재사용).
* 모바일 전용 캔버스(가상 조이스틱 + 점프 버튼)를 추가하고, 플랫폼 감지(`Application.isMobilePlatform` 또는 화면 크기 기준)로 표시 여부 토글.
* `CameraMove.cs`가 현재 하드코딩 오프셋 고정 카메라라 모바일 화면 비율에서도 크게 문제 없을 것으로 예상되나, 실기기/에디터 시뮬레이터로 확인 필요.

**완료 기준**: 모바일 빌드(또는 에디터 터치 시뮬레이션)에서 가상 조이스틱+점프 버튼만으로 스테이지 클리어 가능.

**구현 결과**: 계획과 달리 Input System의 On-Screen Stick/Button 컴포넌트는 사용하지 않았습니다 — `.inputactions` 자산에 가상 디바이스 바인딩을 추가하는 과정이 에디터 검증 없이는 깨지기 쉬워서, 대신 `PlayerBall`에 `SetMoveInput()`/`RequestJump()` 공개 메서드를 추가해 모바일 UI가 Input System을 완전히 우회해 직접 호출하는 방식으로 구현했습니다. 키보드 입력(`OnMove`/`OnJump`)과 같은 내부 변수를 공유하므로 충돌 없이 공존합니다. 상세 에디터 작업은 `Docs/editor\_tasks\_M5\_M7.md` 참고.

\---

### M8. 신규 스테이지 30개 (병행 트랙)

* 코드 작업이 아닌 콘텐츠 제작이므로 별도 마일스톤이라기보다 **M1\~M7 사이 사이에 배치해 지속 진행**하는 것을 권장합니다.
* 기술적 준비물(M1\~M5 완료 후 확정): `SceneInformation`에 `parTime`, 필요 시 `difficultyTag` 필드 추가된 최신 템플릿 씬을 만들어 이후 스테이지 제작의 베이스로 사용.
* 진행 방식 제안: 사용자가 스테이지 컨셉/난이도/사용할 신규 기믹(열쇠·문·물기둥 등)을 알려주면, 씬 구성(오브젝트 배치, `SceneInformation` 값 세팅)을 제가 진행하고 실제 플레이 느낌 튜닝은 사용자가 에디터에서 테스트하며 피드백을 주는 방식이 효율적입니다(레벨의 "재미"는 플레이 테스트 없이 코드만으로 보장하기 어려움).

\---

## 4\. 확인이 필요한 사항 (다음 세션 시작 전 답변 주시면 좋음)

1. **점프 횟수 수정**: 난이도별로 "가산" 방식(M1-1 제안)으로 바꿔도 되는지, 아니면 다른 의도(예: 모든 난이도에서 정확히 4번 고정)가 있는지.
2. **저장 코드**: 수동 복사/붙여넣기용 백업 코드가 맞는지.
3. **물기둥**: 장애물형(타이밍 통과) vs 이동보조형(분수 엘리베이터) 중 어느 쪽인지.
4. **열쇠/문**: 스테이지당 열쇠-문 관계(1:1 vs 다중).
5. **별 등급 기준**: M5 제안 기준 사용 여부, 스테이지 그룹 크기/해금 별 개수.
6. **골드 공식 수치**: M2 제안값 사용 여부(추후 튜닝 가능한 부분이라 우선 진행해도 무방).

\---

## 5\. 참고 — 발견된 부수적 이슈 (이번 요청 범위 밖, 여유 있을 때 처리)

* `DeadZone.cs`가 `GameManager.OnPlayerDead()`를 거치지 않고 직접 씬을 리로드해 HP 감소가 누락됨.
* `HUDController`의 시간 경고음 래치(`timer1/5/10`)가 씬 전환 시 리셋되지 않음.
* `MainScene.cs` 파일명과 실제 클래스명(`MainMenuController`)이 불일치.
* `Light.cs` 클래스명이 Unity 내장 `Light` 타입과 충돌(그림자 네이밍).

