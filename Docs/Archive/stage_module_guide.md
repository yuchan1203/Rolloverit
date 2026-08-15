# 모듈형 스테이지 제작 가이드

> 아카이브. 모듈 수·프리팹 연결·경로가 현재와 다를 수 있다. 현재 기준은 `Docs/Agent/phase_3_status_report.md`와 `Docs/Agent/README.md`다. 이 문서의 “프리팹이 비어 있음”을 현재 사실로 쓰지 않는다.

이 문서는 2026-08 모듈형 구조 개편 이후, **모듈 프리팹을 실제로 만드는 법**을 다룹니다.
코드/데이터 구조는 이미 모두 구현되어 있습니다. 여기서부터는 Unity 에디터에서 손으로 해야 하는 작업입니다.

---

## 1. 무엇이 바뀌었나

- 스테이지 1개 = 더 이상 씬 파일이 아니라 **모듈 ID의 배열**입니다. 예: `[1, 3, 6]`
- 플레이 씬은 `Assets/05. Scenes/Stage.unity` 하나뿐입니다. `StageAssembler`가 이 씬 위에서
  `StageCatalog`를 읽어 해당 스테이지의 모듈들을 런타임에 이어붙입니다.
- 모듈은 `Assets/08. Prefabs/3. Stage Modules/` 폴더의 프리팹입니다. **아직 실제 지형 프리팹은
  하나도 없습니다** — 뼈대(`StageModuleData` 에셋 10개)만 만들어져 있고, 각 프리팹의 `Prefab` 필드가
  비어 있습니다. 이 가이드를 따라 프리팹을 만들고 연결하면 됩니다.
- `Assets/26. MegaCity/`의 도로/건물 에셋으로 모듈의 겉모습(Visual)을 채웁니다.

## 2. 미리 정해진 규칙 (바꿀 수 없음)

- **직진만 가능합니다.** 플레이어는 뒤로 갈 수 없고(`PlayerBall.cs`의 기존 규칙), 카메라도 항상
  `(0, 3, -5)` 오프셋으로 플레이어를 쫓아갑니다. 모듈 안에서 좌우로 꺾지 마세요. 높이(Y)는 자유롭게
  바꿀 수 있습니다(상승/하강 모듈).
- **모듈은 Entry → Exit 방향(로컬 +Z)으로 설계합니다.** 다음 모듈의 시작점이 이전 모듈의 Exit
  위치에 정확히 맞춰져 이어붙습니다.
- **같은 모듈을 여러 스테이지, 심지어 한 스테이지 안에서 여러 번 재사용해도 안전합니다.** 아이템
  개수는 자동으로 합산되고, Key/LockedDoor의 ID는 조립 시 슬롯 번호로 자동 접두사가 붙어 서로
  충돌하지 않습니다. 모듈 프리팹 안에서는 `key_1`처럼 단순한 이름을 그대로 써도 됩니다.

## 3. 모듈 하나 만드는 전체 순서

### 3-1. 뼈대 생성

Unity 메뉴에서 실행합니다.

```
Roll Over It > Modules > Create New Module Template
```

저장 위치를 물으면 `Assets/08. Prefabs/3. Stage Modules/` 아래에 이름을 정해 저장하세요
(예: `Mod_Straight_Basic_A.prefab` — 이름은 자유입니다, 아래 10개 슬롯 이름과 꼭 같을 필요는 없습니다).

자동으로 만들어지는 구조:

```
<프리팹 루트>          ← StageModule 컴포넌트 (Entry/Exit 자동 연결됨)
├── Entry              ← 로컬 (0, 0, 0). 건드리지 마세요.
├── Exit                ← 로컬 (0, 0, 10). 모듈 길이/높이에 맞게 이동하세요.
├── Collision           ← Floor 태그 BoxCollider. 크기 (4, 1, 10), 위치 (0,0,5)가 기본값.
├── Visual              ← 비어 있음. MegaCity 메시를 여기에 자식으로 넣으세요.
└── Decor               ← 비어 있음. 건물/가로등 등 장식용 프리팹을 여기에 넣으세요.
```

### 3-2. Collision 조정

