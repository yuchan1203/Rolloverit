# Roll Over It 2 — Phase 3 통합 현황 보고서

- 작성일: 2026-08-14
- 갱신: 2026-08-14 제품 결정 반영
- 상태: 출시 목표는 확정됨. 코드·레거시 정리는 반영됨. Play Mode 인수와 스테이지 4~20 제작은 남아 있음
- 대상 Unity: `6000.3.15f1`
- 관련 작업: PR #3 Phase 2 UI 막힘 수정(미머지일 수 있음). 이 보고서는 제품 결정 반영 브랜치 기준

이 문서는 코드·에셋·문서를 대조한 결과와, 이후 확정한 제품 결정을 함께 둔다. `Docs/Archive/`의 완료 문구를 사실로 재사용하지 않는다.

## 1. 한 줄 요약

시스템 골격(모듈 스테이지, 수동 저장, 상점, 도전과제, 클리어 보상)은 Phase 2까지 들어가 있다. 마감 기준은 **Unity Play에 올리는 포트폴리오 빌드**다. 스테이지 상한은 **20개**다. 모바일 조작과 난이도 5단계는 폐기했다.

현재 카탈로그에 등록된 플레이 가능 스테이지는 **1, 2, 3**이다. `StageProgression.TotalStages`는 **20**이다. 남은 콘텐츠 작업은 4~20을 맵으로 채우는 것이다.

## 2. 지금 실제로 있는 것

|영역|현재 사실|
|---|---|
|플레이 흐름|`Main → StageSelect → Stage → Clear → StageSelect`. Main에서 Shop/Achievements 진입|
|Build Settings|6개 씬: Main, StageSelect, Stage, Clear, Shop, Achievements|
|스테이지 콘텐츠|`StageCatalog`에 1, 2, 3만 등록. 4~20 에셋 없음. 빈 레이아웃을 미리 만들지는 않음|
|모듈 라이브러리|에셋 15개(Straight A~J, UP A~E) + 라이브러리 배열 끝의 빈 슬롯 1개|
|스테이지 1~3이 쓰는 모듈|1, 2, 3, 6, 9, 11~15. 미사용: 4, 5, 7, 8, 10 (Straight D/E/G/H/J)|
|스킨|2개 (`Skin 1` 무료, `Skin 2` 10G)|
|도전과제|7개. 달성 시 골드 지급. `all_clear`는 20개 전부 클리어|
|저장|메모리 전용, Base64 저장 코드, SaveData v3, `lifetimeGoldEarned`|
|보상|스테이지 클리어 골드 + 도전과제 `goldReward`(최초 해금 1회)|
|공용 매니저|`MasterManager.prefab` 아래 GameManager, AudioManager, HUDController, SkyboxController. AchievementPopupCanvas도 추가됨|
|제품 표시 이름|`companyName: BluePixelCompany`, `productName: Roll Over It 2`|
|조작|키보드/Input System. 모바일 가상 조이스틱·점프 버튼 없음|
|Packages|저장소에 `Packages/manifest.json`이 없다. 로컬 Unity 설치에만 패키지가 있을 가능성이 크다|

Phase 2 기획서 §14 체크리스트는 파일상 미체크일 수 있다. **코드 존재 ≠ Play Mode 인수**. Play Mode는 사용자가 로컬 Unity에서 확인한다.

## 3. 문서 구조 평가

의도한 3분할 자체는 맞다.

```text
Docs/
  README.md          전체 지도
  User/              에디터에서 사람이 따라 하는 현재 가이드
  Agent/             에이전트용 기준·리뷰·기획·작업 기록
  Archive/           과거 계획. 구현 기준으로 쓰지 않음
AGENTS.md            에이전트 진입점
```

현재 가이드로 써야 하는 파일:

1. `AGENTS.md`
2. `Docs/Agent/README.md`
3. 이 보고서 (`phase_3_status_report.md`)
4. `Docs/Agent/work_log.md`
5. `Docs/User/phase_2_editor_guide.md`
6. `Docs/User/stage_select_ui_auto_generation.md`

`Docs/Archive/`와 `phase_2_implementation_plan.md`의 과거 상태 표는 역사 자료다. 새 기능을 그 표 기준으로 구현하지 않는다.

