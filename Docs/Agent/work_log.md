# 작업 기록

에이전트와 기여자가 **작업이 끝날 때마다** 이 파일 **맨 아래**에 항목을 추가한다. 지난 항목은 고쳐 쓰지 않는다. 현재 상태는 코드와 에셋을 직접 확인한다.

## 항목 형식

```text
## YYYY-MM-DD — 한 줄 제목

- 범위: 씬/스크립트/문서 중 손댄 곳
- 한 일: 무엇을 바꿨는지
- 결과: 확인한 것, 또는 확인하지 못한 것
- 관련: 이슈, PR, 커밋
```

---

## 2026-08-08 — Phase 2 코드와 UI 기반 반영

- 범위: 저장 v3, 클리어 보상, 포기 UI, Shop/Achievements 씬, Phase 2 에디터 도구
- 한 일: `7448636`에서 기획서 기준으로 구현. 이후 문서 인덱스는 “구현 전”으로 남은 채였다.
- 결과: 코드·6씬은 존재. Play Mode 전체 인수는 이 기록에 없음.
- 관련: 당시 `master` `7448636`

## 2026-08-14 — Phase 3 통합 현황 보고서와 작업 기록 규칙 (원문)

- 범위: `Docs/`, `AGENTS.md`. 게임플레이 코드는 변경하지 않음
- 한 일: 문서 구조·남은 작업·레거시 후보를 조사해 보고서를 작성. 작업 기록 규칙을 추가함.
- 결과: 조사 문서. 출시 목표·스테이지 수·플랫폼은 사용자 답 대기. 당시 기준은 GitHub `7448636`.
- 관련: 원격 초안 PR https://github.com/yuchan1203/roll-over-it-2/pull/4 (`0bab4d1`). 당시에는 현재 `master`에 없었음.

## 2026-08-15 — 로컬 WIP를 `master` 정본으로 복구

- 범위: 브랜치 `master`. GitHub 초안 PR #3/#5 코드·씬은 정본에서 제외
- 한 일: 풀/머지로 섞인 상태를 되돌리고, 풀 이전 로컬 WIP(`db8507a`)를 `master`와 `origin/master`로 맞춤.
- 결과: 현재 작업 트리는 로컬 WIP. Down 모듈, 한글 TMP 도구, Shop/Achievements 씬은 유지. 원격 PR #3/#4/#5는 초안으로만 남음.
- 관련: `db8507a`

## 2026-08-15 — Phase 3 문서 규칙을 현재 `master`에 적용하고 컴파일 오류를 조사

- 범위: `Docs/`, `AGENTS.md`. 게임플레이·에디터 C#은 수정하지 않음
- 한 일: `phase_3_status_report.md`와 `work_log.md`를 현재 WIP 사실(모듈 19개, 한글 TMP 규칙, PR 미머지, 컴파일 오류)에 맞게 넣음. 인덱스와 Archive 배너를 맞춤. Unity `6000.3.15f1` 배치 컴파일로 오류를 확인함.
- 결과: 문서 규칙은 적용. 컴파일 오류 3개는 `Phase2UISetupTool.cs` 312·314행에 있으며 이 작업에서 고치지 않음.
- 관련: 이 변경 세트

## 2026-08-15 — SceneButtonController로 씬 이동 버튼을 공용화

- 범위: `MainScene.cs` → `SceneButtonController.cs`, Main/StageSelect 씬, `Phase2UISetupTool`, User/Agent 문서
- 한 일: 인스펙터에 연결된 버튼만 씬을 바꾸도록 바꿈. 빈 칸은 무시. StageSelect의 기존 MainMenuButton을 돌아가기에 연결. 설치 도구는 빈 슬롯만 채움.
- 결과: 이전 CS0136/CS0103/CS1061 원인은 제거. Unity 배치 컴파일로 확인. Play Mode 전체 흐름은 미확인.
- 관련: 이 변경 세트

## 2026-08-15 — Phase 4 작업 지시서 작성

