# Roll Over It 2 — Phase 4 작업 지시서

- 작성일: 2026-08-15
- 갱신: 2026-08-15 (사용자 답 반영). 2026-08-21 Play 재검증은 `phase_5_1_verification.md` · `phase_5_3_verification.md`.
- 상태: P4-1~4는 Phase 5.2/5.3에서 라이브 통과(저장 패널, 실제 클리어 팝업 포함). P4-5/P4-6은 미답이라 구현하지 않음. 파이프라인 Phase는 `phase_5_implementation_plan.md`에서 닫힘.
- 대상 Unity: `6000.3.15f1`
- 기준 커밋: `master` `1ac4a9b` (`또막힘 근데 UI실력 늘음 ㄷㄷ`)
- 현황 스냅샷: `phase_3_status_report.md`. **모듈 수·카탈로그 수는 HEAD와 다를 수 있다. 구현 전에 에셋을 다시 센다.**
- 사용자 가이드: `Docs/User/phase_2_editor_guide.md`

`Docs/Archive/`와 원격 초안 PR #3/#4/#5를 구현 기준으로 쓰지 않는다.

## 0. Git 이중 확인 (작업 시작 시 다시 실행)

기획 시점(2026-08-15) 확인 결과:

|항목|사실|
|---|---|
|브랜치|`master`가 `origin/master`를 추적|
|로컬 HEAD|`1ac4a9b`|
|원격 HEAD|`origin/master` = `1ac4a9b` (fetch 후 ahead 0 / behind 0)|
|원격에만 있는 초안 PR|#3 UI 수정, #4 Phase 3 문서, #5 제품 결정. **master에 머지하지 말 것**|
|stash|`stash@{0}` `temp-working-tree`. **pop/apply 금지**|

작업 시작 절차:

1. `git fetch origin`
2. `git status -sb` — 사용자 씬/프리팹 미커밋이 있으면 덮어쓰지 말고 보고한다.
3. `git rev-list --left-right --count HEAD...origin/master`가 `0 0`이 아니면 사용자에게 확인한다. 임의 `pull`/`reset`/`stash pop` 금지.
4. 로컬만 앞선 커밋이 있으면 푸시 여부는 사용자에게 맡긴다.

## 1. 범위

막힘 수정이 먼저다. 제품 결정은 막힘이 풀린 뒤, **답을 받은 항목만** 구현한다.

### 포함 (이 순서)

1. **P4-3** Play 진입 시 `SerializedObjectNotCreatableException` (RectTransformEditor)
2. **P4-2** Shop / Achievements가 골드·제목까지 빈 화면
3. **P4-1** 도전과제 달성 팝업이 씬 전환 뒤에도 보이게
4. **P4-4** 저장/로드 창 토글 (`SceneButtonController`)
5. **P4-5** Phase 3 제품 질문 확정 (스테이지 수, 플랫폼 등)
6. **P4-6** P4-5 답이 난 항목만 구현 (`TotalStages`, 난이도, 모바일, 레거시 정리 등)

P4-3을 P4-2보다 앞에 둔다. Play 진입 때 RectTransform이 파괴되면 상점/도전과제 캔버스가 통째로 안 보일 수 있다.

각 항목은 원인을 `work_log.md`에 남긴 뒤 고친다. 추측만으로 씬을 대량 재생성하지 않는다.

### 제외 (P4-5 답이 오기 전에 하지 말 것)

- 원격 초안 PR #3/#5 통째 머지
- `stash@{0}` 적용
- 스테이지 수를 임의로 3/10/20/50 중 하나로 확정해 Catalog를 채우거나 줄이기
- MegaCity/사운드 팩 대량 삭제
- 난이도 UI 영구 삭제, 모바일 조작 배치 또는 삭제
- 도전과제 골드 보상 추가
- 저장을 파일/클라우드로 바꾸기

### 확정된 제품/구조 결정 (2026-08-15)

