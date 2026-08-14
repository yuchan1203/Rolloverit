# Roll Over It 2 — Phase 2 구현 기획서

## 문서 상태

- 작성일: 2026-08-08
- 상태: 승인 기획. 코드는 2026-08-08 `7448636`에 반영됨. Play Mode 전체 인수는 미완. 현재 스냅샷은 `phase_3_status_report.md`를 본다.
- 후속(2026-08-14): 제품 결정으로 스테이지 상한 20, 도전과제 골드 보상 추가, 모바일 조작·난이도 5단계 폐기. 이 문서의 비범위 표는 Phase 2 당시 기준이다.
- 주의: 아래 §2 표는 기획 당시 기준이라 현재 코드와 다르다. 새 구현의 출발점으로 쓰지 않는다.
- 대상 Unity: `6000.3.15f1`
- 구현 기준 씬: `Main → StageSelect → Stage → Clear`
- 구현 기준 데이터: `Assets/Resources/StageData/StageCatalog.asset`
- 사용자 작업 안내: `Docs/User/phase_2_editor_guide.md`

이 문서는 Phase 2 당시의 승인 기획이다. 새 작업은 `phase_3_status_report.md`와 현재 코드·에셋을 기준으로 한다. `Docs/Archive/`의 과거 난이도별 씬 계획을 구현 기준으로 사용하지 않는다.

## 1. 확정된 제품 결정

1. 저장은 자동 저장, 로컬 파일 저장, 클라우드 저장을 제공하지 않는다.
2. 사용자가 저장 코드를 생성하고 나중에 직접 불러오는 수동 저장 방식만 제공한다.
3. 골드는 `스테이지 기본 보상 + 별 등급 보너스 + 최초 클리어 보너스`로 지급한다.
4. 재클리어에도 `스테이지 기본 보상 + 별 등급 보너스`를 다시 지급한다.
5. 상점은 독립된 `Shop.unity` 씬으로 만든다.
6. 도전과제 목록은 독립된 `Achievements.unity` 씬으로 만든다.
7. 상점 카드와 도전과제 카드는 데이터 에셋을 읽어 런타임에 자동 생성한다.
8. 스테이지 포기는 확인 팝업을 거친 뒤 보상 없이 `StageSelect`로 돌아간다.
9. 스테이지 클리어 결과 화면은 이번 플레이에서 얻은 골드와 별 1~3개를 보여주고 `StageSelect`로 돌아간다.

## 2. 요청 사항별 현재 상태

|요청|현재 상태|Phase 2에서 필요한 작업|
|---|---|---|
|저장/로드|`SaveData` v2와 Base64 내보내기/가져오기 코드가 있음. Main의 로드 입력창과 피드백 연결은 비어 있음|원자적 불러오기, 버전 이관, 확인 UI, 화면 갱신, 완전한 에디터 배선|
|스테이지 포기 UI|없음. 사망은 현재 스테이지를 즉시 재시작함|포기 버튼, 확인 팝업, 일시정지 및 안전한 복귀|
|클리어/포기 후 StageSelect 복귀|클리어는 `Clear`, Clear 버튼은 `Main`으로 이동|Clear 버튼과 포기 흐름을 `StageSelect`로 통일|
|상점 화면|`SkinShopUI`가 수동 배열 방식으로 존재. 스킨 데이터 2개 존재|독립 씬, 카드 프리팹, 자동 생성, 정렬/검증|
|도전과제 화면|매니저와 데이터 6개가 존재. 목록 UI는 수동 배열이며 미달성 내용을 `???`로 숨김|독립 씬, 자동 생성, 달성/미달성 및 진행도 표시|
|클리어 골드/별 표시|실제 골드 지급이 없고 Clear의 직렬화 필드도 비어 있음. 현재 UI는 전체 누적 별만 표시|보상 트랜잭션, 결과 전달 모델, 이번 골드/별 UI|

추가 정리 대상:

