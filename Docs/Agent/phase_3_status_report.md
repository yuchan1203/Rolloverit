# Roll Over It 2 — Phase 3 통합 현황 보고서

- 작성일: 2026-08-14
- 상태: 조사 스냅샷. 구현 완료 선언이 아니다.
- 기준 브랜치: `master` (`7448636` 기획서대로 gpt 작업 진행)
- 관련 미머지 작업: PR #3 `cursor/phase2-blocked-ui-fixes-feb4` (Phase 2 UI 막힘 수정)
- 대상 Unity: `6000.3.15f1`

이 문서는 현재 코드·에셋·문서를 대조한 결과다. `Docs/Archive/`의 완료 문구를 사실로 재사용하지 않았다. 아래에 **열린 질문**이 남아 있으면 그 항목의 완료 기준은 확정되지 않은 것이다.

## 1. 한 줄 요약

시스템 골격(모듈 스테이지, 수동 저장, 상점, 도전과제, 클리어 보상)은 Phase 2까지 코드로 들어가 있다. 게임을 마무리하려면 **출시 목표를 정하고**, **Play Mode로 Phase 2 흐름을 확인하고**, **스테이지 콘텐츠를 얼마나 만들지 결정한 뒤**, **레거시 난이도 UI·미사용 팩을 정리**해야 한다.

현재 플레이 가능한 스테이지는 카탈로그 기준 **3개**다. 코드의 `StageProgression.TotalStages`는 **50**이다. 이 간극이 “남은 작업”의 대부분이다.

## 2. 지금 실제로 있는 것

|영역|현재 사실|
|---|---|
|플레이 흐름|`Main → StageSelect → Stage → Clear → StageSelect`. Main에서 Shop/Achievements 진입|
|Build Settings|6개 씬: Main, StageSelect, Stage, Clear, Shop, Achievements|
|스테이지 콘텐츠|`StageCatalog`에 1, 2, 3만 등록. 4~50 에셋 없음|
|모듈 라이브러리|에셋 15개(Straight A~J, UP A~E) + 라이브러리 배열 끝의 빈 슬롯 1개|
|스테이지 1~3이 쓰는 모듈|1, 2, 3, 6, 9, 11~15. 미사용: 4, 5, 7, 8, 10 (Straight D/E/G/H/J)|
|스킨|2개 (`Skin 1` 무료, `Skin 2` 10G). `description`/`sortOrder` YAML 미기입|
|도전과제|7개. `all_clear` 설명이 아직 “50개 스테이지 전부 클리어”|
|저장|메모리 전용, Base64 저장 코드, SaveData v3, `lifetimeGoldEarned`|
|보상|`EconomySettings` + StageDefinition 골드 필드. master의 Stage 1~3 YAML에는 골드 필드가 없고, PR #3에서 10/10을 기록함|
|공용 매니저|`MasterManager.prefab` 아래 GameManager, AudioManager, HUDController, SkyboxController. AchievementPopupCanvas도 추가됨|
|제품 표시 이름|`companyName: DefaultCompany`, `productName: unity_practice_3d_rolling_ball_game` (ROI1 잔여)|
|Packages|저장소에 `Packages/manifest.json`이 없다. 로컬 Unity 설치에만 패키지가 있을 가능성이 크다|

Phase 2 기획서 §14 체크리스트는 파일상 전부 미체크다. 코드와 씬은 들어가 있으나, 이 환경에서 Play Mode 전체 흐름은 확인하지 못했다. **코드 존재 ≠ 인수 완료**.

## 3. 문서 구조 평가

의도한 3분할 자체는 맞다.

```text
Docs/
  README.md          전체 지도
  User/              에디터에서 사람이 따라 하는 현재 가이드
  Agent/             에이전트용 기준·리뷰·기획·작업 기록
  Archive/           과거 계획. 구현 기준으로 쓰지 않음
AGENTS.md            에이전트 진입점
```

문제는 분류가 아니라 **상태가 서로 다른 말**을 하고 있다는 점이다.

