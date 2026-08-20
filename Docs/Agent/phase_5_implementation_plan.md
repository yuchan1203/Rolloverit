# Roll Over It 2 — Phase 5 작업 지시서

- 작성일: 2026-08-21
- 단계: **5.3 Play 흐름 검증 완료. Phase 5(파이프라인·문서·검증) 종료**
- 상태: 5.2 코드 유지. 저장/포기/클리어/실제 팝업은 5.3에서 통과. 제품 질문 Q1–Q9는 미답이며 이후 제품 Phase로 이관
- 대상 Unity: `6000.3.15f1`
- 기준 커밋: `master` `02eb494`
- 검증 기록: `phase_5_1_verification.md`, `phase_5_3_verification.md`
- 스크린샷: `verification/phase_5/`
- 사용자 가이드: `Docs/User/phase_2_editor_guide.md`

`Docs/Archive/`와 원격 초안 PR #3/#4/#5를 구현 기준으로 쓰지 않는다.

## 0. 이번 Phase에서 확정한 결정 (2026-08-21)

1. Phase 5의 1차 목표는 **파이프라인·문서·검증**이다. 스테이지 확장, 스토어/WebGL 출시 준비, 모바일 HUD 배치는 하지 않는다.
2. Phase 4 막힘 4개(P4-1~4)는 라이브 에디터 Play Mode로 다시 본다. 안 되는 것만 5.2 수정 대상이다.
3. Phase 4 §8 제품 질문(스테이지 수, 플랫폼, 난이도, 모바일, 레거시 삭제, 도전과제 골드 등)은 **이번에도 미답**. 답을 기획서에 넣지 않고, 구현하지 않는다.
4. `stash@{0}` pop/apply 금지. 초안 PR #3/#4/#5 머지 금지. 사용자 씬/프리팹 미커밋 보존.
5. 빌드 프로파일 `Web - Desktop - Development.asset`의 LF/CRLF dirty는 사용자가 연 에디터 상태다. 5.2에서 고치거나 커밋하지 않는다.
6. Overlay 검증 PNG는 삭제하지 않고 `Docs/Agent/verification/`에 아카이브한다. **git에는 넣지 않는다.**

계획이 필요할 때만 쓰는 가정 (구현에 쓰지 않음): 1차 목표는 플레이 가능한 데모, 플랫폼은 에디터 + 기존 WebGL 프로파일, 스테이지 수·모바일·대량 삭제는 보류.

## 1. Git 이중 확인 (작업 시작 시 다시 실행)

5.1 시점 결과는 `phase_5_1_verification.md` §1. 5.2를 열 때 다시:

1. `git fetch origin`
2. `git status -sb` — 사용자 씬/프리팹 미커밋이 있으면 덮어쓰지 말고 보고한다.
3. `git rev-list --left-right --count HEAD...origin/master`가 `0 0`이 아니면 사용자에게 확인한다. 임의 `pull`/`reset`/`stash pop` 금지.
4. 로컬만 앞선 커밋이 있으면 푸시 여부는 사용자에게 맡긴다.

## 2. 단계 구분 (최소)

|단계|목적|코드 변경|
|---|---|---|
|**5.1**|저장소·문서·라이브 검증으로 현재 사실을 고정하고 이 지시서를 쓴다|문서·인덱스만|
|**5.2**|5.1에서 **재현된** 파이프라인/UI 호스트 결함만 고친 뒤 같은 Play 절차로 재확인한다|아래 §4만|
|**5.3**|5.2 재확인 + 5.1에서 못 돌린 핵심 흐름만 이어서 검증하고 Phase 5를 닫는다|원칙적으로 없음. 5.2 잔여만|

5.2에 넣지 않는 것(제품 답이 필요하거나 범위 밖):

- `TotalStages`/카탈로그를 3 또는 4 또는 50으로 맞추기
- `all_clear` 문구 변경
- 스테이지 5 이상 제작, 모듈 신규
- 난이도 UI 삭제, 모바일 조작 배치/삭제
- MegaCity / CasualGameSounds / vFolders 삭제
- 도전과제 골드 보상
- 초안 PR 내용 통째 적용
- 2026-08-08 P2(낙사 분리, StageBuilder 롤백, 검증기 확장, 테스트 asmdef) — 막힘이 아니면 다음 Phase

## 3. 5.1 완료 기준

