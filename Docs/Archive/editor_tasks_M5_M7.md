# M5\~M7 에디터 작업 체크리스트 (구 구조 기록)

> 이 문서는 난이도 및 구 스테이지 선택 구조의 기록입니다. 신규 스테이지는 `Docs/User/stage_select_ui_auto_generation.md`와 Catalog 등록을 사용한다. `stage_creation_workflow.md`는 폐기됐다.

> M5(스테이지 선택 모드), M6(업적), M7(모바일 조작)의 코드는 전부 작성 완료된 상태입니다.
> 하지만 유니티 에디터를 직접 열 수 없어서 \*\*씬/UI/에셋 배치는 아래 항목대로 직접 해주셔야\*\* 실제로 동작합니다.
> M1\~M4의 에디터 작업(발판/열쇠/문/물기둥 배치, 스킨 에셋, 저장 코드 UI 등)은 `Docs/development\_plan\_v2.md`의 각 마일스톤 "구현 결과" 절을 참고하세요. 이 문서는 M5\~M7만 다룹니다.

\---

## M5. 스테이지 선택 모드 (별 시스템)

### 1\) 새 씬 "StageSelect" 만들기

* `Main.unity`를 복제하거나 새 씬을 만들어 이름을 정확히 \*\*"StageSelect"\*\*로 지정하세요. (코드에서 `SceneManager.LoadScene("StageSelect")`로 이름을 직접 참조합니다.)
* Canvas + EventSystem이 필요합니다 (Main.unity에 이미 있는 것을 참고해서 구성하면 됩니다).
* **File > Build Profiles (또는 Build Settings) > Scene List에 "StageSelect" 씬을 반드시 추가**하세요. 빌드 목록에 없으면 `LoadScene`이 실패합니다.

### 2\) 스테이지 버튼 그리드 구성

* 현재 스테이지 20개(Stage\_1\~20) 기준으로 **버튼 20개**를 만드세요. (M8에서 스테이지가 추가되면 그만큼 버튼도 늘려야 합니다.)
* 버튼마다 위에 라벨용 TMP\_Text를 하나씩 올려두세요(별 개수/잠금 표시용).
* 씬의 아무 GameObject(Canvas 등)에 `StageSelectUI.cs`를 부착하세요.
* 인스펙터에서:

  * `Stage Buttons` 배열에 버튼 20개를 **스테이지 번호 1번부터 순서대로** 드래그
  * `Stage Labels` 배열에 각 버튼의 TMP\_Text를 **같은 순서**로 드래그
  * ⚠️ **배열 순서가 스테이지 번호와 어긋나면 버튼을 눌렀을 때 엉뚱한 스테이지가 열립니다.** (코드는 배열의 i번째 요소를 스테이지 번호 `i+1`로 취급합니다.)
* 별 표시는 유니티 기본 폰트에서 깨질 수 있는 `★` 대신 `\*`/`-` 문자로 임시 표시하도록 만들어뒀습니다(`stageNumber\\n\*\*\*--` 형태). 원하시면 `StageSelectUI.cs`의 `RefreshUI()`를 수정해 별 아이콘 이미지로 바꿀 수 있습니다.

### 3\) 메인 메뉴로 돌아가기 버튼

* "메인 메뉴" 버튼을 하나 만들고 OnClick에 `StageSelectUI.OnMainMenuButtonClicked`를 연결하세요.

### 4\) Main 씬에 "스테이지 모드" 진입 버튼 추가

* `Main.unity`에 새 버튼을 하나 추가하세요(예: "스테이지 모드").
* 이 버튼을 가진 오브젝트가 아니라, **`MainMenuController` 컴포넌트**(파일명은 `MainScene.cs`이지만 클래스명은 `MainMenuController`입니다)가 붙은 오브젝트를 선택 → 인스펙터의 `Stage Select Button` 필드에 새로 만든 버튼을 드래그하세요.

### 5\) 스테이지별 Par Time 설정