- `Main.unity`와 `StageSelect.unity`에 남아 있는 불필요한 `ClearSceneUI` 컴포넌트를 제거한다.
- `Clear.unity`의 `ClearSceneUI` 텍스트 참조가 비어 있는 상태를 수정한다.
- `AchievementPopupUI`가 씬 전환 중에도 유지되도록 `MasterManager` 계층 또는 그 아래의 영속 HUD에 배치한다.
- 공용 매니저를 씬마다 새로 만들지 않고 현재 `MasterManager.prefab` 구성을 유지한다.

## 3. 범위와 비범위

### 포함

- 수동 저장 코드 생성/복사/불러오기
- 저장 데이터 버전 이관과 유효성 검사
- 클리어 보상 및 별 결과 트랜잭션
- 포기 확인 UI와 씬 복귀
- Clear 결과 화면 개편
- 스킨 상점 독립 씬과 자동 카드 생성
- 도전과제 독립 씬과 자동 카드 생성
- Main 진입 버튼과 Build Settings 등록
- Phase 2 에디터 설정/검증 도구
- 핵심 Edit Mode 및 Play Mode 테스트

### 제외

- 자동 저장, PlayerPrefs 저장, 로컬 파일 저장, 클라우드 동기화
- 저장 코드 암호화 및 치팅 방지
- 스킨 외 아이템 판매
- 도전과제 달성 보상
- 사망 시 재시작 규칙 변경
- 4~50번 스테이지 콘텐츠 제작
- 기존 코드 리뷰의 `PlayerBall` 렌더러/낙사 결합 및 `StageBuilder` 부분 생성 정리 문제

비범위 항목이 Phase 2 검증을 직접 막는 경우에만 별도 수정 근거를 남기고 최소 범위로 처리한다.

## 4. 목표 씬 흐름

```mermaid
flowchart TD
    Main["Main"] --> StageSelect["StageSelect"]
    Main --> Shop["Shop"]
    Main --> Achievements["Achievements"]
    Shop --> Main
    Achievements --> Main
    StageSelect --> Stage["Stage"]
    Stage -->|"사망"| Stage
    Stage -->|"포기 확인"| StageSelect
    Stage -->|"클리어 결과 확정"| Clear["Clear"]
    Clear -->|"스테이지 선택"| StageSelect
    StageSelect -->|"메인으로"| Main
```

씬 이름 문자열을 여러 UI 스크립트에 흩뿌리지 않는다. `GameSceneNames` 또는 동등한 단일 상수 클래스를 두고 모든 전환이 이를 사용하도록 한다.

Build Settings의 목표 순서는 다음과 같다.

1. `Main.unity`
2. `StageSelect.unity`
3. `Stage.unity`
4. `Clear.unity`
5. `Shop.unity`
6. `Achievements.unity`

## 5. 저장/로드 설계

### 5.1 저장 정책

- 게임 실행 중 상태는 `PlayerDataManager`의 메모리에만 존재한다.
- 사용자가 `저장 코드 만들기`를 누르면 현재 전체 상태를 JSON으로 직렬화하고 Base64 문자열로 변환한다.
- 생성된 코드는 선택 가능한 읽기 전용 TMP Input Field에 표시하고 클립보드 복사를 시도한다.
- 클립보드 접근이 실패해도 코드를 직접 선택해 복사할 수 있어야 한다.
- 사용자가 게임 탭을 닫으면 내보내지 않은 변경은 사라진다는 안내를 저장 패널에 항상 표시한다.
- 저장 코드는 보안 기능이 아니며 사용자가 내용을 수정할 수 있다는 점을 전제로 한다.

### 5.2 데이터 버전

`SaveData.version`을 3으로 올리고 다음 의미를 분리한다.

```text
gold                 현재 상점에서 사용할 수 있는 보유 골드
lifetimeGoldEarned   구매로 차감되지 않는 누적 획득 골드
ownedSkinIds         보유 스킨 ID
selectedSkinId       장착 스킨 ID
stageStars           스테이지별 최고 별 및 최고 기록
unlockedAchievementIds  달성한 도전과제 ID
```

`lifetimeGoldEarned`를 추가하는 이유는 현재 `TotalGoldAtLeast` 도전과제가 보유 골드를 검사하여, 상점 구매 후 달성 조건이 다시 낮아지는 문제를 막기 위해서다.

