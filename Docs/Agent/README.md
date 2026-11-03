# 에이전트용 프로젝트 안내

## 현재 기준

- Unity: `6000.3.22f1`
- 실제 플레이 씬: `Assets/05.Scenes/Stage.unity`
- 스테이지 데이터: `Assets/Resources/StageData/StageCatalog.asset`
- 런타임 조립: `StageAssembler` → `StageBuilder`
- 선택 화면 자동 생성: `StageSelectUI`
- 현재 카탈로그 등록 스테이지: 라이브 에디터 기준 1–10. 작업 트리 미커밋일 수 있음. 이 숫자만으로 커밋하지 않는다
- 모듈 라이브러리: 연결 24개(Straight 10 + Tutorial 5 + UP 5 + Down 4) + 빈 슬롯 4개. 정확한 숫자는 에셋과 `phase_5_1_verification.md`를 본다
- 전체 현황 스냅샷: `phase_3_status_report.md` (2026-08-15. 카탈로그/모듈/제품명은 HEAD와 다를 수 있음)
- 운영 체크리스트: `pipeline.md`
- 자동 검증: `ci.md`
- 닫힌 검증 Phase: `phase_5_implementation_plan.md` (5.3)
- 5.1 검증 사실: `phase_5_1_verification.md`
- 5.3 흐름 검증: `phase_5_3_verification.md`
- Play Mode 스크린샷 아카이브: `verification/` (PNG는 로컬만, git 제외)
- 작업 기록: `work_log.md`
- 계정 연동 계약: `BluepixelSaveIntegration/` (`api-contract.md`, `game-client-common.md`, `roi2-save-data.md`)

## Unity CLI

- 로컬 CLI: `unity` (`1.0.0-beta.6` 기준, 2026-08-29). 프로젝트 에디터는 `6000.3.22f1`.
- 라이브 제어: 에디터가 이 프로젝트를 연 상태에서 `unity status`가 `ready`여야 한다. 그다음 `unity command`로 씬·오브젝트·Play Mode를 다룬다. 열린 에디터가 있으면 `.unity`/`.prefab` YAML을 직접 고치지 않는다.
- Cursor MCP: `.cursor/mcp.json`의 `unity` 서버 (`unity mcp --project-path <이 프로젝트>`). 도구가 안 보이면 Cursor Settings → MCP에서 서버를 켠 뒤 창을 다시 로드한다.
- Pipeline 패키지: `com.unity.pipeline` (UPM). 매니페스트는 `Packages/manifest.json`.

## 작업 전 필수 확인

1. `pipeline.md`의 시작 체크리스트(Git, MCP, 열린 에디터)를 따른다.
2. `git status --short`로 사용자 씬/프리팹/Stage 에셋 편집을 확인한다. 덮어쓰지 않는다.
3. `phase_5_1_verification.md`와 `phase_5_3_verification.md`의 라이브 사실을 확인한다. `phase_5_implementation_plan.md`는 닫힌 검증 Phase다. `phase_3_status_report.md`는 스냅샷이다.
4. `code_review_2026-08-08.md`의 미해결 항목을 확인한다.
5. `Docs/Archive/`의 경로·씬 구조·완료 상태를 현재 사실로 재사용하지 않는다.
6. C# 검증은 프로젝트 Unity 버전의 배치 모드 또는 에디터 Console로 수행한다.
7. 실제 UI/게임 동작은 Play Mode에서 화면, Console, 선택된 스테이지 번호까지 확인한다.

## TMP 한글 폰트 규칙

- 프로젝트의 모든 TextMeshPro UI 텍스트는 `Assets/ThirdParty/TextMesh Pro/Fonts/BMJUA_ttf SDF 2.asset`를 사용한다.
- `LiberationSans SDF`는 한글을 지원하지 않으므로 새 UI, 프리팹, 씬에 사용하거나 기본 폰트로 설정하지 않는다.
- `BMJUA_ttf SDF 2`의 문자 테이블에는 기본 공백 `U+0020`이 포함되어야 한다. 공백 누락 시 `Placeholder` 등의 한글 문장에서 TMP missing character 경고가 발생한다.
- UI를 생성하거나 폰트를 수정한 뒤 Unity 메뉴 `Roll Over It > Typography > Validate BMJUA_ttf SDF 2 Usage`로 확인한다. 일괄 전환은 같은 메뉴의 `Apply BMJUA_ttf SDF 2 To All TMP Text`를 사용한다.

## 작업이 끝난 뒤

같은 변경 세트에 `work_log.md` 항목을 추가한다. 지난 항목은 수정하지 않는다. 에디터 절차가 바뀌면 `Docs/User/`를 함께 고친다.

## 구현 기획과 현황

- `phase_2_implementation_plan.md`: 수동 저장, 포기, 상점, 도전과제, 클리어 보상의 **당시 승인 기획**. 코드는 반영됐으나 문서 체크리스트와 Play Mode 인수는 별개다.
- `pipeline.md`: MCP·CLI·Git·폴더 맵. **일상 운영 기준**.
- `phase_3_status_report.md`: 통합 현황 스냅샷(2026-08-15). 숫자보다 현재 에셋과 `pipeline.md`를 우선한다.
- `phase_4_implementation_plan.md`: 막힘 4개와 제품 질문의 **당시** 실행 기준. 현재 통과/실패는 `phase_5_1_verification.md` · `phase_5_3_verification.md`.
- `phase_5_implementation_plan.md`: 파이프라인·문서·검증 Phase. 5.3으로 닫힘. 다시 열지 않는다.
- `phase_5_1_verification.md`: 2026-08-21 라이브 검증 사실.
- `phase_5_3_verification.md`: 2026-08-21 저장·포기·클리어·실제 팝업.

## 사용자 문서

Unity 에디터 수동 작업을 안내할 때는 `Docs/User/`를 기준으로 하고, 필요한 연결 대상·실패 증상·완료 체크리스트를 함께 갱신한다.