- `Collision`은 실제 물리 바닥입니다. 플레이어가 착지하려면 `Floor` **또는** `Pad` 태그가 붙은
  비-트리거 콜라이더가 필요합니다. 둘은 착지 판정에서 동일하게 취급되므로, 점프대(`Jumppad.prefab`,
  태그 `Pad`)만 놓은 상승 모듈에는 별도의 `Floor`를 두지 않아도 됩니다.
- **착지면이 아예 없는 빈 모듈도 정상입니다.** 낙하 구간이나 간격 띄우기용으로 의도적으로 쓸 수
  있으며, 검증 툴도 이 경우 실패가 아니라 `[주의]`로만 알려줍니다. 필요 없으면 `Collision`
  오브젝트를 지워도 됩니다.
- 모듈 길이/폭에 맞게 `Collision`의 `BoxCollider.size`와 위치를 조정하세요. 여러 단(계단식,
  상승/하강)이 필요하면 `Collision` 아래에 `BoxCollider`가 붙은 자식을 더 추가해도 됩니다
  (전부 `Floor` 태그).
- **Collision에는 MeshRenderer를 넣지 마세요.** 눈에 보이는 지형은 항상 `Visual` 쪽 MegaCity
  메시가 담당합니다. Collision은 투명한 물리 박스로만 남겨두세요.

### 3-3. Visual 채우기 (MegaCity 에셋)

`Assets/26. MegaCity/Models/Floor/`, `Buildings/`, `BuildingsDecor/`, `Props/`, `Nature/`,
`FX/`, `Vehicles/` 안의 FBX를 `Visual` 아래로 드래그하면 됩니다. 카테고리별 추천:

| 카테고리 | 추천 에셋 | 비고 |
|---|---|---|
| Straight (직선) | `SM_Floor_Road_01_M`, `SM_Floor_Road_02`~`08` | 가장 무난한 도로 |
| Straight_Narrow (좁은 길) | `SM_Floor_Road_01_S`, `SM_Floor_Bridge_01` | 다리는 폭이 좁고 옆이 뚫려 있어 긴장감 연출에 좋음 |
| Ascend (상승) | `SM_Floor_Road_09_UP`, `SM_Floor_Road_18_UP`, `SM_Floor_Road_18_UP_02` | 이름에 `_UP`이 붙은 에셋이 이미 경사/고가도로 형태 |
| Descend (하강) | 위 `_UP` 에셋을 반대 방향(180도 회전)으로 배치 | 별도 하강 전용 메시는 없음, 회전으로 재사용 |
| Obstacle | 임의의 Straight 계열 + `Assets/08. Prefabs/1. Stage Design/Fire.prefab` | Fire 프리팹은 이미 존재, `Decor`가 아니라 `Visual`과 같은 레벨의 별도 자식으로 배치 |
| Puzzle(문/게이트) | `SM_Buildings_Factory_01_Gate`, `SM_Buildings_Warehouse_01_Gate` | 시각적 문 모양. 실제 잠금 로직은 3-4 참고 |
| 장식(Decor 전용) | `Buildings/`, `BuildingsDecor/`, `Nature/`, `Vehicles/` 아무거나 | 게임플레이에 영향 없음, 배경만 채움 |

MegaCity 메시는 자체 콜라이더/태그가 없습니다. **Visual/Decor 안의 오브젝트에는 절대 `Floor`
태그를 달지 마세요** — 물리 바닥은 오직 `Collision`만 담당합니다(이 구분이 깨지면 보이지 않는
곳에서 플레이어가 막히거나 뚫립니다).

### 3-4. 게임플레이 요소 배치 (필요한 모듈에만)

기존 프리팹을 그대로 씁니다. 전부 `Assets/08. Prefabs/1. Stage Design/`에 있습니다.

