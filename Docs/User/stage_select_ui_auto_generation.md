# 스테이지 선택 UI 자동 생성 설정 가이드

이 가이드는 `StageSelectUI`가 `StageCatalog`를 읽어 버튼 프리팹을 자동 복제하도록 최초 1회 설정하는 절차입니다.

현재 데이터 기준으로 `Hide Undefined Stages`가 켜져 있으면 버튼 3개(Stage 1~3)가 나오는 것이 정상입니다.

## 먼저 해결할 필수 조건: 공용 매니저

현재 `MasterManager.prefab`에는 자식 매니저가 없고 핵심 씬에도 `GameManager`가 없습니다. 이 상태에서는 버튼이 보여도 클릭이 아무 일도 하지 않으며 Stage 씬 조립도 시작되지 않습니다.

권장 설정:

1. Project 창에서 `Assets/08. Prefabs/2. Else/MasterManager.prefab`을 더블 클릭해 Prefab Mode로 엽니다.
2. 다음 네 프리팹을 `MasterManager` 루트의 자식으로 드래그합니다.
   - `GameManager.prefab`
   - `AudioManager.prefab`
   - `HUDController.prefab`
   - `SkyboxController.prefab`
3. Overrides가 아닌 MasterManager 프리팹 자체에 저장됐는지 확인합니다.
4. Prefab Mode를 닫습니다.

`MasterManager` 루트가 `DontDestroyOnLoad`이므로 그 자식들도 `Main → StageSelect → Stage → Clear` 흐름에서 유지됩니다. 각 씬에 네 매니저를 따로 중복 배치하지 마세요.

## 1. 버튼 프리팹 확인

사용할 프리팹은 `Assets/08. Prefabs/2. Else/Stage Button.prefab`입니다.

프리팹 루트에 다음이 있어야 합니다.

- `RectTransform`
- `Image`
- `Button`
- 자식 `TMP_Text` 1개 이상

Button의 On Click 목록은 비워두세요. 클릭 이벤트는 `StageSelectUI`가 런타임에 자동 연결합니다.

## 2. 올바른 컨테이너 만들기

현재 씬의 일반 `container` 오브젝트는 `Transform`이고, `Stage Button Container` 필드는 현재 프리팹 에셋 내부를 가리키므로 그대로 사용하면 안 됩니다.

1. `Assets/05. Scenes/StageSelect.unity`를 엽니다.
2. Hierarchy에서 `Canvas`를 선택합니다.
3. 우클릭 후 `UI > Empty Object`를 선택해 UI 오브젝트를 만듭니다.
   - 메뉴 이름이 다르면 임시 UI Image를 만든 뒤 Image 컴포넌트만 제거해도 됩니다.
   - Inspector에 `Transform`이 아니라 `Rect Transform`이 보여야 합니다.
4. 이름을 `StageButtonContainer`로 바꿉니다.
5. Anchor Presets를 Stretch/Stretch로 두고 필요한 화면 영역을 잡습니다.
6. 기존 일반 `container`가 다른 용도로 쓰이지 않는 것을 확인한 뒤 비활성화하거나 삭제합니다.

## 3. Grid Layout Group 설정

`StageButtonContainer`에 `Grid Layout Group`을 추가하는 방식을 권장합니다.

시작값 예시:

- Cell Size: `160 x 160`
- Spacing: `20 x 20`
- Start Corner: Upper Left
- Start Axis: Horizontal
- Child Alignment: Upper Left
- Constraint: Fixed Column Count
- Constraint Count: `5`

50개까지 보여줄 계획이라면 Scroll View의 `Viewport/Content`를 컨테이너로 사용하고, Content에 `Grid Layout Group`과 `Content Size Fitter`를 설정하세요. 현재 3개만 확인할 때는 일반 컨테이너로 충분합니다.

## 4. StageSelectUI Inspector 연결

Hierarchy의 `StageSelectUI` 오브젝트를 선택하고 다음처럼 연결합니다.

- Stage Button Prefab: Project 창의 `Stage Button.prefab` 루트 Button
- Stage Button Container: Hierarchy의 `Canvas/StageButtonContainer`
- Hide Undefined Stages: 켬
- Stage Buttons: Size `0`
- Stage Labels: Size `0`
- Catalog: 비워도 됨