## 4. 게임을 마무리하기 위해 남은 단계

달력 일정이 아니라 의존 순서다.

### 4.1 목표 확정 — 완료

§8의 제품 결정이 반영됐다.

### 4.2 Phase 2 인수 — 사용자 Play Mode

Unity 에디터 Play Mode에서 `Docs/User/phase_2_editor_guide.md` 흐름을 돈다.

- Main 저장 코드 생성/불러오기
- 포기 취소·확인
- Stage 1 클리어 → Clear 골드/별 → StageSelect 복귀
- 재클리어 보상과 최고 별 보존
- Shop 카드 2개, 구매/장착
- Achievements 카드 7개, 진행도, 달성 골드
- Console 예외·Missing Reference 없음

PR #3이 아직 `master`에 없다면 한글 Fallback, Main 버튼 겹침, Clear 죽은 다시하기, Stage 골드 YAML 이슈가 남아 있을 수 있다. 머지 후 확인하는 편이 맞다.

메뉴 `Roll Over It > Phase 2 > Validate Phase 2 Setup`와 `Run Phase 2 Edit Mode Tests`도 에디터에서 실행한다.

### 4.3 콘텐츠 — 스테이지 4~20

상한은 20이다. 1~3만 카탈로그에 있다. 4~20은 맵 디자인으로 채운다. 빈 StageDefinition을 미리 대량 생성하지 않는다.

절차는 `stage_select_ui_auto_generation.md` §5. 버튼이 늘어나면 Scroll View 컨테이너를 쓰는 것이 맞다.

열쇠/문, 물기둥, 특수 발판 스크립트는 남겨 두었으므로 이후 스테이지에서 쓰면 된다.

### 4.4 기술 부채 (콘텐츠와 무관하게 하는 편이 안전)

|항목|이유|
|---|---|
|`StageBuilder` 실패 시 부분 생성 오브젝트 미정리|리뷰 P2. 잘못된 모듈 ID면 반쪽 스테이지가 남음|
|`StageModuleValidator` 확장|태그, Trigger, Key ID, 중복 ID, 카탈로그 누락 미검사|
|라이브러리 빈 슬롯 `{fileID: 0}` 제거|검증/테스트가 실패할 수 있음|
|`IsStageClearable()`가 항상 true|Finish가 무조건 클리어. 아이템 조건이 필요하면 여기|
|`Packages/manifest.json` 커밋|클론/에이전트 환경에서 패키지 복원이 안 됨|
|Skin/Achievement `sortOrder` 기입|지금은 ID 문자열 정렬에 의존|
|`skin_collector`가 스킨 3개인데 카탈로그는 2개|도전과제를 맞추거나 스킨을 추가해야 달성 가능|
|Play Mode 테스트 부재|Edit Mode 메뉴 테스트만 있음. asmdef 테스트는 없음|

### 4.5 출시 준비 — Unity Play

1차 스토어/모바일 빌드는 없다. 마감은 Unity Play 게시(포트폴리오).

- 제품 이름/회사명은 Player Settings에 반영됨
- WebGL 빌드 프로파일 `Assets/13. Build Profiles/Web - Desktop - Development.asset`이 있음
- 저장 코드는 WebGL 클립보드 실패 시 화면에서 직접 복사
- 스플래시, 아이콘, 실제 업로드는 사용자 작업

## 5. 레거시 정리 결과

### 5.1 이번에 삭제한 것

|경로|이유|
|---|---|
|`MobileJoystick.cs`, `MobileJumpButton.cs`, `MobileControlsVisibility.cs`|모바일 조작 영구 제외. `PlayerBall`의 모바일 진입점도 제거|
|`RecordUI.cs`|구 난이도 기록 UI. 씬 참조 없음|
|Main 난이도 버튼 5개|난이도 5단계 영구 폐기|
|StageSelect의 빈 `MainMenuController`|버튼 참조가 모두 None|
|`Assets/23. CasualGameSounds`|프로젝트 참조 없음. 실제 오디오는 `03. BGM` / `04. Effect`|
|MegaCity `Models/Food`, `Nature`, `Props`, `FX`|모듈·게임 씬에서 GUID 미참조|
|`Assets/08. Prefabs/8. Food`, `9. FX`, `11. Nature`, `12. Props`|위 모델의 미사용 프리팹 복사|
|`Assets/26. MegaCity/Scenes/`|샘플 씬. Build Settings 밖|
|`unity_practice_3d_rolling_ball_game.slnx`, `3d_rolling_ball_game.slnx`|ROI1 솔루션 이름|