* 각 `Stage\_N.unity` 씬을 열어 `SceneInformation` 컴포넌트를 확인하세요. 새로 추가된 `Par Time` 필드가 기본값 30초로 되어 있습니다.
* 별 등급 기준(현재 코드 기준):

  * **3성**: 점프 소모가 절반 이하(허용 점프의 50% 이상 남기고 클리어) **그리고** 클리어 시간이 Par Time 이내
  * **2성**: 위 두 조건 중 하나만 충족
  * **1성**: 클리어만 하면 획득
* 스테이지마다 난이도에 맞는 Par Time을 직접 설정해주세요. 기본 30초는 모든 스테이지에 맞지 않을 수 있으니, 실제로 플레이해보고 조정하는 걸 권장합니다.

### 6\) 그룹 해금 기준 (참고만, 코드 상수)

* 스테이지를 5개씩 그룹으로 묶어(1-5, 6-10, ...), 이전까지 누적 별 개수가 `그룹 번호 × 5 × 2`개 이상이어야 다음 그룹이 열리도록 되어 있습니다(`PlayerDataManager.cs`의 `stagesPerGroup`, `starsPerStageToUnlockNext` 상수).
* 첫 번째 그룹(스테이지 1\~5)은 항상 열려 있습니다.
* 이 숫자들이 마음에 안 들면 말씀해주시면 조정해드릴게요. 지금은 밸런스를 모르는 상태라 임의로 정한 값입니다.

\---

## M6. 업적 시스템

### 1\) 업적 데이터 에셋 만들기

* `Assets` 아래에 **정확히 "Resources"라는 이름의 폴더**를 새로 만들고 (Unity가 특수하게 인식하는 폴더명입니다), 그 안에 **"Achievements"** 폴더를 만드세요. 최종 경로: `Assets/Resources/Achievements/`
* 이 폴더 안에서 우클릭 → `Create > Roll Over It > Achievement Data`로 업적을 원하는 개수만큼 만드세요.
* 업적마다 인스펙터에서 채울 값:

  * `Achievement Id`: 업적을 구분하는 고유 문자열 (예: `gold\_100`). **저장 데이터에 이 문자열이 그대로 저장되므로, 한 번 정하면 나중에 바꾸지 마세요.** 바꾸면 이미 저장된 유저의 달성 기록과 연결이 끊어집니다.
  * `Title`: 업적 이름
  * `Description`: 업적 설명
  * `Condition Type`: 아래 5가지 중 선택
  * `Required Value`: 조건에 따른 임계치 (Any/AllDifficultiesCleared는 사용 안 함)

|Condition Type|의미|Required Value|
|-|-|-|
|TotalGoldAtLeast|누적 골드가 N 이상|골드 수|
|AnyDifficultyCleared|아무 난이도나 1개 이상 클리어|(미사용)|
|AllDifficultiesCleared|5개 난이도 전부 클리어|(미사용)|
|SkinCountAtLeast|보유 스킨이 N개 이상|스킨 개수|
|TotalStarsAtLeast|스테이지 모드 누적 별이 N개 이상|별 개수|

* 참고용 예시 6개 (그대로 써도 되고 자유롭게 바꿔도 됩니다):

  1. `gold\_100` / "첫 수집가" / TotalGoldAtLeast=100
  2. `gold\_500` / "골드 부자" / TotalGoldAtLeast=500
  3. `first\_clear` / "첫 클리어" / AnyDifficultyCleared
  4. `all\_clear` / "올클리어" / AllDifficultiesCleared
  5. `skin\_collector` / "패셔니스타" / SkinCountAtLeast=3
  6. `star\_master` / "별 수집가" / TotalStarsAtLeast=20

### 2\) 업적 달성 팝업 UI

* `Main.unity`처럼 **DontDestroyOnLoad로 유지되는 HUD 캔버스**(HUDController가 있는 캔버스를 추천) 안에 팝업용 패널을 만드세요. 제목 텍스트 1개 + 설명 텍스트 1개, 평소엔 비활성화 상태로 둡니다.
* 이 팝업의 부모(또는 HUD 캔버스 자체)에 `AchievementPopupUI.cs`를 부착하세요.
* `Popup Root`에 팝업 패널 오브젝트, `Title Text`/`Description Text`에 각 텍스트를 연결하세요.
* ⚠️ **DontDestroyOnLoad 오브젝트에 있어야** 스테이지 전환 중에도 업적 알림을 놓치지 않습니다. 일반 스테이지 씬에 두면 씬 전환 시 사라져서 팝업이 뜨다 말 수 있습니다.