1. Phase 4는 막힘 4개와 Phase 3 §8 제품 질문을 모두 포함한다.
2. 저장 창 **버튼은 지금은 Main에만** 둔다. 코드는 다른 씬 인스펙터에 같은 칸을 연결하면 동작해야 한다. Shop/Achievements에 버튼을 미리 만들지는 않는다.
3. Shop/Achievements는 카드뿐 아니라 **골드·제목까지 빈 화면**이다.
4. RectTransform 예외는 **Play를 누를 때** 난다.
5. Play Mode 검증은 사용자 로컬 Unity에서 가능하다.

## 2. 현재 HEAD에서 확인된 사실

에이전트는 아래를 출발점으로 쓰고, Play Mode로 검증한 뒤에만 “고쳤다”고 쓴다.

### 2.1 도전과제 팝업

- `AchievementPopupUI`는 `MasterManager.prefab`의 `AchievementPopupCanvas`에 있다.
- `MasterManager`는 `DontDestroyOnLoad`다. 팝업 전용 DDOL은 아직 없다.
- `AchievementManager`는 `BeforeSceneLoad` 부트스트랩 + 자체 DDOL이다.
- 팝업 캔버스 `sortingOrder`는 0, `m_AdditionalShaderChannelsFlag`는 0이다. TMP가 안 보일 수 있다.
- 여섯 씬 모두에 `MasterManager` 프리팹이 있다. 두 번째 인스턴스는 `Destroy`된다. 파괴되는 쪽 `OnDisable`이 구독을 끊는지 확인한다.

### 2.2 상점 / 도전과제 (골드·제목까지 공백)

- `SkinShopUI` / `AchievementListUI`에 프리팹·컨테이너·골드/피드백 텍스트 참조가 있다.
- `Resources/Skins` 2개, `Resources/Achievements` 7개. ShopCanvas / AchievementsCanvas는 Overlay(`m_RenderMode: 0`)다.
- 카드는 런타임 `Instantiate`다. 씬 YAML 컨테이너 `m_Children: []`는 정상이다.
- Viewport `Mask` Image `m_Sprite`가 `{fileID: 0}`이다. 카드만 가릴 수는 있어도, **제목·골드까지 없으면 원인 후보가 더 넓다.**
- 우선 볼 것: Play 진입 예외(P4-3)로 캔버스/텍스트 RectTransform이 파괴됐는지, Canvas/Camera/Layer, CanvasGroup alpha, 부모 비활성, Overlay가 다른 카메라 뒤로 갔는지, Hierarchy에 텍스트 오브젝트가 남아 있는지.

### 2.3 SerializedObjectNotCreatableException — Play 시

스택은 **C# 컴파일 오류가 아니다.** Play 진입 때 Inspector가 **이미 파괴된 RectTransform**으로 `serializedObject`를 만들면 난다.

커밋 `1ac4a9b`에서 `Player.prefab`, `Canvas.prefab`, `Else.prefab`이 삭제됐다. 씬 YAML에서 그 GUID 잔여는 검색되지 않았다.

Play 때 4번 반복이면, Awake에서 파괴되는 RectTransform 4개(예: 중복 `MasterManager` UI)일 가능성이 있다. 잠긴 Inspector가 Edit Mode 오브젝트를 가리킨 채 Play에 들어가도 난다.

### 2.4 저장/로드 토글

- `saveLoadButton`에 클릭 리스너가 없다.
- `Start`의 `Toggle()`이 버튼을 `SetActive`한다. 조건이 불러오기 확인창이라, 확인창이 꺼져 있으면 버튼이 꺼진다.
- Main `saveLoadButton: {fileID: 0}`. `SavePanel`은 `m_IsActive: 1`.
- `SaveCodeUI.Instance`는 Main SavePanel에만 있다.

## 3. 공통 작업 규칙

1. 사용자 씬/프리팹 미커밋을 보존한다.
2. C# 검증은 Unity `6000.3.15f1` 배치 또는 에디터 Console이다. `dotnet build`만으로 완료를 주장하지 않는다.
3. UI 텍스트는 `BMJUA_ttf SDF 2`만 쓴다.
4. `SceneButtonController`의 빈 칸은 무시한다. 연결된 칸만 동작해야 한다.
5. Shop/Achievements 카드를 수동 배열로 되돌리지 않는다.
6. 끝난 항목마다 `work_log.md` 맨 아래에 한 블록을 추가한다. 지난 항목은 고치지 않는다.
7. 에디터 절차가 바뀌면 같은 변경 세트에서 `Docs/User/phase_2_editor_guide.md`를 고친다.
8. Play Mode 확인 없이 완료를 쓰지 않는다.
9. P4-5 답이 없는 제품 항목은 구현하지 않고 사용자에게 다시 묻는다. 추측으로 스테이지 수나 플랫폼을 확정하지 않는다.