### 5.2 유지하는 것

|경로|이유|
|---|---|
|`Assets/22. vFolders`|에디터 폴더 꾸미기. 유지 결정|
|`Key`, `LockedDoor`, `WaterPillar`, `SpecialPlatform`|이후 맵 디자인에서 사용|
|`Assets/26. MegaCity/Models`의 Buildings, Floor, Vehicles 등|스테이지 모듈 메시 GUID|
|`Assets/21. BTM_Items_Gems`의 Star/Key 메시·머티리얼|아이템 비주얼|
|`Assets/20. Fantasy Skybox`|Stage 스카이박스|
|`Assets/25. 2D Game UI Kit` 스프라이트|Main UI가 일부 참조|
|Archive 문서 5개|삭제하지 않고 배너만 유지|

## 6. Phase 2 대비 실제 구현 상태

기획서 §14를 코드 존재 여부로만 보면 저장/포기/Clear/Shop/Achievements/6씬은 있다. Play Mode 인수는 사용자 확인.

Phase 2 당시 비범위였던 도전과제 골드 보상은 제품 결정 후 넣었다. 달성 시 `gold`와 `lifetimeGoldEarned`에 한 번만 더한다.

## 7. 권장 문서 운영

스냅샷과 작업 기록을 섞지 않는다.

- **스냅샷**: 큰 조사/마일스톤이 끝날 때 이 보고서 또는 이후 phase 보고서를 갱신한다.
- **작업 기록**: 작업이 끝날 때마다 `Docs/Agent/work_log.md`에 한 블록을 추가한다. 예전 항목을 고쳐 쓰지 않는다.
- **User 가이드**: 에디터에서 사람이 따라 하는 절차가 바뀌면 같은 커밋에서 `Docs/User/`를 고친다.
- **Archive**: 새 작업을 적지 않는다.

상세 규칙은 `AGENTS.md`와 `Docs/Agent/README.md`에 있다.

## 8. 확정된 제품 결정

2026-08-14 사용자 답.

1. **마무리 기준**: Unity Play 게시. 포트폴리오 용도.
2. **스테이지 수**: 20개만 만들고 끝낸다. 코드 상한 20. 카탈로그는 맵이 생길 때까지 1~3.
3. **1차 플랫폼**: 별도 스토어/모바일 타겟 없음. Unity Play(WebGL)로 올린다.
4. **모바일 조작**: 이 프로젝트에서는 적용하지 않음. 스크립트와 모바일 진입점 삭제.
5. **열쇠/문, 물기둥, 특수 발판**: 맵 디자인에서 사용. 유지.
6. **난이도 5단계**: 영구 폐기. Main 난이도 버튼과 `RecordUI` 삭제.
7. **에셋**: `vFolders` 유지. `CasualGameSounds`, MegaCity 미사용 카테고리(Food/Nature/Props/FX)와 샘플 씬 삭제. 모듈이 쓰는 MegaCity Models는 유지.
8. **도전과제 골드**: 넣는다. `AchievementData.goldReward`, 최초 해금 1회 지급.
9. **표시 이름**: 게임 `Roll Over It 2`, 회사 `BluePixelCompany`.
10. **Play Mode 확인**: 사용자가 담당. 에이전트 환경에는 Unity 에디터가 없다.

## 9. 다음 작업

우선순위는 콘텐츠와 확인이다.

1. (사용자) PR #3 머지 여부와 Play Mode 인수
2. (사용자) 스테이지 4~20 맵 디자인. 필요하면 열쇠/문·물기둥·특수 발판 배치
3. (선택) §4.4 기술 부채
4. (사용자) Unity Play WebGL 빌드와 게시
