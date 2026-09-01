# bluepixel 백엔드 에이전트 인수서 — Roll Over It 2

이 파일만 보면 된다. Unity 저장소를 열 필요 없다. publishable/public API key·access token·비밀번호를 이 문서나 git·채팅에 붙이지 마라.

게임 클라이언트는 이미 Mock으로 로그인·newer-wins·로컬 저장을 구현했다. **실연동은 아래 체크리스트가 끝난 뒤에만** 한다.

사람이 2026-08-29에 확정한 제품 결정이다. 재해석하지 마라.

1. 게스트 플레이 허용. 클라우드 저장/불러오기는 **로그인한 계정만**.
2. 게임 안 **회원가입·비밀번호 재설정·이메일 확인 UI 없음**. 계정은 bluepixel 웹에서 만든다.
3. 충돌은 필드 머지가 아니라 **세이브 블롭 통째 newer-wins**.
4. 커스텀 API 서버 없음. **같은 Supabase 프로젝트**의 Auth + `game_saves` REST만 쓴다.

---

## 1. 해야 할 일 (체크리스트)

- [ ] Auth: 이메일+비밀번호(GoTrue password grant)가 이 프로젝트에서 켜져 있는지 확인. 아니면 계약을 고치고 의뢰인에게 보고.
- [ ] 테이블 `game_saves` 생성. 유니크 `(user_id, game_id)`.
- [ ] `user_id` 기본값 `auth.uid()`, FK는 Auth uid와 같게 (`auth.users(id)` 권장, ON DELETE CASCADE). 기존 profiles 테이블을 바꾸거나 데이터를 옮기지 말 것.
- [ ] RLS: `authenticated`만 본인 `user_id` 행 SELECT/INSERT/UPDATE/DELETE. `anon`에 정책 열지 말 것. service role 키는 게임에 주지 말 것.
- [ ] `updated_at` 트리거: INSERT/UPDATE 시 항상 `now()`. 클라이언트가 보낸 `updated_at`은 무시.
- [ ] CORS: Unity Play 게임 iframe origin을 우선 확인·허용. 실제 origin이 바뀌면 그 값을 갱신하며, Windows 스탠드얼론은 CORS 무관.
- [ ] 게임 에이전트에게 **비밀 채널로만** 전달: 프로젝트 URL, publishable/public API key. 전달 여부만 기록하고 원문은 이 파일에 적지 말 것.

완료되면 게임 에이전트에게 알려 주면, Unity는 gitignore된 `SupabaseConfig`에 URL/키를 넣고 실연동을 연다.

---

## 2. 인증

- 제공자: **Supabase Auth**. bluepixel 웹과 **동일한 프로젝트**.
- 게임 로그인: `POST /auth/v1/token?grant_type=password` body `{ "email", "password" }`.
- 갱신: `POST /auth/v1/token?grant_type=refresh_token`.
- Auth token grant 요청은 `apikey: <publishable key>`만 보내고 publishable key를 `Authorization: Bearer`로 보내지 않는다.
- `game_saves` 요청은 `apikey: <publishable key>`와 **유저 access token** `Authorization: Bearer`를 함께 보낸다. publishable key만으로 세이브를 읽거나 쓰지 못하게 할 것.

---

## 3. 테이블 `game_saves`

| 컬럼 | 타입 | 제약 | 클라이언트 |
|---|---|---|---|
| `id` | UUID | PK, `gen_random_uuid()` | 보내지 않음 |
| `user_id` | UUID | NOT NULL, 기본값 `auth.uid()`, FK | **생략**. 넣더라도 본인 uid만 |
| `game_id` | TEXT | NOT NULL | 보냄. Roll Over It 2는 아래 문자열 **그대로** |
| `save_data` | JSONB | NOT NULL | 보냄. **해석하지 말 것**. 마이페이지는 `game_id`와 `updated_at`만 써도 됨 |
| `updated_at` | TIMESTAMPTZ | NOT NULL, 기본값 `now()` | **쓰지 않음**. 서버만 찍음 |

**`game_id` = `roll_over_it_2`** (철자·언더스코어·소문자 고정). 없는 id로 행을 만들지 말 것. 한 유저·이 게임당 행 하나.

조회:

```
GET /rest/v1/game_saves?select=save_data,updated_at&game_id=eq.roll_over_it_2&limit=1
```

`user_id` 필터는 없어도 된다. RLS가 본인 행만 남긴다. 결과는 0건 또는 1건.

저장:

```
POST /rest/v1/game_saves?on_conflict=user_id,game_id
Prefer: resolution=merge-duplicates,return=representation
```

body 예:

```json
{
  "game_id": "roll_over_it_2",
  "save_data": { }
}
```

`user_id`와 `updated_at`은 body에 넣지 않는다. 응답의 `updated_at`을 클라이언트가 로컬 `clientUpdatedAt`에 되돌린다.

### RLS 스케치

```sql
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

마이그레이션 파일명·폴더 관례는 bluepixel 저장소에 맞출 것.

### `updated_at` 트리거 스케치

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

---

## 4. `save_data` (불투명 JSONB)

bluepixel은 내용을 파싱하거나 필드 단위로 머지하지 않는다. 참고용 스키마다. Unity `JsonUtility`, 버전 필드 `version`은 **3 유지**.

```json
{
  "version": 3,
  "clientUpdatedAt": 0,
  "gold": 0,
  "lifetimeGoldEarned": 0,
  "ownedSkinIds": [],
  "selectedSkinId": "",
  "stageStars": [],
  "unlockedAchievementIds": []
}
```

`stageStars[]`: `{ "stageNumber": 1, "stars": 3, "bestTime": 12.5 }`. 기록 없음의 `bestTime`은 `float.MaxValue`.

`clientUpdatedAt`은 UTC 밀리초. 한 번도 실데이터가 없으면 `0`. 클라우드 쪽 비교 시각은 행의 `updated_at`뿐이다.

한 판 도중의 위치·타이머·시드는 넣지 않는다.

---

## 5. newer-wins (클라이언트가 수행)

서버는 최신 블롭 하나만 보관하면 된다. 머지 로직을 서버에 넣지 말 것.

- 클라우드 `updated_at`(서버 `now()`) vs 로컬 `save_data.clientUpdatedAt`.
- 1초 이내 차이는 동점.
- 기본값 로컬은 클라우드 행이 없으면 **업로드하지 않음**.
- 클라우드만 있고 로컬이 기본값이면 기기를 클라우드로 덮고 **재업로드하지 않음** (올리면 `updated_at`이 새로 찍힘).
- 로그아웃은 토큰만 지움. 로컬 진행은 유지.

---

## 6. 하지 말 것

- `save_data` 일부 패치. 항상 전체 JSON.
- 클라이언트가 `updated_at`을 시계로 쓰게 하기.
- 타인 `user_id`를 클라이언트가 넣게 하기.
- service role 키를 게임/WebGL에 넣기.
- anon 역할로 `game_saves` 열기.
- Unity 클라이언트의 Mock을 “실데이터”로 착각하기. §1이 끝나기 전 게임은 실 URL을 쓰지 않는다.

Multitask 1은 `game_id = multitask_1`로 **같은 테이블**에 둘 수 있다. 그 JSON은 이 게임과 다르다. 이 인수서는 Roll Over It 2만 다룬다.