|문서|문제|
|---|---|
|`Docs/README.md`, `Docs/User/README.md`|Phase 2를 여전히 “구현 전”으로 적음. `phase_2_editor_guide.md`는 구현됐다고 적음|
|`Docs/Agent/phase_2_implementation_plan.md`|헤더가 “구현 전 승인 기획”, §2 표가 Phase 2 이전 상태, §14 전부 미체크|
|`Docs/Agent/README.md`|모듈 11개라고 적음. 실제 라이브러리는 15개+빈 슬롯|
|`Docs/Agent/code_review_2026-08-08.md`|“테스트용 C# 없음”. 실제로는 `Phase2EditModeTests.cs`가 있음 (별도 asmdef는 없음)|
|`Docs/User/stage_select_ui_auto_generation.md`|본문은 설정 완료, 끝 체크리스트는 전부 `[ ]`|
|`Docs/Archive/stage_module_guide.md`|아카이브인데 배너가 없고, “프리팹이 비어 있음”을 현재처럼 서술|
|`Docs/Archive/editor_tasks_interactions_and_assets.md`|아카이브 배너 없음. `Stage_NEW` 경로를 현재 작업처럼 안내|
|`Docs/Archive/development_plan_v2.md`|배너는 아카이브인데 본문이 “다음 세션에서 바로 착수”|
|작업 기록 규칙|이번 Phase 3 이전에는 **없었다**|

Phase 3에서 한 문서 정리:

- 이 보고서를 현재 스냅샷의 기준 문서로 둔다.
- 인덱스와 Agent README의 어긋난 상태 문구를 고친다.
- Archive 문서 두 개에 “과거 문서” 배너를 붙인다. 본문은 삭제하지 않는다.
- `Docs/Agent/work_log.md`와 작업 기록 규칙을 추가한다.

현재 가이드로 써야 하는 파일:

1. `AGENTS.md`
2. `Docs/Agent/README.md`
3. 이 보고서 (`phase_3_status_report.md`)
4. `Docs/Agent/work_log.md`
5. `Docs/User/phase_2_editor_guide.md`
6. `Docs/User/stage_select_ui_auto_generation.md`

`Docs/Archive/`와 `phase_2_implementation_plan.md`의 과거 상태 표는 역사 자료다. 새 기능을 그 표 기준으로 구현하지 않는다.

## 4. 게임을 마무리하기 위해 남은 단계

아래는 달력 일정이 아니라 **의존 순서**다. 규모는 어떤 하위 시스템이 바뀌는지로만 적는다.

### 4.1 목표 확정 (이 보고서의 열린 질문에 답이 필요)

완료의 정의가 없으면 4~50 스테이지, 모바일, 에셋 삭제를 임의로 진행할 수 없다. 우선 답을 받아야 하는 항목은 §8이다.

### 4.2 Phase 2 인수 (코드는 있음, 확인이 없음)

Unity 에디터 Play Mode에서 `Docs/User/phase_2_editor_guide.md` §13 흐름을 돈다.

- Main 저장 코드 생성/불러오기
- 포기 취소·확인
- Stage 1 클리어 → Clear 골드/별 → StageSelect 복귀
- 재클리어 보상과 최고 별 보존
- Shop 카드 2개, 구매/장착
- Achievements 카드 7개(기획서는 6개였음), 진행도
- Console 예외·Missing Reference 없음

PR #3이 머지되면 한글 Fallback, Main 버튼 겹침, Clear 죽은 다시하기, Stage 골드 YAML을 포함한 상태로 확인한다. 머지 전이면 그 증상은 아직 `master`에 있다.

메뉴 `Roll Over It > Phase 2 > Validate Phase 2 Setup`와 `Run Phase 2 Edit Mode Tests`도 에디터에서 실행한다.

### 4.3 콘텐츠 — 스테이지 수

코드는 50칸을 가정한다. 콘텐츠는 3개다.

가능한 완료 정의:

- **데모 완성**: 1~3만 다듬고, `TotalStages`와 `all_clear`를 실제 수에 맞춘다.
- **짧은 캠페인**: 10개 전후. 기존 Straight/UP 모듈 조합으로 Catalog만 늘릴 수 있다.
- **원래 50**: 모듈 종류(곡선, 함정, 열쇠/문 등)를 늘리고 Catalog를 채운다. 가장 크다.

스테이지를 늘리는 절차는 이미 `stage_select_ui_auto_generation.md` §5에 있다. 없는 것은 **어떤 모듈을 어떤 순서로 배치할지**와 **3성 시간**이다.

### 4.4 콘텐츠 — 상호작용

코드만 있고 스테이지에 안 붙어 있는 것:

- `Key` / `LockedDoor` (열쇠 스크립트는 BTM 샘플 프리팹에만 붙어 있음)
- `WaterPillar`
- `SpecialPlatform` (공 투명/발광)
- `DeadZone`
- 모바일 `MobileJoystick`, `MobileJumpButton`, `MobileControlsVisibility`

