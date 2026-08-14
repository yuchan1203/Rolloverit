# 새 스테이지 제작 흐름 (구 방식, 폐기됨)

> **이 문서는 2026-08 모듈형 구조 개편으로 대체되었습니다.**
> 스테이지는 더 이상 씬을 복제해서 만들지 않습니다. 모듈 현황은 `Docs/Agent/README.md`와 `Docs/Agent/phase_3_status_report.md`를 참고하세요.
> 이 문서는 과거 기록용으로만 남겨둡니다.

## 가장 안전한 생성 방법

Unity 상단 메뉴에서 다음 항목을 실행한다.

`Roll Over It > Stages > Create Next Stage From Stage 1`

이 메뉴는 다음 작업을 자동으로 처리한다.

1. `Stage 2`부터 `Stage 50` 사이에서 아직 없는 첫 번호를 찾는다.
2. `Stage 1`을 복제해 `Assets/05. Scenes/Stage_NEW/Stage N.unity`로 만든다.
3. 새 씬을 Build Settings에 자동 등록한다.
4. Project 창에서 생성된 씬을 선택한다.

## 복제 후 수정할 부분

- `Objects` 아래의 도로, 건물, 장식 및 퍼즐 구조
- Player 시작 위치와 회전
- FinishPoint 위치
- 열쇠, 문, 아이템 배치
- `SceneInformation`의 `Max Item`, `Base Jump Time`
- 기본 구간 시간과 다른 경우에만 `Three Star Time Override`

씬 파일명이 `Stage N` 형식이면 `SceneInformation.Stage Number`는 실행 시 자동으로 맞춰진다.

`Three Star Time Override`가 0이면 다음 중앙 규칙을 사용한다.

- Stage 1~10: 10초
- Stage 11~20: 20초
- Stage 21~30: 30초
- Stage 31~40: 40초
- Stage 41~50: 50초

## 수정하지 않아도 되는 공통 부분

다음 항목은 연결된 프리팹을 수정하면 모든 새 스테이지에 반영된다.

- `MasterManager`: GameManager, AudioManager, SkyboxController, HUDController
- `Canvas`: 플레이 HUD
- `Else`: Camera, Directional Light, Global Volume, EventSystem
- `Player`
- `FinishPoint`

각 씬에서 공통 프리팹을 Unpack하면 이후 공통 수정이 전파되지 않으므로 Unpack하지 않는다.

## 주의사항

- 씬 이름은 정확히 `Stage 1`, `Stage 2` 형식을 사용한다.
- 구 스테이지 폴더 `Stage_OLD`의 씬은 Build Settings에 넣지 않는다.
- 다음 스테이지가 아직 없으면 현재 스테이지 클리어 후 StageSelect로 돌아간다.
- StageSelect 화면에는 현재 연결된 버튼 수만 표시된다. 50개 선택 UI의 레이아웃은 별도로 확장해야 한다.