v1/v2 저장 코드를 불러올 때는 알 수 없는 과거 획득량을 복원할 수 없으므로 `lifetimeGoldEarned = max(0, gold)`로 이관한다. 이 제한을 사용자 안내서에도 기록한다.

### 5.3 안전한 불러오기

불러오기는 다음 순서를 지킨다.

1. Base64와 JSON을 임시 `SaveData`로 파싱한다.
2. 버전 이관과 정규화를 임시 데이터에만 수행한다.
3. 음수 골드, 잘못된 별 범위, 중복 스테이지 기록, 유효하지 않은 스테이지 번호를 검사한다.
4. 목록 null을 빈 목록으로 바꾸고 ID 중복을 제거한다.
5. 선택 스킨이 보유 목록에 없으면 기본 스킨으로 되돌린다.
6. 전체 검증이 성공한 경우에만 현재 `Data`를 한 번에 교체한다.
7. 실패하면 기존 플레이 데이터는 한 글자도 바꾸지 않는다.
8. 성공 후 `OnDataChanged` 이벤트를 발생시켜 현재 화면을 갱신하고 도전과제를 다시 검사한다.

알 수 없는 스킨/도전과제 ID는 미래 버전 호환을 위해 저장 데이터에서 임의 삭제하지 않는다. 현재 카탈로그에 없는 스테이지 기록은 유효한 1~20 범위인 경우 유지한다.

### 5.4 저장 UI

Main 씬에 다음 패널을 둔다.

- `SavePanel`
- `SaveCodeOutputInput` — 읽기 전용, 여러 줄
- `LoadCodeInput`
- `GenerateSaveCodeButton`
- `CopySaveCodeButton`
- `LoadSaveCodeButton`
- `LoadConfirmPanel`
- `FeedbackText`
- `SessionOnlyWarningText`

불러오기 버튼은 즉시 덮어쓰지 않고 확인 팝업을 연다. 성공/실패 후 입력창과 피드백 상태가 명확히 남아야 한다.

## 6. 골드와 클리어 결과 설계

### 6.1 데이터 기반 보상

`StageDefinition`에 스테이지별 필드를 추가한다.

```text
baseGoldReward      기본값 10
firstClearBonus     기본값 10
```

전역 `EconomySettings` ScriptableObject를 `Assets/Resources/Settings/EconomySettings.asset`에 두고 별 보너스를 관리한다.

|이번 클리어 별|기본 별 보너스|
|---:|---:|
|1|0G|
|2|5G|
|3|10G|

최종 공식:

```text
earnedGold = StageDefinition.baseGoldReward
             + EconomySettings.starBonus[earnedStars]
             + (최초 클리어 ? StageDefinition.firstClearBonus : 0)
```

기본값 기준 첫 클리어 보상은 1성 20G, 2성 25G, 3성 30G다. 재클리어 보상은 1성 10G, 2성 15G, 3성 20G다.

현재 스테이지 안의 `Item` 수집 개수는 골드 공식에 포함하지 않는다. 추후 포함하려면 `EconomySettings.goldPerCollectedItem` 같은 별도 필드로 명시적으로 확장한다.

### 6.2 단일 보상 트랜잭션

UI에서 골드를 계산하거나 지급하지 않는다. `GameManager.CompleteStage()`가 다음을 한 번만 수행한다.

1. 중복 호출 방지 플래그 확인
2. 타이머 정지
3. 이번 별 계산
4. 기존 기록을 기준으로 최초 클리어 여부 계산
5. `PlayerDataManager.CommitStageClear(...)` 호출
6. 최고 별, 최고 기록, 보유 골드, 누적 획득 골드를 한 트랜잭션으로 갱신
7. 도전과제 검사
8. 반환된 `StageClearResult`를 `GameManager.LastStageClearResult`에 저장
9. `Clear` 씬 로드

`StageClearResult`에는 최소한 다음 값이 있어야 한다.

```text
stageNumber
earnedStars
previousBestStars
newBestStars
elapsedTime
earnedGold
totalGold
isFirstClear
```

Finish 트리거가 여러 번 호출되거나 Clear UI가 다시 활성화되어도 보상은 중복 지급되지 않아야 한다.

### 6.3 Clear 화면