| 요소 | 프리팹/컴포넌트 | 배치 방법 |
|---|---|---|
| 아이템 | `Item.prefab`, `Item_Bundle_3.prefab`, `Item_Bundle_7.prefab` | 모듈 아무 곳에나. 개수는 자동 집계되어 스테이지 클리어 조건에 반영됨 |
| 열쇠 | `Key.prefab` | `keyId`는 기본값(`key_1`) 그대로 둬도 됨 |
| 잠긴 문 | 빈 오브젝트 + `BoxCollider(Is Trigger)` + `LockedDoor.cs` 컴포넌트, 태그 `Door` | **아직 전용 프리팹이 없습니다.** 위 3-3의 Gate 메시를 자식으로 붙이고 `requiredKeyId`를 `key_1`로 맞추면 Key와 짝이 맞음 |
| 불장애물 | `Fire.prefab` | 태그 `Fire`, 닿으면 즉사 |
| 물기둥(엘리베이터) | 빈 오브젝트 + `BoxCollider(Is Trigger)` + `WaterPillar.cs` | **아직 전용 프리팹이 없습니다.** `WaterPillar.cs`를 새 트리거에 직접 붙이세요 |
| 스페셜 상태 발판 | 빈 오브젝트 + `Collider` + `SpecialPlatform.cs` | 밟으면 `PlayerBall.isSpecialState`가 켜짐/꺼짐 |
| 점프 부스트 패드 | 태그 `Pad`가 붙은 `Collider` | 닿으면 다음 점프가 2배 강해짐(`PlayerBall.cs` 기존 로직) |

> `Key`/`LockedDoor`는 조립 시 `StageBuilder`가 자동으로 `s0_`, `s1_`처럼 슬롯 접두사를 붙입니다.
> 모듈 프리팹 자체에서는 신경 쓰지 말고 항상 기본값(`key_1`)을 쓰면 됩니다.

### 3-5. Entry / Exit 최종 조정

- `Entry`는 보통 그대로 `(0,0,0)` 두면 됩니다.
- `Exit`을 모듈의 실제 끝 지점(다음 모듈이 이어붙는 자리)으로 옮기세요.
  - 평지 10m 직선이면 `(0, 0, 10)` 그대로.
  - 5m 상승했다면 `(0, 5, 10)`처럼 **Y를 바꾸면 상승 모듈**이 됩니다. 반대로 낮추면 하강 모듈.
  - **X는 절대 바꾸지 마세요** (좌우 꺾기 금지 규칙, 2장 참고).
- Exit 높이는 반드시 Collision의 실제 바닥 높이와 맞아야 합니다. 어긋나면 다음 모듈이 공중에
  뜨거나 바닥에 파묻힙니다.

### 3-6. 검증

Project 창에서 만든 프리팹을 선택하고 실행합니다.

```
Roll Over It > Modules > Validate Selected Module
```

Console 창에 다음을 출력합니다: StageModule 컴포넌트/Entry/Exit 존재 여부, 길이·높이 변화,
Floor 콜라이더 존재 여부, 아이템 개수, 열쇠/문 개수. `[실패]`가 하나도 없어야 합니다.

### 3-7. StageModuleData에 연결

`Assets/08. Prefabs/3. Stage Modules/` 안에 이미 10개의 `StageModuleData` 에셋이 만들어져
있습니다(아래 표). 방금 만든 프리팹을 어울리는 슬롯의 `Prefab` 필드에 드래그해서 연결하세요.

| moduleId | 에셋 이름 | 카테고리 | 권장 점프 수 | 상태 |
|---|---|---|---|---|
| 1 | Module_01_Straight_Basic | Straight | 0 | Prefab 비어있음 |
| 2 | Module_02_Straight_Narrow | Straight | 1 | Prefab 비어있음 |
| 3 | Module_03_Obstacle_Fire | Obstacle | 1 | Prefab 비어있음 |
| 4 | Module_04_Obstacle_Gap | Obstacle | 2 | Prefab 비어있음 |
| 5 | Module_05_Obstacle_WaterPillar | Obstacle | 1 | Prefab 비어있음 |
| 6 | Module_06_Ascend_Ramp | Ascend | 1 | Prefab 비어있음 |
| 7 | Module_07_Ascend_JumpPad | Ascend | 2 | Prefab 비어있음 |
| 8 | Module_08_Descend_Ramp | Descend | 0 | Prefab 비어있음 |
| 9 | Module_09_Descend_Drop | Descend | 1 | Prefab 비어있음 |
| 10 | Module_10_Puzzle_KeyDoor | Puzzle | 1 | Prefab 비어있음 |

