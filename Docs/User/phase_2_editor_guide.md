# Phase 2 Unity 에디터 사용 안내서

## 이 문서의 상태

이 문서는 `Docs/Agent/phase_2_implementation_plan.md`에 따라 Phase 2 코드와 UI 기반이 구현된 뒤, 사용자가 스테이지 보상·스킨·도전과제를 에디터에서 추가하고 점검하는 방법을 설명합니다.

Phase 2의 코드·기본 UI 에셋·6개 씬은 구현되어 있습니다. UI 디자인을 바꾸기 전에는 아래 검증 메뉴를 실행해 연결 상태를 확인하세요.

기준 Unity 버전은 `6000.3.15f1`입니다.

## TMP 한글 폰트 규칙

모든 TextMeshPro UI 텍스트에는 `BMJUA_ttf SDF 2`를 사용합니다. `LiberationSans SDF`는 한글 글리프를 포함하지 않으므로 사용하지 않습니다. 기존 UI를 일괄 전환하거나 작업 후 확인할 때는 Unity 상단 메뉴를 사용하세요.

```text
Roll Over It > Typography > Apply BMJUA_ttf SDF 2 To All TMP Text
Roll Over It > Typography > Validate BMJUA_ttf SDF 2 Usage
```

새 TMP 텍스트를 생성하는 도구도 기본적으로 `BMJUA_ttf SDF 2`를 지정합니다.

## 1. Phase 2에서 완성될 화면 흐름

- Main에서 스테이지 선택, 상점, 도전과제 화면으로 이동합니다.
- Stage에서 포기 버튼을 누르면 확인창이 열립니다.
- 포기를 확정하면 보상 없이 StageSelect로 돌아갑니다.
- 스테이지를 클리어하면 Clear 화면에서 이번 골드와 별 1~3개를 확인합니다.
- Clear의 스테이지 선택 버튼을 누르면 StageSelect로 돌아갑니다.
- Shop과 Achievements는 각각 독립된 씬입니다.
- 진행은 이 기기 PlayerPrefs에 남습니다. Main 저장 패널에서 저장 코드를 만들면 다른 기기로 옮길 수 있습니다.
- 클라우드 저장은 같은 패널의 계정(이메일·비밀번호) 로그인 후에만 됩니다. 게임 안 회원가입은 없습니다.

## 2. 최초 1회 Phase 2 UI 설정

프로젝트에 아직 없는 공통 에셋과 독립 화면만 만들 때는 Unity 상단 메뉴에서 다음을 실행합니다.

```text
Roll Over It > Phase 2 > Create Missing UI Assets
```

이 메뉴는 없는 기본 에셋만 만듭니다.

- `Assets/05. Scenes/Shop.unity`
- `Assets/05. Scenes/Achievements.unity`
- 상점 카드 프리팹
- 도전과제 카드 프리팹
- `Assets/Resources/Settings/EconomySettings.asset`

이 메뉴는 이미 사용자가 수정한 씬이나 프리팹을 덮어쓰지 않습니다. 기존 Main/Stage/Clear 씬의 비어 있는 Phase 2 참조까지 설치해야 하면, 씬을 저장한 뒤 다음 명시적 메뉴를 실행합니다.

```text
Roll Over It > Phase 2 > Install Phase 2 UI Into Existing Scenes
```

이 메뉴는 이름이 겹치지 않는 `SavePanel`, `StageExitCanvas`, `Phase2ClearResult`, Main의 상점/도전과제 진입 버튼만 추가합니다. 또한 Main/StageSelect에 잘못 남은 `ClearSceneUI`를 제거하고 Build Settings를 6개 씬 순서로 갱신합니다.

생성 또는 설치 결과를 확인한 뒤 아래 검증 메뉴를 실행하세요.

```text
Roll Over It > Phase 2 > Validate Phase 2 Setup
```

Console에 오류가 나오면 메시지에 표시된 에셋과 필드를 먼저 확인합니다.

코드·저장·보상 규칙의 자동 확인은 다음 메뉴로 실행합니다.

```text
Roll Over It > Phase 2 > Run Phase 2 Edit Mode Tests
```