`ClearSceneUI`는 `LastStageClearResult`만 표시하며 보상을 변경하지 않는다.

- `StageTitleText`: `Stage N 클리어!`
- `EarnedGoldText`: `+NN G`
- `TotalGoldText`: `보유 골드 NNN G`
- `StarDisplay`: 이번 플레이에서 얻은 별 1~3개
- `FirstClearBonusText`: 최초 클리어일 때만 표시
- `StageSelectButton`: `StageSelect`로 이동

별은 문자열이 아니라 채워진 별/빈 별 이미지 3개로 표시한다. 재클리어에서 낮은 별을 받아도 결과 화면은 이번 별을 보여주고, 저장 기록은 기존 최고 별을 유지한다.

`Clear.unity`를 직접 Play하여 결과 데이터가 없을 때는 오류를 내지 않고 `결과 정보가 없습니다`를 표시하며 StageSelect 버튼은 사용할 수 있어야 한다.

## 7. 스테이지 포기 UI

공통 `Stage.unity`에 한 번만 배치한다.

### 구성

- `StageExitCanvas`
- `GiveUpButton`
- `GiveUpConfirmPanel` — 최초 비활성
- `ConfirmGiveUpButton`
- `CancelGiveUpButton`
- `StageExitUI.cs`

### 동작

1. `포기` 버튼을 누르면 입력을 막고 `Time.timeScale = 0`으로 일시정지한다.
2. `계속하기`를 누르면 팝업을 닫고 `Time.timeScale = 1`로 복구한다.
3. `포기하기`를 누르면 `GameManager.AbandonStage()`를 호출한다.
4. `AbandonStage()`는 타이머를 멈추고 보상/별/기록을 변경하지 않은 채 `StageSelect`를 로드한다.
5. 씬 전환, 오브젝트 비활성화, 예외 경로에서도 `Time.timeScale`이 1로 복구되어야 한다.

포기 확인 중에는 플레이어 이동, 점프, Finish 트리거의 중복 처리를 막는다. 사망은 기존대로 같은 스테이지를 재시작한다.

## 8. 상점 화면

### 8.1 씬과 런타임 구성

`Assets/05. Scenes/Shop.unity`를 추가한다.

- `MasterManager.prefab` 인스턴스
- Canvas와 EventSystem
- 보유 골드 텍스트
- Scroll View
- `SkinCardContainer`
- `SkinCard.prefab`
- Main 복귀 버튼
- `SkinShopUI`

`SkinShopUI`의 기존 `skins`, `skinButtons`, `skinButtonLabels` 수동 배열은 제거하고 다음 참조만 사용한다.

```text
skinCardPrefab
skinCardContainer
goldText
feedbackText
```

시작 시 `Resources/Skins`의 `SkinData`를 읽어 카드 하나씩 자동 생성한다. `sortOrder`, 그다음 `skinId` 순서로 정렬하여 플랫폼마다 순서가 바뀌지 않게 한다.

### 8.2 SkinData 확장

```text
skinId        저장에 쓰는 영구 고유 ID
displayName
description
cost
baseColor
previewSprite 선택값
sortOrder
```

카드는 미보유/보유/장착 중 상태를 분명히 표시한다. 구매 성공 시 골드를 차감하고 즉시 장착할 수 있다. 골드가 부족하거나 ID가 중복된 경우 조용히 실패하지 않고 피드백과 Console 진단을 남긴다.

`skinId`는 출시 후 변경하지 않는다. 표시 이름, 가격, 색, 정렬 순서는 자유롭게 바꿀 수 있다.

## 9. 도전과제 화면

### 9.1 씬과 런타임 구성

`Assets/05. Scenes/Achievements.unity`를 추가한다.

- `MasterManager.prefab` 인스턴스
- Canvas와 EventSystem
- 전체/달성/미달성 필터 버튼
- Scroll View
- `AchievementCardContainer`
- `AchievementCard.prefab`
- Main 복귀 버튼
- `AchievementListUI`

`AchievementListUI`의 수동 `achievementTexts` 배열은 제거한다. 시작 시 `Resources/Achievements`의 데이터를 읽고 `sortOrder`, 그다음 `achievementId` 순서로 카드를 자동 생성한다.

