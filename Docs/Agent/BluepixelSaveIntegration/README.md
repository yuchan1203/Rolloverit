# bluepixel 세이브 연동 (Roll Over It 2)

원본 계약은 별도 저장소 `Docs/BluepixelSaveIntegration/`에 있다. 이 폴더는 게임 저장소에서 쓰는 복사본과 ROI2 스키마다.

**웹 백엔드(bluepixel) 에이전트에게는 [`backend-agent.md`](backend-agent.md)만 전달하면 된다.**

- [`backend-agent.md`](backend-agent.md) — 백엔드 인수서 (이 파일만으로 테이블·RLS·`game_id`·불투명 JSON)
- [`api-contract.md`](api-contract.md) — 양쪽 공통 계약 복사본
- [`game-client-common.md`](game-client-common.md) — Unity 공통
- [`roi2-save-data.md`](roi2-save-data.md) — 이 게임 JSON 상세

- [`api-contract.md`](api-contract.md) — 테이블, `game_id`, newer-wins, §5 비밀값
- [`game-client-common.md`](game-client-common.md) — Unity 공통 (REST, 세션, 오류 문구)
- [`roi2-save-data.md`](roi2-save-data.md) — 이 게임 `save_data` JSON

§5가 비어 있으면 Mock만 쓴다. publishable/public API key 원문을 이 폴더에 적지 않는다. 로그인 유지 기본값은 OFF다.
