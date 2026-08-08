# 코드 리뷰 결과 — 2026-08-08

## 범위와 검증

- 자체 코드 44개: `Assets/01. Scripts/**/*.cs`, `Assets/Editor/*.cs`
- 핵심 씬 4개와 공용/스테이지 프리팹, Resources 데이터, Build Settings
- Unity `6000.3.15f1` 배치 모드 스크립트 컴파일 성공
- 컴파일 오류와 C# 경고 없음
- Edit Mode/Play Mode 테스트 어셈블리 없음

컴파일 성공은 확인됐지만 아래 런타임·구성 문제 때문에 현재 상태를 정상 동작 완료로 판정할 수 없다.

## 발견 사항

### P0 — GameManager가 실제 씬 흐름에 존재하지 않음

`GameManager.cs`는 자동 생성되지 않고 `GameManager.prefab`도 현재 네 개 핵심 씬에서 사용되지 않는다. `MasterManager.prefab`에는 `MasterManager` 컴포넌트 하나만 있고 자식 매니저가 없다. 이 상태에서 `StageSelectUI.OnStageButtonClicked`는 `GameManager.Instance == null`이라 아무 동작 없이 반환하며, `StageAssembler`도 조립을 중단한다.

추가로 `GameManager.Awake()`는 `DontDestroyOnLoad`를 호출하지 않는다. StageSelect에만 배치하면 선택 번호를 기록한 인스턴스가 `Stage` 씬 전환 때 파괴될 수 있다.

권장 해결 방향은 둘 중 하나다.

1. `MasterManager.prefab` 아래에 `GameManager`, `AudioManager`, `HUDController`, `SkyboxController` 프리팹을 중첩해 루트의 `DontDestroyOnLoad` 적용을 받게 한다.
2. 코드에서 GameManager를 부트스트랩하고 영속화하되 중복 생성 규칙을 함께 정리한다.

현재 프로젝트의 프리팹 설계와 사용자 에디터 작업을 고려하면 1번이 가장 작은 변경이다.

### P1 — 현재 StageSelectUI의 컨테이너 참조가 프리팹 에셋을 가리킴

작업 중인 `StageSelect.unity`에서 `stageButtonPrefab`과 `stageButtonContainer`가 모두 `Stage Button.prefab`의 GUID를 참조한다. 컨테이너는 씬 Canvas 아래의 `RectTransform`이어야 한다. 현재 씬의 `container` 오브젝트는 일반 `Transform`이므로 해당 필드의 올바른 대상도 아니다.

이 상태에서는 프리팹 에셋의 자식을 파괴하거나 에셋 Transform을 부모로 사용하려는 런타임 오류가 날 수 있다. 수정 방법은 `Docs/User/stage_select_ui_auto_generation.md`에 기록했다.

### P1 — StageAssembler가 Awake 순서에 의존함

`StageAssembler.Awake()`가 즉시 `GameManager.Instance`를 요구한다. 같은 씬에서 GameManager도 `Awake()`로 Instance를 설정하면 Unity의 서로 다른 GameObject 간 Awake 호출 순서는 보장되지 않는다. 특히 `Stage.unity`를 직접 Play할 때 조립이 간헐적으로 먼저 실행될 수 있다.

`StageAssembler`의 조립 시작을 `Start()`로 옮기거나 Script Execution Order를 명시하는 편이 안전하다. 영속 GameManager가 이전 씬에서 이미 생성된 정상 흐름에서는 위험이 줄어든다.

### P2 — 렌더러가 없으면 낙사 판정도 중단됨

`PlayerBall.Update()`는 `targetMaterial == null`이면 즉시 반환한다. 그 아래에 있는 상대 높이 낙사 판정까지 실행되지 않으므로 Renderer 연결 실패가 게임 규칙까지 비활성화한다. 시각 효과 갱신과 낙사 판정을 분리해야 한다.

### P2 — StageBuilder 실패 시 부분 생성 오브젝트가 남음

여러 모듈 중 뒤쪽 모듈 검증이 실패하면 앞에서 생성한 `ModuleRoots`를 정리하지 않고 반환한다. 런타임에서는 실패한 반쪽 스테이지가 남고, Bake 도구에서는 실패한 미리보기 씬이 열린 채 남는다. 성공 전 임시 루트에 만들고 실패 시 정리하거나 생성된 루트를 역순 파괴하는 처리가 필요하다.

### P2 — 제작 검증기가 실제 연결 조건을 충분히 검사하지 않음

`StageModuleValidator`는 Key와 LockedDoor의 개수만 센다. 태그, Trigger Collider, Key ID 일치, 중복 moduleId/stageNumber, 카탈로그 누락은 검사하지 않는다. 콘텐츠가 늘어나기 전에 Edit Mode 검증 테스트 또는 메뉴 검증을 확장하는 것이 좋다.

### P2 — 자동화된 테스트가 없음

현재 테스트용 C# 또는 테스트 asmdef가 없다. 최소한 다음을 Edit Mode 테스트로 고정할 필요가 있다.

- StageCatalog의 스테이지 번호 중복/범위/누락 참조
- StageModuleLibrary의 moduleId 중복과 prefab/Entry/Exit 연결
- StageBuilder의 아이템·점프 합산 및 Key/Door 접두사
- StageProgression 별 계산 경계값

Play Mode에서는 `Main → StageSelect → Stage 2 선택 → StageAssembler가 2번 정의 조립` 흐름을 확인해야 한다.

## 현재 UI 데이터 기대값

`hideUndefinedStages = true`이면 버튼은 3개가 정상이다. 1~50 버튼을 기대한다면 옵션을 끄거나, 각 StageDefinition을 만든 뒤 StageCatalog에 등록해야 한다. 버튼 수는 모듈 프리팹 개수와 무관하다.

## 이번 리뷰에서 수정하지 않은 것

리뷰 요청은 진단 범위로 처리했으므로 런타임 C#과 사용자의 `StageSelect.unity`, `Stage Button.prefab`은 수정하지 않았다. 문서 분류와 가이드만 변경했다.