### 9.2 표시 규칙

미달성 도전과제도 기본적으로 다음 정보를 공개한다.

- 제목
- 설명
- 현재 진행도와 목표값
- `달성` 또는 `미달성` 상태

기존의 `[미달성] ???` 표시는 사용하지 않는다. 추후 비밀 도전과제가 필요할 때만 `hideUntilUnlocked` 옵션을 추가하고 기본값은 꺼짐으로 둔다.

`AchievementData`에는 다음 편집 필드를 추가한다.

```text
achievementId
title
description
conditionType
requiredValue
icon 선택값
sortOrder
hideUntilUnlocked 기본 false
```

`AchievementManager`는 조건 판정과 함께 `GetProgress(AchievementData)`를 제공한다. `TotalGoldAtLeast`는 보유 골드가 아니라 `lifetimeGoldEarned`를 기준으로 한다.

## 10. 에디터 확장 기반

### 10.1 Phase 2 설정 도구

`Assets/01. Scripts/6. Editor/Phase2UISetupTool.cs`에 다음 메뉴를 제공한다.

```text
Roll Over It > Phase 2 > Create Missing UI Assets
Roll Over It > Phase 2 > Validate Phase 2 Setup
```

`Create Missing UI Assets`는 없는 씬, 카드 프리팹, `EconomySettings.asset`의 기본 골격만 만든다. 이미 존재하는 씬이나 사용자가 수정한 프리팹을 덮어쓰지 않는다. 사용자 확인 없이 현재 열린 씬을 저장하거나 교체하지 않는다.

### 10.2 검증 항목

- Build Settings에 6개 목표 씬이 모두 등록됨
- 각 씬에 EventSystem이 정확히 하나 있음
- Shop/Achievements 씬의 카드 프리팹과 컨테이너 참조가 연결됨
- Clear 화면의 필수 텍스트/별/버튼 참조가 연결됨
- Stage의 포기 버튼과 확인 패널 참조가 연결됨
- `EconomySettings.asset`이 존재하고 별 보너스가 음수가 아님
- StageCatalog의 모든 StageDefinition 보상 값이 음수가 아님
- `skinId`, `achievementId`, `stageNumber`가 비어 있거나 중복되지 않음
- 스킨 가격과 도전과제 목표값이 유효함
- `MasterManager.prefab`의 기존 네 공용 매니저 구성이 보존됨

검증 결과는 에셋 경로와 수정 방법을 포함한 오류/경고로 출력한다.

## 11. 구현 순서

### P2-1 — 데이터와 수동 저장

- `SaveData` v3 및 이관기
- 원자적 Import와 `OnDataChanged`
- Main 저장 패널 완성
- 유효/무효/구버전 저장 코드 Edit Mode 테스트

### P2-2 — 보상 트랜잭션과 Clear

- `EconomySettings`
- StageDefinition 보상 필드
- `StageClearResult`
- 중복 없는 클리어 커밋
- Clear 결과 화면과 StageSelect 복귀

### P2-3 — 포기와 씬 전환 정리

- 중앙 씬 이름/전환 진입점
- `StageExitUI`
- 포기 확인, 취소, 복귀
- Main/StageSelect의 잘못된 `ClearSceneUI` 정리

### P2-4 — 자동 생성 상점

- SkinData 편집 필드 확장
- `SkinCard` 프리팹과 바인더
- Shop 씬 및 Main 진입 버튼
- 구매/장착/골드 부족 검증

### P2-5 — 자동 생성 도전과제

- AchievementData 편집 필드 확장
- 진행도 API
- `AchievementCard` 프리팹과 필터
- Achievements 씬 및 Main 진입 버튼
- 영속 업적 팝업 배치 정리

### P2-6 — 에디터 도구와 전체 검증

- 생성/검증 메뉴
- Build Settings 갱신
- 사용자 안내서와 실제 Inspector 이름 일치 확인
- Unity 배치 모드 컴파일
- Play Mode 전체 흐름 확인

각 단계는 독립 커밋이 가능하도록 구성하되, 사용자 요청이 없는 한 임의로 브랜치 생성·푸시·머지하지 않는다.

