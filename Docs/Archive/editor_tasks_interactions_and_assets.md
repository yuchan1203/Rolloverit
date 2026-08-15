# M1~M4 에디터 작업 안내서

> 아카이브. 난이도별 씬·`Stage_NEW` 경로는 폐기된 구조다. 현재 작업에는 `Docs/User/`와 `Docs/Agent/phase_3_status_report.md`를 사용한다.

> 이 문서는 코드가 준비되어 있지만 Unity 에디터에서 오브젝트, 콜라이더, 태그, 프리팹, UI를 직접 연결해야 실제로 작동하는 항목을 정리한 문서입니다.
>
> 특히 열쇠와 잠긴 문은 현재 코드의 연결 방식에 맞춰 작성했습니다. 먼저 `열쇠 → 문` 테스트를 한 스테이지에서 완료한 뒤, 정상 동작하면 프리팹으로 만들어 다른 스테이지에 복사하는 것을 권장합니다.

---

## 0. 작업 전 확인

1. Unity Hub에서 `Roll_Over_It_2` 프로젝트를 엽니다.
2. Console 창에 기존 컴파일 오류가 없는지 확인합니다.
3. 플레이어 오브젝트에 다음 조건이 있는지 확인합니다.
   - Tag: `Player`
   - `PlayerBall` 컴포넌트
   - `Rigidbody`
   - Collider
4. 열쇠와 문을 배치할 씬을 엽니다. 예: `Assets/05. Scenes/Stage_NEW/Stage 1.unity`
5. 씬을 수정한 뒤에는 반드시 `Ctrl+S`로 저장합니다.

---

## 1. 열쇠 넣기

### 1-1. 열쇠 오브젝트 만들기

1. Hierarchy에서 `Create Empty` 또는 3D 오브젝트를 만듭니다.
2. 이름을 예를 들어 `Key_1`로 지정합니다.
3. 열쇠 모양의 Mesh, Sprite 또는 자식 오브젝트를 추가합니다.
4. `Key.cs` 컴포넌트를 **트리거 콜라이더가 있는 동일한 오브젝트**에 붙입니다.
5. Collider를 추가하고 `Is Trigger`를 켭니다.
6. 오브젝트의 Tag를 `Key`로 지정합니다.
7. `Key.cs`의 `Key Id`를 설정합니다.

예시:

| 항목 | 값 |
|-|-|
| 오브젝트 이름 | `Key_1` |
| Tag | `Key` |
| Collider | 있음, `Is Trigger` 켬 |
| Script | `Key.cs` |
| Key Id | `key_1` |

### 1-2. 열쇠가 작동하는 조건

열쇠를 먹으면 `Key.cs`가 플레이어의 `PlayerBall.AddKey(keyId)`를 호출하고, 열쇠 오브젝트를 비활성화합니다.

따라서 다음 연결이 필요합니다.

- 플레이어 Tag가 반드시 `Player`여야 합니다.
- 열쇠 Collider가 `Is Trigger`여야 합니다.
- `Key.cs`와 열쇠 Collider는 같은 GameObject에 있어야 합니다.
- `Key Id`는 문에 지정할 `Required Key Id`와 정확히 같아야 합니다.

현재 코드는 자식 Collider에서 부모의 `PlayerBall`을 자동으로 찾지 않습니다. 따라서 플레이어의 실제 충돌 Collider는 `PlayerBall`이 붙은 플레이어 오브젝트에 두는 것이 안전합니다.

### 1-3. 열쇠를 프리팹으로 만들기

1. 열쇠 오브젝트를 Hierarchy에서 `Assets/Prefabs/` 폴더로 드래그합니다.
2. 생성된 프리팹을 다른 스테이지에 드래그해 배치합니다.
3. 같은 종류의 열쇠를 여러 개 만들 때는 `Key Id`를 같게 사용할 수 있습니다.
4. 문마다 다른 열쇠를 사용하려면 열쇠와 문에 서로 다른 ID를 지정합니다. 예: `key_red`, `key_blue`

---

## 2. 잠긴 문 넣기

### 2-1. 문 오브젝트 만들기

1. Hierarchy에서 문 모양의 3D 오브젝트를 만듭니다.
2. 이름을 예를 들어 `Door_1`로 지정합니다.
3. 문 오브젝트에 Collider를 추가합니다.
4. Collider의 `Is Trigger`를 켭니다.
5. 같은 오브젝트에 `LockedDoor.cs`를 붙입니다.
6. 같은 오브젝트의 Tag를 `Door`로 지정합니다.
7. `LockedDoor.cs`의 `Required Key Id`를 열쇠의 `Key Id`와 동일하게 설정합니다.
8. 열쇠를 사용한 뒤 문을 사라지게 할 것인지 `Consume Key On Open`으로 정합니다.

예시:

| 항목 | 값 |
|-|-|
| 오브젝트 이름 | `Door_1` |
| Tag | `Door` |
| Collider | 있음, `Is Trigger` 켬 |
| Script | `LockedDoor.cs` |
| Required Key Id | `key_1` |
| Consume Key On Open | 보통 켬 |

### 2-2. 열쇠와 문 연결

현재 연결은 직접 오브젝트를 드래그하는 방식이 아니라 **문자열 ID가 같은지 비교하는 방식**입니다.

```text
Key_1.Key Id              = key_1
Door_1.Required Key Id    = key_1
```

두 값이 정확히 같으면 문이 열립니다. 대소문자와 공백도 다르면 다른 ID로 취급될 수 있으므로 복사해서 입력하는 것이 안전합니다.

### 2-3. 문이 실제로 열리는 조건

플레이어가 문 Trigger에 들어가면 `PlayerBall.OnTriggerEnter()`가 `Door` 태그를 확인하고 `LockedDoor.TryOpen()`을 호출합니다.

- 해당 ID의 열쇠가 있으면 문 GameObject가 비활성화됩니다.
- `Consume Key On Open`이 켜져 있으면 열쇠가 소모됩니다.
- 열쇠가 없으면 현재 구현상 플레이어가 사망하고 사망 씬/재시작 흐름으로 이동합니다.
- 문은 현재 애니메이션으로 열리지 않고 즉시 비활성화됩니다.

### 2-4. 중요한 주의사항: 문을 물리적으로 막고 싶을 때

현재 `LockedDoor.cs`는 Trigger 진입을 전제로 합니다. 따라서 Collider의 `Is Trigger`를 끄면 플레이어가 문에 부딪힐 수는 있지만 `TryOpen()`이 호출되지 않아 잠금 해제가 작동하지 않습니다.

현재 버전에서 사용할 설정은 다음과 같습니다.

```text
문 Collider: Is Trigger 켬
문 Tag: Door
LockedDoor.cs: 같은 오브젝트에 부착
```

문이 실제 벽처럼 물리적으로 막히면서 열쇠가 있을 때만 통과되게 만들고 싶다면, 나중에 코드 수정으로 `OnCollisionEnter` 처리 또는 물리 Collider와 Trigger Collider를 분리해야 합니다.

### 2-5. 문을 프리팹으로 만들기

1. 문 Mesh와 Collider, `LockedDoor.cs`가 들어 있는 오브젝트를 `Assets/Prefabs/`로 드래그합니다.
2. 프리팹을 다른 스테이지에 배치합니다.
3. 프리팹을 배치한 뒤 각 문이 요구하는 `Required Key Id`를 확인합니다.
4. 문을 열었을 때 사라지는 것이 의도한 동작인지 확인합니다.

---

## 3. 열쇠-문 테스트 절차

처음에는 `Stage 1`에만 테스트 배치를 합니다.

### 정상 동작 테스트

- [ ] `Key_1`의 Tag가 `Key`이다.
- [ ] `Key_1`의 Collider가 Trigger이다.
- [ ] `Key_1`에 `Key.cs`가 붙어 있다.
- [ ] `Key_1.Key Id`가 `key_1`이다.
- [ ] `Door_1`의 Tag가 `Door`이다.
- [ ] `Door_1`의 Collider가 Trigger이다.
- [ ] `Door_1`에 `LockedDoor.cs`가 붙어 있다.
- [ ] `Door_1.Required Key Id`가 `key_1`이다.
- [ ] 플레이어 Tag가 `Player`이다.
- [ ] 플레이어가 열쇠에 닿으면 열쇠가 사라진다.
- [ ] 플레이어가 문에 닿으면 문이 사라진다.

### 실패 동작 테스트

1. 열쇠를 먹지 않고 문에 먼저 닿습니다.
2. 플레이어가 사망하면 현재 코드 기준으로 정상입니다.
3. 열쇠를 먹었는데 문에서 사망한다면 다음을 확인합니다.
   - 열쇠와 문의 ID가 완전히 같은지
   - 문 Tag가 `Door`인지
   - 문 Collider가 Trigger인지
   - 문 Collider와 `LockedDoor.cs`가 같은 오브젝트에 있는지
4. 열쇠를 먹어도 사라지지 않으면 다음을 확인합니다.
   - 열쇠 Collider가 Trigger인지
   - `Key.cs`와 Collider가 같은 오브젝트에 있는지
   - 플레이어 Tag가 `Player`인지

---

## 4. 특수 발판 넣기

`SpecialPlatform.cs`는 플레이어가 발판에 **충돌**하는 동안 공을 특수 상태로 바꿉니다.