### 3\) 업적 목록 화면 (선택 사항)

* 업적을 한눈에 보는 화면이 필요하면, 새 UI 패널을 만들고 업적 개수만큼 TMP\_Text를 준비한 뒤 `AchievementListUI.cs`를 부착하고 `Achievement Texts` 배열에 순서대로 연결하세요.
* 필수는 아니고, 팝업 알림만으로도 업적 자체는 정상 동작합니다.

\---

## M7. 모바일 조작

### 1\) 가상 조이스틱

* 게임 플레이 Canvas 안에 배경 이미지(원형 등)를 만들고 이름을 예: `JoystickBackground`로 지정하세요.
* 그 자식으로 손잡이 이미지를 만들고 예: `JoystickHandle`로 지정하세요.
* 배경 오브젝트에 `MobileJoystick.cs`를 부착하세요.
* `Background`에 배경 자신의 RectTransform, `Handle`에 손잡이의 RectTransform을 연결하세요.
* `Target Player`는 비워둬도 됩니다(자동으로 "Player" 태그를 가진 오브젝트를 찾습니다).

### 2\) 점프 버튼

* Canvas 안에 Button을 하나 만들고 "점프" 라벨을 붙이세요.
* 같은 오브젝트에 `MobileJumpButton.cs`를 부착하세요.
* Button의 OnClick에 `MobileJumpButton.OnJumpButtonPressed`를 연결하세요.

### 3\) 모바일에서만 보이게 설정

* 조이스틱 + 점프 버튼을 부모 오브젝트 하나(예: `MobileControls`)로 묶으세요.
* 그 부모 오브젝트에 `MobileControlsVisibility.cs`를 부착하세요. PC 빌드/에디터에서는 자동으로 꺼지고, 모바일 기기(또는 터치가 지원되는 환경)에서만 켜집니다.
* 에디터에서 확인하려면 Device Simulator 창을 사용해 터치 환경을 시뮬레이션해보세요.

### 4\) 모든 스테이지 씬에 반복 적용

* ⚠️ Player가 스테이지마다(Stage\_1\~20) 개별적으로 배치되어 있는 것과 마찬가지로, 조이스틱/버튼 UI도 **각 스테이지 씬마다 있어야** 합니다.
* 매번 새로 만들지 않으려면: 위에서 만든 `MobileControls` 오브젝트를 **프리팹으로 저장**한 뒤, 각 스테이지 씬에 그 프리팹을 드래그해 넣는 방식을 추천합니다. (프리팹으로 만들어두면 나중에 버튼 위치/크기를 한 번에 수정하기도 쉽습니다.)
* Input System은 그대로 키보드 바인딩만 사용합니다 — `.inputactions` 자산은 수정하지 않았습니다. 모바일 스크립트들은 `PlayerBall.SetMoveInput()` / `PlayerBall.RequestJump()`를 직접 호출하는 별도 경로라 키보드 입력과 충돌하지 않습니다.

\---

## 전체 공통 주의사항

* 코드 레벨 리뷰만 진행했고, 유니티 에디터에서 실제로 플레이 테스트는 하지 못했습니다. 위 배치를 마친 뒤 꼭 직접 플레이해서 확인해주세요.
* 특히 M5 별 등급 기준(점프 50% 이상 남기기 + Par Time)과 그룹 해금 기준(그룹당 평균 별 2개)이 실제 플레이 감각과 맞는지 확인하고, 필요하면 말씀해주세요 — 조정해드리겠습니다.
* 새로 만든 스크립트들은 전부 GUID를 직접 생성해 `.meta` 파일을 만들어뒀습니다. 유니티 에디터에서 프로젝트를 열면 정상적으로 인식되어야 하지만, 혹시 "Missing Script" 경고가 뜨면 알려주세요.