- 범위: `Docs/Agent/phase_4_implementation_plan.md`, `AGENTS.md`, `Docs/Agent/README.md`, `Docs/README.md`. 게임플레이 코드는 변경하지 않음
- 한 일: 로컬/원격 `master`가 `1ac4a9b`로 일치함을 확인한 뒤, 팝업 DDOL·Shop/Achievements 빈 화면·RectTransform 에디터 예외·저장 창 토글을 Phase 4 실행 기준으로 정리
- 결과: 지시서만 추가. Play Mode 수정은 하지 않음. stash pop 및 초안 PR 머지는 지시서에서 금지
- 관련: `origin/master` `1ac4a9b`

## 2026-08-15 — Phase 4 지시서에 사용자 답 반영

- 범위: `phase_4_implementation_plan.md`, `phase_3_status_report.md` §8, `Docs/Agent/README.md`
- 한 일: 제품 질문을 Phase 4 범위에 넣고, 저장은 Main 버튼만·다른 씬 확장 가능한 구조, Shop/Achievements는 골드·제목까지 공백, RectTransform 예외는 Play 진입으로 확정
- 결과: 지시서 갱신. 게임플레이 코드는 변경하지 않음. 스테이지 수·플랫폼 등은 여전히 미답이라 P4-6 구현 금지
- 관련: 이 변경 세트

## 2026-08-15 — P4-3 Play 진입 RectTransform 예외

- 범위: `MasterManager.cs`, `PlayModeInspectorGuard.cs`, Shop/Achievements 캔버스 자식
- 한 일: 중복 MasterManager는 Destroy 전에 비활성화. Play 진입 때 인스펙터 선택을 비움. Shop/Achievements의 일반 Transform 컨트롤러를 RectTransform으로 바꿈
- 결과: Unity `6000.3.15f1` 배치 컴파일 성공. Play Mode에서 예외가 사라졌는지는 사용자 확인 필요
- 관련: Phase 4 P4-3

## 2026-08-15 — P4-2 Shop/Achievements 빈 화면

- 범위: `Shop.unity`, `Achievements.unity`, `Phase2UISetupTool.cs`
- 한 일: 캔버스 아래 일반 Transform이 배치를 깨는 문제를 제거하고, Viewport Mask(스프라이트 없음)를 RectMask2D로 교체. 카드 자동 생성은 유지
- 결과: 검증 메뉴에서 Shop/Achievements 캔버스 자식이 모두 RectTransform임을 확인. Game 뷰 표시는 사용자 Play 확인 필요
- 관련: Phase 4 P4-2

## 2026-08-15 — P4-1 도전과제 팝업 DDOL

- 범위: `AchievementPopupUI.cs`, `MasterManager.prefab`
- 한 일: 팝업은 MasterManager 아래 유지. 생존 인스턴스만 구독하고, 복제본 OnDisable이 구독을 끊지 않게 OnDestroy에서만 해제. 캔버스 sortingOrder 200, TMP Additional Shader Channels 25
- 결과: 프리팹 검증 통과. 클리어 후 씬 전환 표시는 사용자 Play 확인 필요
- 관련: Phase 4 P4-1

## 2026-08-15 — P4-4 저장/로드 패널 토글

- 범위: `SceneButtonController.cs`, `SaveCodeUI.cs`, `Main.unity`, `Docs/User/phase_2_editor_guide.md`
- 한 일: Main `SaveButton`을 `saveLoadButton`에 연결. 클릭 시 SavePanel만 토글하고 버튼은 끄지 않음. 패널 기본 숨김. 패널을 MasterManager 팝업 캔버스로 옮겨 다른 씬에서 칸만 연결해도 같은 API를 쓰게 함. 씬 이름 하드코딩 없음
- 결과: 검증 메뉴에서 Main 버튼 연결과 SavePanel 숨김 확인. Play Mode 토글은 사용자 확인 필요. Shop/Achievements에 저장 버튼은 만들지 않음
- 관련: Phase 4 P4-4

## 2026-08-21 — Unity CLI 에이전트 워크플로우 연결