## 4. P4-3 Play 진입 RectTransform 예외

### 목표

Play를 눌러도 `SerializedObjectNotCreatableException` / `RectTransformEditor.OnEnable`이 반복되지 않는다. UnityEditor 내장 코드를 고치지 않는다.

### 조사 순서

1. Inspector 잠금을 풀고 선택을 비운 뒤 Play한다. 그래도 나면 프로젝트 안 파괴가 원인이다.
2. Play 직후 Hierarchy에서 사라지거나 Missing이 되는 RectTransform을 찾는다. 우선: 중복 `MasterManager`, Shop/Achievements 캔버스, SavePanel, 카드 프리팹.
3. `Destroy`/`DestroyImmediate`가 Awake/OnEnable에 있는지 본다. `MasterManager` 중복 파괴가 UI RectTransform 4개를 가져가는지 센다.
4. Missing Script / Missing Prefab 인스턴스를 씬에서 찾는다.
5. 예외 직후 Shop/Achievements 텍스트 오브젝트가 Hierarchy에 남아 있는지로 P4-2와 연결한다.

### 수정 방향

- 파괴되는 중복 프리팹/잘못된 참조를 고친다. Play 중 Inspector가 죽은 오브젝트를 붙잡지 않게 한다.
- 재현이 선택 비우기만으로 사라지면 work_log에 “인스펙터 세션”으로 남기고, 프로젝트 쪽 파괴가 있으면 그쪽을 고친다.

### 완료 기준

- Main, Shop, Achievements, Stage를 각각 Play해도 같은 스택이 4번씩 반복되지 않는다.
- CS 컴파일 오류와 이 예외를 한 보고에 섞지 않는다.

## 5. P4-2 Shop / Achievements 빈 화면 (골드·제목 포함)

### 목표

Shop은 제목·골드·스킨 카드 2개가 보인다. Achievements는 제목·도전과제 카드 7개가 보인다.

### 조사 순서

1. P4-3과 같은 Play에서 Hierarchy를 본다. Canvas, Title, Gold Text가 **파괴됐는지 / 비활성인지 / 스케일 0인지 / 화면 밖인지**.
2. Game 뷰 카메라, Canvas Overlay, Sorting Order, Layer를 확인한다. Overlay인데 Game 뷰가 다른 Display이거나 해상도 0인지도 본다.
3. Console의 `[SkinShopUI]` / `[AchievementListUI]` 오류를 기록한다.
4. 텍스트 오브젝트는 있는데 `m_text`가 비었거나 TMP 폰트/셰이더 채널 문제인지 본다. 골드·제목까지 공백이면 Mask만의 문제로 단정하지 않는다.
5. `SkinShopUI`가 일반 `Transform`(RectTransform 아님)인 점은 컨트롤러로는 허용이다. 제목/골드 오브젝트 자체 활성 상태를 본다.

### 수정 방향

- Play 때 파괴되면 P4-3과 함께 고친다.
- 살아 있는데 안 보이면 Canvas/Camera/Sorting/CanvasGroup을 고친다.
- 오브젝트는 있는데 카드만 없으면 Mask/레이아웃을 고친다.
- 카드 자동 생성 코드는 유지한다.

### 완료 기준

- Shop: 제목, 보유 골드, 카드 2개, 장착/가격 표시.
- Achievements: 제목, 카드 7개, 필터가 화면을 비우지 않음.
- 해당 UI 연결 오류가 Console에 없다.

## 6. P4-1 도전과제 팝업 DDOL

### 목표

도전과제 달성 팝업이 어느 씬에서든 보이고, 씬을 바꿔도 끊기지 않는다.

### 조사·수정

