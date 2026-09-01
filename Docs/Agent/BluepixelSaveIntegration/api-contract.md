# API 계약서 — 유니티 게임 ↔ bluepixel 세이브 연동

## 이 문서의 역할

이 문서는 **bluepixel 담당 에이전트**와 **게임 담당 에이전트**가 서로 다른 저장소·채팅에서 작업할 때, 양쪽이 동일하게 맞춰야 하는 연결 지점만 모은다.

**어느 쪽이든 이 문서에 정의된 내용을 임의로 바꾸면 안 된다.** 바꿔야 하면 이 문서를 먼저 수정하고 사람(의뢰인)에게 보고한다.

같이 읽을 문서:

| 파일 | 대상 |
|---|---|
| 이 파일 (`api-contract.md`) | 양쪽 |
| [`bluepixel-side.md`](bluepixel-side.md) | bluepixel 에이전트만 |
| [`game-client-common.md`](game-client-common.md) | 유니티 게임 에이전트 (공통) |
| [`multitask-1.md`](multitask-1.md) | Multitask 1 저장소 에이전트만 |

Roll Over It 2 전용 스키마는 이 계약에 넣지 않는다. 그 게임은 같은 테이블·같은 `game_id` 규칙만 쓰고, `save_data` JSON은 해당 코드베이스를 본 뒤에 따로 고정한다.

---

## 확정된 제품 결정

사람이 2026-08-29에 확정했다. 에이전트가 재해석하지 않는다.

1. **게스트 플레이 허용.** 로그인하지 않아도 게임을 할 수 있다. 클라우드 저장/불러오기는 **로그인한 계정만** 한다. 로그인 UI는 부팅 게이트가 아니라 **설정**에 둔다.
2. **충돌은 전체 블롭 단위로 더 새로운 쪽을 채택한다** (newer-wins). 필드 단위 머지(plays 최댓값 등)는 없다.

---

## 1. 인증

- 인증 주체: **Supabase Auth**. bluepixel이 이미 쓰는 것과 **동일한 Supabase 프로젝트**.
- 기본 가정: 이메일 + 비밀번호 (GoTrue password grant). **커스텀 인증 서버 없음.**
- 게임은 **로그인만** 한다. 회원가입·비밀번호 재설정·이메일 확인 UI는 게임에 만들지 않는다. 계정은 bluepixel 웹에서 만든다.
- 게임 클라이언트는 bluepixel과 **동일한 프로젝트 URL과 publishable/public API key**를 쓴다. 값은 이 문서 본문에 붙여 넣지 않는다. §5를 따른다.
- Auth 로그인·갱신 요청에는 publishable/public API key를 `apikey`로만 보내고, DB 요청에는 해당 유저의 access token을 `Authorization: Bearer`로 쓴다. publishable key만으로 `game_saves`를 읽거나 쓰지 않는다.

### 1.1 Auth 제공자 확인 (계약 선행)

이메일+비밀번호가 bluepixel 프로젝트에서 켜져 있지 않으면 Unity 로그인 UI는 무효다. bluepixel 에이전트는 작업 0단계에서 Auth 제공자를 MCP로 확인하고, 이메일+비밀번호가 아니면 **이 문서 §1을 수정한 뒤** 의뢰인에게 보고한다. 게임 에이전트는 그 전까지 실연동 로그인을 구현하지 말고 목을 쓴다.

---

## 2. 데이터 테이블

테이블명: `game_saves`

커스텀 API 서버는 없다. 게임은 Supabase REST(PostgREST)로 이 테이블에만 접근한다.

| 컬럼 | 타입 | 제약 | 설명 |
|---|---|---|---|
| `id` | UUID | PK, `gen_random_uuid()` | 행 식별자 |
| `user_id` | UUID | `NOT NULL`, 기본값 `auth.uid()`, FK | 세이브 소유자. **클라이언트가 다른 유저 ID를 넣지 못하게** 기본값을 `auth.uid()`로 둔다 |
| `game_id` | TEXT | `NOT NULL` | §3의 고정 문자열 |
| `save_data` | JSONB | `NOT NULL` | 게임이 정의한 블롭. bluepixel은 해석하지 않는다 |
| `updated_at` | TIMESTAMPTZ | `NOT NULL`, 기본값 `now()` | 서버 시각. **클라이언트가 이 값을 직접 쓰지 않는다** |

유니크: **`(user_id, game_id)`**. 한 유저·한 게임당 행 하나.

### 2.1 `user_id` FK

