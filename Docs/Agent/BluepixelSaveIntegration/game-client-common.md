# [게임 클라이언트 공통] bluepixel 계정 연동

## 이 문서의 대상

유니티 게임 에이전트용 공통 지시서다. **테이블·`game_id`·newer-wins·Multitask JSON은 [`api-contract.md`](api-contract.md)가 우선**한다. 이 파일과 계약서가 다르면 계약서를 따른다.

Multitask 1은 이 파일에 더해 **[`multitask-1.md`](multitask-1.md)를 반드시** 읽는다. 그 저장소에서 `save_data`를 새로 설계하지 않는다.

Roll Over It 2는 이 공통 규칙 + 계약서의 `game_id = roll_over_it_2`만 쓰고, JSON 필드는 해당 코드베이스를 본 뒤에 정한다. 이 폴더에 ROI2 스키마를 추측해서 적지 않는다.

---

## 작업 방식

- 코드를 작성한 뒤 로그인·저장·불러오기를 실제로 확인하고 한국어로 보고한다.
- `api-contract.md` §5가 비어 있어도 **목으로 UI와 충돌 알고리즘은 진행해도 된다.** 실 URL/키 연동 테스트만 보류한다.
- 비밀값(토큰·비밀번호)을 git·작업 내역서·스크린샷 파일명에 넣지 않는다. publishable/public API key는 공개 클라이언트 값이지만 원문은 문서에 기록하지 않는다.

---

## 1. 제품 전제 (공통)

- **게스트 플레이 허용.** 로그인하지 않아도 로컬 저장으로 게임을 할 수 있다.
- 클라우드 읽기/쓰기는 **유효한 Supabase 세션이 있을 때만**.
- 로그인 UI는 **설정(또는 해당 게임의 계정 화면)** 에 둔다. 부팅을 로그인으로 막지 않는다.
- 게임 안에서 **회원가입을 만들지 않는다.**
- 한 유저·한 게임당 클라우드 행 하나. 슬롯 여러 개는 없다.

---

## 2. Unity에서 Supabase 붙이는 방법

### 2.1 권장: REST + `UnityWebRequest`

공식 `supabase-csharp`는 `HttpClient`를 쓰는 경우가 많아 **WebGL에서 실패하기 쉽다.** 패키지를 추가하기 전에 WebGL 빌드에서 Auth+PostgREST가 되는지 확인한다. 확신이 없으면 **GoTrue + PostgREST를 `UnityWebRequest`로 직접 호출**한다.

공통 헤더:

- `apikey: <publishable/public API key>`
- Auth 로그인·갱신 요청: `apikey`만 사용하며 publishable key를 `Authorization: Bearer`로 보내지 않는다.
- `game_saves` 요청: `apikey: <publishable/public API key>` + `Authorization: Bearer <유저 access token>`
- `Content-Type: application/json`
- `Accept: application/json`

엔드포인트 (프로젝트 URL은 §5):

| 동작 | 방법 |
|---|---|
| 로그인 | `POST /auth/v1/token?grant_type=password` body `{ "email", "password" }` |
| 토큰 갱신 | `POST /auth/v1/token?grant_type=refresh_token` body `{ "refresh_token" }` |
| 로그아웃 (선택) | `POST /auth/v1/logout` 유저 Bearer |
| 세이브 조회 | `GET /rest/v1/game_saves?select=save_data,updated_at&game_id=eq.<game_id>&limit=1` |
| 세이브 upsert | `POST /rest/v1/game_saves?on_conflict=user_id,game_id` + `Prefer: resolution=merge-duplicates,return=representation` |

upsert body에는 `game_id`와 `save_data`만 넣는다. `user_id`·`updated_at`은 넣지 않는다.

### 2.2 설정 값 보관

프로젝트 URL과 publishable/public API key는 **gitignore된 ScriptableObject 또는 로컬 전용 설정**에 둔다. 저장소에 커밋하지 않는다. 에디터에서만 채운 에셋이 빌드에 포함되어야 WebGL이 동작한다. 포함 방식(Resources vs 빌드 파이프라인)은 게임에 맞게 정하되, **원문을 git에 올리지 않는 것**이 조건이다.

§5가 채워지기 전에는 목 백엔드만 연결한다.

---

## 3. 세션

