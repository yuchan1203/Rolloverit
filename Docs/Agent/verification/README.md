# Play Mode 검증 스크린샷

에이전트가 Overlay UI를 확인할 때 남긴 화면이다. **삭제하지 않고** 단계 폴더에 보관한다.

- 촬영: Unity MCP `capture_game_view`, `source=screen` (Screen Space Overlay 포함)
- `screenshot` `view=game`은 Overlay를 빠뜨리므로 증거로 쓰지 않는다
- 보관 위치는 이 폴더(`Docs/Agent/verification/`)다. Unity가 임포트하지 않도록 **`Assets/` 밖**에 둔다
- MCP는 `save_path`를 `Assets/` 아래로 쓴다. 요청이 `Docs/Agent/verification/...`이면 실제 파일은 `Assets/Docs/Agent/verification/...`에 생긴다. 여기로 옮긴 뒤 Assets 쪽 복사본과 `.meta`만 지운다
- 게임플레이 코드가 아닌 로컬 검증 증거다. PNG는 git에 넣지 않는다 (`.gitignore`)

## phase_5/ — 2026-08-21 Phase 5.3

|파일|장면|
|---|---|
|`p53-01-save-code.png`|Main 저장 패널, 생성된 v3 코드|
|`p53-02-invalid-load-confirm.png`|잘못된 코드 불러오기 확인창|
|`p53-03-invalid-load-rejected.png`|거부 피드백, 기존 골드 유지|
|`p53-04-valid-load-gold42.png`|올바른 코드 불러오기 완료(골드 42)|
|`p53-05-giveup-confirm.png`|Stage 1 포기 확인, `timeScale=0`|
|`p53-06-giveup-cancelled.png`|포기 취소 후 Stage 유지|
|`p53-07-giveup-confirmed-select.png`|포기 확인 후 StageSelect, 스테이지 1만 해금|
|`p53-08-first-clear-popup.png`|Clear + 실제 `첫 클리어` 팝업|
|`p53-09-clear-rewards.png`|Clear 골드·별·최초 보너스 (팝업 숨은 뒤)|
|`p53-10-select-after-clear.png`|클리어 후 StageSelect, 1 별3 · 2 해금|