현재 이 검증은 최초/재클리어 보상, 최고 기록 보존, v2 저장 이관, 잘못된 코드의 원자적 거부, 누적 골드 도전과제, 포기 확인 중 입력 차단, 현재 콘텐츠 ID, 클라우드 newer-wins, 기본값 판정을 검사합니다.

## 3. Build Settings 확인

`File > Build Profiles`의 Scene List에 다음 씬이 모두 있어야 합니다.

1. `Assets/05. Scenes/Main.unity`
2. `Assets/05. Scenes/StageSelect.unity`
3. `Assets/05. Scenes/Stage.unity`
4. `Assets/05. Scenes/Clear.unity`
5. `Assets/05. Scenes/Shop.unity`
6. `Assets/05. Scenes/Achievements.unity`

Shop 또는 Achievements 버튼을 눌렀을 때 씬을 찾을 수 없다는 오류가 나오면 이 목록을 확인하세요.

## 3.1 씬 이동 버튼

메뉴 씬의 이동 버튼은 `SceneButtonController` 하나에 모읍니다. 쓸 버튼만 Inspector에 연결하고, 필요 없는 칸은 비워 둡니다.

|필드|이동 씬|
|---|---|
|플레이|StageSelect|
|상점|Shop|
|도전과제|Achievements|
|돌아가기|Main|

현재 Main은 플레이/상점/도전과제를 연결하고, StageSelect는 상점/도전과제/돌아가기를 연결합니다. Shop과 Achievements의 `Main Button`은 아직 각 화면 UI의 UnityEvent입니다.

포기 확인(`StageExitUI`)과 Clear 결과(`ClearSceneUI`)는 이 컴포넌트를 쓰지 않습니다.

## 4. 저장하고 불러오는 방법

저장 데이터는 게임 실행 중 메모리에만 있습니다. 자동 저장은 하지 않습니다.

Main의 `SaveButton`은 `SceneButtonController.saveLoadButton`에 연결되어 있습니다. 버튼을 누르면 `SavePanel`이 열리거나 닫힙니다. SavePanel은 처음부터 숨겨져 있고, 버튼 자체는 끄지 않습니다.

Play를 시작하면 SavePanel은 `MasterManager` 아래 `PersistentOverlayCanvas`(항상 켜진 Overlay, sorting 150)로 옮겨집니다. 도전과제 팝업 캔버스(`AchievementPopupCanvas`, sorting 200)와는 분리되어 있습니다. 팝업 캔버스는 평소 꺼져 있고, 알림을 띄울 때만 켜집니다.

상점·도전과제·스테이지 선택처럼 Main이 아닌 화면으로 넘어가면 저장 패널과 불러오기 확인창은 자동으로 닫힙니다. 다른 씬에도 같은 칸에 버튼을 연결하면 같은 패널을 토글합니다. 지금은 Main에만 버튼을 두었습니다.

### 저장

1. Main 화면에서 저장 패널을 엽니다.
2. `저장 코드 만들기`를 누릅니다.
3. 코드가 클립보드에 복사되면 메모장처럼 안전한 곳에 붙여넣어 보관합니다.
4. 자동 복사가 되지 않으면 출력 입력창의 전체 코드를 직접 선택해 복사합니다.

### 불러오기

1. Main 화면의 불러오기 입력창에 저장 코드를 붙여넣습니다.
2. `불러오기`를 누릅니다.
3. 현재 진행 상황을 교체한다는 확인창에서 다시 승인합니다.
4. 성공 메시지와 보유 골드·스테이지 별·스킨 상태를 확인합니다.

잘못된 코드를 입력하면 현재 데이터는 그대로 유지되어야 합니다.

주의할 점:

- 게임 탭이나 브라우저를 닫기 전에 새 저장 코드를 만들지 않으면 그 세션의 변경은 사라집니다.
- 저장 코드는 암호가 아니므로 공개된 장소에 올릴 필요는 없습니다.
- 구버전 저장 코드는 불러올 수 있지만, 과거에 이미 사용한 골드까지 정확히 계산할 수는 없습니다.

## 5. 스테이지 골드 보상 조정

각 스테이지의 기본 보상과 최초 클리어 보너스는 StageDefinition에서 조정합니다.

경로:

```text
Assets/Resources/StageData/Stage N.asset
```

Inspector에서 다음 값을 설정합니다.