`recommendedJumps`(권장 점프 수)는 스테이지의 점프 예산(`MaxJumpTime`)을 자동으로 계산하는 데
쓰입니다. 실제로 만든 모듈이 표의 값보다 점프가 더 필요하면 이 숫자를 수정하세요. 필요하면
`difficultyRating`(1~5)도 참고용으로 조정할 수 있습니다.

새 모듈을 더 만들고 싶으면(11번, 12번...) `Assets/08. Prefabs/3. Stage Modules/`에서
우클릭 → `Create > Roll Over It > Stage Module Data`로 새 에셋을 만들고, `moduleId`를 겹치지
않게 지정한 뒤 `Assets/Resources/StageData/StageModuleLibrary.asset`의 `Modules` 배열에
추가하세요.

---

## 3-8. 스테이지 선택 화면 버튼 (한 번만 설정하면 끝)

스테이지를 추가할 때마다 버튼을 손으로 만들 필요는 **없습니다**. `StageSelectUI`가 버튼 프리팹
하나를 복제해 스테이지 수만큼 자동 생성합니다. 최초 1회만 아래처럼 설정하면 됩니다.

1. `StageSelect.unity`를 엽니다. 기존 `Stage_1 Button`~`Stage_7 Button` 중 **하나만 남기고**
   나머지는 지웁니다.
2. 남긴 버튼을 `Assets/08. Prefabs/2. Else/` 같은 곳으로 드래그해 **프리팹으로 만들고**, 씬에
   남아있던 인스턴스는 지웁니다. (버튼 하위에 TMP 텍스트가 있어야 번호/별이 표시됩니다.)
3. Canvas 아래에 빈 오브젝트를 하나 만들고 이름을 `StageButtonContainer`로 지정합니다.
4. `StageSelectUI` 컴포넌트의 `Stage Button Prefab`에 2번 프리팹을, `Stage Button Container`에
   3번 오브젝트를 연결합니다. 구 방식 `Stage Buttons` / `Stage Labels` 배열은 **비워둡니다.**

배치 방식은 두 가지 중 편한 쪽을 고르면 됩니다.

- **GridLayoutGroup 사용(권장)**: `StageButtonContainer`에 `Grid Layout Group` 컴포넌트를 추가하고
  `Cell Size`/`Spacing`/`Constraint(Fixed Column Count)`를 설정합니다. 이게 붙어 있으면
  `StageSelectUI`는 좌표를 건드리지 않고 유니티 레이아웃에 맡깁니다. 스테이지가 50개로 늘어나면
  컨테이너를 `Scroll View`의 Content로 넣으면 스크롤까지 됩니다.
- **좌표 수식 사용**: 레이아웃 컴포넌트를 붙이지 않으면 `StageSelectUI`의 `Columns`,
  `Cell Size`, `Spacing`, `First Cell Position` 값으로 직접 계산해 배치합니다.
  `x = FirstCell.x + 열 * (CellSize.x + Spacing.x)`, `y = FirstCell.y - 행 * (CellSize.y + Spacing.y)`

`Hide Undefined Stages`가 켜져 있으면(기본값) `StageCatalog`에 등록된 스테이지만 버튼으로
만들어집니다. 즉 **StageDefinition을 추가하고 카탈로그에 등록하는 것만으로 버튼이 자동으로
늘어납니다.** 끄면 1~50번 전체가 나오고 미제작 스테이지는 "(준비 중)"으로 비활성 표시됩니다.

## 4. 스테이지 구성하기

모듈이 하나 이상 준비되면 스테이지를 만들 수 있습니다. 이미 예시 3개가 있습니다.

`Assets/Resources/StageData/Stage 1.asset`, `Stage 2.asset`, `Stage 3.asset` — 각각
`StageDefinition` 에셋이며 `moduleIds` 배열이 있습니다.

- Stage 1: `[1, 2]`
- Stage 2: `[1, 3, 2]`
- Stage 3: `[6, 1, 9]` (상승 → 직선 → 하강)

**새 스테이지를 추가하려면:**

1. `Assets/Resources/StageData/`에서 우클릭 → `Create > Roll Over It > Stage Definition`
2. `stageNumber`를 원하는 번호로, `moduleIds`에 원하는 순서대로 모듈 ID를 나열
   (예: `[1, 3, 7]`)