- 로그인 성공 시 access token, refresh token, 만료 시각, 이메일을 기기에 보관한다. PlayerPrefs에 넣을 경우 키 이름을 게임별로 구분해 섞이지 않게 한다.
- 만료 전에 refresh 한다. 401이면 한 번 refresh 후 재시도하고, 그래도 실패하면 세션을 버리고 설정에 “다시 로그인하세요”를 보여 준다.
- **공유 PC(학교 실습실)를 가정한다.**
  - 설정에 **지금 로그인된 이메일**과 **로그아웃**을 항상 보여 준다.
  - 자동 로그인(시작 시 refresh token 복원)을 쓰더라도 설정에서 누가 로그인했는지 보이게 한다.
  - 로그아웃은 토큰만 지운다. 로컬 게임 진행은 유지한다 (`api-contract.md` §4.3).
- 비밀번호를 기기에 저장하지 않는다.

---

## 4. 게스트 vs 로그인

| 상태 | 로컬 세이브 | 클라우드 |
|---|---|---|
| 게스트 | 기존처럼 기기에 저장 | 호출하지 않음 |
| 로그인 직후 | newer-wins (`api-contract.md` §4) | GET 후 필요 시 upsert |
| 로그인 유지 | 로컬 저장 훅마다 `clientUpdatedAt` 갱신 | 같은 블롭 upsert. 실패해도 플레이 계속 |
| 로그아웃 | 유지 | 이후 호출 없음 |

네트워크 없음·타임아웃: 게임을 멈추지 않는다. 설정에 짧은 한국어 메시지 (예: “클라우드에 연결하지 못했습니다”). 게스트와 같이 로컬만 갱신한다.

---

## 5. 오류 메시지 (사용자에게)

기술 스택(PostgREST, RLS, JWT)을 그대로 보여 주지 않는다.

| 상황 | 방향 |
|---|---|
| 이메일/비밀번호 틀림, 계정 없음 | 이메일 또는 비밀번호가 올바르지 않습니다 |
| 네트워크, CORS, DNS | 클라우드에 연결하지 못했습니다 |
| 타임아웃 | 클라우드 응답이 늦습니다. 로컬 진행은 저장됐습니다 |
| 세션 만료 | 다시 로그인하세요 |
| 서버 5xx | 클라우드에 저장하지 못했습니다 |

로그인 입력은 이메일·비밀번호. 비밀번호 필드는 마스킹한다.

---

## 6. 충돌 알고리즘 구현 계약

구현은 `api-contract.md` §4를 코드로 옮긴다. 게임마다 JSON 필드는 달라도 다음 인터페이스로 목을 갈아끼울 수 있게 한다.

권장:

- `ICloudSaveBackend`: `TryLogin`, `TryRefresh`, `TryGetSave(gameId)`, `TryUpsert(gameId, saveJson)` , `Logout`
- `CloudConflictResolver`: 로컬 블롭 + 로컬 `clientUpdatedAt` + 클라우드 행(없으면 null) → `ApplyLocal` / `UploadLocal` / `NoOp`

EditMode에서 Resolver만 순수 함수로 테스트한다. 실 Supabase는 §5 이후 PlayMode 또는 수동 확인.

시각 비교 시 클라우드 `updated_at` ISO-8601을 UTC 밀리초로 변환한다. 1초 이내 차이는 동점으로 본다.

---

## 7. WebGL

- CORS 미설정 origin에서는 로그인·저장이 실패한다. 크래시하지 말고 §5 오류로 처리한다.
- Unity Play iframe이 일부 키를 가로챌 수 있다. 그건 세이브 문제가 아니라 입력 문제다.
- `Application.absoluteURL`로 origin을 로그에 남겨 CORS 보고에 쓸 수 있다. URL에 토큰이 있으면 로그에서 자른다.

---

## 8. 검증 (공통)

실연동은 테스트 계정만 사용한다.

1. 게스트로 진행이 로컬에 남는지 (기존 동작 회귀).
2. 로그인 → 저장 → 로그아웃 → 같은 기기 재로그인 → 로드.
3. 로컬 실데이터 vs 더 오래된 클라우드 → 로컬이 올라가는지.
4. 로컬 기본값 vs 클라우드 실데이터 → 클라우드가 기기를 덮는지. 재업로드로 `updated_at`이 튀지 않는지.
5. 다른 계정으로 로그인하면 이전 계정 클라우드 행이 보이지 않는지 (RLS는 서버 쪽이지만, 클라이언트가 이전 토큰을 쓰는지 확인).
6. 오프라인에서 플레이가 멈추지 않는지.

Multitask 1 추가 항목은 [`multitask-1.md`](multitask-1.md) 검증 절.