- `Base Gold Reward`: 클리어할 때마다 지급하는 기본 골드
- `First Clear Bonus`: 해당 스테이지를 처음 클리어할 때 한 번만 추가 지급하는 골드

권장 시작값:

- Base Gold Reward: `10`
- First Clear Bonus: `10`

별 보너스는 다음 에셋에서 전체 스테이지에 공통으로 설정합니다.

```text
Assets/Resources/Settings/EconomySettings.asset
```

기본값:

- 1 Star Bonus: `0`
- 2 Star Bonus: `5`
- 3 Star Bonus: `10`

계산 예시:

|상황|계산|획득 골드|
|---|---|---:|
|첫 1성 클리어|10 + 0 + 10|20G|
|첫 3성 클리어|10 + 10 + 10|30G|
|재도전 2성 클리어|10 + 5|15G|
|재도전 3성 클리어|10 + 10|20G|

스테이지 안의 Item 개수는 현재 골드에 포함되지 않습니다.

값을 바꾼 뒤 `Validate Phase 2 Setup`을 실행하여 음수나 누락된 설정이 없는지 확인하세요.

## 6. 새 스킨을 상점에 추가하기

상점 버튼은 수동 배열에 연결하지 않습니다. 올바른 폴더에 SkinData를 만들면 Shop 화면이 자동으로 카드를 생성합니다.

### 만들기

1. Project 창에서 `Assets/Resources/Skins/`를 엽니다.
2. 우클릭 후 `Create > Roll Over It > Skin Data`를 선택합니다.
3. 알아보기 쉬운 에셋 이름을 지정합니다.
4. Inspector 필드를 채웁니다.

### 필드 의미

- `Skin Id`: 저장 데이터에 들어가는 고유 ID
- `Display Name`: 상점에 표시할 이름
- `Description`: 설명
- `Cost`: 가격
- `Base Color`: 플레이어 공에 적용할 색
- `Preview Sprite`: 카드 미리보기 이미지, 없어도 됨
- `Sort Order`: 상점 표시 순서

### 중요한 규칙

- `Skin Id`는 다른 스킨과 중복되면 안 됩니다.
- 배포 후 `Skin Id`를 바꾸면 기존 저장 코드의 보유 정보와 연결이 끊깁니다.
- 표시 이름, 가격, 색상, 설명, 정렬 순서는 나중에 바꿔도 됩니다.
- 가격은 0 이상이어야 합니다.

Play Mode에서 Main → Shop으로 이동하면 새 카드가 자동으로 나타나야 합니다.

## 7. 새 도전과제 추가하기

도전과제도 수동 텍스트 배열에 연결하지 않습니다. AchievementData를 추가하면 목록 화면이 자동으로 카드를 생성합니다.

### 만들기

1. Project 창에서 `Assets/Resources/Achievements/`를 엽니다.
2. 우클릭 후 `Create > Roll Over It > Achievement Data`를 선택합니다.
3. Inspector 필드를 채웁니다.

### 필드 의미

- `Achievement Id`: 저장에 쓰는 영구 고유 ID
- `Title`: 제목
- `Description`: 달성 조건 설명
- `Condition Type`: 판정할 조건 종류
- `Required Value`: 목표 수치
- `Icon`: 카드 아이콘, 없어도 됨
- `Sort Order`: 목록 표시 순서
- `Hide Until Unlocked`: 비밀 도전과제일 때만 켬

### 현재 조건 종류

|Condition Type|의미|Required Value|
|---|---|---:|
|TotalGoldAtLeast|지금까지 획득한 누적 골드가 목표 이상|골드 수|
|AnyStageCleared|스테이지를 하나 이상 클리어|사용하지 않음|
|AllStagesCleared|전체 50개 스테이지 클리어|사용하지 않음|
|SkinCountAtLeast|보유 스킨 수가 목표 이상|스킨 수|
|TotalStarsAtLeast|스테이지 최고 별 합계가 목표 이상|별 수|

기본적으로 미달성 도전과제도 제목, 설명, 현재 진행도와 목표를 보여줍니다. 정말 숨겨야 하는 도전과제에만 `Hide Until Unlocked`를 켜세요.

`Achievement Id`는 중복하거나 출시 후 변경하지 않습니다.

## 8. 상점 카드 디자인 변경

