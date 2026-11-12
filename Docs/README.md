# 에이전트용 프로젝트 안내

## 작업 전 확인

- Unity: `6000.3.22f1`
- 운영 체크리스트: [`pipeline.md`](pipeline.md)
- 자동 검증: [`ci.md`](ci.md)
- 작업 기록: [`work_log.md`](work_log.md)
- 실제 씬, 스테이지 데이터, 모듈 구조는 현재 프로젝트 에셋과 코드를 기준으로 확인한다.
- Unity 에디터에서 씬·프리팹·에셋을 수정할 때는 `pipeline.md`의 라이브 에디터 규칙을 따른다.
- C# 검증은 이 프로젝트의 Unity 버전으로 한다.

## TMP 한글 폰트 규칙

- 프로젝트의 모든 TextMeshPro UI 텍스트는 `Assets/ThirdParty/TextMesh Pro/Fonts/BMJUA_ttf SDF 2.asset`를 사용한다.
- `LiberationSans SDF`는 새 UI, 프리팹, 씬에 사용하거나 기본 폰트로 설정하지 않는다.
- 폰트 문자 테이블에는 기본 공백 `U+0020`이 포함되어야 한다.
- UI를 생성하거나 폰트를 수정한 뒤 Unity 메뉴 `Roll Over It > Typography > Validate BMJUA_ttf SDF 2 Usage`로 확인한다.