- 범위: `.gitignore`, `Packages/manifest.json`, `Packages/packages-lock.json`, `.cursor/mcp.json`, `.cursor/rules/unity-cli.mdc`, `AGENTS.md`, `Docs/Agent/README.md`
- 한 일: NuGet `Packages` 무시 규칙을 피해 UPM 매니페스트를 추적하게 함. Cursor 프로젝트 MCP와 Unity CLI 규칙을 넣고, 열린 에디터는 `unity command`로 다루도록 에이전트 안내를 보강함
- 결과: CLI `1.0.0-beta.5`, 에디터 `6000.3.15f1` Pipeline `ready`, `unity command editor_status` 성공. 이 세션의 MCP 도구 목록에는 `unity`가 아직 없음(Cursor MCP 토글/창 재로드 필요). Build Profile 수정은 포함하지 않음
- 관련: Unity CLI + `com.unity.pipeline` 0.5.0-exp.1

## 2026-08-21 — Phase 5.1 기획·라이브 검증

- 범위: `Docs/Agent/phase_5_implementation_plan.md`, `phase_5_1_verification.md`, 인덱스(`AGENTS.md`, `Docs/README.md`, `Docs/Agent/README.md`, `Docs/User/README.md`, `Docs/Archive/README.md`), `phase_3_status_report.md` 배너, `phase_4_implementation_plan.md` 상태. 게임플레이 코드·씬·프리팹은 변경하지 않음
- 한 일: 로컬/원격 `master` `02eb494` 일치 확인. Unity MCP로 Main/Shop/Achievements/StageSelect/Stage Play를 돌리고 Overlay를 `source=screen`으로 확인. 문서 실행 기준을 Phase 5로 옮김
- 결과: RectTransform 예외·Shop/Achievements 표시·Stage 1 조립은 통과. 저장 패널과 도전과제 팝업은 꺼진 `AchievementPopupCanvas` 때문에 화면에 안 보임 → 5.2. 제품 질문(Q1~Q9)은 미답 유지. 빌드 프로파일 LF/CRLF dirty와 `stash@{0}`는 손대지 않음
- 관련: Phase 5.1. 원격 초안 PR #3/#4/#5는 계속 미머지

## 2026-08-21 — Phase 5 종료 보고 형식에 사용자 대기 항목 추가

- 범위: `Docs/Agent/phase_5_implementation_plan.md` §8~§9
- 한 일: 단계 종료 보고에 ‘사용자를 기다리는 항목’을 필요할 때만 넣도록 적음. 5.2는 사용자 승인 후에만 연다고 명시
- 결과: 문서만 변경. 5.2 코드는 아직 시작하지 않음
- 관련: Phase 5.1 후속

## 2026-08-21 — Phase 5.2 저장 패널 호스트와 팝업 캔버스 활성

- 범위: `SaveCodeUI.cs`, `AchievementPopupUI.cs`, `MasterManager.cs`, `Docs/User/phase_2_editor_guide.md`, `phase_5_implementation_plan.md`, `phase_4_implementation_plan.md`
- 한 일: SavePanel을 꺼진 `AchievementPopupCanvas` 대신 항상 켜진 `PersistentOverlayCanvas`로 옮김. 팝업은 ShowPopup 때 캔버스를 켜고 숨길 때 끈다. MasterManager Awake에서 꺼진 팝업을 한 번 켜 구독이 돌게 함
- 결과: Main Overlay에서 저장 패널이 보임. 강제 ShowPopup으로 Main·Shop Overlay에 `첫 클리어` 배너 확인. Shop 카드 2, Achievements 카드 7, Stage 1 모듈 5 회귀. 실제 클리어 달성은 5.3. 빌드 프로파일 dirty는 손대지 않음
- 관련: Phase 5.2

## 2026-08-21 — Phase 5.3 플레이 흐름 검증과 스크린샷 아카이브