- Hierarchy에서 `AchievementPopupCanvas`가 Main → 다른 씬 이후에도 살아 있는지 본다.
- 중복 `MasterManager` Destroy가 구독을 끊으면, 살아 있는 인스턴스만 구독하게 고친다.
- 기본은 MasterManager 자식 유지. Play로 안 남으면 팝업 캔버스만 분리해 `DontDestroyOnLoad`한다. 씬마다 캔버스가 쌓이면 안 된다.
- sortingOrder와 TMP Additional Shader Channels를 고친다.

### 완료 기준

- Stage 1 클리어 등 달성 시 Clear/StageSelect에서도 팝업이 보인다.
- Shop 단독 Play가 구독을 영구히 끊지 않는다.

## 7. P4-4 저장/로드 창 토글

### 확정된 구조

- **지금은** Main에만 버튼을 연결한다. Shop/Achievements/StageSelect에 저장 버튼을 새로 만들지 않는다.
- **구조는 씬에 묶지 않는다.** `SceneButtonController.saveLoadButton`이 연결된 씬이면 같은 패널을 토글해야 한다. 사용자가 나중에 다른 씬 인스펙터에 버튼만 넣으면 동작해야 한다.
- 토글 대상은 `SaveCodeUI`가 붙은 SavePanel 루트다. 불러오기 확인 팝업이 아니다.
- 버튼 GameObject를 `SetActive(false)`로 끄지 않는다. 패널만 토글한다.
- Main에서 SavePanel 기본 상태는 **숨김**, 버튼으로 연다.

### 수정 방향

1. `SaveCodeUI`에 패널 루트 `TogglePanel()` / `IsPanelVisible`을 둔다. `OnDestroy`에서 Instance를 비운다.
2. 다른 씬 버튼이 나중에 동작하려면 SavePanel(또는 `SaveCodeUI`)이 Main 언로드 뒤에도 살아 있어야 한다. `MasterManager` 아래로 옮기거나 동등한 DDOL 한 곳을 쓴다. 패널은 기본 숨김.
3. `SceneButtonController`는 `saveLoadButton` 클릭 시 `SaveCodeUI.Instance`를 찾아 토글한다. Instance가 아직 없으면 한 번 찾고, 그래도 없으면 로그만 남긴다. `if (scene == Main)` 분기는 넣지 않는다.
4. Main 인스펙터에 실제 버튼을 연결한다. `saveLoadButton: {fileID: 0}`을 코드만 고치고 끝내지 않는다.

### 완료 기준

- Main에서 버튼으로 패널이 열리고 닫힌다.
- 불러오기 확인은 기존과 같다.
- 다른 씬의 `saveLoadButton` 칸이 비어 있으면 아무 일도 없다.
- 코드에 Main 전용 하드코딩이 없다. 다른 씬에 칸만 연결하면 같은 API를 탄다. (그 씬에 버튼을 만드는 것은 이 Phase의 구현 범위가 아니다.)

## 8. P4-5 Phase 3 제품 질문 (답이 있어야 P4-6)

아래는 코드로 추측하지 않는다. **막힘(P4-1~4)과 별개로, 답이 없는 항목은 구현하지 않는다.** 답이 오면 이 절에 답을 적고 P4-6을 연다.

|ID|질문|답|
|---|---|---|
|Q1|마무리 기준: 수업/포트폴리오 데모, WebGL 배포, 스토어 출시?|미답|
|Q2|제출/출시 때 스테이지 수: 3 / 약 10 / 50 / 그 사이?|미답|
|Q3|1차 플랫폼: 에디터, WebGL, Windows, 모바일?|미답|
|Q4|모바일 조작: 1차 포함 / 코드만 유지 / 삭제?|미답|
|Q5|열쇠/문, 물기둥, 특수 발판을 이후 스테이지에서 쓰는가?|미답|
|Q6|난이도 5단계(연습~하드코어) 영구 폐기?|미답|
|Q7|MegaCity 미사용 카테고리, CasualGameSounds, vFolders 삭제 허용? Models 유지는 전제|미답|
|Q8|도전과제 달성 골드 보상? Phase 2는 제외였음|미답|
|Q9|빌드 표시 이름·회사명? 지금은 ROI1 연습 프로젝트명|미답|

