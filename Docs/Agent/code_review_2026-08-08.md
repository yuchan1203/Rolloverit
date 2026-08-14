# 코드 리뷰 결과 — 2026-08-08

## 범위와 검증

- 자체 코드 44개: `Assets/01. Scripts/**/*.cs`, `Assets/Editor/*.cs`
- 핵심 씬 4개와 공용/스테이지 프리팹, Resources 데이터, Build Settings
- Unity `6000.3.15f1` 배치 모드 스크립트 컴파일 성공
- 컴파일 오류와 C# 경고 없음
- 별도 테스트 asmdef는 없음. 이후 `Phase2EditModeTests.cs` 메뉴 검증이 추가됨. Play Mode 테스트 어셈블리는 여전히 없음

컴파일 성공은 확인됐지만 아래 런타임·구성 문제 때문에 현재 상태를 정상 동작 완료로 판정할 수 없다.

## 발견 사항

### 정정 완료 — MasterManager의 공용 매니저 구성

후속 재검사 결과 `MasterManager.prefab`에는 `GameManager`, `AudioManager`, `HUDController`, `SkyboxController` 네 중첩 프리팹이 정상적으로 연결되어 있다. 루트 `MasterManager`의 `DontDestroyOnLoad`가 전체 계층을 유지하므로 선택한 스테이지 번호도 씬 전환 뒤 유지된다.

Stage 1 버튼 클릭과 Stage 1 로드도 사용자가 Play Mode에서 확인했다. 따라서 이전의 “GameManager가 실제 흐름에 없다”는 판정은 현재 프리팹 상태에 대해 잘못된 내용이며 철회한다.

현재 유지해야 할 조건:

- 네 매니저는 MasterManager 루트의 자식으로 유지한다.
- 개별 씬에 같은 매니저를 별도로 중복 배치하지 않는다.
- `MasterManager.prefab` 인스턴스를 `Main`, `StageSelect`, `Stage` 흐름에서 제거하지 않는다.

### 수정 완료 — FinishPoint 생성 InvalidCastException

`Stage.unity`의 `finishPointPrefab`이 FinishPoint 프리팹 루트 GameObject의 실제 fileID 대신 범용 prefab fileID `100100000`으로 저장되어 있었다. `Instantiate<GameObject>`가 실제 직렬화 참조 타입과 반환 타입을 캐스팅하는 과정에서 `InvalidCastException`이 발생했다.

씬 참조를 FinishPoint 루트 GameObject fileID로 수정했고, `StageAssembler.PlaceFinishPoint`도 비제네릭 Object 생성 결과가 GameObject 또는 Component인 경우를 모두 처리하도록 보강했다.

### 수정 완료 — StageSelectUI 컨테이너 참조

후속 재검사 결과 `stageButtonContainer`는 씬 Canvas 아래의 `StageButtonContainer` RectTransform을 가리키며, 해당 오브젝트에는 `GridLayoutGroup`이 연결되어 있다. `stageButtonPrefab`만 Project의 `Stage Button.prefab`을 가리키므로 현재 연결이 올바르다.

사용자가 Play Mode에서 버튼 3개 표시와 Stage 1 로드를 확인했으므로 이 항목은 완료 처리한다.

### 수정 완료 — StageAssembler가 Awake 순서에 의존함

`StageAssembler.Awake()`가 즉시 `GameManager.Instance`를 요구한다. 같은 씬에서 GameManager도 `Awake()`로 Instance를 설정하면 Unity의 서로 다른 GameObject 간 Awake 호출 순서는 보장되지 않는다. 특히 `Stage.unity`를 직접 Play할 때 조립이 간헐적으로 먼저 실행될 수 있다.

조립 시작을 `Start()`로 옮겨 모든 씬 오브젝트의 `Awake()`가 끝난 뒤 실행되도록 수정했다.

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