1차 완성에서 쓸지 버릴지에 따라 유지 또는 삭제한다.

### 4.5 기술 부채 (콘텐츠와 무관하게 하는 편이 안전)

|항목|이유|
|---|---|
|`StageBuilder` 실패 시 부분 생성 오브젝트 미정리|리뷰 P2. 잘못된 모듈 ID면 반쪽 스테이지가 남음|
|`StageModuleValidator` 확장|태그, Trigger, Key ID, 중복 ID, 카탈로그 누락 미검사|
|라이브러리 빈 슬롯 `{fileID: 0}` 제거|검증/테스트가 실패할 수 있음|
|`IsStageClearable()`가 항상 true|Finish가 무조건 클리어. 아이템 조건이 필요하면 여기|
|`Packages/manifest.json` 커밋|클론/에이전트 환경에서 패키지 복원이 안 됨|
|제품 이름/회사명|빌드와 창 제목이 ROI1 연습 프로젝트명|
|Skin/Achievement `sortOrder` 기입|지금은 ID 문자열 정렬에 의존|
|Play Mode 테스트 부재|Edit Mode 메뉴 테스트만 있음. asmdef 테스트는 없음|

### 4.6 레거시 정리 (목표 확정 후)

난이도 5단계 UI, `RecordUI`, 미사용 사운드 팩, MegaCity 샘플 씬은 게임이 동작하는 데 필수가 아니다. 삭제 허용 여부는 §8 질문이다. 함부로 지우면 이후 스테이지용 메시가 같이 날아갈 수 있다.

### 4.7 출시 준비 (플랫폼 답이 난 뒤)

- WebGL: TMP 입력, 긴 저장 코드, 클립보드 실패 경로
- 데스크톱: 해상도/종료
- 모바일: 터치 조작 프리팹을 HUD에 실제로 배치
- 스플래시, 아이콘, 빌드 프로파일 씬 목록

## 5. 레거시·불필요 후보

삭제는 아직 하지 않았다. **지금 지워도 된다고 단정하지 않는 것**과 **거의 확실한 잔여물**을 나눈다.

### 5.1 거의 확실한 잔여물 (게임플레이에 연결 없음)