기본 대상은 `auth.users(id) ON DELETE CASCADE`다. bluepixel에 별도 `profiles` / `users` 테이블이 있어도, `game_saves.user_id`는 **Auth uid**와 같아야 RLS `auth.uid() = user_id`가 성립한다.

bluepixel 에이전트가 MCP로 실제 FK 대상을 확인한 뒤 §5에 실제 테이블명을 적는다. 기존 유저 테이블을 바꾸거나 데이터를 옮기지 않는다.

### 2.2 RLS (필수)

정책 요지: 로그인한 유저는 **본인 `user_id` 행만** SELECT / INSERT / UPDATE / DELETE 할 수 있다.

```sql
-- 스케치. 실제 마이그레이션은 bluepixel 저장소 관례에 맞출 것.
ALTER TABLE game_saves ENABLE ROW LEVEL SECURITY;

CREATE POLICY game_saves_select_own ON game_saves
  FOR SELECT TO authenticated
  USING (auth.uid() = user_id);

CREATE POLICY game_saves_insert_own ON game_saves
  FOR INSERT TO authenticated
  WITH CHECK (auth.uid() = user_id);

CREATE POLICY game_saves_update_own ON game_saves
  FOR UPDATE TO authenticated
  USING (auth.uid() = user_id)
  WITH CHECK (auth.uid() = user_id);

CREATE POLICY game_saves_delete_own ON game_saves
  FOR DELETE TO authenticated
  USING (auth.uid() = user_id);
```

`anon` 역할에는 정책을 열지 않는다. service role 키는 게임 클라이언트에 넣지 않는다.

### 2.3 `updated_at` 트리거

INSERT/UPDATE 시 `updated_at`은 항상 데이터베이스 `now()`다. 클라이언트가 보낸 `updated_at`은 무시한다.

```sql
CREATE OR REPLACE FUNCTION set_game_saves_updated_at()
RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
  NEW.updated_at := now();
  RETURN NEW;
END;
$$;

CREATE TRIGGER game_saves_set_updated_at
  BEFORE INSERT OR UPDATE ON game_saves
  FOR EACH ROW EXECUTE FUNCTION set_game_saves_updated_at();
```

### 2.4 조회와 upsert

- 조회: `GET /rest/v1/game_saves?select=save_data,updated_at&game_id=eq.<game_id>&limit=1`
  - `user_id` 필터는 넣지 않아도 된다. RLS가 본인 행만 남긴다.
  - 결과는 0건 또는 1건.
- 저장: `POST /rest/v1/game_saves` + `Prefer: resolution=merge-duplicates,return=representation`
  - `on_conflict=user_id,game_id`
  - body: `{ "game_id": "...", "save_data": { ... } }`
  - `user_id`는 생략한다 (컬럼 기본값 `auth.uid()`). 넣더라도 본인 uid만 허용된다.
  - 응답의 `updated_at`을 로컬 `clientUpdatedAt`에 되돌린다 (§4).

---

## 3. game_id 값

철자·대소문자를 정확히 맞춘다.

| 게임 | game_id |
|---|---|
| Roll Over It 2 | `roll_over_it_2` |
| Multitask 1 | `multitask_1` |

없는 `game_id`로 행을 만들지 않는다. 새 게임을 추가할 때는 이 표를 먼저 고친다.

---

## 4. 충돌 규칙 (newer-wins)

bluepixel은 `save_data`를 해석하지 않는다. 비교에 쓰는 시각은 다음 둘뿐이다.

| 쪽 | 필드 | 의미 |
|---|---|---|
| 클라우드 | 행 `updated_at` | timestamptz, **항상 서버 `now()`** |
| 기기 | `save_data.clientUpdatedAt` | UTC 밀리초 `int64`. 사용자 데이터가 한 번도 없으면 **`0`** |

필드 단위 머지는 없다. 이기는 쪽의 **`save_data` 전체**를 채택한다. 기존 Multitask `MT6-` 계정 코드의 통째 덮어쓰기와 같은 철학이다.

### 4.1 로컬이 “기본값”인 조건

아래를 **모두** 만족할 때만 기본값이다.

- `clientUpdatedAt == 0`
- 모든 난이도의 `plays == 0` 이고 `clears == 0`
- 동작 키·설정이 해당 게임의 기본값 (Multitask는 [`multitask-1.md`](multitask-1.md) §3)

기본값이 아니면 “실데이터”다.

### 4.2 기존 로컬 세이브 마이그레이션 (필수)

