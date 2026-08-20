# Phase 5.1 검증 기록 — 2026-08-21

- 상태: 조사·라이브 검증 기록. 구현 완료 선언이 아니다.
- 대상 Unity: `6000.3.15f1` (에디터 MCP `editor_status` = `ready`)
- 기준 HEAD: `master` `02eb494` (`Enable Unity CLI agent control and track UPM manifests.`)
- 실행 기준: `phase_5_implementation_plan.md`
- Overlay UI 화면 확인은 `capture_game_view` `source=screen`만 사용했다. `screenshot` `view=game`은 Overlay 캔버스를 빠뜨린다.

`Docs/Archive/`와 원격 초안 PR #3/#4/#5를 현재 사실로 쓰지 않았다.

## 1. Git · 클라우드

|항목|사실|
|---|---|
|원격|`https://github.com/yuchan1203/roll-over-it-2.git` (private)|
|기본 브랜치|`master`가 `origin/master`를 추적|
|fetch 후|`HEAD...origin/master` = `0 0`|
|로컬 전용 커밋|없음|
|작업 트리|`Assets/13. Build Profiles/Web - Desktop - Development.asset`만 수정. 내용 diff는 비어 있고 LF/CRLF 경고만 난다. **커밋·리셋하지 않음**|
|stash|`stash@{0}` `temp-working-tree` (21 files). **pop/apply 금지**|
|초안 PR|`#3` UI, `#4` Phase 3 문서, `#5` 제품 결정(20스테이지·모바일/난이도 제거). 모두 DRAFT. **master에 머지하지 말 것**|
|머지된 PR|`#1` 스테이지 오버홀, `#2` 모듈 시스템|

## 2. 파이프라인 · 에디터

|항목|사실|
|---|---|
|에디터|프로젝트 경로 일치, Play Mode 시작 전 `stopped`, 컴파일 중 아님|
|`EditorUtility.scriptCompilationFailed`|`False`|
|활성 빌드 타깃|WebGL|
|활성 빌드 프로파일|`Web - Desktop - Development` (Release 프로파일은 비활성)|
|Build Settings 씬|Main, StageSelect, Stage, Clear, Shop, Achievements (6개, 모두 enabled)|
|UPM|`Packages/manifest.json` 추적됨. `com.unity.pipeline` `0.5.0-exp.1` 직접 의존|
|Test Framework 테스트|`list_tests` = 0. Edit Mode는 메뉴 `Phase2EditModeTests`만 있음. 프로젝트 asmdef 테스트 없음|
|Cursor MCP|`.cursor/mcp.json`의 `unity` 서버로 이 세션에서 연결됨|

## 3. 코드·에셋 재검사 (에디터 eval)

`phase_3_status_report.md`(2026-08-15) 숫자와 **다른** 현재 값:

|항목|Phase 3 스냅샷|2026-08-21|
|---|---|---|
|카탈로그|1, 2, 3|**1, 2, 3, 4**|
|Stage 1 모듈|ID 1~13|`1,301,1,1,1`|
|Stage 2 모듈|1, 3, 2|`1,302,2,3,2,3`|
|Stage 3 모듈|6, 1, 9|`1,101,101,2,2`|
|Stage 4|없음|`1,5,5` (골드 10/10)|
|라이브러리 연결|19 + 빈 슬롯 3|연결 **24** + 빈 슬롯 **4**. Straight 10 + Tutorial 5 + Ascend(UP) 5 + Descend(Down) 4. Down_A 없음. 빠진 프리팹 0|
|`TotalStages`|50|50 (그대로)|
|`all_clear` 설명|50개 스테이지 전부 클리어|그대로|
|스킨|2개, sortOrder 미기입|Skin 1 무료, Skin 2 10G, sortOrder 0|
|도전과제|7개|7개, sortOrder 0. ID 문자열 정렬이라 `gold_1000`이 `gold_500`보다 앞|
|제품 이름|`DefaultCompany` / `unity_practice_3d_rolling_ball_game`|**`BluePixelCompany` / `roll over it 2` / `0.2.0`**|
|Packages|매니페스트 미추적 가능|매니페스트 추적됨|

