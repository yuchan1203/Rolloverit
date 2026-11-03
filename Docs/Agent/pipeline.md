# 개발 파이프라인 (작업 시작 체크리스트)

Phase가 닫혀도 이 파일을 쓴다. 계정 서버 연동 같은 제품 기능은 별도 MD가 온 뒤에만 착수한다.

- 대상 Unity: `6000.3.22f1`
- 로컬 CLI: `unity` (`1.0.0-beta.6` 기준, 2026-08-29)
- Pipeline 패키지: `com.unity.pipeline` `0.5.0-exp.1` (`Packages/manifest.json`)
- Cursor MCP: `.cursor/mcp.json`의 `unity` 서버
- 닫힌 검증 Phase: `phase_5_implementation_plan.md` (5.3). 다시 열지 않는다.

## 1. 매 작업 시작

1. `git fetch origin`
2. `git status -sb` — 사용자 씬·프리팹·Stage 에셋 미커밋이 있으면 덮어쓰지 말고 보고한다.
3. `git rev-list --left-right --count HEAD...origin/master`가 `0 0`이 아니면 사용자에게 확인한다. 임의 `pull` / `reset` / `stash pop` 금지.
4. `git stash list` — `stash@{0}` `temp-working-tree`는 **pop/apply 금지**.
5. 에디터가 이 프로젝트를 연 상태에서 `unity status` 또는 MCP `editor_status`가 `ready`인지 확인한다. 그다음 씬·오브젝트·에셋을 다룬다.
6. C# 컴파일 오류면 Pipeline이 안 뜬다. `unity pipeline list`로 Safe Mode를 확인하고, 소스를 고친 뒤 에디터를 재시작한다.

열린 에디터가 `ready`이면 `.unity` / `.prefab` / `.asset` YAML을 직접 고치지 않는다. MCP 또는 `unity command`를 쓴다.

C# 완료 기준은 Unity `6000.3.22f1` Console 또는 배치다. `dotnet build`만으로 완료를 쓰지 않는다.

초안 PR `#3` / `#4` / `#5`는 master에 머지하지 않는다. 빌드 프로파일 `Assets/13.Build Profiles/Web - Desktop - Development.asset`의 LF/CRLF dirty는 커밋·리셋하지 않는다.

## 2. Cursor MCP

설정: `.cursor/mcp.json` → `unity mcp --project-path` 이 프로젝트.

도구 네임스페이스: `project-0-Roll_Over_It_2-unity`.

도구가 안 보이면:

1. Cursor Settings → MCP에서 `unity` 서버를 켠다.
2. 창을 다시 로드한다.
3. 전체 도구 카탈로그에 없어도 네임스페이스 `project-0-Roll_Over_It_2-unity`를 **직접 조회**한다. 카탈로그 누락과 실제 미연결은 다르다.

Overlay UI 증거는 MCP `capture_game_view`의 `source=screen`만 쓴다. `screenshot` `view=game`은 Overlay 캔버스를 빠뜨린다. PNG는 `Docs/Agent/verification/` (Assets 밖)에 두고 git에는 넣지 않는다. MCP `save_path`는 `Assets/` 아래로 떨어지므로, 아카이브로 옮긴 뒤 Assets 복사본과 `.meta`만 지운다.

## 3. 폴더 맵

번호 공백(10–12, 14–19)은 에셋팩 번호다. 빈 번호를 채우거나 폴더 이름을 바꾸지 않는다.

|경로|역할|
|---|---|
|`Assets/01.Scripts/`|자체 코드. `1.Managers` / `2.Controllers` / `3.Entities` / `4.UI` / `5.Data` / `6.Editor` / `7.Network` (cs 56개, 2026-08-29)|
|`Assets/05.Scenes/`|플레이 씬 6개: Main, StageSelect, Stage, Clear, Shop, Achievements|
|`Assets/Resources/StageData/`|`StageCatalog.asset`, 스테이지 정의, 모듈 라이브러리|
|`Assets/08.Prefabs/`|스테이지 모듈·플레이 프리팹|
|`Assets/13.Build Profiles/`|WebGL 등 빌드 프로파일|
|`Assets/ThirdParty/TextMesh Pro/`|UI 폰트. 한글은 `BMJUA_ttf SDF 2`만|
|`Assets/ThirdParty/`|서드파티 (Fantasy Skybox, BTM, vFolders, CasualGameSounds, TextMesh Pro, 2D Game UI Kit, MegaCity)|

계정 클라이언트: `Assets/01.Scripts/7.Network/`. 비밀값 에셋 `Assets/Resources/Settings/SupabaseConfig.asset`은 gitignore.

라이브 카탈로그(2026-08-29 에디터): 스테이지 **1–10**. Stage 5–10과 `StageCatalog.asset` 변경은 작업 트리 미커밋일 수 있다. 보존만 하고 이 문서만으로 커밋하지 않는다. `StageProgression.TotalStages`는 50 그대로다.

## 4. 저장 (로컬 + 계정)

- `SaveData` v3 + `clientUpdatedAt`(UTC 밀리초). `game_id` = `roll_over_it_2`
- 게스트: PlayerPrefs `roi2.save.json`. 로그인 전에는 클라우드를 호출하지 않는다
- 로그인: newer-wins (`CloudConflictResolver`). 계약은 `Docs/Agent/BluepixelSaveIntegration/`
- 문자열 코드(Base64)는 기기간 복사로 유지. Main 저장 패널 오른쪽이 계정 UI
- `api-contract.md` §5가 비면 Mock 백엔드. 실 URL/키는 gitignore된 `SupabaseConfig`
- 회원가입 UI는 게임에 없다. 계정은 bluepixel 웹에서 만든다

## 5. 문서

- 운영: 이 파일
- 자동 검증: `ci.md`
- 닫힌 Phase 5: `phase_5_implementation_plan.md`. 라이브 기록은 `phase_5_1_verification.md`, `phase_5_3_verification.md`
- 작업 기록: `work_log.md` (끝난 항목만 맨 아래에 추가, 지난 항목 수정 금지)
- 에디터 수동 절차: `Docs/User/`
- `Docs/Archive/`는 과거 증거. 구현 기준으로 쓰지 않는다.

제품 질문 Q1–Q9는 `phase_5_implementation_plan.md` §7에 있고 미답이다. 답을 추측해 구현하지 않는다.

TMP 한글·Play Mode 확인 규칙은 `README.md`와 같다.