- 범위: `Docs/Agent/phase_5_3_verification.md`, `phase_5_implementation_plan.md`, `phase_4_implementation_plan.md`, `verification/phase_5/*.png`, 인덱스. 게임플레이 코드·씬·프리팹은 변경하지 않음
- 한 일: Main 저장 코드 생성·잘못된 코드 거부·골드 42 왕복, Stage 1 포기 취소/확인, `CompleteStage()`로 클리어·Clear 보상·실제 `first_clear` 팝업을 Play Mode에서 확인. Overlay PNG는 `Docs/Agent/verification/`에 보관하고 MCP가 만든 `Assets/Docs` 복사본만 지움
- 결과: 5.3 항목 통과. Phase 5(파이프라인·문서·검증) 종료. Q1–Q9는 미답으로 이후 제품 Phase에 이관. 빌드 프로파일 dirty와 `stash@{0}`는 손대지 않음. PNG 커밋 여부는 사용자 결정
- 관련: Phase 5.3

## 2026-08-21 — 검증 PNG는 git에 넣지 않음

- 범위: `.gitignore`, `Docs/Agent/verification/README.md`, `phase_5_implementation_plan.md`
- 한 일: `Docs/Agent/verification/**/*.png`를 무시하고, 로컬 아카이브만 유지하도록 문서를 맞춤
- 결과: PNG는 작업 트리에 남고 커밋 대상에서 빠짐. 빌드 프로파일 dirty는 계속 제외
- 관련: Phase 5 커밋

## 2026-08-29 — 개발 파이프라인 문서 고정 (계정 기능 착수 전)

- 범위: `.gitignore`, `Docs/Agent/pipeline.md`, 인덱스(`AGENTS.md`, `Docs/README.md`, `Docs/Agent/README.md`, `Docs/User/README.md`, `Docs/Archive/README.md`). 게임플레이 코드·씬·프리팹·Stage 에셋은 변경하지 않음
- 한 일: `origin/master`와 HEAD `e711ce5`가 `0 0`임을 확인. MCP `editor_status` `ready`, Unity `6000.3.15f1`, CLI `1.0.0-beta.6`. 라이브 카탈로그 1–10을 운영 문서에 적되 Stage 5–10은 커밋하지 않음. `PerformanceTestRunInfo.json`을 gitignore하고 인덱스에서만 제거(디스크 파일 유지). 일상 운영 기준을 `pipeline.md`로 고정하고 Phase 5는 닫힌 채로 둠
- 결과: 계정/서버 저장은 구현하지 않음. `stash@{0}`와 빌드 프로파일 dirty는 손대지 않음. 다음 단계는 사용자가 공유할 계정 기능 MD
- 관련: 파이프라인 정리. 초안 PR #3/#4/#5는 계속 미머지

## 2026-08-29 — bluepixel 계정 연동 (목 + newer-wins)

- 범위: `SaveData.clientUpdatedAt`, `PlayerDataManager` PlayerPrefs, `Assets/01. Scripts/7. Network/`, `AccountPanelUI`, `Docs/Agent/BluepixelSaveIntegration/`, `pipeline.md`, User 가이드. Stage 에셋·씬 YAML은 변경하지 않음
- 한 일: `game_id=roll_over_it_2`, 게스트 로컬 저장, Main 저장 패널 옆 로그인(회원가입 없음), Mock 백엔드, `CloudConflictResolver` newer-wins. §5 URL/키 없어 실 Supabase 연동 테스트는 보류. Edit Mode 검증 9개 통과
- 결과: 잘못된 비밀번호 메시지·목 로그인·로컬 Prefs 확인. 실계정은 bluepixel §5 완료 후
- 관련: `api-contract.md` §5 미기입. stash·빌드 프로파일·Stage 5–10 미커밋 유지

## 2026-08-29 — 백엔드 에이전트 인수 문서

- 범위: `Docs/Agent/BluepixelSaveIntegration/backend-agent.md`
- 한 일: 웹 백엔드 에이전트가 Unity 저장소 없이 `game_saves`·RLS·`roll_over_it_2`를 맞출 수 있게 한 파일로 정리
- 결과: 인수서는 `backend-agent.md`. Stage 에셋과 빌드 프로파일은 이 커밋에 넣지 않음
- 관련: bluepixel §5·테이블 완료 대기