Shop 씬에서 카드가 들어가는 곳은 `SkinCardContainer`입니다. 개별 카드 모양은 카드 프리팹 하나를 수정해 전체에 적용합니다.

카드 프리팹에는 다음 표시 영역이 있어야 합니다.

- Preview Image
- Name Text
- Description Text
- Price/State Text
- Action Button

Action Button의 On Click을 Inspector에서 스킨마다 따로 연결하지 마세요. `SkinShopUI`가 생성할 때 자동으로 연결합니다.

Scroll View의 Content에 `Vertical Layout Group` 또는 `Grid Layout Group`과 `Content Size Fitter`를 사용하면 스킨 수가 늘어도 자동으로 길이가 맞춰집니다.

## 9. 도전과제 카드 디자인 변경

Achievements 씬에서 카드가 들어가는 곳은 `AchievementCardContainer`입니다. 카드 프리팹 하나를 수정하면 전체 도전과제에 적용됩니다.

카드 프리팹에는 다음 표시 영역이 있어야 합니다.

- Icon Image
- Title Text
- Description Text
- Progress Text
- Status Text 또는 달성 표시

전체/달성/미달성 필터 버튼은 카드 데이터를 다시 만들지 않고 현재 카드의 표시 여부만 갱신하도록 구성됩니다.

## 10. 포기 UI 확인과 수정

포기 UI는 공통 `Assets/05. Scenes/Stage.unity`에 한 번만 있습니다. 각 StageDefinition이나 모듈 프리팹에 복제하지 마세요.

Hierarchy에서 다음 구성을 확인합니다.

```text
StageExitCanvas
├─ GiveUpButton
└─ GiveUpConfirmPanel
   ├─ ConfirmGiveUpButton
   └─ CancelGiveUpButton
```

완료 동작:

- GiveUpButton을 누르면 게임이 멈추고 확인창이 열립니다.
- 취소하면 게임이 다시 움직입니다.
- 확인하면 골드와 별을 받지 않고 StageSelect로 돌아갑니다.

확인창을 닫은 뒤 게임이 계속 멈춰 있다면 Console 오류와 `Time.timeScale` 복구 경로를 점검해야 합니다.

## 11. Clear 화면 확인과 수정

`Assets/05. Scenes/Clear.unity`의 `ClearSceneUI`에는 다음 참조가 연결되어야 합니다.

- Stage Title Text
- Earned Gold Text
- Total Gold Text
- 별 이미지 3개
- First Clear Bonus Text
- Stage Select Button

이 화면에서 표시하는 별은 이번 클리어 결과입니다. StageSelect 버튼에 저장되는 별은 지금까지 받은 최고 별입니다.

예를 들어 이전에 3성을 받고 이번에 1성을 받으면:

- Clear 화면: 1성
- StageSelect 기록: 3성 유지
- 골드: 이번 1성 기준 재클리어 보상 지급

Clear 씬에서 골드를 직접 더하는 On Click 이벤트나 별도 스크립트를 만들지 마세요. 보상은 Stage에서 Clear로 넘어가기 전에 한 번만 확정됩니다.

## 12. 새 씬의 공용 매니저

Shop과 Achievements 씬에는 직접 Play Mode를 시작할 수 있도록 `MasterManager.prefab` 인스턴스를 둡니다.

`MasterManager.prefab` 아래에는 다음 네 공용 매니저가 유지되어야 합니다.

- GameManager
- AudioManager
- HUDController
- SkyboxController

각 씬에 이 네 프리팹을 따로 배치하지 마세요. Main에서 이동해 온 경우 기존 MasterManager가 유지되고 새 중복 인스턴스는 자동으로 정리됩니다.

## 13. 전체 Play Mode 확인 순서

