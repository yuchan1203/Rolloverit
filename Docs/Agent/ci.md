# Unity CI

정본 Unity 버전은 `ProjectSettings/ProjectVersion.txt`의 `6000.3.22f1`이다.
`.github/workflows/unity-tests.yml`은 pull request, `master`/`main` push, 수동 실행에서
정식 EditMode Test Framework 어셈블리를 실행하고 결과 XML과 로그를 artifact로 보관한다.

GameCI Personal 라이선스 실행에는 저장소 Actions secrets인 `UNITY_LICENSE`,
`UNITY_EMAIL`, `UNITY_PASSWORD`가 필요하다. 값은 저장소나 로그에 기록하지 않는다.
fork pull request에는 secrets가 전달되지 않으므로 신뢰된 브랜치에서 다시 실행한다.

런타임 코드는 `RollOverIt.Runtime.asmdef`, 회귀 테스트는
`Assets/Tests/EditMode/RollOverIt.EditModeTests.asmdef`로 경계를 분리한다. Phase 22의
정식 베이스라인은 EditMode 5개이며, 이전 에디터 메뉴 기반 16개 검증도 보조 증거로 유지한다.

