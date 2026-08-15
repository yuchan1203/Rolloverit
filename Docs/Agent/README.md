# 에이전트용 프로젝트 안내

## 현재 기준

- Unity: `6000.3.15f1`
- 실제 플레이 씬: `Assets/05. Scenes/Stage.unity`
- 스테이지 데이터: `Assets/Resources/StageData/StageCatalog.asset`
- 런타임 조립: `StageAssembler` → `StageBuilder`
- 선택 화면 자동 생성: `StageSelectUI`
- 현재 카탈로그 등록 스테이지: 1, 2, 3
- 모듈 라이브러리: Straight 10 + UP 5 + Down 4 = 19개 에셋. `StageModuleLibrary.modules`에 빈 슬롯 3개가 있음
- 전체 현황: `phase_3_status_report.md`
- 작업 기록: `work_log.md`

## 작업 전 필수 확인

1. `git status --short`로 사용자 씬/프리팹 편집을 확인한다.
2. `phase_3_status_report.md`의 남은 작업과 열린 질문을 확인한다.
3. `code_review_2026-08-08.md`의 미해결 항목을 확인한다.
4. `Docs/Archive/`의 경로·씬 구조·완료 상태를 현재 사실로 재사용하지 않는다.
5. C# 검증은 프로젝트 Unity 버전의 배치 모드 또는 에디터 Console로 수행한다.
6. 실제 UI/게임 동작은 Play Mode에서 화면, Console, 선택된 스테이지 번호까지 확인한다.

## TMP 한글 폰트 규칙

- 프로젝트의 모든 TextMeshPro UI 텍스트는 `Assets/24. TextMesh Pro/Fonts/BMJUA_ttf SDF 2.asset`를 사용한다.
- `LiberationSans SDF`는 한글을 지원하지 않으므로 새 UI, 프리팹, 씬에 사용하거나 기본 폰트로 설정하지 않는다.
- `BMJUA_ttf SDF 2`의 문자 테이블에는 기본 공백 `U+0020`이 포함되어야 한다. 공백 누락 시 `Placeholder` 등의 한글 문장에서 TMP missing character 경고가 발생한다.
- UI를 생성하거나 폰트를 수정한 뒤 Unity 메뉴 `Roll Over It > Typography > Validate BMJUA_ttf SDF 2 Usage`로 확인한다. 일괄 전환은 같은 메뉴의 `Apply BMJUA_ttf SDF 2 To All TMP Text`를 사용한다.

## 작업이 끝난 뒤

같은 변경 세트에 `work_log.md` 항목을 추가한다. 지난 항목은 수정하지 않는다. 에디터 절차가 바뀌면 `Docs/User/`를 함께 고친다.

## 구현 기획과 현황

- `phase_2_implementation_plan.md`: 수동 저장, 포기, 상점, 도전과제, 클리어 보상의 **당시 승인 기획**. 코드는 반영됐으나 문서 체크리스트와 Play Mode 인수는 별개다.
- `phase_3_status_report.md`: 현재 `master` 기준 통합 현황. 새 큰 작업의 출발점이다.

## 사용자 문서

Unity 에디터 수동 작업을 안내할 때는 `Docs/User/`를 기준으로 하고, 필요한 연결 대상·실패 증상·완료 체크리스트를 함께 갱신한다.