3. `threeStarTimeOverride`는 0으로 두면 10단위 구간 기본값(1~10번은 10초, 11~20번은 20초...)을
   자동으로 씁니다. 특정 스테이지만 다르게 하고 싶을 때만 값을 넣으세요.
4. `jumpBudgetSlack`은 기본 2(모듈 권장 점프 합계에 여유분 2회를 더함). 너무 빡빡하면 늘리세요.
5. 만든 에셋을 `Assets/Resources/StageData/StageCatalog.asset`의 `Definitions` 배열에 추가.
   **이 등록을 빼먹으면 StageSelect 화면에 "(준비 중)"으로 표시되고 플레이할 수 없습니다.**

## 5. 테스트하기

**방법 A — 실제 플레이 (권장)**

`Assets/05. Scenes/Stage.unity`를 열고 Play를 누르면 `StageAssembler`가 자동으로 1번
스테이지를 조립합니다(직접 씬을 연 경우 기본값). 실제로는 `Main → StageSelect`에서 스테이지를
고르면 `GameManager.LoadStage`가 원하는 번호를 넘겨줍니다.

**방법 B — 미리보기 (Play 모드 없이 눈으로 확인)**

Project 창에서 확인하려는 `StageDefinition` 에셋(예: `Stage 2.asset`)을 선택하고 실행합니다.

```
Roll Over It > Stages > Bake Selected StageDefinition To Preview Scene
```

`Assets/05. Scenes/Stage_Preview/`에 미리보기 전용 씬이 저장됩니다. Scene 뷰에서 날아다니며
모듈 이음새가 잘 맞는지, 뜬 부분이나 파묻힌 부분이 없는지 확인하세요. **이 씬은 참고용이며 여기서
고쳐도 실제 플레이에는 반영되지 않습니다** — 문제를 찾으면 원본 모듈 프리팹을 고치세요.

## 6. 흔한 실수 체크리스트

- [ ] 착지가 필요한 모듈이라면 `Floor` 또는 `Pad` 태그의 비-트리거 콜라이더가 있는가
      (빈 모듈/낙하 구간이면 없어도 정상)
- [ ] Visual/Decor 안의 MegaCity 메시에 실수로 `Floor` 태그를 달지 않았는가
- [ ] Exit의 Y가 실제 바닥 높이와 일치하는가 (안 맞으면 다음 모듈과 단차 발생)
- [ ] Exit의 X가 0인가 (좌우로 안 꺾였는가)
- [ ] `StageModuleValidator`를 돌려서 `[실패]`가 없는가
- [ ] `StageModuleData`의 `Prefab` 필드를 연결했는가
- [ ] `StageDefinition`을 `StageCatalog.Definitions`에 등록했는가

## 7. 참고: 자동으로 처리되는 것들 (직접 안 해도 됨)

- 시작 지점: 첫 모듈의 Entry 위치로 플레이어가 자동 배치됨
- 도착 지점: 마지막 모듈의 Exit 위치에 `FinishPoint`가 자동 생성됨
- 아이템 총 개수(`MaxItem`): 모든 모듈의 Item 컴포넌트 수를 자동 합산
- 점프 예산(`MaxJumpTime`): 모듈별 `recommendedJumps` 합 + `jumpBudgetSlack`
- 3별 통과 시간: `threeStarTimeOverride`가 0이면 10단위 구간 기본값 자동 적용
- 열쇠/문 ID 충돌 방지: 슬롯별 자동 접두사

## 8. 남은 자잘한 정리 (선택, 급하지 않음)

`Main.unity`, `StageSelect.unity`, `Clear.unity`에는 이번에 삭제한 `SceneInformation`
스크립트가 붙어 있던 빈 오브젝트가 하나씩 남아 있습니다. 기능에는 전혀 영향이 없고(원래도
아무 동작을 안 하던 잔재였습니다), Unity에서 열면 "Missing Script" 경고만 뜹니다. 신경 쓰이면
각 씬에서 이름이 `SceneInformation`인 오브젝트를 찾아 지우면 됩니다.
