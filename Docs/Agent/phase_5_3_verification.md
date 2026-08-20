# Phase 5.3 검증 기록 — 2026-08-21

- 상태: Play 흐름 검증. 새 게임플레이 기능은 넣지 않음.
- 대상 Unity: `6000.3.15f1` (MCP `editor_status` = `ready`, Play 종료 후 `stopped`)
- 기준 HEAD: `master` `02eb494` (`HEAD...origin/master` = `0 0`)
- 실행 기준: `phase_5_implementation_plan.md`
- 화면: `capture_game_view` `source=screen`. PNG는 `verification/phase_5/`에 아카이브.

`Docs/Archive/`와 원격 초안 PR #3/#4/#5를 현재 사실로 쓰지 않았다.

## 1. 방법

- 저장·포기·클리어는 라이브 Play Mode에서 해당 UI의 **공개 API**를 호출했다 (픽셀 클릭이 아님).
- Stage 1 클리어는 공을 Finish까지 굴리지 않고 `GameManager.CompleteStage()`를 썼다. 보상·도전과제 경로는 `CommitStageClear` → `RefreshAchievementsAndNotify` → `CheckAll` → `OnAchievementUnlocked`로, 강제 `ShowPopup`이 아니다.
- 골드 왕복은 에이전트가 `SaveData.gold`를 42로 맞춘 뒤 코드를 만들고 0으로 되돌린 다음 불러왔다. 플레이어가 상점에서 산 결과가 아니다.

## 2. 결과

|항목|결과|
|---|---|
|저장 코드 생성|출력 188자, `eyJ2ZXJzaW9uIjoz`로 시작(v3 JSON Base64). 피드백: 클립보드 복사됨|
|잘못된 코드|확인창 후 `ConfirmLoad` → 골드 0 유지. 피드백: 올바르지 않음. Console: Base64 형식 아님|
|올바른 코드|골드 42 왕복 성공. 확인창 닫힘. 피드백: 불러오기 완료|
|포기 취소|확인창 `timeScale=0` → 취소 후 Stage, 모듈 5, 골드 0, `timeScale=1`|
|포기 확인|StageSelect, 골드 0, 스테이지 1 별 0, 버튼 1만 해금|
|Stage 1 클리어|골드 30, 별 3, 최초 클리어. Clear 문구: `Stage 1 클리어!` / `+30 G` / `보유 골드 30 G` / `최초 클리어 보너스 +10 G` / 별 3|
|실제 팝업|`first_clear` 해금. 제목 `첫 클리어`, 설명 `스테이지를 1개 이상 클리어`. Overlay에 보임|
|클리어 후 StageSelect|스테이지 1·2 버튼 활성, 3·4 잠김. 스테이지 1 라벨에 별 3|

## 3. 관측 (고치지 않음)

- 잘못된 코드로 `ConfirmLoad`가 실패하면 확인 패널이 열린 채로 남는다. 성공·취소만 닫는다.
- StageSelect PNG는 베이지 UI라 용량이 작다. Overlay는 포함되어 있다.
- MCP `save_path`는 `Assets/` 아래로 쓴다. `Docs/Agent/verification/`로 옮긴 뒤 `Assets/Docs` 복사본만 지웠다.
- 5.3 Play 구간에 새 CS 오류는 없었다. Console의 `AchievementPopupCanvas` 코루틴 오류는 이전 세션(강제 ShowPopup 실험) 잔여다.

## 4. 스크린샷

`verification/phase_5/` 파일표는 `verification/README.md`를 본다.