## 2026-08-31 — 오른손 점프 기본키, 저장 패널 자동 닫힘, 계정 UI 둥근 모서리

- 범위: `PlayerControls.inputactions`, `SaveCodeUI.cs`, `SceneButtonController.cs`, `AccountPanelUI.cs`, `UiCornerStyle.cs`, `Phase2UISetupTool.cs`, `Docs/User/phase_2_editor_guide.md`. Stage 에셋·씬 YAML은 변경하지 않음
- 한 일: Jump 기본 바인딩에 넘버패드 0을 추가(스페이스 유지). 상점·도전과제 등 Main이 아닌 씬으로 가면 저장/로드 패널을 닫음. 런타임 계정 패널·입력·버튼에 `ImageWithRoundedCorners`를 넣고 기존 SavePanel 반경(40/10)과 맞춤
- 결과: Edit Mode 검증 9개 통과. Play Mode에서 저장 패널을 연 뒤 상점으로 이동하면 `SavePanel`/`LoadConfirmPanel`이 비활성. 계정 섹션에 둥근 모서리 컴포넌트 5개. 이 프로젝트에는 인게임 키 리바인드 UI가 없어 오른쪽 Shift는 Input Actions에서 다시 넣을 수 있음
- 관련: 빌드 프로파일 dirty·Stage 5–10 미커밋·`stash@{0}`는 손대지 않음

## 2026-08-31 — 스테이지 점프에서 넘버패드 0 바인딩 제거

- 범위: `Assets/09. Input Actions/PlayerControls.inputactions`. 저장 패널·계정 둥근 모서리 코드는 유지. Stage 에셋·씬 YAML은 변경하지 않음
- 한 일: 점프 미니게임이 아닌 스테이지 공 점프에 넣었던 `<Keyboard>/numpad0` 바인딩을 지움. Jump는 다시 Space만
- 결과: 라이브 에디터에서 Jump 바인딩이 `<Keyboard>/space`만 남음. 넘버패드 0 기본키는 Multitask 동작 A로 옮김
- 관련: 빌드 프로파일 dirty·Stage 5–10 미커밋·`stash@{0}`는 손대지 않음

## 2026-08-31 — WebGL 빌드 실패: 에디터 스크립트가 플레이어에 포함됨

- 범위: `Assets/01. Scripts/6. Editor/*.cs` 8개. Stage 에셋·씬 YAML은 변경하지 않음
- 한 일: 폴더 이름이 `6. Editor`라 Unity가 에디터 전용으로 보지 않아 `MenuItem` 등 플레이어 컴파일 오류가 났다. 8개 파일을 `#if UNITY_EDITOR`로 감쌈
- 결과: 프로필 `Web - Desktop - Development` WebGL 빌드 `Succeeded`. 출력 `Build/WebGL-Development` (약 62MB)
- 관련: 빌드 프로파일 dirty·Stage 5–10 미커밋·`stash@{0}`는 손대지 않음

## 2026-09-01 — Phase 22 클라우드 저장 및 런타임 결함 교정

- 범위: `CloudSaveService.cs`, `GameManager.cs`, `StageBuilder.cs`, `PlayerBall.cs`, `Phase2EditModeTests.cs`. 씬·프리팹·Stage 에셋은 변경하지 않음
- 한 일: 최초 cloud sync 전에 로컬 업로드가 시작되지 않도록 baseline gate를 추가하고, 업로드 401은 refresh 후 한 번만 재시도하도록 함. 모든 아이템 수집 클리어 조건을 복구하고, Renderer가 없어도 낙사 판정이 실행되게 분리했으며, 스테이지 조립 중 실패하면 이미 생성한 모듈을 비활성화·정리하도록 함
- 결과: Unity `6000.3.22f1` 배치 컴파일 성공. 기존 13개 cloud/save 검증 통과 후 런타임 회귀 3개를 더해 Edit Mode 검증 16/16 통과. 결과 로그는 중앙 `BluePixel/artifacts/phase22/roll-editmode-after-runtime-fixes/unity.log`. 실 Supabase A/B·오프라인·토큰 만료는 Phase 22 최종 검증에 남김
- 관련: Phase 22 BP-02, BP-06, BP-11. 기존 render asset·MegaCity meta·ProjectSettings 변경은 포함하지 않음