`clientUpdatedAt`이 생기기 전에 기기에 남은 JSON은 파싱하면 `clientUpdatedAt == 0`이다. 그대로 클라우드와 비교하면 **실데이터인데 시각 0**이라 클라우드가 항상 이기고 로컬 진행이 지워진다.

동기화 **전에** 다음을 한다.

- PlayerPrefs(또는 동등한 로컬 저장)에 기존 블롭이 있고 `clientUpdatedAt == 0`이며, §4.1 기본값이 **아니면**
- 한 번만 `clientUpdatedAt = 지금 UTC 밀리초`를 찍어 로컬에 저장한다.
- 그 다음에 §4.3을 실행한다.

### 4.3 동기화 알고리즘

로그인 직후 한 번, 그리고 이후 로컬 실데이터가 저장될 때마다 (로그인 세션이 있을 때만) 실행한다. **세션이 없으면 클라우드에 손대지 않는다 (게스트).**

시각 비교: 클라우드 `updated_at`을 UTC 밀리초로 바꾼 값과 `clientUpdatedAt`을 비교한다. 변환 오차 1초 이내는 같은 시각으로 본다.

1. `GET` 해당 `game_id`.
2. **클라우드 행 없음**
   - 로컬이 기본값 → **업로드하지 않음**.
   - 로컬이 실데이터 → upsert. 응답 `updated_at`을 로컬 `clientUpdatedAt`에 반영.
3. **클라우드만 있고 로컬이 기본값** → 클라우드 `save_data`로 기기를 통째 교체. 로컬 `clientUpdatedAt`을 클라우드 `updated_at`과 같게 맞춘다. **다시 업로드하지 않는다** (올리면 서버 시각이 새로 찍혀 “로컬이 더 새것”이 된다).
4. **둘 다 실데이터**
   - 로컬이 더 새로움 → upsert. 응답 `updated_at`을 `clientUpdatedAt`에 되돌린다. (기기 시계 드리프트 보정)
   - 클라우드가 더 새로움 → 클라우드 블롭으로 기기 교체. `clientUpdatedAt`을 클라우드 `updated_at`에 맞춤. 재업로드 없음.
   - 같음 → 무동작.
5. 로그인 중 로컬 실데이터 저장(플레이/클리어/설정/키/계정 코드 적용) → 먼저 `clientUpdatedAt = 지금 UTC 밀리초`로 로컬 저장, 이어서 upsert. 실패해도 게임은 멈추지 않는다. 설정 화면에 오류를 남긴다.

로그아웃: 토큰만 지운다. **로컬 진행·설정은 지우지 않는다.** 이후 저장은 로컬만.

### 4.4 클라이언트가 하면 안 되는 일

- `updated_at`을 클라이언트 시계로 INSERT/UPDATE
- 타인 `user_id`를 body에 넣기
- `save_data` 일부를 패치. 항상 전체 JSON
- 한 판 도중의 HP/타이머/시드/조합을 `save_data`에 넣기 (Multitask 1 금지. Roll Over It 2는 해당 게임이 따로 정함)

---

## 5. 실제 값 (채움 여부만 이 문서에 적는다)

**publishable/public API key와 access token을 이 파일·git·작업 내역서·채팅 로그에 붙여 넣지 않는다.** publishable key는 RLS 전제에서 클라이언트에 실리지만, 전달은 gitignore된 로컬 에셋·비밀 채널로 한다.

bluepixel 에이전트가 확인한 뒤 아래를 채운다. URL은 공개 플레이스홀더로 두어도 된다. 키 원문은 “전달 완료 여부”만 적는다.

| 항목 | 값 |
|---|---|
| Supabase 프로젝트 URL | `(미기입)` |
| publishable/public API key | `(미전달 — 원문 금지. 게임 에이전트에게 비밀 채널로 전달했는지: 아니오)` |
| Auth 제공자 (이메일+비밀번호 여부) | `(미확인)` |
| `user_id` FK 대상 | `(미기입 — 예상: auth.users)` |
| `game_saves` 생성·RLS·트리거 완료 | `(미완료)` |
| CORS에 허용한 origin | `(미기입)` |

게임 담당 에이전트:

- §5가 비어 있어도 **목(mock)으로 로그인 UI·충돌 알고리즘·로컬 훅은 개발할 수 있다.**
- **실계정 연동 테스트**(실제 URL/키로 로그인·upsert)는 이 표가 채워지고 테이블이 완료된 뒤에만 한다. 그 전이면 의뢰인에게 “bluepixel 값이 아직 없다”고 보고하고 실연동만 보류한다.