1. 특수 발판 오브젝트에 `SpecialPlatform.cs`를 붙입니다.
2. 발판의 충돌용 Collider는 `Is Trigger`를 끕니다.
3. 플레이어가 실제로 밟는 Collider와 스크립트가 같은 오브젝트에 있는지 확인합니다.
4. 플레이어 Tag가 `Player`인지 확인합니다.
5. 플레이어가 발판에 닿을 때 반투명/발광 상태가 되고, 벗어나면 원상복귀하는지 확인합니다.

일반 발판 전체에 붙이면 모든 발판에서 효과가 발생하므로, 특수 효과를 원하는 발판에만 붙입니다.

---

## 5. 물기둥 넣기

현재 `WaterPillar.cs`는 장애물이 아니라 **플레이어를 위로 밀어 올리는 이동 보조형**으로 구현되어 있습니다.

1. 물기둥 모양의 오브젝트를 만듭니다.
2. Collider를 추가하고 `Is Trigger`를 켭니다.
3. `WaterPillar.cs`를 같은 오브젝트에 붙입니다.
4. 필요하면 물기둥 파티클/이펙트를 자식 오브젝트로 추가합니다.
5. `Visual Effect`에 해당 이펙트를 연결합니다.
6. `Active Duration`, `Inactive Duration`, `Push Force`를 조정합니다.

현재 동작:

- 비활성/활성 상태를 주기적으로 반복합니다.
- 활성 상태에서 플레이어가 Trigger 안에 있으면 위로 힘을 받습니다.
- 이펙트를 연결하지 않아도 기능 자체는 작동합니다.
- 플레이어 Tag가 `Player`여야 합니다.

---

## 6. 저장 코드 UI와 스킨 에셋

### 저장 코드 UI

`SaveCodeUI.cs`는 코드만 작성되어 있고 UI 오브젝트와 버튼 연결은 에디터에서 해야 합니다.

- 저장 코드 표시용 TMP 텍스트 연결
- 불러오기 입력용 TMP Input Field 연결
- 저장 코드 생성 버튼의 OnClick에 저장 코드 생성 메서드 연결
- 클립보드 복사 버튼 연결
- 코드 불러오기 버튼 연결

현재 Main 씬에 UI가 없다면 패널, TMP 텍스트, 입력 필드, 버튼을 직접 만들어야 합니다.

### 스킨 에셋

1. `Assets/Resources/Skins/` 폴더를 만듭니다.
2. Project 창에서 우클릭합니다.
3. `Create > Roll Over It > Skin Data`를 선택합니다.
4. 각 스킨의 ID, 이름, 가격, 색상을 입력합니다.
5. 스킨 상점 UI의 배열 순서와 스킨 에셋 목록을 맞춥니다.

`PlayerBall`은 선택된 스킨을 `Resources.LoadAll<SkinData>("Skins")`로 찾으므로 폴더 이름과 위치가 정확해야 합니다.

---

## 7. 모든 스테이지에 적용할 때의 권장 순서

1. `Stage 1`에서 열쇠-문 기능을 먼저 완성합니다.
2. 열쇠와 문을 각각 프리팹으로 저장합니다.
3. 다른 스테이지에는 프리팹을 배치합니다.
4. 스테이지별로 Key Id와 Required Key Id 조합을 확인합니다.
5. 플레이어가 접근할 수 없는 위치에 열쇠가 놓이지 않았는지 확인합니다.
6. 문 뒤에 반드시 진행 가능한 공간이나 목표가 있는지 확인합니다.
7. 각 스테이지를 한 번씩 Play Mode로 테스트합니다.

열쇠와 문은 저장 데이터에 보관되지 않습니다. 씬을 다시 로드하거나 플레이어가 사망해 스테이지를 재시작하면 열쇠 보유 상태가 초기화됩니다.

---

## 8. 최종 확인표

- [ ] 열쇠와 문을 모두 프리팹으로 만들었다.
- [ ] 열쇠 Collider는 Trigger이다.
- [ ] 문 Collider는 Trigger이다.
- [ ] 열쇠/문 스크립트와 Collider가 각각 같은 오브젝트에 있다.
- [ ] 열쇠의 Tag는 `Key`, 문의 Tag는 `Door`, 플레이어의 Tag는 `Player`이다.
- [ ] 열쇠 ID와 문 Required Key ID가 일치한다.
- [ ] 열쇠 없이 문에 닿았을 때 사망하는 것을 확인했다.
- [ ] 열쇠를 먹은 뒤 문이 사라지는 것을 확인했다.
- [ ] 특수 발판과 물기둥은 필요한 오브젝트에만 배치했다.
- [ ] 씬을 저장하고 Console에 새로운 오류가 없는지 확인했다.

관련 문서:

- `Docs/development_plan_v2.md`: 전체 마일스톤 설계와 코드 구현 결과
- `Docs/editor_tasks_M5_M7.md`: 스테이지 선택, 업적, 모바일 조작 에디터 작업