## 2026-09-01 — Phase 22 정식 EditMode 테스트와 Unity CI

- 범위: 런타임/test asmdef, `Assets/Tests/EditMode`, GitHub Actions, Agent CI·버전 문서. 씬·프리팹·Stage 에셋은 변경하지 않음
- 한 일: 메뉴 호출식 검증과 별도로 Test Framework가 직접 발견하는 핵심 회귀 5개를 만들고, Unity `6000.3.22f1` GameCI workflow와 결과 artifact 업로드를 추가함
- 결과: 로컬 정식 EditMode 5/5 통과. Actions 실제 실행은 라이선스 secret 등록 뒤 확인 대기
- 관련: Phase 22 BP-09. 기존 render asset·MegaCity meta·ProjectSettings 변경은 포함하지 않음

## 2026-09-02 — Unity CI runner 디스크 용량 보강

- 범위: `.github/workflows/unity-tests.yml`, `Docs/Agent/work_log.md`. 게임 코드·씬·에셋은 변경하지 않음
- 한 일: Unity 6 Linux IL2CPP 이미지 추출 전에 GitHub-hosted runner의 불필요한 Android/.NET/Haskell SDK와 swap을 정리하도록 고정 SHA action을 추가하고, 실패 시에도 artifact 경로가 비지 않도록 EditMode 경로를 명시함
- 결과: 최초 PR 실행은 저장소에 Unity secret가 없어 license 단계 전에 실패함. 같은 시각 Multitask는 secret 세 개를 정상 주입했지만 runner 디스크 부족으로 실패해 공통 workflow 결함을 확인함. 수정 후 실제 재실행과 Roll secret 입력은 대기
- 관련: Phase 22 CI 후속. 비밀값은 로그·문서·Git에 기록하지 않음

## 2026-09-04 — WebGL 빌드 실패 수정 (unitytls undefined symbol)

- 범위: `Assets/13. Build Profiles/Web - Desktop - Development.asset`, `ProjectSettings/ProjectSettings.asset`, `Assets/Plugins/WebGL/UnityTlsStub.cpp` (신규). 씬·프리팹·게임 코드는 변경하지 않음
- 한 일: Unity 6 (`6000.3.22f1`) WebGL 빌드에서 `wasm-ld: undefined symbol: unitytls_ssl_set_client_transport_id` 링크 에러로 빌드 실패하는 문제 해결. 원인은 `UnityWebRequest`가 TLS 엔진 모듈을 끌어오지만, WebGL 플랫폼의 네이티브 `.a` 라이브러리에 해당 심볼 정의가 누락된 Unity 엔진 버그. 두 가지 보완 수정 적용: (1) `webGLEmscriptenArgs`에 `-s ERROR_ON_UNDEFINED_SYMBOLS=0` 추가하여 Emscripten이 undefined symbol을 import로 처리하도록 함, (2) `Assets/Plugins/WebGL/UnityTlsStub.cpp`에 no-op C++ 스텁을 생성하여 `wasm-ld`가 직접 심볼을 해결하도록 함
- 결과: Pipeline `build` 명령으로 WebGL Development 빌드 성공 확인. `Build/WebGL-Development/` 에 `index.html`, `.wasm` (31MB), `.data` (33MB), `.framework.js`, `.loader.js` 정상 생성. 에러 0건, 경고 2건 (CS0414 미사용 필드, Pipeline RuntimeConfig 미설정 — 모두 무해)
- 관련: `Editor.log` wasm-ld 에러 분석, `llvm-nm` 심볼 조사로 Unity 엔진 누락 확인

## 2026-10-07 — PR과 브랜치를 master로 정리