1. `Main.unity`를 열고 Play합니다.
2. `SaveButton`으로 저장 패널을 연 뒤, `저장 코드 만들기`를 눌러 코드가 표시되는지 확인합니다.
3. 같은 버튼으로 패널이 다시 숨겨지는지 확인합니다.
4. StageSelect에서 Stage 1에 들어갑니다.
5. 포기 버튼을 누른 뒤 취소하여 플레이가 재개되는지 확인합니다.
6. 다시 포기하고 확인하여 StageSelect로 돌아오는지 확인합니다.
7. 골드와 별이 늘지 않았는지 확인합니다.
8. Stage 1을 클리어합니다.
9. Clear 화면에 이번 골드와 별 1~3개가 보이는지 확인합니다.
10. StageSelect 버튼으로 돌아가 별이 갱신됐는지 확인합니다.
11. Stage 1을 다시 클리어해 재클리어 골드가 지급되는지 확인합니다.
12. Main → Shop에서 제목·골드·스킨 카드 2개가 보이는지 확인합니다.
13. 스킨을 구매하고 장착한 뒤 Stage에서 색이 적용되는지 확인합니다.
14. Main → Achievements에서 제목과 카드 7개가 보이는지 확인합니다.
15. 스테이지 클리어 등 달성 시 팝업이 씬을 바꿔도 보이는지 확인합니다.
16. 새 저장 코드를 생성합니다.
17. 데이터를 일부 변경한 뒤 저장 코드를 불러와 이전 상태가 복원되는지 확인합니다.
18. Console에 `SerializedObjectNotCreatableException`과 Missing Reference가 없는지 확인합니다.

## 14. 문제 해결

### Shop 또는 Achievements 버튼을 눌러도 이동하지 않음

- 씬 파일 이름이 정확히 `Shop`, `Achievements`인지 확인
- Build Settings Scene List 확인
- Console의 씬 로드 오류 확인

### 데이터 에셋을 추가했는데 카드가 안 나옴

- 스킨 경로가 `Assets/Resources/Skins/`인지 확인
- 도전과제 경로가 `Assets/Resources/Achievements/`인지 확인
- ID가 비어 있거나 중복되지 않았는지 확인
- 카드 프리팹과 Container가 UI 컴포넌트에 연결됐는지 확인
- Shop/Achievements 캔버스 아래에 일반 Transform(RectTransform 아님) 자식이 없는지 확인. `SkinShopUI`/`AchievementListUI`는 RectTransform이어야 합니다.
- `Validate Phase 2 Setup` 실행

### 저장 버튼을 눌렀는데 패널이 안 보임

- Play 중 Hierarchy에서 SavePanel 부모가 `PersistentOverlayCanvas`인지 확인합니다. `AchievementPopupCanvas` 아래면 팝업이 꺼져 있어 패널도 안 보입니다.
- 버튼 GameObject 자체가 꺼지지 않았는지 확인합니다. 꺼지는 대상은 패널뿐입니다.

### 저장 코드를 만들었지만 복사되지 않음

- 출력 입력창에서 코드를 직접 전체 선택해 복사
- Unity Play/WebGL 브라우저의 클립보드 권한 확인
- 코드가 화면에 표시됐다면 저장 생성 자체는 성공한 것임

### 저장 코드를 불러와도 아무 변화가 없음

- 확인 팝업에서 최종 승인을 했는지 확인
- 앞뒤 공백을 제외한 전체 코드를 붙여넣었는지 확인
- 피드백 텍스트와 Console 확인
- 잘못된 코드는 현재 데이터를 보호하기 위해 적용되지 않음

### 클리어했는데 골드가 두 번 늘어남

- Clear 버튼 On Click에 골드 지급 메서드가 연결되지 않았는지 확인
- Finish 오브젝트에 보상 스크립트를 별도로 붙이지 않았는지 확인
- `GameManager.CompleteStage()`의 중복 방지 검증 실패이므로 구현 에이전트에게 전달

### 포기 후 다음 화면에서도 게임이 멈춤

- `StageExitUI`가 비활성화/씬 전환 시 `Time.timeScale = 1`로 복구하는지 확인
- Console 예외 확인

## 15. 콘텐츠 추가 후 체크리스트

- [ ] 새 StageDefinition의 골드 값이 0 이상이다.
- [ ] 새 SkinData가 Resources/Skins 아래에 있다.
- [ ] 새 Skin Id가 고유하고 출시 후 바뀌지 않는다.
- [ ] 새 AchievementData가 Resources/Achievements 아래에 있다.
- [ ] 새 Achievement Id가 고유하고 목표값이 올바르다.
- [ ] Phase 2 검증 메뉴가 오류 없이 완료된다.
- [ ] Play Mode에서 새 카드가 자동 생성된다.
- [ ] 저장 코드를 생성하고 다시 불러와 새 콘텐츠 상태가 복원된다.