Catalog를 비우면 코드가 `Resources/StageData/StageCatalog`를 자동으로 읽습니다.

가장 중요한 구분:

- Prefab 필드에는 Project 창의 에셋을 넣습니다.
- Container 필드에는 Hierarchy의 씬 오브젝트를 넣습니다.
- 두 필드가 같은 `Stage Button.prefab`을 가리키면 잘못 연결된 것입니다.

## 5. 버튼 수를 늘리는 방법

버튼은 모듈 수가 아니라 `StageCatalog.definitions` 수를 기준으로 생성됩니다.

현재 카탈로그에는 Stage 1, 2, 3만 등록되어 있으므로 버튼 3개가 생성됩니다.

새 버튼을 늘리려면:

1. `Assets/Resources/StageData/`에서 `Create > Roll Over It > Stage Definition`을 실행합니다.
2. 고유한 `stageNumber`와 사용할 `moduleIds`를 입력합니다.
3. 새 에셋을 `StageCatalog.asset`의 Definitions 배열에 추가합니다.
4. Play Mode를 다시 시작합니다.

`Hide Undefined Stages`를 끄면 1~50 버튼이 모두 보이지만, 정의가 없는 버튼은 `(준비 중)`으로 비활성화됩니다.

## 6. 검증 순서

1. `Main.unity`를 열고 Play합니다.
2. Play 버튼으로 StageSelect에 들어갑니다.
3. Console에 예외가 없는지 확인합니다.
4. 버튼이 현재 기준 3개 생성되는지 확인합니다.
5. Stage 1은 활성, 아직 이전 스테이지를 클리어하지 않았다면 Stage 2와 3은 잠김인지 확인합니다.
6. Stage 1을 눌렀을 때 `Stage.unity`로 이동하고 모듈이 조립되는지 확인합니다.
7. 저장 코드를 이용하거나 Stage 1을 클리어한 뒤 Stage 2 버튼이 활성화되는지 확인합니다.

## 문제 해결

### 버튼이 하나도 안 보임

- Stage Button Prefab이 비어 있지 않은지 확인
- Stage Button Container가 Hierarchy의 RectTransform인지 확인
- StageCatalog가 `Assets/Resources/StageData/StageCatalog.asset`에 있는지 확인
- Hide Undefined Stages가 켜졌다면 카탈로그에 정의가 등록됐는지 확인

### 버튼은 보이지만 눌러도 반응이 없음

- Console에서 `GameManager.Instance` 관련 상태를 확인
- `MasterManager.prefab` 안에 `GameManager.prefab`이 자식으로 들어갔는지 확인
- 잠긴 스테이지인지 확인
- 정의가 StageCatalog에 등록되어 있는지 확인

### 프리팹 에셋을 파괴할 수 없다는 오류가 남

Stage Button Container에 프리팹이나 프리팹 자식을 넣은 것입니다. 필드를 비운 뒤 Hierarchy의 `Canvas/StageButtonContainer`를 다시 드래그하세요.

### 항상 Stage 1만 열림

선택 번호를 저장한 GameManager가 씬 전환 중 파괴되고 새 인스턴스로 바뀐 증상입니다. GameManager가 `MasterManager`의 자식으로 영속되는지 확인하세요.

### StageAssembler가 GameManager가 없다고 출력함

공용 매니저 설정이 누락됐거나 직접 `Stage.unity`부터 실행하면서 초기화 순서 문제가 발생한 것입니다. 우선 `Main.unity`부터 정상 흐름으로 테스트하세요. 직접 Stage 씬 실행도 보장하려면 코드에서 StageAssembler 조립 시점을 `Start()`로 옮기는 보완이 필요합니다.

## 완료 체크리스트

- [ ] MasterManager 프리팹 아래에 네 공용 매니저가 있다.
- [ ] Stage Button Prefab은 Project 에셋을 가리킨다.
- [ ] Stage Button Container는 Hierarchy의 RectTransform을 가리킨다.
- [ ] 구 Stage Buttons/Stage Labels 배열은 비어 있다.
- [ ] 현재 카탈로그 기준 버튼 3개가 생성된다.
- [ ] Stage 1 클릭 시 Stage 씬에서 1번 정의가 조립된다.
- [ ] Console에 프리팹/Transform/GameManager 관련 예외가 없다.