스크립트는 `Assets/01. Scripts` 아래 56개(에디터 도구 포함). `code_review_2026-08-08.md` 당시 44개에서 늘었다.

### 2026-08-08 리뷰 P2 — 코드상 아직 열림

- `PlayerBall.Update()`가 `targetMaterial == null`이면 낙사 판정까지 return
- `StageBuilder.Build`가 중간 실패 시 이미 만든 `ModuleRoots`를 정리하지 않음
- `StageModuleValidator`는 Entry/Exit·착지·아이템 수 중심. 태그/Key ID/중복 ID/카탈로그 누락은 없음
- `GameManager.IsStageClearable()`는 항상 `true`
- Test Framework 테스트 어셈블리 없음

## 4. Play Mode (격리 씬 + 일부 흐름)

Console에 `SerializedObjectNotCreatableException` / `RectTransformEditor`는 **한 번도 없었다.** Pipeline의 “Editor is not in automated mode” 경고만 반복됐다. 새 CS 오류 없음.

|검증|결과|메모|
|---|---|---|
|Main Play, Overlay UI|통과|한글 버튼(저장/로드, 상점, 도전과제, 플레이), 골드 0G, 말풍선. 난이도 5단계 버튼은 화면에 없음|
|Main 저장 패널 토글|**실패**|`SaveButton`은 활성. `TogglePanel()` 후 `IsPanelVisible=true`이지만 부모가 꺼진 `AchievementPopupCanvas`. `activeInHierarchy=false`라 화면에 안 보임. 토글 뒤에는 SavePanel이 DDOL로 옮겨짐|
|Shop 단독 Play|통과|제목 `스킨 상점`, 골드, 카드 2개(장착 중 / 10G). 피드백 기본문이 `골드가 부족합니다!`|
|Main→Shop `LoadScene` 후 4초|통과|카드 2개. 이전 2초 측정에서 0으로 보인 것은 Start 전 측정으로 본다|
|Achievements 단독 Play|통과|제목 `도전과제`, 카드 7개, 필터 전체/달성/미달성. `all_clear`가 여전히 50개|
|StageSelect Play|통과|버튼 4개. 1만 해금, 2~4 `(잠김)`|
|Stage 1 (선택 화면에서 진입)|통과|모듈 5개 조립, Player (0, 0.55, 0), `FinishPoint(Clone)` z=30, HUD 점프/시간/Stage 1, 튜토리얼 문구, 포기 버튼|
|도전과제 팝업 강제 ShowPopup|**실패**|`PopupRoot.activeSelf=true`이나 캔버스 `AchievementPopupCanvas.activeSelf=false`라 `inHier=false`. 씬 전환 유지 여부는 팝업이 켜지지 않아 확인 못 함|

### 이번 세션에서 하지 않은 Play

저장 코드 생성/복사/불러오기, 포기 확인, Stage 1 클리어→Clear 보상, 재클리어, 스킨 구매, 실제 달성으로 팝업, Shop/Achievements를 버튼으로만 왕복, Clear 씬 단독 Play.

## 5. 문서 구조

의도한 3분할은 유지한다.

```text
Docs/
  README.md     지도
  User/         에디터가이드 (현재)
  Agent/        기준·리뷰·기획·작업 기록
  Archive/      과거. 구현 기준 아님
AGENTS.md       에이전트 진입점
```

5.1 이전 문제: 인덱스가 Phase 3 스냅샷·Phase 4 지시서를 “현재 실행 기준”으로 가리키고, 카탈로그 3개·모듈 19개 같은 **지난 숫자**가 Agent README에 남아 있었다. Phase 2 기획서 §14 체크리스트는 구현 전 기준 그대로다.

현재 가이드로 써야 하는 파일:

1. `AGENTS.md`
2. `Docs/Agent/README.md`
3. `phase_5_implementation_plan.md` (이번 Phase 실행 기준)
4. 이 파일 (5.1 검증 사실)
5. `work_log.md`
6. `Docs/User/phase_2_editor_guide.md`, `stage_select_ui_auto_generation.md`

`phase_3_status_report.md`, `phase_4_implementation_plan.md`, `phase_2_implementation_plan.md`, `code_review_2026-08-08.md`는 역사·당시 범위다. 숫자는 이 파일과 에셋을 우선한다.