계획이 필요할 때만 쓰는 기본 가정 (구현에 쓰지 않음):

- 1차 목표는 플레이 가능한 데모
- 플랫폼은 에디터 + 기존 WebGL 빌드 프로파일
- 스테이지 수·모바일·대량 삭제는 보류
- MegaCity Models와 Archive는 유지

## 9. P4-6 제품 답 반영 (P4-5 이후)

답이 온 항목만 한다. 없는 항목은 건너뛴다.

|답|할 일|
|---|---|
|Q2 스테이지 수|`StageProgression.TotalStages`, `all_clear` 설명/목표, Catalog를 그 수에 맞춘다. 없는 스테이지를 지어내지 말고, 수가 늘면 모듈 조합 절차는 `Docs/User/stage_select_ui_auto_generation.md`를 따른다|
|Q3 플랫폼|해당 빌드 프로파일 씬 목록, 해상도/종료, WebGL이면 TMP 입력·클립보드 실패 경로|
|Q4 모바일|1차 포함이면 HUD에 배치. 삭제면 미사용 스크립트만 레거시로 제거. 코드 유지면 손대지 않음|
|Q5 상호작용|안 쓰면 스크립트·프리팹을 레거시 후보로만 정리. Models는 유지|
|Q6 난이도 폐기|맞으면 Main 난이도 버튼 제거. 아니면 유지|
|Q7 에셋 삭제|허용된 폴더만 삭제. `Assets/26. MegaCity/Models` 통삭제 금지|
|Q8 도전과제 보상|넣는다고 하면 Phase 2 비범위였음을 work_log에 적고 경제 공식과 함께 구현|
|Q9 이름|`ProjectSettings` companyName / productName|

## 10. Play Mode 인수

P4-1~4 완료 전:

- [x] 코드: Play 진입 시 파괴되는 중복 MasterManager UI를 먼저 비활성화, 인스펙터 선택 해제
- [x] 코드: Shop/Achievements 컨트롤러를 RectTransform으로 바꾸고 Viewport를 RectMask2D로 교체
- [x] 코드: 팝업 캔버스 sortingOrder 200, TMP 셰이더 채널, 생존 인스턴스만 구독
- [x] 코드: Main SaveButton으로 SavePanel 토글, 기본 숨김, 씬 이름 하드코딩 없음
- [x] Main/Shop/Achievements/Stage Play 시 RectTransformEditor 예외가 반복되지 않는다 (2026-08-21 MCP Play)
- [x] Shop: 제목, 골드, 카드 2개 (2026-08-21 MCP Play)
- [x] Achievements: 제목, 카드 7개 (2026-08-21 MCP Play)
- [x] 달성 시 팝업이 Overlay에 보인다. Shop 씬에서도 DDOL 인스턴스가 보인다 (2026-08-21 Phase 5.2 강제 ShowPopup). 실제 클리어 `first_clear`는 Phase 5.3 (`phase_5_3_verification.md`)
- [x] Main 저장 버튼으로 SavePanel 표시/숨김 (2026-08-21 Phase 5.2, PersistentOverlayCanvas)
- [x] Console에 새 CS 오류가 없다 (Unity `6000.3.15f1` 배치 컴파일)
- [x] `work_log.md`에 항목이 있다
- [x] 저장 버튼 설명이 `phase_2_editor_guide.md`와 맞다

P4-5~6 완료 전:

- [ ] §8 표에 답이 적혀 있다 (미답 항목은 구현하지 않음)
- [ ] 답과 `TotalStages` / Catalog / 난이도 / 모바일 / 삭제가 모순되지 않는다

## 11. 문서 운영

- 이 파일은 Phase 4 당시 실행 기준이다. **현재 실행 기준은 `phase_5_implementation_plan.md`.**
- 큰 그림 스냅샷: `phase_3_status_report.md` (숫자보다 Phase 5 지시서와 현재 에셋 우선). Phase 3 §8은 이 문서 §8로 이관했다.
- 2026-08-21 Play 재검증: `phase_5_1_verification.md`, `phase_5_3_verification.md`
- 작업 기록: `Docs/Agent/work_log.md`