---

## 6. CORS (WebGL)

두 게임의 현재 WebGL 검증 호스트는 **Unity Play**다. 실제 요청 origin을 확인해 CORS에 반영하며, 에디터 테스트는 `http://localhost` 계열일 수 있다.

bluepixel 에이전트는 Supabase 프로젝트 Authentication → URL Configuration의 allowed redirect / additional CORS origins에 게임 WebGL origin을 넣는다. 빠진 origin에서 호출하면 브라우저가 막고, 게임은 네트워크 오류로 처리한다.

Windows 스탠드얼론은 CORS와 무관하다.

---

## 7. Multitask 1 `save_data` 스키마 (고정)

`game_id = multitask_1` 일 때 `save_data`는 아래 구조다. **새로 설계하지 않는다.** 기존 Unity 타입 `PlayerAccountState` (`Assets/Multitask/Runtime/Progress/PlayerAccountState.cs`)에 `clientUpdatedAt`만 더한다.

스키마 버전 필드 `v`는 **1을 유지**한다. `v`를 2로 올리면 현재 `PlayerAccountStore.Parse`가 상위 버전을 거부한다.

bluepixel은 이 JSON을 파싱하지 않는다. 마이페이지는 `game_id`와 `updated_at`만 쓴다.

```json
{
  "v": 1,
  "clientUpdatedAt": 0,
  "difficulties": [
    { "sourceId": 1, "plays": 0, "clears": 0 },
    { "sourceId": 2, "plays": 0, "clears": 0 },
    { "sourceId": 3, "plays": 0, "clears": 0 },
    { "sourceId": 4, "plays": 0, "clears": 0 },
    { "sourceId": 5, "plays": 0, "clears": 0 },
    { "sourceId": 6, "plays": 0, "clears": 0 }
  ],
  "actionRightShift": "Numpad0",
  "actionSpace": "Space",
  "effectsVolume": 0.65,
  "effectsEnabled": true,
  "highContrast": false,
  "fullscreen": false,
  "resolutionIndex": 1
}
```

| 필드 | 타입 | 규칙 |
|---|---|---|
| `v` | int | 항상 `1` |
| `clientUpdatedAt` | int64 | UTC 밀리초. 기본값 `0` |
| `difficulties` | array[6] | `sourceId` 1~6 필수. 해금 여부는 저장하지 않음 (`clears(n-1) >= 1`로 유도) |
| `difficulties[].plays` | int | `>= 0`. 그 난이도로 새 판이 시작될 때마다 +1 |
| `difficulties[].clears` | int | `>= 0`. `Success`로 끝났을 때만 +1 |
| `actionRightShift` | string | Unity Input System `Key` 이름. 기본 `"Numpad0"` |
| `actionSpace` | string | 기본 `"Space"`. 두 키는 서로 달라야 함. WASD·방향키·Escape·`None` 금지 |
| `effectsVolume` | float | 0~1 |
| `effectsEnabled` | bool | |
| `highContrast` | bool | |
| `fullscreen` | bool | 웹에서는 적용하지 않고 값만 유지 |
| `resolutionIndex` | int | 0=1280×720, 1=1920×1080, 2=2560×1440 |

직렬화는 Unity `JsonUtility`다. Dictionary나 임의 맵을 쓰지 않는다. 필드 이름을 바꾸거나 중첩을 바꾸면 기존 로컬 세이브와 `MT6-` 코드가 깨진다.

넣지 않는 것: 한 판의 HP, 남은 시간, 단계, 조합 시드, 도감 페이지, 점수, 최고 기록. 이 게임에는 점수·라이프·중간 체크포인트가 없다.

상세 훅·UI·테스트는 [`multitask-1.md`](multitask-1.md).

---

## 8. Roll Over It 2

`game_id = roll_over_it_2` 행을 같은 테이블에 둘 수 있다. `save_data` 내부는 이 계약이 정하지 않는다. 해당 게임 에이전트가 코드베이스를 보고 별도 문서로 고정한다. newer-wins와 `clientUpdatedAt`(또는 동등한 로컬 시각) 규칙은 공통으로 따른다.

---

## 9. 변경 절차

테이블 컬럼, `game_id` 문자열, newer-wins, Multitask JSON 필드명을 바꾸려면:

1. 이 문서를 수정한다.
2. 의뢰인에게 알린다.
3. 다른 쪽 에이전트가 읽을 수 있게 수정본을 전달한다.

한쪽 채팅에서만 조용히 바꾸지 않는다.
