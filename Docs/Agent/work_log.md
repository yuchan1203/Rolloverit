# 작업 기록

에이전트와 기여자가 **작업이 끝날 때마다** 이 파일 **맨 아래**에 항목을 추가한다. 지난 항목은 고쳐 쓰지 않는다. 현재 스냅샷은 `phase_3_status_report.md` 같은 보고서를 본다.

## 항목 형식

```text
## YYYY-MM-DD — 한 줄 제목

- 범위: 씬/스크립트/문서 중 손댄 곳
- 한 일: 무엇을 바꿨는지
- 결과: 확인한 것, 또는 확인하지 못한 것
- 관련: 이슈, PR, 커밋
```

---

## 2026-08-08 — Phase 2 코드와 UI 기반 반영

- 범위: 저장 v3, 클리어 보상, 포기 UI, Shop/Achievements 씬, Phase 2 에디터 도구
- 한 일: `7448636`에서 기획서 기준으로 구현. 이후 문서 인덱스는 “구현 전”으로 남은 채였다.
- 결과: 코드·6씬은 존재. Play Mode 전체 인수는 이 기록에 없음.
- 관련: `master` `7448636`

## 2026-08-14 — Phase 2 UI 막힘 수정 (미머지)

- 범위: TMP Fallback, Main 상점/도전과제 위치, Clear RestartButton, Stage 골드 YAML, PlayerBall 낙사 판정
- 한 일: 한글 미표시, Stage Select 클릭 가로채기, 죽은 다시하기 버튼을 수정. 별도 브랜치.
- 결과: 코드 수정. Unity Play Mode는 에이전트 환경에서 실행하지 못함. 사용자 에디터 확인 필요.
- 관련: PR https://github.com/yuchan1203/roll-over-it-2/pull/3

## 2026-08-14 — Phase 3 통합 현황 보고서와 작업 기록 규칙

- 범위: `Docs/`, `AGENTS.md`. 게임플레이 코드는 변경하지 않음
- 한 일: 문서 구조·남은 작업·레거시 후보를 조사해 `phase_3_status_report.md`를 작성. 작업 기록 규칙을 추가하고 인덱스 상태 문구를 맞춤.
- 결과: 조사 문서. 출시 목표·스테이지 수·플랫폼은 사용자 답 대기.
- 관련: 이 커밋

## 2026-08-14 — 제품 결정 반영 (Unity Play, 20스테이지, 레거시 삭제)

- 범위: Player Settings, 스테이지 상한, 도전과제 골드, Main/StageSelect 씬, 모바일·난이도 스크립트, 미사용 MegaCity/사운드 팩, User/Agent 문서
- 한 일: 게임 이름 `Roll Over It 2`, 회사 `BluePixelCompany`. `TotalStages` 20. 도전과제 최초 해금 골드. 모바일 조작·난이도 5단계 UI 삭제. `vFolders` 유지, CasualGameSounds와 MegaCity 미사용 카테고리/샘플 씬 삭제. 열쇠/문·물기둥·특수 발판은 유지.
- 결과: 코드·에셋 반영. Unity Play Mode는 사용자가 확인. 카탈로그는 여전히 1~3이며 4~20은 맵 작업.
- 관련: 이 커밋

## 2026-08-15 — Main 메뉴 설치 도구 컴파일 오류 정리

- 범위: `MainMenuController`, `Phase2UISetupTool`
- 한 일: 설치 도구가 `play` 버튼과 `ConfigureButtons`를 한 번씩만 쓰도록 정리. `mainMenu` 중복 선언을 없앰. Stage Select 버튼도 함께 연결.
- 결과: 해당 CS0136/CS0103/CS1061 패턴이 저장소 코드에서 재현되지 않음. Unity 배치는 이 환경에서 실행하지 못함.
- 관련: PR https://github.com/yuchan1203/roll-over-it-2/pull/5