- 범위: GitHub PR, 로컬·원격 브랜치, 작업 기록. 게임 코드와 Unity 에셋 변경 없음.
- 한 일: 사용자 요청으로 초안 PR #3/#4/#5를 머지 없이 닫고, master 외 원격 브랜치 6개를 삭제함. 삭제 전 전체 Git 이력을 외부 bundle로 백업하고 검증함.
- 결과: 열린 PR 0개, 로컬·원격 브랜치는 master만 유지. 기존 PR 기록은 보존. 작업 시작 시 미커밋 변경과 stash가 없었고 HEAD와 origin/master가 일치했음.
- 관련: https://github.com/yuchan1203/roll-over-it-2 ; 복구 백업 C:/Unity/roll-over-it-2-git-backups/2026-10-07-before-branch-cleanup-142332.bundle

## 2026-10-28 — 공 착지 판정·최고 속도 교정, 폴더 이름 변경 후 에디터 도구 경로 복구

- 범위: `PlayerBall.cs`, 에디터 도구 4개(`KoreanTmpFontPolicyTool`, `ModuleCreationTool`, `Phase2UISetupTool`, `StageBakeTool`), `RuntimeRegressionTests.cs`, `Docs/Agent/README.md`, `Docs/Agent/pipeline.md`, `Docs/User/` 가이드 2개. 씬·프리팹·Stage 에셋은 변경하지 않음
- 한 일: 바닥 두 개에 걸친 모듈 이음새를 지나면 Enter(B) 뒤 Exit(A)가 와서 착지 상태가 꺼지고 점프가 막히던 문제를 접촉 중 바닥 집합(`GroundContactTracker`)으로 고침. 쓰이지 않던 `maxspeed`로 수평 속도만 제한(`PlayerMoveRules`). 사망 처리 뒤 씬 재로드 전까지 이동 입력이 들어가던 것을 막음. `05.Scenes`·`08.Prefabs`·`ThirdParty/TextMesh Pro` 폴더 이름 변경 뒤 깨진 에디터 도구 하드코딩 경로와 문서 경로를 갱신
- 결과: Unity `6000.3.22f1` 배치 컴파일 오류 0, 정식 EditMode 7/7 통과(신규 2개). Play Mode 실제 조작 확인은 하지 않음
- 관련: 배치 실행이 만든 `ProjectSettings/TimeManager.asset` 줄바꿈 변경은 되돌림

## 2026-11-12 — 이전 Unity 솔루션 파일 정리

- 범위: `3d_rolling_ball_game.slnx`, `unity_practice_3d_rolling_ball_game.slnx`
- 한 일: 현재 프로젝트 이름을 사용하지 않는 이전 `.slnx` 파일 2개 삭제
- 결과: `Roll_Over_It_2.slnx`만 유지
- 관련: 사용자 요청

## 2026-11-12 — 프로젝트 단계 명칭 제거

- 범위: 에디터 도구·검증 코드, 운영 체크리스트
- 한 일: 과거 단계명을 쓰던 도구·메뉴·테스트 식별자를 일반 프로젝트 설정 및 회귀 검증 명칭으로 교체
- 결과: Unity 검증은 아직 실행하지 않음
- 관련: 사용자 요청

## 2026-11-12 — 불필요한 Markdown 문서 정리

- 범위: 과거 계획·검증·아카이브 문서와 User 가이드·연동 참고 문서 삭제, 유지 문서의 링크와 안내 정리
- 한 일: 중복되거나 오래된 Markdown 문서를 제거하고, `AGENTS.md`와 Agent 안내·운영 문서를 현재 유지 파일만 가리키도록 갱신
- 결과: 코드·씬·프리팹·에셋은 변경하지 않음
- 관련: 사용자 요청

## 2026-11-12 — ProjectSetupTool 역할별 분리

- 범위: `Assets/01.Scripts/6.Editor/ProjectSetupTool*.cs`
- 한 일: 에셋 생성, 씬 설정, UI 생성, 씬 유틸리티, 검증 코드를 partial 파일로 분리
- 결과: 각 C# 파일은 300줄 미만. Unity `6000.3.22f1` 라이브 재컴파일에서 컴파일 오류 없음
- 관련: 사용자 요청
