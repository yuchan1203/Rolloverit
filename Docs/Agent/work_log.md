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
- 관련: 당시 `master` `7448636`

## 2026-08-14 — Phase 3 통합 현황 보고서와 작업 기록 규칙 (원문)

- 범위: `Docs/`, `AGENTS.md`. 게임플레이 코드는 변경하지 않음
- 한 일: 문서 구조·남은 작업·레거시 후보를 조사해 보고서를 작성. 작업 기록 규칙을 추가함.
- 결과: 조사 문서. 출시 목표·스테이지 수·플랫폼은 사용자 답 대기. 당시 기준은 GitHub `7448636`.
- 관련: 원격 초안 PR https://github.com/yuchan1203/roll-over-it-2/pull/4 (`0bab4d1`). 당시에는 현재 `master`에 없었음.

## 2026-08-15 — 로컬 WIP를 `master` 정본으로 복구

- 범위: 브랜치 `master`. GitHub 초안 PR #3/#5 코드·씬은 정본에서 제외
- 한 일: 풀/머지로 섞인 상태를 되돌리고, 풀 이전 로컬 WIP(`db8507a`)를 `master`와 `origin/master`로 맞춤.
- 결과: 현재 작업 트리는 로컬 WIP. Down 모듈, 한글 TMP 도구, Shop/Achievements 씬은 유지. 원격 PR #3/#4/#5는 초안으로만 남음.
- 관련: `db8507a`

## 2026-08-15 — Phase 3 문서 규칙을 현재 `master`에 적용하고 컴파일 오류를 조사

- 범위: `Docs/`, `AGENTS.md`. 게임플레이·에디터 C#은 수정하지 않음
- 한 일: `phase_3_status_report.md`와 `work_log.md`를 현재 WIP 사실(모듈 19개, 한글 TMP 규칙, PR 미머지, 컴파일 오류)에 맞게 넣음. 인덱스와 Archive 배너를 맞춤. Unity `6000.3.15f1` 배치 컴파일로 오류를 확인함.
- 결과: 문서 규칙은 적용. 컴파일 오류 3개는 `Phase2UISetupTool.cs` 312·314행에 있으며 이 작업에서 고치지 않음.
- 관련: 이 변경 세트

## 2026-08-15 — SceneButtonController로 씬 이동 버튼을 공용화

- 범위: `MainScene.cs` → `SceneButtonController.cs`, Main/StageSelect 씬, `Phase2UISetupTool`, User/Agent 문서
- 한 일: 인스펙터에 연결된 버튼만 씬을 바꾸도록 바꿈. 빈 칸은 무시. StageSelect의 기존 MainMenuButton을 돌아가기에 연결. 설치 도구는 빈 슬롯만 채움.
- 결과: 이전 CS0136/CS0103/CS1061 원인은 제거. Unity 배치 컴파일로 확인. Play Mode 전체 흐름은 미확인.
- 관련: 이 변경 세트