- [x] 로컬/원격 `master` 대조, stash·초안 PR 상태 기록
- [x] Unity MCP Play Mode로 Main/Shop/Achievements/StageSelect/Stage 확인
- [x] Overlay는 `source=screen`으로 봄
- [x] 문서 인덱스가 Phase 5를 가리킴
- [x] `work_log.md` 항목

## 4. 5.2 — 확인된 결함만

원인은 `work_log.md`에 남긴 뒤 고친다. 추측으로 씬을 대량 재생성하지 않는다. 열린 에디터가 있으면 YAML을 직접 고치지 않고 MCP/`unity command`를 쓴다.

### 4.1 저장 패널이 꺼진 팝업 캔버스 아래로 감 (구 P4-4)

**사실:** `SaveCodeUI.AttachToPersistentHost`가 `MasterManager` 자식 중 첫 Canvas(`AchievementPopupCanvas`)를 고른다. 이 캔버스는 평소 `activeSelf=false`다. 토글 후 SavePanel은 DDOL에 있으나 `activeInHierarchy=false`라 Main에서 보이지 않는다.

**방향:**

- 저장 패널 호스트는 **항상 켜져 있는** Overlay 캔버스여야 한다. 팝업 캔버스와 공유하지 않는다.
- 버튼 GameObject를 끄지 않는다. 패널만 토글한다. 씬 이름 하드코딩은 넣지 않는다.
- Main에만 저장 버튼을 둔 현재 제품 결정은 유지한다.

**완료:** Main에서 저장/로드 버튼으로 패널이 보이고 다시 숨겨진다. 불러오기 확인창과 섞이지 않는다. Shop/Achievements에 저장 버튼을 만들지 않는다.

### 4.2 도전과제 팝업이 캔버스를 켜지 않음 (구 P4-1)

**사실:** `ShowPopup`은 자식 `PopupRoot`만 `SetActive(true)` 한다. 컴포넌트가 붙은 `AchievementPopupCanvas`는 꺼진 채라 팝업이 Hierarchy에서도 안 보인다.

**방향:**

- 표시할 때 캔버스(또는 팝업이 실제로 그려지는 루트)를 켠다. 숨길 때 다시 끈다.
- 산 인스턴스만 구독하는 기존 규칙은 유지한다. 씬마다 캔버스가 쌓이면 안 된다.
- sortingOrder 200, TMP Additional Shader Channels는 유지한다.

**완료:** `ShowPopup` 직후 팝업 텍스트가 Game 뷰 Overlay에 보인다. 씬을 Shop 또는 StageSelect로 바꿔도 표시 시간 동안 남는다. 5.3에서 실제 달성 경로를 한 번 더 본다.

### 4.3 5.2에서 같이 해도 되는 문서 잔여

인덱스는 5.1에서 맞춘다. 5.2 코드가 User 가이드의 저장 버튼/팝업 절차를 바꾸면 `Docs/User/phase_2_editor_guide.md`를 **같은 변경 세트**에서 고친다.

### 4.4 5.2 Play Mode 인수

- [x] Main: 저장/로드 버튼으로 SavePanel이 보이고 닫힌다. RectTransformEditor 예외가 반복되지 않는다
- [x] 도전과제 팝업: ShowPopup 후 Overlay에 제목/설명이 보인다. Shop 씬에서도 같은 DDOL 인스턴스가 보인다. 실제 클리어 달성은 5.3에서 통과 (`phase_5_3_verification.md`)
- [x] Shop: 제목·골드·카드 2개 (Main에서 이동 후 확인)
- [x] Achievements: 카드 7개 (이동 후 확인)
- [x] StageSelect → Stage 1: 모듈 5개, Player, StageNumber 1
- [x] `work_log.md`에 원인과 수정
- [x] 에디터 절차가 바뀌면 User 가이드

## 5. 5.3 — 닫기

5.2가 통과한 뒤에만 연다. 새 기능 없이 아래를 돌리고 결과를 이 문서와 `work_log.md`에 적는다. 상세는 `phase_5_3_verification.md`.