## 12. 테스트와 완료 기준

### Edit Mode 자동 테스트

- 최초/재클리어의 1~3성 골드 공식
- 재클리어 보상 지급과 최고 별/최고 기록 유지
- Finish 중복 호출 시 1회만 지급
- 포기 시 골드, 별, 최고 기록이 변하지 않음
- v1/v2 → v3 이관
- 잘못된 저장 코드가 현재 데이터를 변경하지 않음
- 중복 스킨/도전과제 ID 검출
- 상점/도전과제 정렬 순서 고정
- 도전과제 진행도 및 누적 골드 판정

### Play Mode 확인 흐름

1. `Main → StageSelect → Stage 1` 진입
2. 포기 버튼 → 취소 후 플레이 재개
3. 포기 버튼 → 확인 후 StageSelect 복귀 및 무보상 확인
4. Stage 1 클리어 → Clear에서 이번 별과 골드 확인
5. Clear 버튼 → StageSelect 복귀 및 별 갱신 확인
6. Stage 1 재클리어 → 재클리어 골드 지급과 최고 별 보존 확인
7. Main → Shop → 카드 2개 자동 생성, 구매/장착 확인
8. Main → Achievements → 6개 카드 자동 생성, 달성/미달성/진행도 확인
9. 저장 코드 생성 → 데이터 변경 → 코드 불러오기 → 전체 상태 복원 확인
10. Console에 예외와 Missing Reference가 없는지 확인

### 플랫폼 확인

- Unity `6000.3.15f1` 에디터 Play Mode
- 대상 Unity Play/WebGL 환경에서 TMP 입력, 긴 저장 코드 선택, 붙여넣기, 클립보드 실패 대체 경로
- C# 검증은 Unity 배치 모드로 수행하며 외부 `dotnet build` 결과를 완료 근거로 사용하지 않음

## 13. 에이전트 작업 규칙

1. 작업 전 `git status --short`를 확인하고 사용자 씬/프리팹 변경을 보존한다.
2. 씬과 프리팹을 수정하기 전 현재 직렬화 참조와 중첩 프리팹 관계를 확인한다.
3. 보상 지급은 UI가 아니라 데이터 계층의 단일 트랜잭션으로 처리한다.
4. 자동 생성 목록은 `Resources.LoadAll`의 반환 순서에 의존하지 않고 명시적으로 정렬한다.
5. 새 저장 필드는 반드시 버전 이관과 null/범위 보정을 함께 구현한다.
6. Setup Tool은 기존 에셋을 자동 덮어쓰지 않는다.
7. 컴파일 성공만으로 UI 완료를 주장하지 않고 Play Mode 화면 흐름을 확인한다.
8. 구현 후 `Docs/User/phase_2_editor_guide.md`의 메뉴명과 Inspector 필드를 실제 코드에 맞게 갱신한다.

## 14. 최종 인수 체크리스트

코드와 씬은 들어가 있다. 아래 칸은 Play Mode로 확인한 뒤에만 체크한다. 현황은 `phase_3_status_report.md` §6.

- [ ] 자동 저장 없이 저장 코드로 전체 상태를 복원할 수 있다.
- [ ] 무효 코드가 현재 데이터를 손상시키지 않는다.
- [ ] 포기 확인/취소가 동작하고 확인 시 StageSelect로 간다.
- [ ] 포기에는 골드와 별이 지급되지 않는다.
- [ ] 클리어 결과에 이번 골드와 별 1~3개가 표시된다.
- [ ] 클리어 화면의 버튼이 StageSelect로 간다.
- [ ] 최초 및 재클리어 보상 공식이 정확하다.
- [ ] Shop 씬이 스킨 데이터를 자동으로 카드화한다.
- [ ] Achievements 씬이 달성/미달성 데이터를 자동으로 카드화한다.
- [ ] 도전과제 누적 골드는 구매 후에도 감소하지 않는다.
- [ ] 새 스킨/도전과제/스테이지 데이터 추가 시 코드와 수동 배열 편집이 필요 없다.
- [ ] 6개 씬이 Build Settings에 있고 전체 Play Mode 흐름에 예외가 없다.