|경로|이유|
|---|---|
|`Assets/01. Scripts/4. UI/RecordUI.cs`|씬/프리팹 참조 없음. 구 난이도 기록 UI|
|`MobileJoystick.cs`, `MobileJumpButton.cs`, `MobileControlsVisibility.cs`|배치된 오브젝트 없음. 모바일 1차에 넣을 거면 유지|
|`DeadZone.cs`, `SpecialPlatform.cs`, `WaterPillar.cs`|스테이지에 없음|
|Main 난이도 버튼 5개|씬에 활성으로 남아 있고 `Start()`에서만 숨김|
|StageSelect의 빈 `MainMenuController`|버튼 참조가 모두 None|
|Clear의 빈 `ClearSceneUI` 오브젝트, 비활성 `RestartButton`(PR #3)|Phase 2 결과 UI와 중복|
|`Assets/23. CasualGameSounds`|프로젝트 참조 없음. 실제 오디오는 `03. BGM` / `04. Effect`|
|`Assets/22. vFolders`|에디터 폴더 꾸미기. 런타임 불필요|
|`Assets/26. MegaCity/Scenes/LP_MegaCity_Demo.unity`, `LP_MegaCity_Overview.unity`|샘플 씬. Build Settings 밖|
|`unity_practice_3d_rolling_ball_game.slnx`, `3d_rolling_ball_game.slnx`|ROI1 솔루션 이름. `.gitignore`는 `*.sln`만 무시|
|`Assets/08. Prefabs/2. Else/Gide-Move.prefab`|오타 이름, 참조 없음|
|`Floor_A/B/C.prefab`, `Star.prefab`, `Item_Bundle_7.prefab`, Stage Design `Key.prefab`|현재 모듈이 안 씀|

### 5.2 지우면 안 되는 큰 폴더

|경로|이유|
|---|---|
|`Assets/26. MegaCity/Models` 등|스테이지 모듈 메시가 이 GUID를 가리킴. 폴더 통삭제 금지|
|`Assets/21. BTM_Items_Gems`의 Star/Key 메시·머티리얼|아이템 비주얼|
|`Assets/20. Fantasy Skybox`|Stage 스카이박스|
|`Assets/25. 2D Game UI Kit` 스프라이트|Main UI가 일부 참조|

### 5.3 문서 레거시

Archive 5개는 **삭제하지 말고** 배너만 유지한다. 에이전트가 여기 경로·완료 체크를 현재 작업으로 읽지 않게 하는 것이 목적이다.

## 6. Phase 2 대비 실제 구현 상태

기획서 §14를 코드 존재 여부로만 보면 다음과 같다. Play Mode 인수는 전부 미확인.

|항목|코드/에셋|Play Mode|
|---|---|---|
|저장 코드 복원, 무효 코드 거부|있음 (테스트 메뉴 포함)|미확인|
|포기 확인/취소, 무보상|있음|미확인|
|Clear 골드/별, StageSelect 복귀|있음. master는 한글/죽은 다시하기 이슈. PR #3에서 수정|미확인|
|최초/재클리어 공식|있음|미확인|
|Shop/Achievements 자동 카드|있음. 도전과제 7개(기획 6개)|미확인|
|누적 골드 구매 후 유지|있음|미확인|
|데이터만 추가하면 카드/버튼 증가|있음|미확인|
|6씬 Build Settings|있음|미확인|

Phase 2 비범위였던 것: 자동저장, 치팅 방지, 스킨 외 상점, 도전과제 보상, 사망 재시작 규칙 변경, 4~50 제작. 이 중 무엇을 1차 완성에 넣을지도 §8에 달려 있다.

## 7. 권장 문서 운영 (이번에 추가한 규칙)

스냅샷과 작업 기록을 섞지 않는다.

- **스냅샷**: 큰 조사/마일스톤이 끝날 때 `phase_N_...` 또는 이 보고서를 갱신한다.
- **작업 기록**: 작업이 끝날 때마다 `Docs/Agent/work_log.md`에 한 블록을 추가한다. 예전 항목을 고쳐 쓰지 않는다.
- **User 가이드**: 에디터에서 사람이 따라 하는 절차가 바뀌면 같은 커밋에서 `Docs/User/`를 고친다.
- **Archive**: 새 작업을 적지 않는다. 오해 소지가 있으면 배너만 보강한다.

상세 규칙은 `AGENTS.md`와 `Docs/Agent/README.md`에 있다.

## 8. 열린 질문 (답을 주시면 완료 정의를 고친다)

아래는 코드로 추측하지 않기로 한 제품 결정이다.

1. **이 게임을 마무리한다는 기준**이 수업/포트폴리오 데모인지, WebGL 배포인지, 스토어 출시인지.
2. **출시(또는 제출) 때 스테이지는 몇 개**여야 하는지. 3 / 약 10 / 50 / 그 사이.
3. **타겟 플랫폼**. 에디터 플레이, WebGL, Windows, 모바일 중 어디를 1차에 넣을지.
4. **모바일 조작**을 1차에 넣을지, 코드만 남기고 나중에 할지, 삭제할지.
5. **열쇠/문, 물기둥, 특수 발판**을 이후 스테이지에서 쓸지. 안 쓰면 스크립트·프리팹을 레거시로 지울 수 있다.
6. **난이도 5단계**(연습~하드코어)는 영구 폐기인지. 폐기가 맞으면 Main 난이도 버튼을 삭제해도 된다.
7. **MegaCity 미사용 카테고리**(Food, Nature, Props, FX), `CasualGameSounds`, `vFolders`를 저장소에서 지워도 되는지. 모듈 메시(`Models`)는 유지하는 전제.
8. **도전과제 달성 보상(골드 등)** 을 넣을지. Phase 2에서는 빼기로 되어 있다.
9. **표시 이름**. 빌드 창에 남을 게임 이름과 회사명. 지금은 ROI1 연습 프로젝트명이다.
10. **Play Mode 검증**을 사용자 로컬 Unity에서 진행할 수 있는지. 이 에이전트 환경에는 Unity 에디터가 없다.

답이 없는 동안의 기본 가정 (구현에 쓰지 않고 계획만 잡을 때):

- 1차 목표는 플레이 가능한 데모
- 플랫폼은 에디터 + 기존 WebGL 빌드 프로파일
- 4~50과 모바일은 보류
- Archive와 MegaCity Models는 유지

## 9. 답이 온 뒤의 다음 작업

답이 오면 이 보고서 §4를 확정 로드맵으로 고치고, 그에 맞는 Phase 4 구현(레거시 삭제, 스테이지 확장, 플랫폼 정리 중 선택한 것)을 시작한다. 답이 오기 전에 에셋 대량 삭제나 50스테이지 제작은 하지 않는다.