1. [x] Main 저장 코드 생성 → 복사 칸에 문자열 (v3, 188자)
2. [x] 잘못된 코드 거부 / 올바른 코드 확인창·골드 42 왕복
3. [x] Stage 1 포기 취소(Stage 유지, 골드 0) · 확인(StageSelect, 골드 0)
4. [x] Stage 1 클리어 → Clear 골드 30·별 3·최초 +10 → StageSelect에서 2 해금
5. [x] 실제 `first_clear` 달성으로 팝업 (강제 ShowPopup이 아님). 클리어는 `CompleteStage()` 경로
6. [x] Phase 4 지시서 §10 체크와 이 문서 §4.4를 맞춤
7. [x] 제품 질문 Q1–Q9는 미답. 구현하지 않았고, 답이 오면 **이후 제품 Phase**에서 다룬다

클리어·포기는 막히지 않았다. 보상 공식은 바꾸지 않았다.

## 6. 공통 작업 규칙

1. 사용자 씬/프리팹 미커밋을 보존한다. 현재 dirty 빌드 프로파일도 포함.
2. C# 검증은 Unity `6000.3.15f1` Console 또는 배치다. `dotnet build`만으로 완료를 쓰지 않는다.
3. UI 텍스트는 `BMJUA_ttf SDF 2`만 쓴다.
4. Overlay 확인은 `capture_game_view` `source=screen`을 쓴다. `screenshot` `view=game`은 Overlay 캔버스를 빠뜨린다. PNG는 `Docs/Agent/verification/`에 **아카이브**한다(삭제하지 않음). MCP `save_path`는 `Assets/` 아래로 떨어지므로, 아카이브로 옮긴 뒤 Assets 복사본과 `.meta`만 지운다.
5. Play Mode 확인 없이 “고쳤다”고 쓰지 않는다.
6. 끝난 항목마다 `work_log.md` 맨 아래에 한 블록을 추가한다. 지난 항목은 고치지 않는다.
7. 제품 미답 항목은 구현하지 않고 다시 묻는다.

## 7. 이관된 제품 질문 (구현 금지)

실행 답을 받기 전까지 아래는 코드로 추측하지 않는다. Phase 5는 이 질문에 답하지 않았고 구현하지 않았다. 답이 오면 이후 제품 Phase에서 다룬다. 원문 표는 `phase_4_implementation_plan.md` §8.

|ID|질문|
|---|---|
|Q1|마무리 기준: 수업/포트폴리오 데모, WebGL 배포, 스토어 출시?|
|Q2|제출/출시 때 스테이지 수|
|Q3|1차 플랫폼|
|Q4|모바일 조작|
|Q5|열쇠/문, 물기둥, 특수 발판을 이후 스테이지에서 쓰는가?|
|Q6|난이도 5단계 영구 폐기? (Main Play 화면에는 이미 안 보임. 삭제는 답이 있을 때만)|
|Q7|MegaCity 미사용 카테고리, CasualGameSounds, vFolders 삭제 허용? Models 유지는 전제|
|Q8|도전과제 달성 골드 보상?|
|Q9|빌드 표시 이름·회사명? **현재 에셋은 이미** `BluePixelCompany` / `roll over it 2` / `0.2.0`. 5.2에서 되돌리거나 다시 이름 짓지 않음|

## 8. 문서 운영

- 실행 기준: 이 파일 (파이프라인 Phase는 5.3으로 닫힘. 제품 Phase는 아직 없음)
- 5.1 사실: `phase_5_1_verification.md`
- 5.3 사실: `phase_5_3_verification.md`
- 큰 그림 스냅샷: `phase_3_status_report.md`는 2026-08-15 기준. 숫자보다 이 파일과 현재 에셋
- Phase 4 지시서: 막힘 4개의 **당시** 계획. 현재 통과/실패는 5.1·5.3 검증 기록을 우선
- 작업 기록: `Docs/Agent/work_log.md`
- 5.2/5.3 코드·Play: ○. 제품 질문 답은 착수 조건이 아니었다.

## 9. 작업 종료 보고

단계가 끝날 때 짧게 보고한다. 형태는 고정이 아니나, 해당하면 아래를 쓴다. **6번은 사용자 답이 필요할 때만** 넣는다.

1. 검증된 현재 사실
2. 변경 내용
3. 검증 결과
4. 차단 요소
5. 다음 단계
6. 사용자를 기다리는 항목 — 승인, 제품 답, 미커밋 처리, 로컬에서만 가능한 확인 등. 에이전트가 추측으로 진행하면 안 되는 것만 적는다.
