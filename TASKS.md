# 작업 기록

## 2026-11-14 · Codex · MAP-SELECTION-004
- 요청: Icarus Intel 참조, 접속 맵 자동 표시 및 미접속/플레이 중 다른 지도 선택. Claude의 활성 동굴 작업 보존, 통합/배포 담당 유지.
- 구현: 실제 수신 세계와 열람 세계 분리, 지도 선택/현재 맵 복귀/전체 보기, 맵별 기록과 확대·중심, 타 맵 위치·목표 전달 차단, 동굴 캐시 격리. 새 네이티브 읽기 없음.
- 동시 변경: .18 시작 후 .19 ca606b3 동굴 아이콘 반영. 최종 codex/map-selection-ui(.19 기반); codex/map-selection은 초기 착수 기록용. 설치본/배포 파일 수정 없음.
- 검증: Node 59개 통과. 합성 브라우저에서 올림푸스 접속 중 스틱스 열람 유지·현재 맵 복귀·미설치 안내 확인. 실게임 미검증. .19의 단일 동굴 레벨/추정 표기에 맞춰 기존 시험 기대값 갱신.
- 제한: 지형 이미지는 올림푸스/스틱스만 배포됨. 다른 맵은 격자·저장 기록+미설치 안내. Icarus Intel의 광석 수 범례와 현재 생물 생성 수 기반 규모 분류의 차이를 Claude 검토 대상으로 기록. 상세 MAP-SELECTION-REVIEW.md.

## 2026-11-14 · Codex · SYSTEM-SAFETY-003
- 요청: 전체 HUD/모드 시스템 정비, 게임 튕김 위험 최대한 감소. 기준 .14 d619a16, codex/system-safety. Codex 범위: main.lua 실행 수명/인벤토리/검색/큐, animals.lua reset, main.js 업데이트 시점, updater.js 트랜잭션, diag.js 진단 및 시험. Claude 통합/배포 유지, 동굴 levjob/지도 영역 변경 없음. PR #5 관측 기능은 별도 유지.
- 실제 확인: 현재 게임과 HUD 실행 중. 업데이트 로그는 게임 실행 후 .14 파일 5개를 교체하고 HUD 재시작한 기록. 사용자 서버 중단/설치본 덮어쓰기 없이 별도 작업.
- 보완: 월드·로컬 플레이어 변경/소실 시 캐시 초기화와 60회(약45초) 안정화 재시작, 이전 Inventory UObject 보관 제거, 로컬 플레이어만 선택, 배열 수 상한, 잘못된 클래스의 actor/voxel 함수 호출 방지, 안전 모드/ores 차단 적용, 이동·채굴/단축키 큐 중복 방지.
- 보완: 게임 실행 중/상태 불명 시 업데이트 보류, 다운로드 전체 검증 후 교체, 다운로드 중 게임 시작 재확인, 적용 실패 시 기존 파일 복원 시도. 게임 종료 후 업데이트를 확인하므로 네트워크/다운로드 중 종료가 지연될 수 있음. 요청별 15초 제한. 강제 종료/전원 차단까지 원자성 보장 아님.
- 진단: 작성 중 충돌 보고서 재검사, PortableCallStack 지원, ores 개별 차단, 실행 상태 조회 실패 시 loader 변경 금지. 원인 미확정 문구 정정.
- 검증: Node+Fengari Lua 실행 테스트 53개 통과(스킵0, .15 통합 후), JS 문법/diff 확인. 실제 게임 네이티브 접근/재접속/성능은 미시험. 상세: SYSTEM-SAFETY-REVIEW.md. 기존 fog 격리·Claude 상세창당1회 읽기 보존.
- 동시 작업: .15 / 4c7c2d5의 PR #5·동굴 데이터 반영. TASKS 첫머리 삽입 충돌은 양쪽 기록 모두 유지하여 해결. 배포 산출물/지도 최신 기능 보존.

## 2026-11-14 · Codex · ANIMALS-OBS-002
- 요청: 교배 성공률을 관측 추정 퍼센트로 표시. codex/animal-observations, 기준 .14 / d619a16. 소유 범위 animals.js와 동물 테스트·기록, main.lua의 캐시 JSON 전송 조건. Claude 통합/배포 유지.
- 구현: 실제 새끼 결과를 부모 둘과 조건 이름에 연결하여 수동 기록. 스탯별 '높음 이상' 달성률 = 성공/관측 × 100, 7개 모두 달성은 실제 공동 결과로 집계. 같은 종류·조건 이름·암수 각각의 7개 유전 수치 일치 시만 집계. 부모 평균을 %로 변환하지 않음.
- 기록 0개는 관측 부족, 30개 미만은 표본 적음. 100%도 미래 보장 아님 표시. 최대 2000개 로컬 저장, 식별자 중복 차단, 마지막 잘못된 관측 삭제. 네이티브 읽기/스캔/타이머 추가 없음.
- 검증: Node 44개 통과. 합성 브라우저에서 13/20=65.0%, 새끼 추가 후 14/21=66.7%, 중복 차단 및 새로고침 후 저장 유지 확인. 실제 교배 기록은 아직 없으며 합성 자료는 제품에 포함하지 않음.
- 한계: 자동 혈통 연결 아님. 사용자가 부모·새끼 관계를 확인해야 함. 조건 이름으로 버전/재능/혈통 차이를 구분해야 하며 자동 보정 없음. 액터 식별자가 재접속 때 달라질 수 있어 같은 새끼 재등록 주의. 소스만 갱신, 배포·실게임 검증 대기.
- 동시 작업 반영: 작업 중 PR #4가 .12에 병합되고 .14의 상세창당 1회 읽기가 배포됨을 fetch로 확인. 최신 main에 후속 변경만 옮김. .14의 변경 시에만 전송은 HUD의 12초 만료와 충돌하므로 열린 창의 캐시 JSON만 재전송. native 배열 1회 읽기는 보존. 재전송은 약 3초 간격이며 동일 내용은 화면을 다시 그리지 않음.

## 2026-11-14 · Codex · ANIMALS-EXIT-001
- 요청: 게임 종료 시 HUD 자동 종료, 가벼운 동물 상세/색상 등급/교배 비교.
- 담당: Codex 소스·시험, codex/animals-and-exit. Claude 통합/배포 유지. .11 동굴 변경을 병합하여 보존.
- PC 복구: 옛 app.asar(1.0.1)가 최신 app/를 가리고 있었음. 게임/HUD가 꺼진 상태에서 archive 백업 이동. 일반 실행 후 .11 업데이트와 diag.json 생성 확인. 실게임 종료는 미시험.
- 코드: 진단 알림에도 종료, 3초 간격 2회 부재 확인, 자동 실행 인자, 동물 상세 읽기/탭/개별 색상 경계/저장 및 부모 평균 비교.
- 검증: Node 39개, JS/Lua 문법, 합성 데이터 동물 탭 표시. 실게임 동물 읽기/안정성과 유전 확률은 미검증. 부모 평균을 실제 새끼 확률로 표시하지 않음.
- 다음: Claude 검토·배포 및 실게임 검증. 정확한 유전 예측은 규칙 검증 후 확장. 자세한 근거/한계: [REVIEW-ANIMALS-EXIT.md](REVIEW-ANIMALS-EXIT.md).

## 2026-11-14 · Codex · REVIEW-V8-001 최신 프로그램 검토
- 요청: Claude 최신 업데이트 코드 검토 및 보완. 기준 2026.11.14.8 / 2ba7895, 별도 브랜치 codex/review-v8. Codex 범위: app main.js의 종료/업데이트 조정, HUD tidyDeposits 데이터 이전, 해당 테스트. Claude 통합/배포 담당 유지; Lua/동굴 추출 작업 변경 없음.
- 재현: 이전 키와 표준 위치 키가 공존하면 순서에 따라 tidyDeposits가 방금 옮긴 동굴/광맥과 메모를 삭제. 원본 스냅샷을 그룹화한 뒤 삭제/저장하도록 수정. 양쪽 입력 순서와 멱등성 테스트.
- 재현: tasklist 실패 사이에 있는 미실행 결과를 연속 2회로 세고 종료함. 실패 시 카운트 초기화. 충돌 진단 예외도 무시하고 종료하던 경로는 종료 보류/로그로 변경. tasklist 제한시간 5초.
- 보완: 파일 다운로드/설치 또는 재시작 예약 중 자동 종료 금지, 겹친 업데이트 요청은 진행 중 작업 공유. 실제 다운로드/게임 실행 대신 제어 가능한 비동기 모의 테스트 수행.
- 검증: Node 테스트 31/31 (기존 24 + 추가 7), app/main.js 문법, HUD 스크립트 3개 파싱, diff 검사 통과. 배포 manifest의 26개 파일 Git blob 크기/SHA1 일치. Windows 체크아웃 CRLF가 아닌 실제 Git blob으로 검사함.
- 상태: 검토용 소스 수정 완료. 설치된 프로그램/배포 파일은 변경하지 않음. 실제 Electron 창/게임 서버에서 동작 검증은 미실행. 이미 삭제된 지도 기록은 자동 복구되지 않음. Claude 검토·정상 배포 후 게임 종료/충돌 안내/지도 메모 보존 확인 필요.

## 2026-11-14 · Codex · HOST-SAFETY-001 서버장 반복 충돌 검토
- 요청: 서버장 크래시로 인한 롤백 재발 억제. 기준 main 5315972, 작업 브랜치 codex/host-crash-safety.
- 범위: source/mod/Scripts/main.lua의 fog 차단, source/app/diag.js의 차단 유지·단계 시간 검증·버전 간 반복 집계, source/app/main.js의 업데이트 시 차단 해제 제거, 회귀 테스트. Claude의 동굴 추출 작업은 변경하지 않음. 제품 통합/배포 담당 Claude 유지; 본 변경은 검토용 소스 제안.
- 직접 확인: PC diag_step = fog, 시각 2026-11-14 08:55:21 KST; 충돌 폴더 08:55:22; XML의 0x78 접근 위반. UE4SS.log도 직전 실행 기록과 일치. fog는 유력한 의심 지점이며 네이티브 원인 함수는 확정하지 못함. 10분 간격은 위험 호출 자체를 없애지 않음.
- 즉시 PC 설정: 기존 features_off.txt 항목을 보존하며 fog 추가, 다시 읽어 확인. 당시 게임 프로세스 없음. 설치된 Lua가 이 설정을 읽고 모든 fog 호출을 on("fog")로 제어함을 확인. 다음 게임 시작부터 HUD 안개 읽기 차단. 설치 소스/manifest/배포 파일은 바꾸지 않음.
- 소스 제안: fog를 기본 격리하여 F10/첫 진입/주기 호출도 차단하고 readFog 내부에도 차단 가드 추가. 업데이트만으로 features_off/safe_mode를 해제하지 않음. 오래되거나 충돌 이후인 단계 표시는 원인 기능으로 귀속하지 않음. 버전 변경으로 반복 충돌 집계를 초기화하지 않음.
- 검증: node --test source/tests/*.test.cjs = 20/20 통과 (기존 16 + 진단 회귀 4). node --check source/app/diag.js 및 main.js 통과. git diff --check 통과. Lua 변경은 코드 검토; Lua 실행기 및 실제 게임으로는 미검증.
- 한계/다음 단계: HUD 탐험 안개 동기화 중단, 게임 자체 지도 변경 없음. UE4SS 및 다른 UObject 읽기 경로의 모든 크래시를 방지한다고 보장하지 않음. Claude는 이 브랜치 검토 후 정상 배포 절차로 통합. 실게임은 안개 차단 상태에서 다음 서버 세션의 로그/충돌 여부를 확인; 재발 시 추가 위험 읽기 격리 또는 모드 없는 운영을 우선 검토. 진단 초기 실행이 기존 충돌을 seen 처리하는 동작은 별도 보완 후보.

| 날짜 | 요청 | 담당 | 상태 | 브랜치 / 메모 |
|---|---|---|---|---|
| 11-14 | live.js 읽기 안정화, preload 초기 데이터, updater 경로 검증 | Codex | ✅ 배포 2026.11.14.4 | `codex/live-path-fixes`, Claude 검토 후 병합. 잘못된 경로는 건너뛰도록 보완함 |
| 11-14 | 튕김 자가 진단·안전 모드·보고서 | Claude | ✅ 배포 2026.11.14.1 | 실제 게임 튕김으로는 아직 확인하지 않음 |
| 11-14 | 안 가 본 곳의 동굴 표시 (맵 레벨 파일에서 추출) | Claude | 🔄 진행 중 | 사용자 PC의 `levelraw/`, `levels.txt` 결과를 기다리는 중 |
| 11-14 | 월드 보스 표시 확인 | Claude | ✅ 사용자 확인 완료 (11-14 00:27) | |
| 11-14 | 모드 `os.execute`에서 `%`가 든 경로 처리 점검 | Claude | 📝 할 일 | Codex 검토에서 나온 지적 |
| 11-14 | 나머지 맵 그림(프로메테우스·엘리시움·022·아웃포스트) 배포 | Claude | 📝 할 일 | 원본은 사용자 PC 모드 폴더 `mapraw_*`에 있음 |

## 2026-11-14 01:05 · Claude
- PR #1 (Codex, 중앙 협업 저장소 연결) 검토 후 병합: 29933d7. 문서만 변경.
- 해결 01:08: 사용자가 권한 추가 → Claude가 ai-collaboration 읽음 (중앙 HUB-003).

## 2026-11-14 09:10 · Claude · 게임 튕김 (EXCEPTION_ACCESS_VIOLATION 0x78)
- 근거: diag_step.txt = `fog|08:55:21`, 충돌 폴더 08:55:22. 미니덤프 예외 위치 UE4SS.dll+0x2d6d4f (사용자 UE4SS 빌드는 기호 파일 없음 → 함수 확정 불가). 지도 안개 읽기 중 튕김으로 판단 (직접 확인: 로그·덤프 / 원인 함수는 추정).
- 같은 0x78 튕김이 11-13 21:57~23:34에 6회 더 있었음. 당시 단계 기록은 없음.
- 조치 (claude/fog-crash → main, 2026.11.14.5): 안개 읽기 60초마다 → 접속 직후 1회 + 10분마다 + F10(최소 1분 간격). 테스트: Lua 문법 검사, node 테스트 16개 통과. 실제 게임 테스트는 아직.
- 추가 발견: PC의 HUD가 어젯밤부터 트레이에 남은 옛 프로그램이라 .3/.4 업데이트와 자동 진단(diag.json·update.log 없음)이 안 돌았음. 사용자에게 트레이에서 완전 종료 요청. main.lua는 PC에 직접 넣음.
- 다음: 사용자 재접속 후 UE4SS.log와 diag.json 확인. 다시 튕기면 안개 읽기 기본 끄기 검토.

## 2026-11-14 09:20 · Claude · PR #2 검토·배포
- Codex PR #2 (codex/host-crash-safety, 7359e99) 검토: 안개 읽기 기본 차단, 업데이트 후 자동 재활성화 제거, 충돌 2분 이내 단계만 원인으로 인정. 직접 실행: node 테스트 20개 통과, Lua 문법 OK. 동의하여 병합.
- 배포 2026.11.14.6. HUD의 탐험 안개는 게임 값 대신 HUD 자체 이동 기록으로 표시됨.
- 실제 게임 안정성은 미검증. 다음: 사용자 재접속 후 UE4SS.log·diag.json 확인.

## 2026-11-14 09:45 · Claude · 동굴 레벨 표시 (사용자 요청)
- 요청: 지도에서 동굴 규모별 Lv.1/Lv.2/Lv.3, 부사관 계급장식 갈매기 아이콘, 메가 동굴은 M 표시.
- 변경 (claude/cave-levels → main, 2026.11.14.7): hud `caveInfo`/`drawRank`/`drawCave` — 작은=갈매기 1개 Lv.1, 중간=2개 Lv.2, 큰=3개 Lv.3, 메가=3개+빨간 M Lv.M. 규모 모르면 회색·레벨 없음. 동굴 입구(c)를 위치 기준 1개로 합치고 규모 아는 기록 우선(메모 유지).
- mod: 동굴 입구 액터의 전체 이름에서 `CAVE_XX_SIZE_NN` 추출 (이미 호출하던 GetFullName만 사용, 새 네이티브 읽기 없음). 처음 3개 이름을 로그에 남김.
- 검증: 아이콘 화면 캡처(크롬), JS·Lua 문법, node 테스트 20개. **미확인**: 실제 게임에서 입구 이름에 규모가 들어 있는지, 메가 동굴의 실제 이름(MEGA로 추정). 다음 접속 후 UE4SS.log의 "cave entrance:" 줄로 확인.

## 2026-11-14 09:55 · Claude · 게임 끄면 HUD도 같이 종료 (사용자 요청)
- 변경 (claude/close-with-game → main, 2026.11.14.8): app `watchGame()` — 10초마다 tasklist로 게임 확인, 게임을 한 번 본 뒤 2번 연속 없으면 종료. 튕김 안내가 있으면(최근 5분) 끄지 않고 창을 띄움. 트레이 메뉴 "게임 끄면 같이 끄기"(기본 켜짐, settings.json `closeWithGame`).
- 검증: 새 테스트 4개(source/tests/close-with-game.test.cjs) 포함 총 24개 통과. 실제 Windows 동작은 사용자 확인 필요.

## 2026-11-14 10:00 · Claude · PR #3 검토·배포
- Codex PR #3 (codex/review-v8, 7341241): 지도 기록 위치 키 이전 시 순서에 따라 동굴·광맥·메모가 지워지던 버그(Claude .7 코드) 수정, 게임 종료 감시 보완(조회 실패·진단 실패·업데이트 중엔 종료 보류, tasklist 5초 제한, 겹친 업데이트 공유).
- 직접 확인: node 테스트 31개 통과, main.js·HUD 스크립트 문법 OK, mod Lua 변경 없음. 동의하여 병합, 2026.11.14.9 배포.
- 한계: .7/.8에서 이미 지워진 기록은 복구 안 됨. 실제 Windows/게임 동작 미확인.

## 2026-11-14 10:15 · Claude · 동굴 위험 표시 + 옛 버전 덮어쓰기 방지
- 확인: 사용자 PC main.lua가 .6 내용(09:39:35)으로 되돌아가 있었음 → 09:51 게임에서 동굴 이름 기록 없음. 추정 원인: 트레이의 옛 HUD가 오래된 manifest로 업데이트하며 덮어씀 (확정 아님).
- 조치: updater가 `version.txt`를 남기고, 설치본보다 오래된 manifest면 아무것도 바꾸지 않음 (테스트 추가).
- 요청 기능: 동굴 아이콘에 마우스 → 위험 생물 수(동굴웜·벌·거미·박쥐·땅상어). 근처에서 본 생물을 가장 가까운 동굴(150 m 이내)에 기록, 30분 안의 방문은 가장 많이 본 수 유지. mod: 기존 광석 스캔에 `BP_CRE_C`(동굴웜 계열) 추가, 기능 이름 `hazards`로 끌 수 있고 진단 대상에 포함.
- 한계: 게임 데이터에 동굴별 생물 수 표가 없음(동굴 지도 안에 배치) → "가 본 동굴만" 표시. 벌집 자체는 세지 않음(벌만).
- 검증: node 테스트 33개 통과, Lua·JS 문법. 실제 게임 미확인. 배포 2026.11.14.10.

## 2026-11-14 10:20 · Claude · 동굴 위험 "보통 몇 마리" (사용자 요청 보완)
- 요청 정정: 정확한 수가 아니라 대략적인 평균(예: 웜 2~4, 벌 1)을 안 가 본 동굴에도 보여 줄 것.
- 근거 조사: 게임 데이터 표(D_CaveCreatureConfig 등)와 위키에 동굴별 수 없음 → 동굴 지도 파일(CAVE_XX_SIZE_NN.umap)에 놓인 생물 스포너를 세어야 함.
- 1단계 (claude/cave-hazard-averages, 2026.11.14.11): levjob이 CAVE_* 레벨 파일도 복사(caves.txt 목록). HUD는 그 전까지 "가 본 같은 레벨 동굴의 범위"를 보여 줌, 게임 데이터 평균(CAVEHAZ)은 채워지면 우선.
- 2단계 (대기): 사용자 HUD 재시작 → levelraw/ 생성 → Claude가 받아 스포너 수 집계 → CAVEHAZ 채워 배포.
- Codex 참고: 이 작업 동안 Claude 담당 범위 = source/app/levjob.js, hud의 HAZ/noteHazards/hazTypical/hazText/CAVEHAZ.

## 2026-11-14 10:35 · Claude · PR #4 검토·배포
- Codex PR #4 (codex/animals-and-exit, 6789327): 게임 종료 시 HUD도 항상 종료(Steam이 HUD를 게임 실행 중으로 보던 문제), 진단은 파일로 남김, 3초 간격 확인, `--icarus-auto` 표시. 동물 탭(열린 상세창만 3초마다 읽음, `animals` 기능 스위치·진단 대상).
- 직접 확인: node 테스트 39개, JS·Lua 문법. 동물 읽기는 작은 배열(7개) ForEach를 포함 → 튕김 시 진단이 이 기능만 끄도록 되어 있음. 동의하여 병합, 2026.11.14.12 배포.
- 후속 제안: 게임 종료 후 튕김 안내는 다음 HUD 시작 때 보여 주면 좋음(현재는 파일만).

## 2026-11-14 10:45 · Claude · 동굴 파일 2차 복사
- levelraw 결과: 동굴은 `Prefabs/Cave/CAVE_XX_{SML|MED}_NNN` 프리팹(.uexp만 복사됨). 이름표(.uasset)가 없어 생물 스포너를 셀 수 없음. 프리팹 이름에 LRG·MEGA는 없음(작은·중간만).
- 조치 (2026.11.14.13): levjob이 동굴 파일만 .uasset까지 `caveraw/`에 복사(지형 파일은 이제 안 꺼냄). main.js는 폴더 이름만 바꿈(개발용 블록).

## 2026-11-14 10:55 · Claude · 동물 읽기 튕김 위험 줄이기 (사용자 요청: 끄지 말고 위험 줄이기)
- 변경 (claude/animals-read-once, 2026.11.14.14, Codex의 animals.lua 수정 — Codex 검토 환영):
  - 유전 목록(배열) 읽기를 3초마다 → 상세창을 한 번 열 때 1회로. 같은 동물은 캐시 사용.
  - 상세창이 2번 연속 보일 때(완전히 그려진 뒤)만 읽음.
  - 한 번 이상하게 읽힌 동물은 같은 세션에서 다시 읽지 않음. 목록 개수가 7이 아니면 배열을 아예 안 읽음.
  - main.lua: 값이 바뀔 때만 HUD로 보냄.
- 검증: source/tests/animals_read_once.py (가짜 객체로 18초 동안 배열 읽기 1회, 다시 열면 1회, 잘못된 동물 0회), Lua 문법, node 테스트 전부 통과. 실제 게임 미확인.

## 2026-11-14 10:55 · Claude · 동굴 위험: 게임 데이터 평균 + PR #5 병합
- 동굴 프리팹 70개(Prefabs/Cave/CAVE_*) 분석: `CaveActorSpawnMap`의 생물별 Min/MaxSpawnNumber. 동굴웜·벌집·박쥐 둥지·거미 둥지·땅상어.
- 게임 속 입구 액터 이름은 `BP_CaveEntrance_CF_SML_03_C` 형식(사용자 PC 로그 10:28 확인). 입구 종류 하나를 여러 동굴(1~10종)이 같이 씀 → 입구별로 후보 동굴들의 보통 범위(최솟값·최댓값의 중앙값)와 최대치를 표시. 동굴 레벨도 후보가 섞이면 "Lv.1~2".
- 프리팹에는 SML·MED만 있음 → Lv.3·메가(M)는 현재 게임 데이터에 해당 없음.
- 생성 도구: source/tools/cavepref.py, cavedata.py (caveraw/ → CAVEDATA). 테스트 cave-hazards 3개.
- Codex PR #5(교배 관측 달성률) 검토·병합: 내 .14 변경(값 바뀔 때만 전송)이 HUD 12초 만료와 충돌하는 문제를 Codex가 잡아 캐시 재전송으로 수정 — 배열 읽기는 늘지 않음 확인(animals_read_once.py).
- 배포 2026.11.14.15. 검증: node 45개, Lua·JS 문법. 실제 게임 표시는 미확인.

## 2026-11-14 11:05 · Claude · PR #6 검토·배포
- Codex PR #6 (codex/system-safety, 0dc4fac): 재접속·월드 이동 시 읽기 중단/초기화, 로컬 플레이어만 사용, 인벤토리 객체 보관 안 함, 배열 개수 상한, 단축키·자동작업 중복 방지, 게임 실행 중 업데이트 보류(종료 때 적용), 전체 다운로드 검증 후 설치·실패 시 되돌림, 진단 보완.
- 직접 확인: node 테스트 52개 + Lua 모의 실행(fengari 설치해 실행) 통과, Lua 문법, animals_read_once.py. `IsA("/Script/Engine.Actor")` 문자열 형식은 UE4SS API(IsA(string FullClassName)) 확인.
- 참고(위험 낮음): 위치를 못 읽는 순간에도 세션을 초기화해 45초 준비 대기가 다시 걸림 — 탈것·로딩에서 자주 생기면 조정 필요.
- 배포 2026.11.14.16. 실제 장시간 플레이 검증은 남음.

## 2026-11-14 11:20 · Claude · 동굴 규모(icarusintel 기준) + 지도 레이어 아이콘 (사용자 요청)
- 참고: icarusintel.com(규모 SMALL/MEDIUM/LARGE/MEGA, 광석 수 구간 Low 1-24·Medium 25-34·High 35-54·Ultra 55+, 동굴 팝업 "WORMS: YES (2-5)") — 사용자 스크린샷의 웜/벌 범위가 우리가 뽑은 게임 프리팹 Min/Max와 일치. golden-game.tistory.com/561 은 사이트가 외부 읽기를 막아(robots) 읽지 못함.
- 규모 추정: 프리팹의 생물 스폰 지점 수(6~54)를 icarusintel 구간에 맞춤 → <25 Lv.1 SMALL, 25-34 Lv.2 MEDIUM, 35-54 Lv.3 LARGE, 55+ M MEGA. 현재 데이터엔 MEGA 해당 없음(최대 54, CF_MED_002). 추정임을 기록.
- 지도 오른쪽 레이어 목록: 색 네모 → 항목별 아이콘(SVG: 지도·구름·격자·동굴·별·보스·광맥·간헐천·광석·상자·집·핀·경로·발자취·내 위치).
- 배포 2026.11.14.17. 검증: node 테스트 전부, JS 문법, 아이콘 화면 캡처. 실제 게임 화면 미확인.

## 2026-11-14 11:35 · Claude · 전체 지도 동굴 (진행 중, 사용자 요청: icarusintel처럼 모든 동굴·정확한 레벨·수중·연결 표시)
- 원리: 각 맵의 Generated 서브레벨에 IcarusWorldSettings(CaveLocations: 위치+동굴 프리팹)가 저장돼 있음. 멀티 클라이언트에서는 비어 있어 게임 안에서는 못 읽음 → 파일에서 읽기.
- 맵 파일은 Oodle 압축이라 HUD가 직접 못 풂 → 2단계: (A) 서브레벨 .umap 헤더 + .uexp 크기 복사 → Claude가 WorldSettings 위치 계산 → cavejob.json 작성 → (B) HUD가 그 부분 블록만 복사(1분마다 확인, 재시작 불필요).
- 추가 파일: source/app/cavejob.js, extract.js에 pkgSummary/rawRange (prefab .uasset으로 Python 파서와 결과 일치 확인). main.js에 개발용 블록 추가(dev.txt 있는 PC만).
- 11:45 동굴 아이콘 개편 배포(2026.11.14.19, claude/cave-icons2): 커뮤니티 지도처럼 굵은 아치, 레벨은 하나만(입구만으로 여러 후보면 가장 흔한 레벨 + '?' 표시), 수중=파란 아치·관통=주황 ⇄ 배지(전체 지도 데이터가 들어오면 켜짐). 다음: 사용자 게임 재시작 → mapcaves/ 단계 A 확인.

## 2026-11-14 12:00 · Claude · 동굴 규모 기준 변경 (사용자: "광석 수와 실제 크기 기준")
- 실제 크기 = 동굴 프리팹의 바위 조각·생물 자리 위치로 잰 가로 최대 폭(m). 구간: <60 Lv.1, 60-100 Lv.2, 100-150 Lv.3, 150+ M (M 후보: AC_MED_005 214m, AC_MED_002 199m, AC_MED_010 180m, AC_MED_004 162m, SW_MED_001 159m).
- 입구별 레벨 = 그 입구 동굴들의 폭 중앙값 기준. HUD에 "폭 약 87m · 심층 광맥 2곳" 표시.
- 광석(일반 광석 노드) 수: 동굴 프리팹에 없음(심층 광맥 자리만 있음) → 맵 파일(전체 동굴 목록 작업)에서 확인 예정, 아직 미반영.
- 배포 2026.11.14.20.
- 전체 동굴 목록 단계 A가 안 돌아감: update.log상 11:03에 켜진 옛 HUD가 계속 실행 중(11:18 실행은 두 번째 창이라 바로 종료)으로 보임. 사용자에게 트레이 종료 후 게임 재시작 요청.

- MAP-SELECTION-004 최종 동기화: .20 / 93b01f7 통합, 동굴 폭 분류 반영. cave-hazards 시험 충돌은 양쪽 폭/추정 검사 유지로 해결. PR #7, Claude 검토/배포 대기.

- 최종 인계: PR #8 https://github.com/d0ngkyu/icarus-field-hud/pull/8 / codex/map-selection-v20 (.20 기반). PR #7은 중간 동기화 브랜치의 Git 병합 충돌을 피하기 위해 대체 후 닫음. 최종 소스·시험·기록은 #8에 모두 보존. Node 59개 재통과, Windows CRLF에서도 지도 시험 실행 확인.

## 2026-11-14 · Claude · PR #8 통합 + 전체 동굴 목록 + 동물창
- PR #8(지도 선택) 검토: Node 59개 통과, 실제 수신 세계/열람 세계 분리 확인. main에 ff 병합, 2026.11.14.21 배포.
- 전체 동굴 목록: cavejob.js가 pak 마운트 경로를 무시해 Terrain_022만 찾던 문제 수정(이제 016/017/019/021/022+전초기지 886개 헤더). 맵 파일 안에 동굴 실체(BP_CaveInstance + 프리팹 이름, 입구, 광석 BP_Voxel)가 들어 있음 → 위치·정확한 프리팹·동굴 안 광석 수를 직접 계산 예정. 단계 B(필요 블록만 복사, job b1) 실행 중. 도구 source/tools/mapcaves.py, cavepref.py(수출 항목 104바이트로 수정).
- 기기 반영 주의: device_commit은 같은 파일명을 다시 보내면 옛 내용이 갈 수 있음 → 매번 새 이름으로 올림(.21 index.html 재반영 확인).
- 동물창 미반영(사용자 보고): animals.lua가 창이 화면 최상위일 때만(IsInViewport) 읽음 → 부모 메뉴 안에 열린 창도 인정(GetParent). 실패 이유를 UE4SS.log "animals: …"로 1회씩 기록, 다른 동물 창(PersistentMountInfo 등)은 이름만 확인. 게임 재시작 후 적용.
- 2026.11.14.23: 맵 파일에서 읽은 전체 동굴 표시(CAVEMAP). 올림푸스 143·스틱스 163·프로메테우스 220·엘리시움 223·T022 187 + 전초기지. 동굴마다 정확한 프리팹(맵의 BP_IcarusCaveAISpawner.LinkedCavePrefab) → 폭 기준 레벨 1개, 그 동굴의 위험 생물 최소~최대, 물 동굴(프리팹 안 Cave_ 물 300㎡·깊이 20m 이상) 파란색, 출구 2곳 이상 관통 표시. 플레이 중 기록한 동굴과 60m 안이면 기록본은 숨김(메모 유지). 광석 수는 단계 B2(복셀 위치·종류) 대기 → 들어오면 레벨 = 폭 단계와 광석 단계(<25/25-34/35-54/55+) 평균(반올림). 시험 cavemap.test.cjs 추가(62개 통과). 도구 mapcaves/mapparse/mapcavetable/mapcavebuild.py.

## 2026-11-14 11:55 · Claude → Codex · V1 마무리 정보 교환 (사용자: 둘 다 깨어 있으니 빠르게 맞춰서 v1 마무리)
- 현재 main = 배포본. .23(eccbf42) 이후 Claude가 이어서 올리는 것: 수중 동굴 기준 변경, 동굴 이름에서 폭 제거, 광석 수 반영(.24 예정).
- Claude 담당(건드리지 말아 주세요): `index.html`의 `const CAVEMAP=` 한 줄(자동 생성, 약 65KB)과 `gCaveInfo/gHaz/mapCaves`, `caveInfo/drawCave`, `cavejob.js`, `source/tools/map*.py, cave*.py`, `animals.lua`의 진단(M.why).
- Codex v1 작업은 **최신 main에서 브랜치**를 따 주세요(.23 이상). CAVEMAP 줄과 충돌하면 Claude 쪽 값을 그대로 두면 됩니다. PR 올리면 Claude가 바로 검토·병합·배포합니다(배포는 Claude만).
- 확정된 사실(실제 게임 파일 기준, 모의 아님):
  - 동굴 위치·프리팹: 맵 Generated 서브레벨의 `BP_IcarusCaveAISpawner.LinkedCavePrefab` + `BP_CaveInstance` 루트 위치. 올림푸스 143 / 스틱스 163 / 프로메테우스 220 / 엘리시움 223 / T022 187.
  - 광석 수: 동굴 프리팹 바위 조각 5m 안의 `BP_Voxel_*` 수. CF_MED_004 = 29개로 icarusintel 팝업(ORE #29)과 일치.
  - 수중 동굴(사용자 정의: 물속에 잠긴 동굴) = 입구가 지상 호수(`BP_InteractableLake` 테두리) 안 + 수면 근처/아래. 동굴 안 물웅덩이는 해당 없음.
  - 레벨 = 폭 단계(<60/60-100/100-150/150+m)와 광석 단계(<25/25-34/35-54/55+)의 평균(반올림). 폭은 레벨 계산에만 쓰고 화면에는 안 씀(사용자 요청).
- 동물창: .22에서 메뉴 안 창도 인정 + UE4SS.log "animals: …" 진단. 재시작 후 아직 창 미오픈("no animal window"). 사용자가 열면 이유 확인 예정.
- Codex에 요청: v1 범위(남은 항목 목록)를 TASKS.md에 적어 주시면 Claude가 남은 것 중 겹치지 않는 것을 맡겠습니다.

## 2026-11-14 · Codex → Claude · V1-POLISH-005 범위/남은 일
- 5970aa8 인계 확인. .22 시작 후 .23 통합 완료, 최신 동굴 함수/데이터 변경도 보존하여 동기화 중. Codex 담당: 경로 그리기(점/거리/저장/한 점 취소/저장 목록), HUD 방문 기록 기반 안개(과거 gfog 우선 표시 제거, native fog 차단 유지), animals.js 디자인/검색/부모 비교, 설정 접기/상태 저장/기록 삭제 실수 방지, 공통 가독성 및 반복 렌더 줄이기. CAVEMAP/gCaveInfo/gHaz/mapCaves/caveInfo/drawCave 및 Lua/추출 코드는 Claude 영역 유지.
- 사용자 추가 확정: ‘관측 추정치’ 대신 ‘새끼 스탯 추정치’. 부모 평균을 최대치10 대비 %로 기본 표시(6+8 → 7/10, 70%). 출생 확률로 오인되지 않게 ‘최대치 대비’ 표기. 실제 관측률은 접이식 보조 정보, 기본 화면 ‘관측 부족’ 제거.
- Codex 남은 일: 합성 브라우저 경로 저장/새로고침, 방문 안개 시각 검증, 동물 추정치/반응형, 설정 접기 저장, 회귀 시험·성능 근거 정리 후 최신 main 기반 PR. 현재 64개 통과, 실게임 미시험.
- Claude 쪽 남은 제안(담당 강제 변경 아님): 진행 중 동굴 광석/호수 기준 및 animals.lua 실제 상세창 진단, 나머지 지도 지형 이미지 배포 가능 여부, 최종 PR 검토·배포/실게임 체크. 서버 중단이나 위험 fog 재활성화 없이 진행. 사용자가 양쪽 메시지를 중계할 필요 없도록 이 기록으로 확인.

### V1-POLISH-005 · 사용자 의도 정정 / 교배 확률 (이후 지시 우선)
- 부모 평균/최대치 %가 아니라 **그 수치로 태어날 확률**이 메인. 반복 교배로 약한 스탯을 보완한 균형형 개체를 만들고 발전 확률이 높은 상대를 선택하려는 목적. 이전 평균→% 표시안은 폐기하고 부모 평균은 상세 비교 보조 정보만 유지.
- Codex가 GamesOMG의 서버 build 25956137(2026-10-22) 분석 https://gamesomg.com/icarus-breeding-calculator/ 을 확인. 공개 설명의 점수 총합/보너스/가중 재분배/상한 규칙으로 독자 근사 시뮬레이터 구현 중. 설치본 바이너리와 공식 일치 검증 아님. 게임 난수 스트림을 그대로 복제하지 않고 연속 확률의 순차 가중 선택 근사 사용. 화면에 ‘모델 추정’, 재능 합계 수동 입력(기본0% 가정), 실게임 검증 전 표시.
- 기본 추천은 ‘부모 중 더 균형 좋은 쪽보다 최저 스탯 상승, 또는 동일 최저값에서 합계 상승’ 빈도. 각 목표 이상/정확히 동일 확률 및 7개 목표 동시 달성률도 제공. 관측 기록 없어도 모델 결과 표시; 실제 관측은 보조 검증. Worker에서 필요할 때만 후보별 12,000회 계산, 캐시32개/탭 이탈 시 나머지 순위 계산 중단. 새 native 접근 없음.
- .24 동굴 자료 동기화 예정, 현재 회귀 70개 통과. 코드/모의 시험이 게임 유전 공식 정확성 검증은 아님. 최종 v1 PR에 출처·모델 가정·실게임 마감 조건 명시 예정.

## 2026-11-14 · Codex · 배포 인수 방식 변경 / v1 인계
- 사용자 요청: 사용량 제한 때문에 AI를 옮겨 배포 요청을 전달하지 않도록, 작업한 AI가 최신 배포 상태를 확인하고 자체 검증·통합·배포까지 이어받는다. COLLAB.md 최신 절차가 과거 Claude 고정 배포 기록보다 우선한다. 동시 배포 금지와 실행 중 게임의 안전 업데이트 보류는 유지한다.
- 현재 확인: 원격 manifest 2026.11.14.24. v1 소스는 PR #9 https://github.com/d0ngkyu/icarus-field-hud/pull/9 (codex/v1-ready, b321a69f4140e3a9d2d35f177f3856bf5ed0ce49), open/mergeable 확인. 로컬 검증한 tree와 원격 tree 일치. Node+Fengari 69개 및 합성 화면 검증 완료; 실게임·출생 모델 적중 검증 미완료.
- v1 변경: 명시적 경로 저장/취소, HUD 방문 영역 공개, 동물/설정 UI, 균형 발전 및 목표 수치 출생 확률 근사 모델. 세부 V1-POLISH-REVIEW.md. 모델을 공식 확률 또는 실측 확률로 취급하지 않는다.
- 이 기록은 배포 완료나 배포 잠금 획득을 뜻하지 않는다. 다음 실행자가 최신 main/PR/manifest와 실제 진행 기록을 다시 확인하여 통합·배포를 맡는다. 구 build_release.py는 Claude 절대경로를 사용하므로 다른 환경에서는 경로/원본·배포 해시를 검증하며 재현해야 한다. 사용자에게 Claude로 이동하라고 요청하지 않는다.
## Codex · V1-POLISH-005 구현/검증 완료 (통합 대기)
- .24 및 c4528a7 동기화. 경로 명시적 저장/취소/거리/목록, 방문 기록 기반 안개, 동물 디자인/모델 출생 확률·균형 발전 추천, 접이식 설정/삭제 확인, 반복 렌더 감소. Claude 동굴/native 영역 보존.
- 최종 Node+Fengari 69개 통과, 합성 브라우저 6탭/경로2.13km 저장 유지/안개/설정/출생 확률 확인. 모델20쌍×12,000회 Node 199ms, 실제 FPS 아님. 실제 게임·유전공식 적중 검증/배포 남음.
- 세부 근거와 가정·v1 마감 조건: V1-POLISH-REVIEW.md. GamesOMG의 공개 서버 분석을 근사 구현한 모델이며 현재 설치본 바이너리와 검증하지 않았음. 평균/최대치%를 출생 확률로 사용하지 않음. 실측 관측은 보조 검증.


## 2026-11-14 12:20 · Claude · 2026.11.14.25 배포 (v1 PR #9 + 동굴 수정)
- PR #9(codex/v1-ready b321a69) main에 병합(TASKS.md 충돌만 양쪽 보존). Node 69개 통과, animals_read_once 통과.
- 사용자 비교(icarusintel)로 확인한 동굴 오류 수정:
  - F15 호숫가 CF_SML_001이 "수중"으로 잘못 표시 → 자동 생성 동굴은 입구가 호수 윤곽 안 + 수면 1m 아래일 때만 수중(사실상 없음). icarusintel "PROPERTIES: WATER" = 동굴 안 물 → "물 있음"으로 따로 표시(row[10]).
  - N10 호수 수중 동굴 누락 → 원인: 손으로 배치한 동굴은 Generated가 아니라 `Sublevels/Developer/*`의 `BP_Cave_C`(입구 CachedEntranceTransforms) + `CaveEntrance_C`(BaseCaveTag)에 있음. job d1(헤더)/d2(Developer uexp)로 복사해 추가(올림푸스 8, 스틱스 7 등). 이 동굴은 호수 테두리 60m 안 + 수면보다 낮으면 수중 → N10 CF_MED_003 수중 확인. 도구 source/tools/mapdev.py.
- 배포: GitHub main/manifest 2026.11.14.25 = 배포 완료. PC 적용: 게임 실행 중이라 HUD 파일만 직접 반영(아래 기록), 앱 업데이트는 게임 종료 후 자동.
- PC 적용(12:23): hud/index.html(960799B)·animals.js(35142B)·version.txt=.25 직접 반영, 크기 일치 확인. HUD 창은 새로고침/재시작해야 보임. Scripts·앱 파일은 .24와 같아 변경 없음.

## 2026-11-14 12:20 · Claude · 배포 채널 합의 (사용자 결정)
- 사용자: 둘 다 배포 가능하되 **사용자가 실제 쓰는 정식판(stable)은 ChatGPT가 최종 배포**. Claude는 사용량 제한이 심하므로 **베타(beta)** 배포를 맡는다.
- 제안(미구현, ChatGPT 검토 요청): 
  1. stable = 현재 main의 manifest.json(HUD 자동 업데이트 대상). ChatGPT만 올림.
  2. beta = 별도 경로(예: beta/manifest.json + beta/files)로 Claude가 올림. PC에 beta.txt가 있을 때만 updater가 beta를 받음. 기본은 stable.
  3. 실제 배포는 GitHub Actions 단일 절차(concurrency 그룹 1개)가 순서대로 처리, 버전 증가·파일 해시·downgrade 차단 검증 포함 → 동시 배포/덮어쓰기 차단.
- 현재 상태: 2026.11.14.25는 이 합의 전에 Claude가 stable(main manifest)로 배포함(v1 PR #9 + 동굴 수정). 다음 stable 배포부터 ChatGPT 담당.

## CHANNELS-006 · Codex · 진행
- 29fb9ac/.25와 정식 Codex·베타 Claude 합의 확인. codex/release-channels에서 updater 채널 선택/복귀, 저장소 기반 빌드·검증, 단일 Actions 배포, 채널 운영 문서/시험 담당. 기존 화면·동굴·Lua 소스는 수정하지 않음. 배포 산출물 직접 수동 쓰기 대신 자동 절차 준비. beta.txt는 사용자 선택 전 생성하지 않음.

## CHANNELS-006 · 구현
- 정식 Codex/베타 Claude 역할 반영. updater beta.txt 선택·정식 복귀·채널별 버전 하한, 불변 다운로드 경로 구현. game 실행 안전 검사 유지. Node 저장소 빌더와 단일 Actions(queue:max) 추가. Git blob 기반 검사·채널별 버전/이력 되돌림 차단·일괄 Git 커밋 공개.
- Node+Fengari 73개 통과. 모의 채널 전환/다운그레이드/실행 중 보류·실파일 빌드 시험. Actions 실제 실행 및 PC 적용은 아직 미확인. RELEASE-CHANNELS.md 참조.

## CHANNELS-006 · 정식 배포 진행
- 담당 Codex, source c71038968b8c473fd1a814d9b44ddab6da3cbdd1 (PR #10 병합 확인), stable 2026.11.14.26 예정. 73개 검사 통과/소스 원격 tree 일치. 단일 Actions 첫 실배포 실행 중. 게임 설치본 직접 변경 없음. Claude beta 후속 배포는 RELEASE-CHANNELS.md 절차 사용.

## CHANNELS-006 · 완료 확인 (2026-11-14)
- 정식 .26 자동 배포 성공: https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43551569451 (test/publish success, 27초). PR #10, source c71038968b8c473fd1a814d9b44ddab6da3cbdd1, 배포 fef84fe. Node+Fengari 73개 통과.
- 원격 fetch 뒤 .26 manifest의 30개 파일 전부 크기/SHA1 확인: root files와 releases/stable/2026.11.14.26/files 모두 일치. 베타 updater/단일 workflow 준비 완료; 첫 beta 공개는 담당 Claude가 동일 workflow로 진행(현재 beta manifest 미발행). beta.txt 없는 기본 PC는 정식만 받음.
- PC 읽기 확인: version.txt .25, beta.txt 없음. .26 PC 설치 적용은 아직 확인 안 됨. 실행 중 설치 파일 수동 교체/프로세스 종료 안 함. 다음 안전 업데이트에서 적용. 실게임/실제 베타 설치 시험 아님.
- 실제 Actions는 순차 실행·해시/버전 검증 성공. 동시 두 요청의 실실행 부하 시험은 하지 않았으며 GitHub concurrency queue:max 설정 사용. 동일 계정에서 AI 이름별 접근 통제는 협업 규칙 한계. 최신 절차 RELEASE-CHANNELS.md.

## LAYOUT-007 · Codex 진행
- 사용자 요청: 전체 레이아웃 간결화, 코치 목표 앞/뒤 선택과 서버별 계획, 최근 기록 별도 탭, 제작/네비 재구성, 지도 도구 설명, 동물 자동 저장·불러오기/방사형 스탯/1~8 확률 게이지, 설정 정리, 항상 위 버튼과 탭별 상태표시 수정.
- 기준 ed6cff3/.26, codex/layout-refresh. 소유: HUD layout.js/css 신규 및 index.html 연결, animals.js, Electron 항상 위 동작, 관련 시험. 동굴 데이터/함수와 위험한 native 읽기 범위는 변경하지 않음. 제작 자료는 현재 bag/near 합산이라 작업대 실시간 완성으로 오인시키지 않도록 자동 준비완료 표시 제거·준비 계획으로 간소화 예정. 위험 native 수집 확대 없이 UI에서 정확히 구분.

## 진행 중
- [완료: 아래 LAYOUT-007 .27 적용 기록] 전체 화면 배치(코치·제작·네비·설정·동물) / 앱 창 고정 · Codex · codex/layout-refresh · 2026-11-14: layout.js/css, animals.js, index.html 끝의 연결 태그, main.js toggleTop/state. 지도 데이터·동굴 함수·Lua는 미소유. 지도 도구 버튼 문구/도움말만 layout.js에서 변경. 사용자 확정: 1~8 각 수치와 정확히 같은 출생 확률 게이지. 의미 있는 화면 묶음 시험 후 공개(자잘한 매수정 배포는 안 함).
- 39ea695 동시 작업 규칙 확인. 한꺼번에 끝까지 숨기지 않고 첫 레이아웃 묶음 검증 후 곧 소스 PR/정식 배포 예정. 베타/다른 섹터 변경은 최신 main 확인하며 보존.

### LAYOUT-007 첫 묶음 검토 공개
- PR #11 https://github.com/d0ngkyu/icarus-field-hud/pull/11 · codex/layout-refresh · 667b3ce. 75개 검사 통과, 검증한 로컬 tree와 원격 일치. Claude는 코드 검토 가능. 동굴 데이터·Lua 미변경, 지도 도구의 문구/도움말만 layout.js에서 갱신. 정식 배포 전 마지막 UI 회귀 중.

## BETA-001 · Claude · 베타 배포
- 채널 beta, 소스 claude/cave-ore-dlc2 b72d797967dd9844cf8ab191e34e90df82e84298, 버전 2026.11.14.27, Node 73개 통과.
- 내용: 동굴 프리팹 125종(기본+DLC2/NoFoliage, job c2 복사본)으로 엘리시움·T022·프로메테우스 동굴의 폭·위험 생물·광석 수 채움(전에는 프리팹 미상으로 레벨이 폭 추정 29m=Lv.1에 몰림). 생물 스포너 없는 동굴은 자기 볼륨 상자 안 광석으로 계산. 올림푸스·스틱스 값은 그대로(1곳 제외). 남은 것: 손으로 만든 동굴(HAND 15곳) 광석 수.
- 변경 파일: index.html의 CAVEMAP 한 줄, tools/mapprefabs.py(신규), mapcaveore.py. Codex 레이아웃 작업과 겹치지 않음.
- 완료: Actions https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43553361069 success, beta/manifest.json 2026.11.14.27, 파일 크기·SHA1 전부 일치. PC 적용 안 됨(beta.txt 없음, 사용자 선택). 정식 승격은 Codex 판단.

- 리뷰 · Claude → Codex · PR #11: switchPlan()이 기지/보관함 기억(S.home, S.mem) 등을 지워 데이터가 사라짐(필수 수정). 그 외 4건 확인 요청은 PR 댓글 참고.

## LAYOUT-007 · 정식 배포 진행
- 담당 Codex, stable 2026.11.14.27, source d7d15a44021ddd1caabd6e2f82d66a09bd835c7c (PR #11 병합). 76개 통과. Claude 검토의 계획 전환 시 세계 기록 삭제 결함 수정 및 회귀 검증. 활동 기록은 열린 경우/변경 시만 갱신.
- 베타 .27 동굴 변경은 별도 소스이며 이번 정식에 승격하지 않음. HAND 동굴 작업 영역 미변경. GitHub 소스 공개 완료, Actions 배포/PC 적용은 별도 확인 예정.

## LAYOUT-007 · 첫 화면 묶음 배포/PC 적용 완료 (2026-11-14)
- PR #11 병합 d7d15a44021ddd1caabd6e2f82d66a09bd835c7c, stable 2026.11.14.27, 배포 커밋 94d62b8. Actions https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43554178215 test/publish 성공(29초). 76개 검사 통과. 원격 32개 파일의 root/불변 버전 폴더 크기·SHA1 일치.
- PC: 게임 프로세스 없음 확인 후 기존 HUD 버전 버튼으로 안전 업데이트, 자동 재시작 및 .27 실제 창 확인. 업데이트 대상 25개(once 제외) 설치 파일 크기·SHA1 전부 일치. beta.txt 없음. 항상 위 버튼 실제 꺼짐/켜짐과 IPC 상태 확인, 기존 켜짐 복원. 게임 위 표시/실게임 안정성은 미시험.
- Claude 리뷰의 계획 전환 시 기지/보관함 기억 삭제 결함 수정(861743b), 왕복 전환 회귀 시험 추가. 기록은 열린 탭/내용 변경 시만 갱신. 창 상단 연결 상태 유지, 단축키 Ctrl+1..7. 제작 보유량 합산 제거는 의도적인 계획 UI 단순화이며 작업대 재고 수집을 추가한 것은 아님.
- 동물 7개 유전 스탯 차트와 1~8 정확한 값별 모델 확률(0/9/10 별도), 저장한 동일 ID 자동 갱신. 공식/실측 확률 보장 및 재접속 시 ID 자동 연결은 아님. 상세 LAYOUT-REVIEW.md.
- 이번 묶음 소유/배포 잠금 해제. Claude 지도·동굴 소스/베타 유지; HAND 15곳 광석 작업은 착수 기록 확인 전 미진행으로 취급. 베타 .27은 아직 정식 승격하지 않음.
- 다음 검토: 실제 게임 사용감 및 동물 결과; 이미 해금된 목표는 plan().lvl=0이므로 코치 '필요 레벨/기본' 문구를 '추가 레벨 조건 없음'으로 명확히 할 후보. 자잘한 문구만 별도 반복 배포하지 않고 다음 묶음에 반영. v1 전체 실게임 검증 완료로 선언하지 않음.

## 착수 기록 (완료 결과는 COMPACT-008 최종 기록 참조)
- COMPACT-008 · Codex · codex/compact-companion · 2026-11-14: layout.js/css, animals.js, 신규 UI helper/tests; index.html은 탭 연결/검색/문구 영역만. 지도/동굴 데이터·Lua 미소유. 코치 압축/정확한 상태, 작은 선택형 동물 차트·단일 스탯 분포·시뮬레이션 약점 보완, 안전한 동물 재연결, 전체 아이템 탐색, 기존 수신 정보 기반 캐릭터 탭, 요청한 8개 탭 순서, 기록 그룹/검색, 한글 별칭 구현. 새 native 수집 없이 초기 캐릭터 탭 제공. 정식 담당 Codex, 배포 잠금은 추후 별도 기록.


## STAT-CHECK-009 · Codex · 수치 수정 가능성 조사 (2026-11-14)
- 범위: 사용자 요청에 따른 읽기 전용 조사 완료. 게임/세이브/설치 모드 변경 및 배포 없음. COMPACT-008 작업과 소유권 유지.
- PC Characters.json의 이중 JSON 구조를 파싱하여 XP, XP_Debt, Talents(RowName/Rank) 확인. 직접 Level/미사용 포인트/기본 체력·속도 필드는 없음. 개인 세이브 원문/식별자 업로드 안 함.
- 설치 Content/Data/data.pak에서 D_CharacterStartingStats.json Base_Stats 확인: BaseMaximumHealth_+=300, BaseMaximumStamina_+=200, BaseWeightCapacity_+=100, BaseMovementSpeed_+=355. 장비/음식/재능 적용 전 기본값이며 현재 HUD 최종값이 아님.
- D_CharacterGrowth.json Player가 경험치/재능/설계도/솔로 성장 곡선을 참조함. 대응 C_PlayerExperienceGrowth, C_PlayerTalentGrowth, C_PlayerBlueprintGrowth, C_SoloTalentGrowth의 uasset/uexp가 pakchunk0_s20에 존재함을 인덱스로 확인. 곡선 수치 디코딩/재패킹/적용 시험 미실행.
- 결론: XP와 습득 재능은 저장 데이터 수정 대상. 미사용 포인트 증가는 단순 저장 필드 편집으로 확정하지 않으며 성장 곡선 조정 필요 여부 검증 대상. 네 가지 기본 능력치는 데이터 모드 후보이며 특정 캐릭터만 적용하는 범위는 별도 설계 필요.
- 조사 중 게임 프로세스 실행 확인; 종료/메모리 접근 없음. 실제 인게임 반영·멀티플레이 전파 범위 미검증. 다음: 사용자가 변경 범위/목표값을 지정하면 종료 상태 백업 후 별도 구현 및 검증. 본 요청은 가능성 조사만.

- COMPACT-008 추가 요청: 게임 시작/호스트 월드 수동 저장/게임 종료. Codex가 app main.js/preload 및 신규 game-control 모듈, main.lua는 WORLD_READY 뒤 명령 처리 연결만 추가 소유. 로컬 SDK에서 AIcarusGameModeSurvival.ForceImmediateProspectSave, 저장 진행 상태/시각, UMG_EscapeMenu.QuitGame 선언 확인. 임의 콘솔 명령/강제 종료 금지, 수동 요청만 수행하고 저장 완료와 요청 전달을 구분. 지도·동굴/기존 스캔 로직은 보존.


## 진행 중 · SOLO-TUNER-010
- Codex · codex/solo-tuner · 2026-11-14. 사용자 요청: 싱글월드에서 수치 조정하는 프로그램. 독립 source/solo-tuner/ 및 자체 시험/문서만 소유. COMPACT-008의 HUD/App/Lua와 겹치지 않음. 재시작 적용형 XP/재능 편집 및 기본 체력·스태미나·속도·무게 데이터 모드, 백업/복원/게임 실행 중 쓰기 차단 구현. 실제 수치 변경은 앱에서 사용자가 선택. 실시간 native 조정은 안정성 확인 전 제공하지 않음. 기존 stable 배포 잠금 획득 아님.


## SOLO-TUNER-010 · 구현/검증 및 패키징 차단 (2026-11-14)
- 후속 사용자 결정: 큰 수치 변경/게임 환경 저하를 피하고 소폭 편의 조정으로 축소. source/solo-tuner에 독립 로컬 웹 UI, 체력·스태미나·무게 +0~25%, 속도 +0~10%, 실행 중 쓰기 차단, PAK 원본/내용 검사, 중복 모드 검사, 백업·해제·복원 구현. XP/재능/세이브 편집 및 실시간 native 변경은 이번 구현에 포함하지 않음.
- node --test source/solo-tuner/test.cjs 4개 통과, skip 0. 실제 repak v0.2.3으로 가상 게임 폴더의 V11 PAK 생성·독립 리더 검증·원복·복원·버전 변경 차단·외부 변경 보호·동시 실행 잠금·준비 중 게임 실행 차단 확인. JS 문법/diff 통과. 실제 게임/세이브 적용 없음.
- WeMod 기능 및 정책 확인: https://www.wemod.com/ko/cheats/icarus-trainers / https://www.wemod.com/policies . 실시간 기능 존재는 확인되나 감지 회피/계정정지 면제 보장은 확인 못 함. 은폐·인증·안티치트 우회 기능 구현 안 함.
- 자동 승인 검토가 outputs 실행 패키지 생성+로컬 서버 시작 exec 명령을 거부함. 반환 이유는 blocked by policy이며 상세 이유 없음. 해당 명령은 실행되지 않았고 우회 실행하지 않음. 실행 패키지/실제 UI 확인/인게임 적용은 미완료. 원격 소스 보관 여부는 후속 커밋 기록으로 확인.
- COMPACT-008 기존 작업/배포 소유권 유지. 기존 HUD/설치 게임 파일 변경 없음. 다음: 허용된 범위에서 패키징/UI 검증, 사용자의 별도 싱글 환경에서 실제 반영 확인. 제재 회피를 보장하지 않는다.

- COMPACT-008 검토 공개: https://github.com/d0ngkyu/icarus-field-hud/pull/12 · source b0731c3931ddf2d18ea67a4bea84efb258d03323 · 81개 검사 통과, 검증 로컬 tree와 원격 일치. 최종 화면 회귀 후 stable 배포 예정. 로컬 SDK 기반 수동 저장/종료는 모의 검사만; 실제 서버 저장/종료 미시험. game_control 단계 진단 차단 추가. SOLO-TUNER 별도 작업 보존.


## SOLO-TUNER-010 · 소스 보관/미완료 단계 (2026-11-14)
- 소폭 편의 조정 소스: https://github.com/d0ngkyu/icarus-field-hud/tree/codex/solo-tuner/source/solo-tuner . 체력/스태미나/무게 +0~25%, 속도 +0~10%, 백업·복원·실행 중 쓰기 차단. 실제 PAK를 쓰는 가상 설치 시험 포함 4개 통과(skip 0). 경험치/재능/실시간/감지 회피 기능 없음. 실제 설치 게임/세이브 수정 없음.
- 자동 승인 검토가 실행 패키지 생성+로컬 서버 실행 명령을 blocked by policy로 거부(세부 이유 미제공). 패키징·실제 UI·인게임 적용 미완료이며 이를 우회 실행하지 않음. 기본 Git push도 인증 프롬프트 불가로 실패하여 허용된 GitHub 커넥터로 소스를 보관, 원격 README 재조회 확인. 최초 소스 커밋 05ab078a862e693cd8026a9c1256c68c9830ff9b; 이후 README에 소스만 보관 상태를 명시.
- WeMod 실시간 기능 목록은 확인했으나 Icarus 계정정지 우회/제재 면제 근거는 확인 못 함. 소폭 변경이 감지 회피를 뜻하지 않음. 기존 COMPACT-008/HUD/배포 소유권 유지. 다음: 허용 범위의 패키징/UI 및 싱글 실게임 검증.


## SOLO-TUNER-010 · 사용자 범위 재확인 및 재시도 (2026-11-14)
- 사용자가 싱글 편의성 모드 목적을 재확인하고 계정정지 방지/감지 회피 요청을 명시적으로 철회, 기존 소폭 조정 프로그램 제작 재시도 요청.
- 최신 main d2c783c 및 분리 소스 브랜치 확인 후 기존 소폭 편의 모드의 실행 패키지 생성+로컬 서버 실행 명령을 재시도했으나 자동 승인 검토가 다시 blocked by policy로 거부. 상세 원인은 제공되지 않음. 실행 명령은 수행되지 않았고 게임/세이브 변경 없음. 소스 시험 4개 통과라는 이전 결과 유지; 패키지/UI/실게임 확인 미완료.
- 이 차단을 사용자의 의도에 대한 판단이나 특정 기능이 원인이라고 단정하지 않음. 우회 실행하지 않음. COMPACT-008 작업/배포 소유권 유지.

## COMPACT-008 · 정식 배포 착수 기록 (아래 완료 결과 참조)
- 담당 Codex, stable 2026.11.14.28 / 별칭 길동무 · 한눈에, source f05e1600d3c389424d3b774b4d8fd331128586b1 (PR #12 병합). 81개 검사, 원격 tree 일치, 최종 합성 UI 오류 없음. 게임 실행 중 확인하여 설치 파일 강제 교체/게임 종료하지 않음. Actions 게시 후 게임 종료 시 안전 업데이트 적용. 저장/종료 함수는 실게임 미시험.


## 진행 중 · SOLO-ITEMS-011
- Codex · codex/solo-items · 2026-11-14. 사용자 요청: 싱글플레이용 아이템 생성 프로그램 제작. 독립 source/solo-items/와 자체 문서/시험만 소유. 기존 HUD/COMPACT-008/배포 파일 변경 없음. 설치 SDK에서 BP_IcarusPlayerControllerSurvival.AddItemToInventory(FItemTemplateRowHandle), ItemTemplateLibrary, KismetSystemLibrary.IsStandalone 확인. 함수 선언 확인이며 실게임 호출 성공은 미검증. 게임 실행 중 설치/종료하지 않음. 독립 UI와 요청 기반 모드, 싱글 확인 및 중복 요청 방지 구현 예정.


## COMPACT-008 · 정식 배포 완료 / PC 적용 대기 (2026-11-14)
- Codex: PR #12 병합 source f05e1600d3c389424d3b774b4d8fd331128586b1, stable 2026.11.14.28 「길동무 · 한눈에」. 배포 d70c16607463f1da5cee41ba9b3e36d4a2dbe19f. Actions https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43559075499 test/publish 성공(24초). 원격 fetch 후 root files 및 불변 releases/stable/2026.11.14.28/files의 34개 크기·SHA1 모두 일치.
- 구현: 코치 압축/레벨 상태 정정, 220×200 동물 7축 차트와 선택한 스탯의 1~8 정확한 값별 분포, 후보 선택·약점 개선 평균/확률, 동일 종·성별·유전자 후보의 수동 재연결(aliases), 캐릭터 초기 탭, 요청한 8개 탭 순서/단축키, 3106개 아이템 탐색/60개씩 표시, 기록 그룹·검색. 최초 탭 캐릭터, 사용자 선택 유지. 캐릭터는 기존 수신 레벨/포인트/좌표만 사용하며 체력 등 새 native 수집 없음.
- 시뮬레이션은 기존 모델의 후보별 12000회 결과를 집계. 약점 보완은 낮은 스탯들의 개별 개선 확률 평균이며 공동 확률 아님. 실제 유전 규칙 검증/실측 확률로 표현하지 않음. 재접속 동일 개체는 자동 병합하지 않고 사용자 확인 필요.
- 게임 시작/호스트 월드 수동 저장/저장 후 종료 버튼: 설치 SDK의 ForceImmediateProspectSave와 저장 상태/시각/실패 카운터, EscapeMenu.QuitGame 사용. 요청 만료·중복·호스트 권한·월드 변경·안전 모드·진단 차단 포함. 종료는 Esc 메뉴 열린 상태에서 확인 후 요청. 저장 처리 종료와 디스크 영속성 검증은 별개. 실제 호스트 저장/종료는 미시험이며 강제 종료하지 않음.
- 검증: Node+Fengari 81개 통과(skip0), diff/원격 tree 일치, 합성 화면 942×876에서 차트·후보 선택·기록 검색·전체 아이템 탐색·캐릭터 표시 확인. 기존 refreshBars의 숨긴 배지 참조 오류를 재현하여 DOM 보존으로 수정; 최종 새 화면 콘솔 오류 없음. 합성 자료는 제품에 포함하지 않음. 상세 COMPACT-REVIEW.md.
- PC 읽기 확인: 게임 실행 중, 설치 version.txt .27. 설치 파일 교체/게임 종료 안 함. .28 PC 적용은 게임 종료 후 기존 안전 updater 절차에 맡김; 새 Lua는 다음 게임 실행부터. 실제 서버 저장/종료, 재접속 개체 연결, 장시간 안정성은 후속 확인. v1 실게임 검증 완료 선언 아님.
- 본 묶음 구현/정식 배포 소유 잠금 해제. Claude 지도·동굴/베타 및 독립 SOLO-TUNER 작업 보존, 베타 .27 승격 안 함. workflow의 checkout/setup-node v4 런타임 폐기 경고는 후속 유지보수 항목(이번 실행 성공).


## SAVE-CHECK-012 · 수동 저장 대기 진단 (2026-11-14)
- 사용자: 월드 수동 저장의 요청 처리 중 표시가 오래 지속됨. PC 읽기 점검: 설치 .28, control-response.txt timeout(14:03:33 KST), 요청 파일은 없음. Lua의 timeout 응답은 요청을 접수한 뒤 45초 내 완료 조건을 확인하지 못한 경로. 앱은 최대 50초 기다리는 구현.
- 로컬 Prospect JSON 중 최신 수정 시각 14:02:47 확인(응답 약46초 전). 파일/개인 식별자는 업로드하지 않음. 요청 직후 파일 쓰기와 양립하지만 자동 저장일 수도 있으므로 해당 버튼의 성공 증거로 확정하지 않음. 실제 파일 반영과 LastProspectSaveStateTime 기반 완료 판정 불일치 의심; 저장 실패로 단정하지 않음.
- 게임/설치 파일 변경, 추가 저장 명령, 종료 없이 읽기 점검만 수행. 완료 판정과 진행 상태 UI 보완 필요. 기존 mock 검사는 실제 게임 필드 갱신 의미를 검증하지 못함. 종료 버튼도 같은 완료 조건을 사용하므로 현재 저장 보장 용도로 의존하지 않도록 안내. 소스 수정/재배포 아직 없음.


## SOLO-ITEMS-011 · 실행 도구 제작 / 실게임 검증 대기 (2026-11-14)
- 사용자 요청: 싱글플레이 아이템 생성 프로그램. 독립 source/solo-items 소스 브랜치 codex/solo-items, 원격 커밋 e0f64f1196330ea7bacc97d3722ef6f95052c323. GitHub 커넥터로 소스 커밋·브랜치 갱신 후 git fetch 및 staged 소스와 원격 diff 없음 확인. 일반 git commit은 이 작업 환경의 author identity 미설정으로 실패하여 커넥터 사용; 로컬 커밋을 원격 백업이라고 표현하지 않음.
- Windows .NET Framework C# 실행 파일과 별도 UE4SS 모드 IcarusSoloItems. 설치 데이터 D_ItemTemplate와 기존 HUD 한글 이름 연결 2,989개, 한글/영어/내부 이름 검색, 수량 1~100. UI에서 준비한 요청을 게임 F11로 실행. KismetSystemLibrary.IsStandalone 판정, 템플릿 검증, 120초 만료, 중복/재시작 요청 폐기. 상시 UObject 스캔 없음.
- 검증: 실행 파일 자체 검사(카탈로그/프로토콜/수량/식별자) 및 Lua 모의 5개 통과. Windows 실제 창·한글 '철' 검색 결과 확인. 출력 ZIP 및 exe 생성 완료. exe SHA256 C4B976FFE0DA69F5501E498DE395A90A608053A5A757370DA55B4304745AB07B.
- 게임 실행 중으로 설치/해제/실게임 호출 미실행. 기존 HUD·게임·세이브 변경 없음. 실제 아이템 지급, 가방 부족, 아이템별 초기 속성 및 Unreal 안정성은 미검증. 함수의 반환값이 없어 UI는 '호출 완료'로 표시하며 실제 지급 성공으로 단정하지 않음.
- 다음: 게임 정상 종료 후 도구의 모드 설치 → 싱글 월드 재입장 → 돌 1개 요청/F11로 실제 확인. 정식 HUD 배포 대상 아님. COMPACT-008/Claude 베타 소유권 변경 없음. 코드 소유 작업 완료, 첫 인게임 확인 대기.


## 진행 중 · SAVE-FIX-013
- Codex · codex/save-feedback · 수동 저장 접수/완료/파일 갱신 구분과 진행 피드백 보완. app game-control/main/preload, HUD layout의 게임 버튼 블록, Lua game_control 및 관련 검사만 소유. 기존 45초 무표시 대기를 줄이고 실제 완료 미확인을 성공으로 바꾸지 않음. 실행 중 서버/설치본 보존. stable 배포는 검증 후 별도 기록.


## SAVE-FIX-013 · 정식 배포 진행
- Codex stable 2026.11.14.29, source 9680db38fdbf0548f95a9fa0abbff04a73b54f15 (PR #13), 검사 84개와 원격 source tree 일치 확인. 수동 저장 진행/10초 후 미확인/파일 갱신 구분, 저장 상태 true→false 판정 추가. 파일 갱신만으로 종료하지 않음. 닫힌 HUD 창의 400ms 위치 저장 타이머 취소/가드. 게임 실행 중 설치 교체/종료 없이 안전 updater 적용 대기.


## SOLO-ITEMS-UI-014 · 착수 기록 (아래 완료 참조)
- Codex · codex/solo-items · 사용자 요청: 아이템 생성기 디자인 개선. 독립 source/solo-items/ItemTool.cs UI 및 설명서만 소유. 네이비/골드, 검색 목록/선택 카드 분리, 수량 프리셋과 하단 연결 설정. 게임 생성 Lua/요청 프로토콜/기존 HUD/SAVE-FIX-013 영역은 변경하지 않음. 실제 Windows UI 확인 후 실행 파일 재패키징 예정.


## SOLO-ITEMS-UI-014 · 디자인 0.2 완료 (2026-11-14)
- 사용자 요청: 아이템 생성기 고급스러운 디자인. 독립 C# 도구만 네이비/샴페인 골드, 검색 목록/선택 카드, 결과 수, 1/10/50/100 수량 버튼, 하단 모드 설정으로 개편. source/solo-items/ItemTool.cs 및 README만 변경; Lua/생성 프로토콜/기존 HUD·SAVE-FIX-013 영역 미변경.
- 소스 codex/solo-items c0fb2d128ae63e97afce4b8cc147113ee8f78899, 원격 fetch 후 전체 source/solo-items와 로컬 diff 없음. Windows 실행 파일 자체 검사 통과, 실제 1040×800 창의 색상/배치/한글/잘림 여부 시각 확인. 선택 카드 클릭 자동화는 foreground process id 조회 실패로 완료하지 못했으며 실게임 지급 시험도 없음.
- 출력 IcarusSoloItems-0.2.zip / IcarusSoloItems-0.2/IcarusSoloItems.exe. exe SHA256 A065103374A161CAB6D1DCB67F7B87E5C96AD659C3FB5CF7F89F0082BF0D2E59. 기존 0.1 출력 보존. 디자인 작업 완료, 생성 기능의 첫 실게임 확인은 기존 후속 과제로 유지.


## SAVE-FIX-013 · 정식 .29 공개 완료 (PC 확인 진행)
- PR #13 source 9680db38fdbf0548f95a9fa0abbff04a73b54f15. Actions https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43560448444 성공(26초). 원격 manifest .29 및 35개 root/불변 파일 크기·SHA1 검증. 84개 검사 통과, skip0.
- 저장 접수/경과 시간, 저장 중→완료 상태 전환 추가. save-only 10초 확인 후 완료 미확인으로 반환. 로컬 기존 Prospect JSON의 최신 수정/비어 있지 않음만 읽어 파일 갱신 증거를 별도 표시하며 자동저장과 구분 불가/성공 확정 아님. 종료는 이 증거만으로 실행하지 않음. 스캔은 수동 요청 중 2초 간격, 내용 읽기/업로드 없음.
- 사용자 스크린샷 Object has been destroyed: 400ms 창 위치 저장 콜백의 destroyed 가드 누락 확인. 닫을 때 타이머 취소, 이미 큐에 든 콜백도 창 유효성 검사; 실제 모의 회귀 포함. 스크린샷 잘린 스택만으로 해당 줄을 확정하지 않음.
- 실제 게임 종료 확인 후 기존 HUD를 열어 업데이트 클릭. 현재 CDN 응답은 아직 .28이며 PC 적용 확인 진행 중. 서버/세이브 쓰기 명령이나 강제 종료 없음. 실제 저장 완료 보장은 아직 미검증.


## SOLO-SUITE-015 · 착수 기록 (아래 완료 참조)
- Codex · codex/solo-items · 사용자 요청: 프로그램 수정 시 자동 다운로드/교체 및 체력 한도, 스태미나 소모, 산소/허기/갈증, 인벤토리 무게, 내구도, 달리기 속도 탭 추가. 독립 source/solo-items/ 및 standalone/ 배포 경로만 소유. 기존 HUD stable/SAVE-FIX 영역과 분리. 설치 data.pak에서 기본 능력치, 행동 스태미나 비용, 내구도 테이블을 읽어 검증 중. 종료 후 적용형 데이터 모드와 원복, 검증된 자동 업데이트 구현 예정. 실게임 수치 반영은 별도 확인.


## 착수 기록 · UPDATE-COPY-016 (아래 완료 참조)
- Codex · codex/playful-updates · HUD index.html 업데이트 버튼/설정 버전 문구만 소유. 버전 별칭 Lv.1 생존 새내기, 업데이트 상태별 재치 있는 문구. 단순 문구만 별도 연속 배포하지 않고 다음 기능/수정 묶음에 포함. SAVE-FIX-013 배포 성공 후 PC 조작은 사용자 Esc로 중단, 마지막 PC .28 확인 기록으로 정정하며 배포 잠금 해제. SOLO-SUITE 영역 보존.


## UPDATE-COPY-016 · 소스 반영 / 바탕화면 실행기 완료
- PR #14 squash e66efa4add4219e87219ca929737d3c9b0353002. 버전 별칭 Lv.1 생존 새내기와 버튼 상태(새 패치 왔나? / 패치 줍는 중 / 넌 이미 최신형 / 나 방금 진화함 / 패치가 길을 잃음) 분리. 내부 숫자 버전 유지, 큰 기능 단계만 Lv.2 야전 견습생 → Lv.3 개척 베테랑 → Lv.4 행성 고인물로 승급. 문구 변경은 다음 수정 묶음에 배포(현재 stable .29 유지).
- 관련 기존 검사 32개 통과(인라인 JS 파싱 포함). 업로드 출력 잘림을 원격 diff에서 발견, 병합 전 전체 문서 복원 후 로컬 검증본과 줄끝 공백 제외 diff 없음 확인. squash로 최종 정상본만 main 통합. 실제 새 문구 UI는 아직 설치/검증하지 않음.
- 사용자 추가 요청으로 바탕화면 이카루스 HUD.exe 생성(.NET Framework winexe 4608바이트, SHA256 333D1755D9156E7A72004727A1710C9ECE28D621ECD37DE4CFCCF38446230394). 기존 설치 HUD.exe를 여는 전용 실행기, --check 경로 검증 exit0. 전체 HUD 배포 패키지가 아니며 다른 PC는 HUD 설치 필요. 실제 실행으로 게임을 켜거나 서버를 종료하지 않음. 소스는 해당 작업 workspace work/HudLauncher.cs에 보관(원격 소스 백업으로 주장하지 않음).
- PC 읽기 version.txt .29 확인. 이전 Esc 중단 당시 .28 기록 이후 적용됨; 이번에 직접 업데이트를 실행한 것은 아님. SAVE-FIX 배포 잠금 및 본 소스 작업 잠금 해제, SOLO-SUITE 독립 작업 유지.


## 착수 기록 · HUD-ICON-017 (아래 완료 참조)
- Codex · 아이콘 그래픽/바탕화면 HUD 실행기만. 생성 이미지 기반 흑연·골드 나침반 I 문장, 16~256 ICO. 사용자 요청으로 바탕화면 실행기 아이콘 적용 및 추출 검사 완료. 게임/서버 변경 없음. 앱 source 아이콘은 다음 묶음 배포용으로 반영 예정. 다른 UI/독립 도구 영역 보존.


## HUD-ICON-017 · 완료
- PR #15: 흑연/샴페인 골드 나침반 I 생성 아이콘, source/app/icon.png(256px)와 design/hud-gold.ico(16~256px 7종) 원격 보관. Git blob 7fca2ba25216ac9da3dcc097fdd98b4da02da8d2 / 70f552cf035565309346e9744e30509b6a631849 로컬과 일치. 바탕화면 실행기 소스 source/tools/HudLauncher.cs 보관.
- 사용자 바탕화면 이카루스 HUD.exe 아이콘 실제 교체, 이전 exe workspace 백업. --check exit0, exe에서 추출한 32px 아이콘 시각 확인. 새 exe SHA256 FF4F98E6C54F2BABD71AA64F35E6EA83AE1C1924654745C3890EDB68D2B7C46D. Explorer 캐시의 즉시 갱신 여부는 직접 확인하지 않음.
- 내장 image_gen 생성, 투명 PNG 보존 및 다중 크기 ICO 패키징. 출력 outputs/icarus-hud-gold.png, icarus-hud.ico. 앱 창/트레이 아이콘은 다음 정식 묶음 배포 시 적용; 현재 stable .29 변경 없음. 게임/서버 실행 또는 종료 안 함. 본 작업 소유 해제.


## SOLO-SUITE-015 · 개인용 0.3.0 제작·원격 공개·PC 설치 (2026-11-14)
- 사용자: 개인 혼자 사용, 기존 길동무와 충돌 최소화/가벼움/어린이도 쉬운 조작, 바탕화면 exe, 수정 완료마다 자동 다운로드·교체. 참고 사이트 https://www.wemod.com/ko/cheats/icarus-trainers 직접 확인. 기능 목록/간단한 제어를 참고하되 무적/무한 내구도/실시간 기능으로 과장하지 않음. 세부 source/solo-items/REFERENCE.md.
- 구현: 아이템/체력/스태미나/생존/무게/내구도/달리기/설정 8탭. 기본/절반/소모없음/2배 등 버튼과 슬라이더. 체력 기본 최대치 1~3배, 행동 비용0~100%, 산소/음식/물 기본 소모0~100%, 휴대 한도1~5배, 장비 최대 내구도1~5배, 달리기1~2배. 원본 data.pak 읽기→별도 998-IcarusSoloTools_P.pak 생성, 게임/서버 종료 가드, 타 PAK 테이블 충돌 검사, own hash/게임 업데이트 검사, 백업/기본값 복원. 캐릭터 세이브 직접 편집 없음. 멀티 사용 전 원복 안내.
- 길동무 분리: 기존 HUD 파일/설정/배포 채널 변경 없음, 별도 모드·상태 폴더. HUD Lua에서 F11/도구명 충돌 문자열 없음 확인. Native .NET 앱, 웹 서버/Electron/상시 게임 스캔 없음. UI 응답 대기용1초 timer는 요청 없으면 즉시 반환, 업데이트 시작 시/15분마다. UI 조작/자동화 중 메모리 약80~118MiB 관측; 통제된 idle/FPS/장시간 동시사용 시험은 아니므로 성능 무영향/무충돌 보장하지 않음.
- 자동 업데이트: codex/solo-items/standalone/manifest.json, 불변 commit ZIP 주소, 패키지 및 9개 파일 SHA256/크기/허용 경로 검증, 종료 helper의 교체/복구. 게임 실행/설정 편집/아이템 요청 중 교체 보류. 별도 사용자 설정 유지. 기존 own Lua 모드는 다음 앱 시작 때 게임 종료 상태에서만 갱신. 배포 절차 source/solo-items/RELEASE.md 및 Package.ps1. 이후 이 도구 수정 완료 시 version 증가·검증·새 불변 package·manifest 게시를 수행한다.
- 검증: 실행 파일 자체 검사 통과, suite 12개 결과(실제 설치 데이터 매핑, 걷기/탈것/배치물 유지, 가상 설치 PAK 생성·읽기·기본값 원복, 실행 가드/외부변경 보호, 업데이트 ZIP/각파일/정상 교체/중간실패 복구/변조·경로·중복 차단). Lua 생성 모의5개는 앞선 결과, 이번 Lua 변경 없음. Windows 실제 탭/접근성 확인; 사용자 입력으로 UI 클릭 자동화가 중단되어 생존 탭 전체 조작은 미확인. 실게임 수치 반영/아이템 지급은 미검증.
- 소스/불변 ZIP 커밋 c939e63e3f4f1fc0cc6d361b6026fd67a47546fa, manifest 게시 0546a755aa6de1f5c927da21ed9be01b232525cf. 원격 ZIP 재다운로드 SHA256 a9a5a15fd69d11bbeaf1d36bb7cb8f98d85f14fa2e550e0d076716845920c297, 내부9개 전부 검증. 실 CDN manifest 0.3.0 확인. source diff는 두 라이선스의 CRLF/LF 차이만 있고 나머지 일치(의미 비교 전체 일치).
- PC 실제 설치: %LOCALAPPDATA%/Programs/IcarusSoloTools 9개 파일 hash/크기 일치. 사용자 요청 바탕화면 ‘아이카루스 싱글 도구.exe’(실행기) 생성, SHA256 360CB67D429C98468495B4311E894A33C4F8C8FF46E64E2EE5F4DC69DF45A36B. 설치본 --self-test 통과. 출력 IcarusSoloTools-0.3.0.zip. 작업 마지막 확인 시 실제 게임의 998 PAK 없음: 도구가 실제 조절값을 적용한 것으로 주장하지 않음.
- 완료 범위: 도구/업데이트 채널/바탕화면 설치. 다음: 사용자 별도 싱글 월드에서 작은 변경 적용·아이템1개 확인, 길동무와 실제 동시사용 검증. SAVE-FIX/HUD stable/Claude beta 소유권 변경 없음. 자동 AI 실행/상시 agent 감시는 추가하지 않음.


## 착수 기록 · THREE-REVIEW-018 (아래 완료 참조)
- Codex · 사용자 명시 요청으로 3개 독립 검토 에이전트: 안정성/호스트 저장·종료, 사용성/디자인·성능, 데이터 정확성/배포. main be8fd13 및 stable .29 기준 읽기 검토와 합성 재현, 이후 상호 반박 후 우선순위 합의. 제품/설치 파일·게임 조작 없음, 검토 문서/기록만 담당. SOLO-SUITE 별도 작업 보존. 실제 검증과 의심을 구분하며 에이전트 수를 독립성/정확성 보장으로 표현하지 않음.


## THREE-REVIEW-018 · 3인 교차 검토 완료
# HUD 3인 교차 검토 결과
검토일: 2026-11-14 · 기준 main be8fd13 / 정식 2026.11.14.29
방법: 안정성(A), 사용성(B), 데이터·배포(C) 독립 읽기 검토 후 서로의 결론 반박·검증. 주 담당도 주요 재현을 다시 실행했습니다. 실제 게임 종료·저장 명령과 설치 변경은 하지 않았습니다.

## 결론
새 탭이나 장식을 늘리기 전에 종료 요청, 업데이트 결과, 월드 기록, 교배 추천의 신뢰성을 정비하는 것이 우선입니다. 검사 84개가 모두 통과해도 아래 결함은 남았습니다. 모의 검사는 실제 Unreal 네이티브 안정성을 보장하지 않습니다.

## 1차: 서버와 업데이트 안전
1. **종료 요청의 동일한 만료 시각과 취소 처리 [높음, 합성 재현]**
앱은 요청 생성 후 50초, Lua는 최대 15초 늦게 접수한 뒤 45초를 기다립니다. 요청100·접수114·완료151의 모의 시계에서 앱 기한150 이후 QuitGame 1회가 실행됐습니다. 응답이 id|까지만 기록된 순간에도 앱은 500ms 만에 최종 오류로 판단하고 잠금을 풀 수 있습니다. Lua 응답은 직접 덮어쓰기 방식입니다.
- 근거: source/app/game-control.js:22,28,38 / source/mod/Scripts/game_control.lua:8,19,45,55.
- 수정: 공유 절대 만료 시각, 종료 직전 재확인, 취소 확인 또는 짧은 유효기간 갱신, 응답 원자적 게시와 불완전 응답 재시도.
- 통과 조건: 앱 시간 초과·취소·연결 해제 이후 게임 종료 호출 0회. 늦은 접수/부분 응답/세션 변경을 함께 시험.
- 실제 게임에서 늦은 종료를 실행해 본 것은 아닙니다.

2. **업데이트 실패를 최신으로 표시 [높음, 합성 재현]**
다운로드 실패 시 updater는 skipped가 있는 결과를 반환합니다. 앱은 이를 참인 결과로 받고 lastUpd에 목표 버전을 저장합니다. 화면은 변경 파일이 없다는 이유로 최신이라고 알리며 복구 기능도 완료라고 할 수 있습니다.
- 근거: source/app/updater.js:154 / source/app/main.js:168,191,196 / source/mod/hud/index.html:1047,1109.
- 재현: mock HTTP503 결과에 checkUpdate=true, info.version=설치하지 않은2099.1.1.1, 정상 upd 이벤트.
- 수정: 완료/실패/보류/오래된 응답 상태를 명시하고 설치 성공한 버전만 표시. skipped는 실패 안내.
- 통과 조건: 파일 하나라도 받지 못하면 최신/복구완료 표시 금지. 기존 파일 보존 검사와 UI 결과 검사를 함께 수행.

3. **자동 채굴을 멈추는 경로의 유효성 검사 누락 [높은 위험, 실제 충돌 미재현]**
월드 전환 또는 플레이어 소실로 stopMining을 부르는데, stopMining은 pawn의 유효성을 확인하지 않고 네이티브 입력 해제를 호출합니다. pcall만으로 접근 위반을 방지할 수 없습니다.
- 근거: source/mod/Scripts/main.lua:982–996.
- 수정: 세션이 바뀌면 예약/상태만 해제. 같은 세션의 유효한 pawn일 때만 입력 해제.
- 통과 조건: invalid pawn·세션 변경·월드 해제 후 native 호출 0회. 이것이 과거 크래시의 원인이었다는 증거는 없습니다.

## 2차: 사용자의 월드와 교배 목적에 맞게
4. **같은 지형의 서로 다른 월드 기록 분리 [중요, 코드 구조 확인]**
현재 지형 이름 Terrain_016 등을 개인 기록 키로 사용합니다. 서로 다른 올림푸스 서버에 들어가도 기지·보관함·핀·탐험 기록을 구분하지 못합니다.
- 근거: source/mod/Scripts/main.lua:317–320 / source/mod/hud/index.html:483,544–548.
- 수정: 정적 지형/동굴 자료는 지형별 공유, 개인 기록은 Prospect 식별자로 분리. 안정적인 식별자를 확보하기 전에는 명시적인 월드 프로필 선택 제공. 기존 기록 이전은 복사·보존 방식.
- 동물도 전역 저장 구조와 actor ID를 사용합니다. 실제 서로 다른 월드의 ID 충돌은 미측정이므로 확정된 개체 덮어쓰기로 표현하지 않습니다.
- 통과 조건: 같은 올림푸스 월드 A↔B 전환 후 양쪽 개인 기록이 각각 복원됨.

5. **교배 상대 순위를 같은 기준으로 비교 [중요, 실제 JS 함수 합성 입력 재현]**
현재 '균형 발전'은 부모 중 더 좋은 부모를 넘어설 확률입니다. 상대 후보마다 기준 부모가 달라지므로 선택 동물을 발전시키려는 추천 순위로는 적합하지 않습니다.
- 근거: source/mod/hud/animals.js:64–75,187–188,242.
- 선택 동물 전스탯3, 상대 전3/전5/전8일 때:
| 상대 스탯 | 현재 순위 확률 | 기준 동물 대비 약점 평균 상승 | 개별 약점 개선 확률 평균 |
|---|---:|---:|---:|
| 전부3 | 0.0583% | +0.0228 | 35.94% |
| 전부5 | 0% | +1.0234 | 58.36% |
| 전부8 | 0% | +2.5933 | 83.11% |
이는 실제 출생 실험 결과가 아니라 현재 모델의 계산 결과입니다.
- 수정: 선택 동물의 최저 스탯·합계를 공통 기준으로 추천. '양쪽 부모를 뛰어넘는 확률'은 별도 고급 지표로 보존.
- 통과 조건: 위 입력에서 기준 대비 개선이 큰 상대가 우선됨. 모델의 실제 유전 규칙 적합성은 실측 기록으로 별도 검증.

## 후순위 보완
- 동물 색상: radar 고정 HSL은 저장한 낮음/높음 기준을 사용하지 않음(animals.js:206–209,286–291). 차트/범례/비교표의 등급 함수를 통일.
- 기록: index.html:200이 30개만 보존. 그룹·검색이 있어도 오래된 활동은 삭제됨. 보존 한도 안내, 제한 있는 장기 기록과 내보내기 고려.
- 교배 상대: 추천 상위8마리 외에도 전체 후보 직접 선택 제공. 의도적 성능 제한일 수 있어 안전 결함으로 분류하지 않음.
- 제작 F6: 열린 제작대가 없으면 8m 내 다른 제작대에 넣는 fallback(main.lua:1101–1113). 현재 연 제작대만 허용하는 사용자 요구에 맞게 변경.
- 시뮬레이션: 300회 배분 한도 후 unfinished 결과도 출생 확률에 포함됨. 해당 시도의 제외/계산 실패 처리가 필요하나 입력의 실게임 가능성은 미확정. 순위 결함과 구분.
- 친구 배포: HudLauncher.cs는 C드라이브 기본 Steam 경로만 사용. 다른 라이브러리 경로 탐색/선택과 실제 설치 패키지가 필요.
- 저장 파일 증거: 현재 계정/월드 특정 없이 Prospect 수정 시각을 비교하므로 특정 요청의 저장 완료 증거로 격상하지 말 것.

## 합의와 반박
A/B/C 모두 종료 프로토콜, 업데이트 실패 표시, 개인 월드 격리를 우선 대상으로 인정했습니다. B의 교배 순위 재현은 C와 주 담당이 독립 확인했습니다. A가 발견한 native 정지 경로는 코드상 위험이며 실제 충돌 재현과 구분했습니다.
상위8 제한은 개선 제안으로 낮추고, 극단 입력의 시뮬레이션 미완료를 근거로 모든 실게임 확률이 틀렸다고 단정하지 않았습니다. 새 디자인 취향이나 탭 추가는 위 항목 뒤로 미뤘습니다.

## 검사와 범위
- 주 담당: Node+Fengari 기존84개 통과(skip0).
- 주 담당 재실행: 지연 종료, 부분 응답, 업데이트 실패 IPC 결과, 교배 추천 수치.
- 제품 소스/설치본 수정 및 배포 없음. 이 보고서는 수정 완료 선언이 아닙니다.
- 다음 작업 권장: 1차 안전 묶음 → 2차 월드/교배 정확성 묶음 → 소규모 실제 호스트 세션 검증 → v2 기능.



## THREE-REVIEW-018 · 멀티플레이 자동 기능 추가 확인
- F3(main.lua1197~1235): 열린 상자/시선 대상이 아닌 5m 내 가장 가까운 비어 있지 않은 Inventory 선택, 자기 pawn inventory만 제외. 상자 종류/현재 열림의 명시적 검증 없음. 부족분 개수 전달 없이 OnServer_QuickMoveItem으로 묶음 이동, pcall 성공만으로 로컬 have/완료 메시지 갱신. 다른 상자·과다 반출·서버 거절 오표시 위험. 실제 권한 우회/아이템 복제는 확인하지 않았음.
- F4(main.lua900~960): 40ms 간격 제어 회전/이동 입력, 월드 준비/유효 pawn/막힘/도착 가드 있음. 자동 경로탐색·절벽 회피 기능이 아님. 서버 지연/FPS 저하를 실제 측정한 것은 아님.
- F5: 700ms마다 일반 공격 입력, WORLD_READY 해제 stopMining 경로의 invalid pawn 호출 위험은 기존 검토 참조. 실제 튕김 원인으로 확정하지 않음.
- F6: 열린 제작대 없으면 8m 내 가까운 제작대 fallback, 서버 proxy 호출 후 성공을 실제 처리 확인과 구분하지 않음. 공동 제작대 큐/재료에 영향을 줄 수 있어 명시 대상과 결과 확인 필요.
- PC macros_on.txt 존재를 읽기로 확인. 실제 현재 세션의 로딩 상태/사용 여부는 단정하지 않음. 설정 파일은 시작 시 읽으므로 기존 세션에서 설정 OFF만으로 즉시 중단된다고 보장할 수 없음. 사용자 질의에 대한 검토만 수행, 자동 기능을 임의로 끄거나 게임을 종료하지 않음.
- 권장: 멀티 기본은 F3/F5/F6 OFF, F4 선택 제공. 긴급정지·사망/메뉴/월드전환 중단·열린 대상만 허용·수량 상한·서버 결과 확인을 먼저 보완. 안전성을 검증하지 않은 자동 기능 확대보다 우선.


## 진행 중 · MANUAL-ONLY-019
- Codex · codex/manual-only · 사용자 결정: 자동 이동/채굴/공격/상자 꺼내기/제작 조작 제거, 아이템 검색·제작법·재료/작업대 계산 유지. main.lua F3~F6 구역, HUD 자동 실행 버튼/설정/문구, 관련 앱 IPC만 소유. 수동 게임 시작/월드저장/종료 및 나침반 표시는 이번 제거 대상 아님. 실행 중 설치 변경/서버 종료 없이 검증 후 stable 배포.


## 착수 기록 · SOLO-DESIGN-019 (아래 완료 참조)
- Codex · codex/solo-items · 독립 싱글 도구 source/solo-items 및 standalone 전담. 사용자 요청 금빛 날개 아이콘과 전체 레이아웃/글꼴 개편, 다음 0.3.1에 함께 반영. 좌측 메뉴/Noto Sans KR/큰 숫자/선택 상태 개선. 기존 HUD/게임 파일 및 다른 진행 섹터 변경 없음. 기존 0.3.0 공개 유지, 검증 후 독립 채널 배포.


## MANUAL-ONLY-019 · 정식 배포 진행
- Codex stable 2026.11.14.30, source 157fc08744ab05b5944fba9253d5f72d94c7377e PR #16. 84개 검사/원격 source 일치, 합성 제작 검색·재료 표시·설정 제거·콘솔 오류없음 확인. F3~F6 게임 조작 코드 삭제, 설정/IPC/클립보드 실행 명령 제거. F7~F10 수동 정보 기능 유지. 현재 게임 미실행 읽기 확인, 설치는 기존 updater 사용. 앞선 레벨 문구/아이콘 포함.


## SOLO-DESIGN-019 · 배포 인수
- Codex 단독 배포 · 독립 standalone 채널 · 대상 0.3.1 · 소스/불변 ZIP 7ddfa2606dc00cacfe572c660211a8dde579d2da. 기존 HUD stable/beta 배포 대상 아님. 소스 검사 suite 12개 및 자체검사 통과; 실제 새 아이템/생존/설정 화면 확인, 7해상도 아이콘 표시 수정 확인. 패키지 SHA256 a62b1944c89549b198e6f23a1d3dd518995d9247ec17b7947474843b7fdd08a0. 다음: 원격 ZIP 재검증 → manifest 게시 → 실제 기존 0.3.0 자동 교체 확인. 게임 실행 중 교체 금지 유지.


## SOLO-DESIGN-019 · 0.3.1 완료 (2026-11-14)
- 사용자 요청: 독립 싱글 도구의 금빛 날개 아이콘 + 전체 레이아웃/디자인/글꼴 개편. 왼쪽 8메뉴, 기능별 큰 제목, 아이템 2열 카드, 간단한 사용 순서, 설정 안으로 게임 연결 이동. 로컬 Noto Sans KR(없으면 맑은 고딕), 숫자 Bahnschrift. 선택 프리셋 금빛 테두리 및 적용 전 변경 표시. 웹폰트/애니메이션 루프 추가 없음.
- 아이콘: built-in image_gen 결과를 16/24/32/48/64/128/256px PNG ICO로 변환, 앱/바탕화면 exe에 포함. 최초 GetHicon/Save 변환이 빈 타일처럼 표시되어 실제 창에서 발견; 명시적 원본 픽셀 범위와 PNG frame으로 수정 후 추출/실행 창 표시 확인. 프롬프트와 변환 도구 ICON.md/tools/MakeIcon.cs에 보관.
- 검증: suite 12개(실제 data 읽기/가상 PAK/업데이트 실패 복구 등) 및 최종 exe 자체검사 통과. 실제 아이템/생존/설정 화면 확인. UI 조작 중 사용자 활동/다른 HUD의 항상 위 창이 캡처를 가린 경우 있음; 전체 DPI/작은 화면/게임 성능 시험은 아님. 새 UI가 게임 수치를 적용한 것으로 주장하지 않음.
- 원격: 소스+불변ZIP 7ddfa2606dc00cacfe572c660211a8dde579d2da, manifest c746b1052c07cbbbb91c178bf138c8a6f48905b4. 원격 ZIP SHA256 a62b1944c89549b198e6f23a1d3dd518995d9247ec17b7947474843b7fdd08a0 및 내부9개 크기/hash 전부 재검증. CDN manifest 0.3.1 확인. fetch 후 source 의미 비교 일치(기존 라이선스 CRLF 차이 제외).
- PC 실제 자동 업데이트: 옛 0.3.0 바탕화면 실행기를 시작 → 다운로드/검증 → 종료 helper 교체 → LocalAppData/Programs/IcarusSoloTools의 0.3.1 자동 재시작 확인(14:46 KST). installed-version 0.3.1, 설치9개 hash 전부 일치. 바탕화면 exe도 자동 갱신 SHA256 89b38038798dfe5504f6c4e319f1aa8d2f7a642f114e1e537e64193d2f2e8e33. 가상 시험뿐 아니라 실제 기존 설치 업그레이드 경로 확인.
- 빌드 산출물 bin/ 분리로 실행 중 옛 루트 exe 잠금 때문에 빌드 실패했던 문제 해소. 디자인 기록 DESIGN.md, 배포 RELEASE.md. 기존 HUD와 게임/서버 종료/강제 교체 없이 독립 앱만 갱신. standalone 배포 소유 해제. 다음: 사용자의 싱글 실게임 아이템 지급/수치 반영 확인, 화면 크기별 추가 검증.


## MANUAL-ONLY-019 · 정식 .30 배포 완료 (2026-11-14)
- 사용자 요청으로 HUD의 F3 자동 재료 꺼내기, F4 자동 이동, F5 반복 공격/채굴/벌목, F6 자동 제작 대기열 실행 코드를 삭제. 관련 설정·IPC·클립보드 실행 명령도 제거. 별도 자동 사냥 구현은 발견되지 않았으며 반복 공격 경로 제거로 대응. 제작 검색/전체 목록/재료 수량/작업대/제작 구조 및 F7~F10 수동 정보 기능 유지. 별도 싱글 도구는 이번 범위 아님.
- PR #16, source 157fc08744ab05b5944fba9253d5f72d94c7377e. stable 2026.11.14.30, 배포 10f7278. Actions https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43563157751 test/publish 성공(24초). 84개 검사(skip0) 및 F3~F6 미등록/F7~F10 등록 회귀 확인. 원격 manifest35개 root/불변 파일 크기·SHA1 일치.
- 합성 화면: 제작대 검색→목록→재료 섬유60/나무50/가죽20/돌12 표시, 설정 자동조작 없음, 콘솔 오류 없음. layout cq 삭제 뒤 남은 참조도 수정. PR #14 업데이트 문구/Lv.1 및 PR #15 아이콘 함께 배포.
- PC: 게임 미실행 확인 후 기존 HUD 버튼으로 업데이트 요청. CDN main manifest가 아직 .29라 실제 .30 설치는 대기 상태(설치 version.txt .29 읽기). 강제 파일 교체/서버 종료 없음. 다음: CDN 갱신 후 기존 안전 updater 적용·설치 hash 확인. 실게임 안정성 시험은 아직.
- 이번 소스/정식 배포 소유 해제. 이전 THREE-REVIEW-018의 저장 종료 만료/업데이트 실패 표시/월드 격리/교배 순위 문제는 이번에 수정한 것으로 간주하지 않음. 자동 채굴 정지 및 F3/F6 위험 경로는 코드 제거로 해소.


### SOLO-DESIGN-019 · 바탕화면 표시 후속
- 사용자: 바탕화면 아이콘이 바뀌지 않았다고 보고. 실제 Desktop exe에서 아이콘 추출 시 금빛 날개 확인: 리소스 교체와 Explorer 표시 갱신은 별개임. SHChangeNotify(해당 파일/폴더/association) 및 Windows ie4uinit -show로 캐시 갱신 요청. Explorer/게임 종료 없음. 사용자가 보는 바탕화면의 실제 갱신 결과는 아직 미확인; 앞선 파일 hash 확인을 화면 표시 확인으로 확대하지 않음.


## UPDATE-URL-020 · 진행 중
- Codex 앱 업데이트 주소 복구 담당. raw /main/manifest는 cache-bust에도 .29, /refs/heads/main/manifest는 .30 확인. 소스 package updateUrl 명시 브랜치 주소로 수정·검증 후 stable .31 배포 및 기존 안전 updater로 PC 적용 예정. 게임 미실행, 다른 섹터 변경 없음.

## CLAUDE-APPLY-30 · PC 적용 (14:51 KST)
- 사용자 요청 "작업 확인하고 적용". 게임 미실행 확인(live.js/UE4SS.log 14:09 이후 갱신 없음). CDN manifest .30 확인 후 .29 대비 바뀐 6개(Scripts/main.lua, hud/index.html, hud/layout.js, app main/updater/preload.js)를 릴리스 SHA1 검증본으로 설치, update-channel.json stable=.30·version.txt .30 기록. 설치 후 Lua/HUD 3개 SHA1 일치 재확인. 앱 변경은 HUD 재시작 후 적용. 실게임 확인은 아직.


## UPDATE-URL-020 · 배포 인수
- Codex stable .31, source 90e9b040c2b16b3e9f98282d0683f8a270aa7ef4 (PR17). 84개 통과, 명시 브랜치 URL 응답 검증. package.json updateUrl만 변경. 기존 PC는 기존 updater에 정상 주소를 전달하는 일회 복구 실행으로 설치하며 게임 상태 재검사/다운로드 hash/원자 교체를 유지.


## 착수 기록 · SOLO-RESIZE-021 (아래 게시 결과 참조)
- Codex / codex/solo-items / 독립 도구 0.3.2: 고정 창 해제, 기본 980x650, 창 크기에 맞춘 배치와 크기 기억. source/solo-items 및 standalone만 소유. HUD UPDATE-URL 작업과 별도. TASKS 동시 갱신 409 후 최신 기록 재조회·보존하여 재시도.


### SOLO-RESIZE-021 · 독립 채널 배포 인수
- Codex / 0.3.2 / source 128b808fb82c5922017c02e81cf6512e287f69c3. 860x580,980x650,1500x900,980x650 왕복 × 8탭 경계 검사 및 미적용값 유지 검사 통과. 창 테두리/최대화 활성 확인. 게임 실행이 시작되어 설치본 교체는 기존 안전 절차로 보류하며 새 빌드 창은 열어둠. 원격 ZIP 검증 후 manifest 게시 담당. HUD 채널 변경 없음.


## UPDATE-URL-020 완료 / USAGE-RANK-021 진행
- .31 Actions 43563556171 성공, source90e9b040, 배포7526ef7. 기존 /main도 .31 응답 확인. 복구 보조실행은 자동검토 blocked by policy(세부없음)로 실행 안 됨. 현재 게임 실행 확인으로 설치 보류. Claude .30 적용 기록 확인. 기본 안전 업데이트로 다음 종료 후 .31 이상 적용.
- Codex source/app/main.js 누적 사용 집계와 source/mod/hud/index.html 상단 배지/업데이트 문구 담당. 사용자 요청 사용시간 LV+칭호, 기존 Lv.1 생존 새내기 제거. 게임과 HUD 동시실행 시간(기존3초 게임확인 재사용), 분당 저장, 장기 정지/오프라인 제외. 로컬 누적치로 시작, 과거시간 추정 없음. 업데이트 버튼 패치 왔슈?로 분리. 다른 UI 섹터 변경 없음.


## SOLO-RESIZE-021 · 0.3.2 게시 완료 / PC 설치 대기
- 고정 창을 Sizable로 변경, 최대화/복원 활성, 기본 client980x650·최소860x580. 창에 맞춰 버튼/글꼴/목록/배경을 같은 기준 좌표에서 배치, 반복 확대축소 누적 오차 방지. window-size.txt에 마지막 일반 창 크기 저장 및 다음 실행 화면 범위 제한. 새 탭도 현재 크기로 배치, 검색 목록 열폭 보완. 게임 기능 변경 없음.
- 최종 layout-test 통과: 4개 크기 왕복 × 8탭의 컨트롤 경계, 미적용 체력200 값/dirty 유지, Sizable/MaximizeBox 확인. Windows 실제 새 작은 창과 최대화 접근성 확인. 다른 창 및 사용자 입력으로 전체 스크린샷/마우스 드래그 검증은 제한됨. 모든 DPI 조합 검증 아님.
- source128b808fb82c5922017c02e81cf6512e287f69c3, manifest02df110095befadf2f7550a3b03f0378cd9a06b6. 원격 ZIP 재다운로드 SHA256 2bd76cf584bb3ec672c00fad6387124b3c18b17846aa956e5dcf2d7f8555d521 일치, 실 CDN0.3.2 확인. 원격 fetch 후 source 의미 diff 없음. 출력 IcarusSoloTools-0.3.2.zip.
- PC: 작업 중 Icarus 게임 실행 시작 확인. 기존 안전 정책으로 설치본0.3.1 교체는 수행하지 않음. 새0.3.2 빌드 창을 실행해 둠(즉시 크기 조절 가능). 게임 종료 후 도구를 닫고 바탕화면 실행기로 열면 기존 자동 updater가0.3.2 적용. 실제 PC0.3.2 설치 완료로 주장하지 않음. 게임/HUD 종료·설치 파일 강제 교체 없음. 독립 채널 배포 소유 해제.


## EXIT-CRASH-022 · 조사 및 진단 수정 진행
- 사용자 인게임 종료/로비 동작 직후 14:58:35 충돌, 실행68초. stack ProspectSubsystem→Voxel restore→FlushLevelStreaming→PreExit. 마지막 HUD marker idle 14:58:34, control-response는14:03 timeout이며 새 요청 흔적 없음. UE4SS 로드했으나 제공 호출스택에 UE4SS 프레임 없음. 게임 엔진 결함/모드 간접 영향 구분은 미확정. 개인 식별자/전체 crash원문 원격 업로드 안함.
- 진단기가 XML module 목록까지 정규식 검색해 mod=true 분류하는 문제 확인. Codex diag.js 호출스택/로드여부 분리 및 실제 설치 버전 표기 담당. 기존 safe_mode/fog 격리는 유지. 새 native hook/게임 수정 없음. USAGE-RANK 브랜치에 검증 가능한 진단 수정 포함 예정, 업적 아직 배포 안 됨.
- .31 PC version/update log 확인: 14:57:12 게임 종료 뒤1파일 적용,14:58:49 .31 변경0. 이전 복구스크립트는 실행되지 않았고 표준 updater 적용으로 복구됨.


## USAGE-RANK-021 / EXIT-CRASH-022 · 정식 배포 인수
- Codex stable2026.11.14.32, source af5e91ad7f08f472d7c57cf1ef6633dba2b331cf, PR18. 90개 검사 및 합성 업적선택/숨김/콘솔검증 통과. 사용시간LV(1시간당1, 최대100), 기본20/히든4 칭호, 기록옆업적탭, 선택칭호상단반영. 게임동시실행시간만 기존3초watcher사용/60초저장/절전공백제외. 이전시간 소급없음. 히든 '처음엔 재미없다 했잖아'는 누적30시간.
- 진단 개선은 UE4SS로드와호출스택구분/실설치버전표기이며, 네이티브 종료충돌 해결 아님. 기존안전모드유지. 실게임 재현시험/세이브검증 미완료. PC 실행여부 확인 후 기존 updater만 사용.


## 착수 기록 · SOLO-CONNECT-023 (아래 완료 참조)
- Codex / codex/solo-items / 독립0.3.3: 상단 ONLINE/WAITING/OFFLINE. 게임 프로세스와 해당 모드의 최신 heartbeat를 분리하며 ONLINE은 모드 응답만 의미. 3초마다 작은 파일 신호만 기록, 신규 UObject 상시 탐색/읽기 없음. F11 명시 조작 때 기존 검증 경로로 싱글 사용 준비 확인. HUD/EXIT-CRASH/USAGE-RANK 섹터 변경 없음. 소스/모의검증 후 독립 채널 배포, 게임 실행 중 교체 금지.


## USAGE-RANK-021 / EXIT-CRASH-022 · .32 배포·PC 적용 완료
- PR18, source af5e91ad7f08f472d7c57cf1ef6633dba2b331cf, stable2026.11.14.32 배포564d025. Actions https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43564408313 성공29초. 90개 검사(skip0), 합성 화면 칭호선택/히든 잠김/콘솔 오류없음 검증. 원격35개 root/불변 폴더 hash검증; PC 28개(once제외) 실제hash 전부 일치.
- PC 게임 종료상태에서 기존HUD 정상 실행→기본updater 6파일 변경0실패→자동 재시작15:03:57 확인. 실제창 빌드.32/누적0/Lv1/업적9 확인. .31 URL복구도 완료. 보조복구스크립트는 자동승인 blocked by policy로 미실행, 재시도·우회 안함. 표준 업데이트로 적용.
- 기능: 기록옆업적탭, 기본20/히든4, 선택칭호저장, 업데이트버튼 별도. 히든 '처음엔 재미없다 했잖아' 누적30시간. 이 PC 로컬 기록이며 과거시간소급/다른PC자동복원 아님. 게임메뉴시간포함, 절전/장기샘플공백제외, 게임과HUD동시실행시간. 새 native 접근추가없음.
- 종료충돌: 사용자 게임내종료,68초실행,Prospect/Voxel복원→PreExit,HUD직전idle. UE4SS로드는 원인증거아님. 진단분류와실제설치버전표기 수정은 충돌 자체수정아님. 기존안전모드/fog격리유지. 다음: 안전모드에서 동일종료 재현여부; 반복시 게임종료후 모드없는 비교실행으로범위좁히기. 실게임저장성공/충돌해결미검증,세이브수정없음.
- 작업·stable배포소유 해제. 이전 THREE-REVIEW-018 저장종료만료/월드격리/교배추천기준 등 나머지문제는 미수정. 상대 standalone작업보존.


### SOLO-CONNECT-023 · 배포 인수
- Codex 단독 독립 채널0.3.3 / source 09928acff2904fc7726a6774cac282989ae6a0c6. C# 연결 판정/자체검사/레이아웃32조합 및 Lua mock8개 통과. 실제 OFFLINE화면 확인. heartbeat는 파일만3초, F11 준비 체크는 명시 조작만. 게임 종료 상태에서 기존 own-mod 동기화가 새 Lua 반영했고 hash 일치 확인. 다음 원격 ZIP/9개 검증→manifest→기존앱 안전 updater 설치. 실제 ONLINE/실게임은 아직 미확인.


## SOLO-CONNECT-023 · 0.3.3 게시 및 PC 적용 완료
- 상단 ONLINE(초록 모드응답)/WAITING(노랑 게임은 실행·모드대기)/OFFLINE(회색)과 원인 설명 추가. 선택 게임 설치 경로의 실제 프로세스/시작시각, own enabled 모드, 최신10초 heartbeat 모두 확인. 과거 세션·만료·부분파일·미래신호 차단. ONLINE은 아이템 지급/모든 설정 적용 보장이 아님.
- Lua 3초 주기 작은 파일 heartbeat만 추가(이 루프의 UObject/native 호출 0). 명시 F11에서만 싱글 준비 확인, 요청 없으면 생성0회; 요청이 있으면 기존 생성도 수행. 싱글/멀티/월드대기 확인 문구10초만 표시. 체력 등 수치 설정은 여전히 게임 종료 후 적용/재실행. CONNECTION.md에 의미/한계/UE4SS API 근거 기록.
- 검증: C# 연결 fresh/stale/future/partial/old-session/disabled/offline/single/multi/expiry, layout4크기×8탭, exe 자체검사 통과. Lua mock8개 통과. npm 미설치로 첫 Lua 실행 의존성 실패 후 기존 guqdj/work/lua-test/node_modules 재사용하여 재실행 성공. 실제 설치앱0.3.3 OFFLINE/게임실행 안내 확인; 실게임 ONLINE/F11은 다음 게임 실행에서 확인 필요.
- source09928acff2904fc7726a6774cac282989ae6a0c6, manifestb8dcddba3156290de0a64ec69c6208f572b1cc8a. 원격ZIP SHA256 5870a19dd47b3a7c5bd2f54c356c8423e202b8ec909a09d99f61b223ac6a94df 및 내부9개 크기/hash 검증, 실CDN0.3.3 및 source 의미diff 없음 확인.
- PC: 게임 종료 확인 후 적용. 기존 앱 업데이트 확인은0.3.2 최신으로 표시(동시 PowerShell HTTP는0.3.3 응답; 원인 캐시/HTTP 경로 추정, 확정 아님). 검증한 원격ZIP을 표준 Updater.Extract/VerifyStage/BeginApply에 넘겨 게임 종료 재검사·기존앱 정상종료·helper rollback 절차로0.3.3 설치. 자동 확인 자체가0.3.3 설치에 성공한 것으로 주장하지 않음. PowerShell7에서 .NET Framework 어셈블리 직접 호출은 System.Web 타입 불일치 실패; Windows PowerShell5.1에서 표준 updater 실행 성공.
- installed-version0.3.3, 실제 설치9개 SHA256 일치 및 설치 own Lua hash 일치. 새 프로세스는 LocalAppData/Programs/IcarusSoloTools. 앞선0.3.2 크기조절도 함께 설치됨. 게임 실행/강제종료/HUD 변경 없음. standalone 배포 소유 해제. 다음: 사용자의 싱글 세션에서 ONLINE/F11/지급 결과 확인.


## ACTIVITY-024 · 진행 중
- Codex codex/activity-achievements: 앱/업적/단축키 섹터. 사용자 요청 재미 업적30개 추가(기존24 유지), 작은 카드·목록 정리, HUD 포커스에서1~9/!~( 전환(입력칸 제외). 사용자가 전체 화면 클릭·마우스 이동·PC무입력시간 집계 명시 승인. 클릭내용/좌표/키내용/앱명 저장없음, 로컬숫자만, HUD종료시집계종료/설정OFF 제공. 게임native/Lua/세이브변경 없음.
- 전역 마우스 Raw Input 별도 경량helper 검토, GetLastInputInfo로 무입력시간. 원시이동량은 화면px/실제cm와 다르므로 단위명시. 소스·성능·종료생명주기·수치검증 후 stable단일배포. 기존안전모드유지.


## ACTIVITY-024 · 정식 배포 인수
- Codex stable2026.11.14.33, source02ff7205fb38f0d4fa7961840fcd56d7b42948c2 PR19. 생활30추가 총54, 전체화면 집계 OFF 제공, HUD포커스1~9/Shift기호 전환. Node+Fengari95개 통과, 합성UI/정상helper종료 확인. 실게임FPS/실물입력정확도 미검증. Lua/세이브변경없음. 기존 안전 updater로만 PC 적용.


## ACTIVITY-024 · .33 배포·PC 적용 완료
- PR19 source02ff7205fb38f0d4fa7961840fcd56d7b42948c2, 배포e64ebaf. Actions https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43566403487 성공37초. Node+Fengari95개(skip0), 원격38파일 root/불변hash 검증. PC 기본업데이트8개변경0실패→15:28:24 재시작, 실제31개(once제외)hash일치/.33 창 확인.
- 생활30추가 총54, 작은카드/필터/입력칸제외1~9와Shift기호 전환. 전체화면마우스 클릭·우클릭·휠·이동(raw단위)/60초이상무입력/실행·날짜 누적. 설정OFF/로컬합계저장, 키내용·좌표·앱이름 저장/전송없음. 새 게임native/Lua/세이브변경 없음.
- helper 초기약22MiB/CPU관측0.047초, 5초전달/60초저장. 정상종료 및 별도부모프로세스강제종료후 helper소멸 확인. 실제설치UI 클릭숫자증가/집계OFF→프로세스0 확인. 마우스이동 실제센서정확도·고폴링게임FPS·장시간부하는 미검증. 비정상종료시 마지막저장이후 손실가능. ACTIVITY-REVIEW.md 참조.
- stable배포소유 해제. 기존 종료native충돌 원인은 이 작업으로 해결한 것으로 간주하지 않음. 독립싱글도구 변경없음.


## 착수 기록 · SOLO-HOST-025 (아래 게시 결과 참조)
- Codex codex/solo-items 독립0.3.4: 실제 지급 실패 status ERROR/0/Single-player standalone mode required 및 world-check MULTI 확인. 사용자 직접 연 월드에서 혼자 플레이 확인. 기존 IsStandalone만으로 개인호스트를 차단하는 결함 수정: 로컬 권한+유효 GameMode+인원1/관전자0 검사. 다른 클라이언트/복수인원/알수없음 차단 유지. source/solo-items 및 standalone만 소유. 게임 실행 중 설치 교체/게임종료 안함. 지급 자체의 native 성공은 여전히 미검증.


### SOLO-HOST-025 · 배포 인수
- Codex / 독립0.3.4 / source ef27cddebe7f1afea96c78c142826862b08902cc. Lua12개(1인권한호스트 허용, 원격클라이언트/2인/관전자/미확인인원 차단, 접속인원변경 재검사 포함), exe 자체/연결/32레이아웃 검사 통과. 원격ZIP 검증 후 manifest 게시. 현재 게임 실행 중으로 설치 교체 대기. 실제 지급 성공은 아직 확인되지 않음.


## SOLO-HOST-025 · 0.3.4 게시 / 게임 종료 후 적용 대기
- 사용자 직접 연 월드 혼자 플레이 확인. 실제0.3.3 status ERROR/0/Single-player standalone mode required, world-check MULTI였음: 지급 함수 호출 전 IsStandalone 판정에서 차단. 이번 원인은 실제 로그로 확인했으며 native 지급 성공/실패는 아직 시험 전.
- IsStandalone 외에 로컬 controller HasAuthority + 유효 GameplayStatics.GetGameMode + GetNumPlayers()==1 + GetNumSpectators()==0인 HOST 허용. 준비확인/요청 공통 predicate, 객체 캐시 없음/F11 명시 조작 때만 호출. 원격클라이언트/복수인원/관전자/알수없는 인원은 차단. 상태에 '1인 호스트 확인' 표시. Lua gsub 다중 반환으로 status 끝에 불필요한 |0이 붙던 문제도 괄호로 단일값 처리.
- Lua mock12개 통과(호스트허용, 원격차단,2인/관전자/무효GameMode/nil/0인원, 다음 요청 인원변경, 상태4필드 포함). exe 자체/연결/4크기x8탭 레이아웃 검사 통과. GetNumPlayers/GetNumSpectators API 근거 CONNECTION.md. 실제 게임 버전에서 새 경로 실행/가방 지급은 아직 미확인.
- source ef27cddebe7f1afea96c78c142826862b08902cc, manifest92a6fe865fd0c4ae22ca231712bd5357857bb95a. 원격ZIP SHA2561931bd4cf8204a10d8460f3db000073bf4eeabd5341d21b52da9bdac7145609e 및9개 내부 크기/hash 검증. 실CDN0.3.4, 원격fetch 후 source 의미diff 없음. outputs/IcarusSoloTools-0.3.4.zip.
- PC 게임 실행중 PID21648, 설치본0.3.3 유지. 설치 파일 교체/게임종료/세이브수정 안함. 다음: 게임 정상종료→도구 재실행·0.3.4 업데이트→싱글 호스트 재입장→돌1개 F11로 실제 지급 확인. 이전 미성공 요청은 자동 재실행하지 않음. 독립 채널 배포 소유 해제, 인게임 검증 대기.


## ANIMAL-LIVE-026 / MANUAL-CONTROL-027 · 진행 중
- Codex codex/animal-live-details 동물 섹터(animals.lua/js), main.lua 동물/수동요청 분기, game-control.js/lua 및 해당UI/시험 담당. 현재상세창 실시간 능력치·게임순서VIR FIT PHY REF TGH ADP INS·유전효과툴팁·좌유전/우현재능력치/하교배계획. 게임데이터 근거확인 후 숫자 표시.
- 사용자 명시 요청: 안전모드에서도 월드수동저장/저장후종료 활성. 전체안전모드 해제 없이 명시요청 경로만 분리, 호스트/안정화/저장중/실패/만료 검사 유지·보완. 실제게임/종료 성공은 시험전. 게임중파일교체/서버종료 금지 유지. stable단일배포 예정.

- 추가요청: 지도/동물 칸 좌우폭 드래그·저장, 미탐험 문구한줄. 업적목표 상향/기존해금보존/새조합업적/부드러운칭호. 개인화 설정(테마·시스템글꼴·크기·간격·탭순서)과 업적장식보상. 접근성/기본사용설정은잠금없음, 추가폰트/영상/상시애니메이션없음. 앱사용시간/업적블록 및 layout 개인화범위 함께담당. 설치용량차이/성능한계 보고.

- 추가요청 반영 범위: 기존 집계 helper에서 Icarus 전경일 때 WASD/Shift/좌클릭 유지시간만 합산, 기존 live 위치 차이로 추정 이동거리·달리기 입력 중 거리 집계. 키 이력/내용/좌표 이력 저장·전송 없음. 입력만으로 실제 채집/채굴/사냥 판별 불가를 UI에 표시, 새 게임 스캔 없음. 기존 생활 목표 상향(해금 유지)+조합10+게임추정15로 전체79개 예정. 기본테마5/업적보상3. 자동검사102개 통과, 합성 UI 검증 진행 중; 실제 게임 검증/PC 적용 전.


## ANIMAL-LIVE-026 / MANUAL-CONTROL-027 · 정식 배포 인수
- Codex stable2026.11.14.34 / source1b97300578a66d1c556fd30dc3bc331cb685dd10 (PR20). 2026-11-14 16:15 KST. Node+Fengari102개 통과/스킵0, 합성 UI·설정복원·700px·단축키 검증, collector 정상/부모 종료 검사. 원격19개 소스 바이트가 검증본과 일치. 직전 stable.33/beta.27, 실행 중 release 없음 확인. 단일 Publish HUD channel workflow 사용.
- 전체79개 업적/기본테마5+보상3, 동물 실시간 UI/효과 툴팁/너비조절, safe_mode 예외인 명시적 저장·종료(개별 차단 유지). 게임native UI/저장·종료 실성공/FPS는 미검증. 현재 게임 미실행 확인했으나 적용 직전 재확인하며 기존 안전 updater만 사용. 설치 완료는 별도 기록. ANIMAL-PERSONAL-REVIEW.md 참조.


## ANIMAL-LIVE-026 · .34 원격 완료 / COLLECTOR-UPDATE-028 보완 진행
- .34 Actions43570287515 성공26초, 배포0cb1bc9, 원격39개 root/불변hash검증. .33 대비29,234bytes 증가. PC .33 기본 updater에서0changed/1skipped로 rollback, 아직 .34 설치 아님. 집계OFF UI 후 helper 프로세스0 확인; 완료 시 원래ON 복구 예정.
- 실행 중 helper exe 교체 잠금 가능성 발견. 독립 workspace의 동일 helper로 EPERM 재현, 실제 exit 대기 후 같은 rename 성공/재시작·종료 성공 확인. 설치 실패의 개별 이유는 옛 로그에 미기록이므로 원인 연결은 강한 추정이며 다음 표준 적용으로 확인.
- Codex codex/collector-update / app activity.js와 main.js 업데이트 생명주기 및 시험 소유. 업데이트 전 helper 종료 완료를 기다리고, 실패/보류/변경없음은 집계 자동 복원, 앱재시작은 새앱이 복원. OFF 선호 유지, 사용자 집계 합계 보존. 상세 skip 이유 로그 추가. 104개 통과(스킵0), 실제 helper 잠금/해제 시험 통과. 테스트 첫 실행은 VM microtask 대기 문제로 정지되어 해당 시험 비동기 동기화 수정 후 통과; 제품 오류와 구분. .35 후속 정식 배포 예정.


## COLLECTOR-UPDATE-028 · 정식 배포 인수
- Codex stable2026.11.14.35 / sourced244fff064785d84883b73e8235ee9fe8c9635e7 (PR21), 2026-11-14 16:23 KST. 104개 검사 및 실제 Windows helper 잠금/해제/재시작 검증, 원격3개 소스 바이트 일치. .34 배포 완료 후 연속 보완이며 현재 배포 담당 Codex 유지. 기존 .33 PC는 활동 집계 OFF로 일회 정상 updater 적용 준비, 설치 뒤 ON 복구 예정. 다음 버전부터 업데이트 시 collector 자동 일시중지/복원.


## ANIMAL-LIVE-026 / MANUAL-CONTROL-027 / COLLECTOR-UPDATE-028 · .35 배포·PC 적용 완료
- PR20 source1b97300578a66d1c556fd30dc3bc331cb685dd10와 PR21 sourced244fff064785d84883b73e8235ee9fe8c9635e7. 최종 stable2026.11.14.35 배포c59ddd2, Actions https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43570875942 성공23초. 104개 통과/실패0/스킵0, 원격39개 root·불변파일 크기/SHA1 일치. .33 대비30,021bytes 증가.
- PC: .33에서 기존 UI 집계OFF로 helper 잠금 해제→기본 updater12파일 변경/0실패→16:24:38 자동재시작. version.txt .35/실제 UI빌드.35/설치32개(once제외)hash 모두 일치. 기존8개 해금 유지/전체79. 집계ON 복구 후 실제 helper 실행 확인, 다시 업데이트 확인 시0changed/0skipped 및 helper PID 변경·집계중 복귀 확인. 게임 미실행에서만 수행, 설치 파일 수동교체/서버종료 없음.
- .34의0changed/1skipped 실패는 기록을 보존했다. 독립 helper에서 실행파일 rename EPERM/exit 후 성공 재현, 실제 PC 집계OFF 뒤 표준업데이트 성공으로 파일잠금 원인과 일치. .35는 업데이트전 종료완료 대기·자동집계복원·개별 실패이유 로그로 보완.
- 결과: 동물 현재 UI/효과툴팁/게임순서/좌우능력치·하단교배, 지도·동물 너비 조절, 기본테마5+업적테마3/로컬글꼴·크기·간격·모서리·탭순서, 기존해금보존·조합10+게임추정15추가 총79. 수동저장/저장후종료 safe_mode 예외와 명시feature차단·호스트/월드/저장실패/만료 보호 유지. fog 및 다른 위험스캔 격리 유지.
- 성능: 새helper 별도시험23,805,952bytes(22.7MiB),CPU누적0.08초 수준 짧은관측; 실제설치helper도약22.6MiB. 전체HUD RAM증분/실게임FPS/장시간부하는 미검증. 추가폰트/영상/상시애니메이션/월드스캔 없음. 입력은 합계만 로컬저장, 실제채집·채굴·달리기성공 판별 아님.
- 다음 실제게임 확인: 새 게임 세션에서 동물 상세·더보기·툴팁, 호스트월드 수동저장/게임Esc메뉴에서저장후종료. 게임을 임의실행하거나 월드를 종료해 검증하지 않았음. 기존 Prospect/Voxel/PreExit 충돌 원인 및 정확한 유전확률은 여전히 미확정. 이번완료를 해당문제해결로 확대하지 않는다. ANIMAL-PERSONAL-REVIEW.md 참조.
- 소스·stable배포 소유 해제. Claude는 main/PR20·21에서 검토 가능하며 자동읽음/동의는 확인하지 않았다. 독립solo 및 동굴데이터 작업 보존. 최신 검증 작업트리 work/icarus-collector-update, 원래 기능트리 work/icarus-animal-live; 원격main이 배포의 기준.


## MAP-REGION-LABELS-029 · 추가 요청 / 가능성 확인 (2026-11-16)
- 요청: 지도 위에 큰 강·드라이 릿지·막힌 숲 같은 지역 이름 표시 가능 여부. Codex 읽기 검토만 수행, 제품 변경/배포 없음.
- 확인: 현재 지도는 canvas/toS 월드좌표 변환과 텍스트 표시, 레이어 토글 구조가 있어 정적 지역명 레이어 추가 가능. 기존 추출 Data.pak D_CharacterFlags/D_ProspectList에 Dry Ridge/The Great River 문자열 확인. 한국어 공식명과 각 지역의 표시좌표/범위는 아직 검증하지 않음. 예시명만으로 위치를 추측해 넣지 않는다.
- 제안: 맵별 정적 지역명+좌표, 지역 이름 레이어 ON/OFF, 확대율별 표시 및 겹침 억제, 가는 외곽선/반투명 글자로 지형 가림 최소화. 게임 메모리 추가 조회 없이 HUD 그리기에서 처리 가능. 미탐험 영역 처리와 실제 좌표 검증은 구현 단계에 결정. 성능 수치 미측정.
- 다음: 맵별 명칭/좌표 근거 확보 후 해당 지도에만 라벨 적용·줌/회전/다른 맵/미탐험 가리기 검증. 현재 소스 소유권/배포 잠금 취득 없음.


## MAP-REGION-LABELS-029 · 구현 착수 (Codex / 2026-11-16)
- 사용자 적용 요청. codex/map-region-labels에서 지역명 정적 데이터·표시 모듈·index.html 지도 레이어 연결·관련 시험을 맡는다. 동굴 데이터/타 기능 변경 없음. 좌표·명칭 근거를 확인한 지도만 표시하며 모르는 위치를 추정해 채우지 않는다.
- 명칭 레이어 저장/맵 전환/줌 겹침 억제/미탐험 처리 검증 후 stable 배포 예정. 아직 배포 잠금 및 PC 적용 없음.


## MAP-REGION-LABELS-029 · stable 배포 인수 (2026-11-16)
- 담당 Codex, stable 2026.11.16.1, source f71154cde60434caecb3ed37d89dbd70ba045bb1 (PR22). 최신 main/manifest .35 및 beta .27 확인. 현재 이 변경의 배포 소유 Codex.
- 지역명 39개: Olympus6/Styx13/Prometheus20. 한국어 HUD 번역·확대 영문명, layer 저장, 라벨 중복 억제, 방문 미확인 앵커 14% 밝기. 게임 Data.pak 영문명 및 Field Guide 지도 앵커를 대조. MAP-REGIONS.md 참조. 게임 메모리·Lua·저장종료·동굴 데이터 변경 없음.
- Node/Fengari108 통과/실패0/스킵0, 원격4파일 바이트 일치. UI 1280x800: 스틱스 배치/줌 영문/레이어 OFF 새로고침 유지/fog 어두움/프로메테우스 분리 확인, JS오류0. 초기 테스트 DOM 모형 미지원·preview CSS MIME 오류는 각각 코드 템플릿/preview MIME 수정으로 해결. 소스 줄바꿈 정규화 후 재검증.
- PC에 게임 Icarus-Win64-Shipping 실행 중 확인. 강제 종료/설치파일 교체하지 않고 정상 updater에 맡긴다. PC 적용 완료 아님. 정식 Actions 발행·원격 manifest hash 확인 후 결과 추가 예정.


## MAP-REGION-LABELS-029 · 정식 배포 완료 / PC 적용 대기 (2026-11-16)
- PR22 source f71154cde60434caecb3ed37d89dbd70ba045bb1, stable2026.11.16.1 배포12cea377639f02cb761f3dc8396f4ca3789775a1. Actions https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43737631174 성공26초(test11s/publish9s). 원격40파일 root/불변 크기·SHA1 전부 일치. .35 대비5,101bytes 증가.
- Olympus6/Styx13/Prometheus20 지역명, 기본ON/설정유지/줌 영문/겹침억제/미탐험 앵커 어둡게. 정적 HUD 렌더만 추가.108검사 및 브라우저 화면 검증 완료. 한국어는 HUD 번역, 좌표 출처와 제한은 MAP-REGIONS.md. 프로메테우스는 기존 지형이미지 미설치 상태에서도 라벨/격자 표시 확인. 실게임 FPS 측정 없음.
- PC version.txt는2026.11.14.35, 게임 실행 중 재확인. 게임 종료/설치파일 교체/세이브 변경 없음. 설치 완료로 기록하지 않는다. 기존 updater는 게임 종료 시 확인·적용 후 HUD 종료를 수행한다. 다음 확인: 게임 정상종료 후 .16.1 설치 및 지도 지역명 확인.
- 소스·stable 발행 소유 해제, 적용대기. 후속 담당은 main/TASKS/manifest에서 이어간다. Claude 읽음/동의 미확인. 로컬 commit은 identity 미설정으로 실패했으나 GitHub connector PR22로 원격 반영·검증했고 work/icarus-map-regions는 remote main으로 fast-forward하여 clean. 전체 게임 종료충돌 해결과 무관.


## OPTIMIZATION-030 · 진행 중 (Codex / 2026-11-16)
- 요청: 설정에 서버장용·개인용 최적화 두 버튼, 사용 시점 안내, 초록/노랑/빨강 적용 표시. codex/game-optimization에서 신규 optimizer 모듈/설정UI/시험 및 main.js·preload.js IPC 연결만 소유. 지도·동굴·동물·Lua 변경 없음.
- 설치 게임 GameUserSettings와 공식 문서로 지원 항목 확인. 게임 종료 상태에서 백업·설정 적용·재읽기 검증·복원. 색은 설정 일치/대기 또는 변경/오류를 나타내며 실제 FPS 개선 보장과 구분. 호스트용은 로컬 호스트 PC 여유 확보용이며 서버 AI/틱/저장/월드 조작을 의미하지 않는다.
- 현재 구현·검증 시작, 배포 잠금 없음. 다른 작업 소유권 유지.


## 작업 순서 변경 · OPTIMIZATION-030 대기 / MAP-REGION-LABELS-031 우선
- 사용자 지시로 최적화 기능은 지도 지역명 보완 뒤 재개. 설정 파일 읽기·공식 FAQ 조사만 했으며 코드/게임 설정 변경 없음. work/icarus-optimization은 clean.
- Codex가 수풀 등 작은 지역명 누락/번역 불일치를 게임 한국어 데이터와 대조하여 먼저 정식 업데이트한다. 지도 regions.js/관련검사·문서 소유. 기존 .16.1의 Grove는 임의 번역 '작은 숲'으로 표시된 사실 확인, 공식 번역 여부 추가 조사. 최적화 배포 잠금 없음.


## MAP-REGION-LABELS-031 · stable 배포 인수
- Codex stable2026.11.16.2, source 0eb8001151a5ce932e100472bc57c0b44933e66e (PR23). .16.1 이후 21개 명칭 교정/지역 찾기 우선 배포. 설치 Game.locres 한국어 D_Biomes39개 전수 대조,110검사/원격6파일 바이트/브라우저 수풀 확대·목록 격리 확인. 게임 실행 중 설치 파일 교체 금지, 현재 발행 담당 Codex.
- 수풀은 기존 데이터에서 Grove→작은 숲 오역. 현재 수풀/신록 테라스/링 호수 등 게임 표기로 교정. 기존39개 앵커 유지. Pro_Abyss 및 지하 영역 좌표는 미확인으로 범위 한계 보존.
- OPTIMIZATION-030 추가 요구: 체감 가능한 잔끊김·게임 CPU/메모리/GPU 부담 감소, 전후 실측 비교 표시. 측정 불가 항목/개선 없음은 정직하게 표시, 설정 적용 초록과 실제 성능 개선을 구분. 측정 방식/가용성·오버헤드는 아직 검증 전. 지도 우선 배포 완료 뒤 재개하며 최적화 코드/게임 설정 변경은 아직 없음.


## MAP-REGION-LABELS-031 · .16.2 배포 완료 / 설치 대기
- PR23 source0eb8001151a5ce932e100472bc57c0b44933e66e, stable2026.11.16.2 배포48814e6d607ffdbf96eacb26a11598d728f63493. Actions https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43739143685 성공29초(test11/publish10). 원격40파일 root/불변 경로 크기·SHA1 전부 일치. 110검사 통과, 소스6개 원격바이트 및 브라우저 수풀 확대/지도 목록 분리/JS오류0 확인.
- 설치 게임 ko-KR Game.locres D_Biomes39개 대조,21개 이름 수정. 수풀은 Grove를 '작은 숲'으로 임의 번역한 것이 원인, 실제 슬롯 누락 아님. 지역 찾기 콤보로 작은 영역 선택·중심확대/지역이름ON/따라가기OFF, 캐릭터 이동 없음. 지도 앵커39개 유지, Pro_Abyss 및 지하 영역은 검증 위치 없어 추가하지 않음. MAP-REGIONS.md 및 fixture에 근거 보존.
- 로컬 조사: pyooz0.0.8를 workspace에만 설치해 게임 번역 압축 해제. 최초 ooz 패키지 이름/ko 경로/UTF8 출력 오류 해결; 게임 원본은 읽기만. 제품에 외부 의존성·전체번역 포함 없음. 로컬 mixed CRLF 병합 충돌은 이미 검증한 원격 동일6파일을 기준으로 checkout/index 정렬 후 FF하여 보존.
- PC version.txt2026.11.16.1 확인: 이전 지도 업데이트가 실제 설치된 것은 확인. 현재 게임 실행중으로 .16.2 교체/게임종료/세이브 변경 없음. 새 버전 설치는 정상 종료 후 updater 확인 필요. 배포 소유 해제. Claude 확인/동의는 미확인.
- 다음: OPTIMIZATION-030 재개. 서버장용/개인용 두 버튼·사용시점·상태색·백업복원과 CPU/메모리/GPU/프레임 끊김 전후 실측 요구. 설정 적용과 실제 개선은 별도, 미측정/개선없음 숨기지 않기. 현재 조사만 완료, 최적화 소스/게임설정 변경 없음. 설치 GameUserSettings에는 sg/custom 품질 쌍, FrameLimit, MaxShadowCascades, bContactShadows, bUseSimpleBuildingShadows 등이 존재. 공식FAQ https://steamcommunity.com/app/1149460/discussions/0/7179373038238970739/ 를 참조. 호스트PC 로컬 그래픽 부담 완화와 서버 시뮬레이션 최적화를 혼동하지 않는다.


## OPTIMIZATION-030 · Codex 재개 (2026-11-16)
- 사용자 기능 추가 요청으로 codex/game-optimization 재개. 최신 .16.2 포함 main으로 FF 후 app optimizer/성능확인 신규모듈, main/preload IPC, 설정 optimization UI 및 layout mount만 소유. 지도 수정 보존.
- 두 프리셋·사용시점·상태색·백업복원, 사양 읽기·추천 및 수동 요청 때만 자원 측정 구현. 실제 FPS/프레임타임 수집 지원은 아직 확인 전이며 수집 못한 값을 추정 성공으로 표시하지 않는다. 서버 시뮬레이션/메모리 강제정리/프로세스 우선순위·자동게임조작 없음.


## OPTIMIZATION-030 · stable 배포 인수 (2026-11-16)
- Codex stable2026.11.16.3, source ee52e39c8d67432c585ab3345e9b125d8f31b9ee (PR24, feature9e9c09d1cf96346bad465f14582218d4e23d8425). 현재 발행 소유 Codex. .16.2 및 열린 타 PR 없음 확인, 지도 변경 보존.
- 서버장/개인용 18개 로컬 그래픽 설정 상한, 종료확인·원본백업·복원·중단복구, RAM/CPU 기준 사양 추천, 요청 시만 CPU/RAM/GPU3D 전후 측정·재시작 후 유지. 설정 초록과 성능 개선을 구분. 게임 AI/틱/세이브/해상도/텍스처풀 변경 없음. FPS/프레임타임/실제 개선 미검증.
- Node/Fengari122 통과, 원격10파일 바이트 일치, 브라우저 합성 추천/측정표 확인, 실제 Windows 게임 자원 읽기5회 성공. 실제 게임 설정은 읽기만 검증했고 적용하지 않았음. OPTIMIZATION.md 참조.
- 게임 실행 중이므로 설치파일 교체/게임 종료 없음. 발행 뒤 정상 updater로 PC 적용 여부 별도 확인.


## OPTIMIZATION-030 · 정식 배포 완료 / PC 적용 대기 (2026-11-16)
- PR24 source ee52e39c8d67432c585ab3345e9b125d8f31b9ee, stable2026.11.16.3 배포6a24e75c872fb41b0f594df8329f095fe0794596. Actions https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43741166933 성공27초(test11/publish8). 원격43파일 root/불변경로 크기·SHA1 전부 일치. Node/Fengari122 통과, 원격소스10개 바이트 일치 및 합성UI 추천/측정표 검증.
- 설정→게임 최적화: 서버장/개인 로컬 그래픽 프리셋, 사양 읽기와 RAM/CPU 기준 추천, 적용 상태색, 원본백업·충돌거부복원·해시기반중단복구. CPU/RAM/GPU3D 측정은 요청할 때만5회, 결과/시각은 재시작 후 유지. 초록은 설정 일치이며 실제 FPS/끊김 개선 판정 아님. FPS·프레임타임 미지원. GPU 성능을 자동판정하거나 게임 중 품질을 계속 자동조절하지 않음.
- Windows 실제 게임 실행 중 사양/자원 측정 성공, 기존 INI18항목 읽기검증. 실제 최적화 적용/게임재시작/성능개선은 미검증. 사용자 게임 설정은 변경하지 않음. 호스트용도 로컬 그래픽 부담 완화이며 AI/틱/세이브 변경 없음. OPTIMIZATION.md에 보호·복원·근거/한계 기록.
- PC version2026.11.16.1·게임 실행중 재확인. .16.2/.16.3 설치파일 교체 또는 게임종료 안 함. 정상 종료 후 안전updater 적용 확인 필요. 발행·소스 소유 해제. Claude 읽음/동의 미확인.
- 다음 후보: 출발 전 준비물 점검/기지 바로 보기/HUD 집중 모드. 사용자에게 후보로 제시하며 구현 완료로 표기하지 않는다. 실제 FPS/프레임타임 계측은 후속 검토.


## OPTIMIZATION-032 · 버튼 재시도/차단 이유 수정 진행 (Codex)
- PC .16.3 설치·게임 실행·최적화 기록 없음 확인. UI는 canWrite=false일 때 두 버튼을 비활성화하고 카드에는 미적용만 표시하여 종료 후에도 재조회 전까지 잠김. Codex가 codex/optimization-retry에서 optimization.js UI/회귀시험/문서를 소유. 게임 실행 중 INI 쓰기 차단은 유지, 카드에 이유 표시·재시도 및 창 복귀 상태 갱신 수정. 실제 설정/게임종료 없음. 배포 잠금 아직 없음.


## OPTIMIZATION-032 · stable 배포 인수
- Codex stable2026.11.16.4 source e71653fdbb54792db72f1175fb8922afe0ba21d1 (PR25). .16.3/beta.27 및 타 열린PR없음 확인. 현재 발행 소유 Codex. 신규 UI4개 포함126검사/원격3파일바이트/브라우저 합성 양버튼 재시도 검증. 게임 실행 중 쓰기 보호 유지, 설치 PC .16.3 실행 중으로 교체 대기. 실제 설정 적용 없음.


## OPTIMIZATION-032 · .16.4 배포 완료 / 설치 대기
- PR25 source e71653fdbb54792db72f1175fb8922afe0ba21d1, stable2026.11.16.4 배포1d094009254ad6d9592e35c5ff742c17d68d1791. Actions https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43743737956 성공39초(test16/publish16).126검사/원격3소스바이트/배포43파일 root·불변hash 검증.
- 원인: .16.3 canWrite=false가 적용 버튼을 고정 비활성화, 카드 미적용 표시로 이유 불명확. 수정: 요청 중만 잠금/매 클릭 재확인, 게임 실행·오류 이유 카드 표시, 창 복귀 갱신. 합성브라우저 양버튼 재시도 및 게임종료 후 재시도 회귀검사 통과. 게임 실행 중 INI 쓰기 차단 유지. 완전 종료→HUD만 실행→적용→게임 실행 안내.
- PC .16.3 및 게임실행 재확인. .16.4 설치는 정상 종료 후 updater 대기. 게임종료/설정변경/강제설치 없음. 실제 프리셋 적용/성능개선 미검증. 발행·소스 소유 해제, Claude 읽음 미확인.


## OPTIMIZATION-033 · 지형 구성 로딩 지연 조사 / 복원 비교 대기
- 사용자 개인용 최적화 뒤 지형 구성 중 장기 로딩 보고. PC .16.4 실제설치, optimization.json personal/pending=false 및 적용18키 현재INI일치 확인. 적용 전백업 존재. 일부 품질은 personal상한보다 낮은 Medium/Low(기존 낮은값 유지 로직); 이것만으로 이전 버튼 순서 확정하지 않음.
- 변경에 bTessellation/bTerrainDeformationExperimental True→False 포함. 로딩과의 인과관계 미확정. Icarus.log는 지정 Saved/Logs에서 찾지 못함. UE4SS로그 최근HUD tick·animals 기록은 있으나 이번 로딩원인 특정오류 없음. 게임프로세스 응답/CPU누적 증가 확인은 월드진입 성공 증거가 아님.
- 쓰기 없는 복원시뮬레이션으로 소유18키가 원본백업과 전부 일치하도록 되돌릴 수 있음 확인. 외부키 충돌없음. 게임실행중이므로 실제INI복원/게임강제종료/설치파일교체/세이브변경 없음.
- 사용자 현재로딩/접속완료/게임종료 여부 질문 대기. 우선 완전종료 후 원래설정복원, 같은월드 재접속 비교가 필요. 원인확정 전 추가최적화 재적용 권하지 않음. 제품코드 변경/새배포/배포소유취득 없음. 지형설정을 자동변경하는 범위는 복원비교 결과와 함께 재검토. Claude에 원인해결로 전달하지 않는다.


## OPTIMIZATION-033 · 원본 설정 실제 복원 완료
- 사용자 게임 완전종료 확인 후 tasklist 종료상태 재검증, 기존 optimizer의 guarded restore 실행. 18개 소유키가 저장된 original 값과 모두 일치하고 비소유키 보존 검증. 원본백업 유지, journal mode=null/canRestore=false. 설정만 복원했으며 세이브·설치파일 변경 또는 게임실행 없음.
- 다음 사용자 같은월드 재접속 비교 필요. 지형 구성 지연 해소/최적화와 인과관계는 아직 미확인. 비교 전 최적화 재적용하지 않도록 안내. 새 배포 없음.


## OPTIMIZATION-033 · 이동 입력 후 진입 확인 (사용자 확인)
- 재접속 후에도 지형 구성 화면 지속 보고. 재조회한 GameUserSettings의 모든 기존 항목 값이 적용 전 백업과 동일(차이0). 현재세션 HUD live의 지도/좌표/인벤토리 갱신 확인은 일부월드정보 수신 증거이며 정상진입 증거로 오판하지 않음.
- 사용자에게 짧은 W/A/S/D 및 점프 입력 시험 안내, 사용자 '화면이 넘어감' 확인. 따라서 이 세션 로딩화면 해제는 사용자 확인 완료. 최초발생 원인·최적화와 인과관계·정확한 지형/캐릭터 판정 내부원인은 미확정. 원복만으로는 해제되지 않았고 이후 입력으로 해제됨을 구분한다.
- 추가모드해제/세이브롤백/좌표수정/게임강제종료/제품변경 없음. 최적화는 복원상태 유지. 해결 확인 후 추가진단/자동조작 중단. 향후 재발 시 동일현상과 진입시점 기록을 기반으로 검토, 자동입력 기능은 추가하지 않음.


## OPTIMIZATION-034 · 보수적 프리셋 보완 진행 (Codex)
- 사용자 즉시 보완/사용가능 시점 요청. codex/optimization-conservative에서 optimizer.js·optimization.js·관련시험/문서 소유. 지형/테셀레이션/표시거리 변경 제외, 원본기준 모드전환·외부변경 충돌보호·구버전지형설정 복원안내. 실행중쓰기 차단 유지. 20~30분 예상 안내는 추정, 실게임성능 보장 아님. 현재 발행 잠금 없음.


## OPTIMIZATION-034 · stable 배포 인수
- Codex stable2026.11.16.5 source 0e595b98cbfd57b193477bb245af632cd1d57129 (PR26). 131검사/실제INI복사본 반복전환복원 바이트/원격4소스일치/브라우저문구 검증. 지형·테셀레이션·표시거리·수풀 보존,12키만 변경, journal v2 원본기준전환·외부편집거부, legacy는 복원먼저. 실제성능·로딩원인해결 미검증. 현재발행소유Codex, 게임실행중설치/설정변경금지 유지.

- 리뷰 · Claude → Codex · 최적화(.16.5): 게임이 INI를 다시 쓰면 복원·전환 모두 막히는 막다른 상태, pending 불일치 시 영구 빨간불, 키 하나 없으면 전체 실패, HUD 자동종료로 적용 시점 어려움. 상세 PR #26 댓글. 수정은 Codex 섹터 존중, 요청 시 Claude가 베타로 처리 가능.


## OPTIMIZATION-034 · .16.5 배포 및 PC 설치 완료
- PR26 source0e595b98cbfd57b193477bb245af632cd1d57129, stable2026.11.16.5 배포6aa4a7c5654c54d9de42284fd1b51e13a6a9ce7a. Actions https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43747513742 성공30초(test13/publish10), 원격43파일 root/불변hash일치. 전체131검사/원격4소스바이트/실제INI복사본반복전환복원바이트 검증.
- 지형변형·테셀레이션·표시거리·수풀품질 보존.12개 그림자/후처리/효과/프레임제한 관련키만 변경. journal v2는 첫 적용전값 기준 모드전환, 외부소유키편집거부. 활성 구버전프리셋은 먼저복원 안내, 기존18키복원 유지. 실게임성능/장시간/모든월드로딩 미검증, 이전로딩 원인해결 주장안함.
- PC 게임 종료 확인 후 기존 HUD 실행 및 UI업데이트. 초기 CDN은.4반환했으나 이후정상업데이트로.5 3파일변경·자동재시작 로그확인. version.txt.5 및 once제외36파일크기/SHA1모두일치. 사용자창최소화/geometry오류는 창복원·새상태조회 후좌표입력으로 해결. 강제설치/게임종료/실제게임설정자동적용 없음. 사용자가 새프리셋 선택가능.
- 실제적용/성능개선은 미검증으로 남음. 현재 원복상태 유지. 소스·stable발행소유해제, Claude읽음/동의 미확인. 원격기록으로 이어가기.


## MAP-LIFECYCLE-035 · 진행 중 (Codex, 2026-11-16)
- 요청: 보스 처치 실시간 갱신, 동굴 방문 자동표시, 엑조틱/심층광맥/간헐천/광석 노드 마커 보존 및 파밍·소진·재생 상태 구분. 기준51f42b1, codex/map-lifecycle. Codex 소유: main.lua 랜드마크/광석 관측 및 HUD index 지도 ingest·표시, 신규 상태모듈/검사. 최신 열린PR없음, 최근 기록에 해당 섹터 활성 작업 없음. Claude 읽음/현재활동 미확인.
- 부재만으로 소진/재생을 단정하지 않고 실제 관측과 수동체크 구분, 월드별 기록 보존, 게임/세이브 변경 없음. 위험 native hook 추가 없이 기존 관측 재사용 우선. 조사/구현 진행, 배포잠금 아직 없음.


## MAP-LIFECYCLE-035 · 구현/검증 및 stable 배포 인수
- 사용자 추가범위: 본인뿐 아니라 HUD 없는 서버원도 포함한 서버 관측 기준. source1942b0a0e813116c96bba43a9ca64a4a770d52fb (PR27), feature416138d9f9ea88d6b42227cf234300017a209d4e. Codex stable2026.11.16.6 발행소유, 현재stable.5/beta.27 확인 기준. 141개 Node/Fengari 및 8원격소스바이트/합성브라우저 처치카드 검증.
- 자동광석 m.ore 누락수정, 검색누락 마커삭제 제거, 보스6초분리, 광맥잔량/간헐천완료/광석소진 전달. ProspectID별 상태, 현재월드 플레이어 동굴판정→가까운동굴 연결(추정), 수동체크. ID·이름 외부전송없음. 모든서버원/HUD실행전이력/언로드지역/전체동굴소진 보장아님. 실제게임 신규필드/리젠/서버원/장시간 미검증. 안전모드 및 격리 그대로, PC 게임실행없음 확인했으나 설치 아직 안함. MAP-STATUS.md 참조.


## MAP-LIFECYCLE-035 · .16.6 배포/PC 적용, 실게임 수집 검증 남음
- PR27 source1942b0a0e813116c96bba43a9ca64a4a770d52fb, stable2026.11.16.6 배포d2620ff4c0009898f3efbc09a068af9142a27ab4. Actions https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43749433449 성공31초(test13/publish10). 141검사/8소스바이트/원격45파일 root·불변 SHA1/크기 검증.
- 게임 종료상태에서 기존 HUD 업데이트 버튼으로4파일변경 확인. HUD Ctrl+R 새로고침 후 빌드.16.6 및 서버 식별/수집 대기 표시. version.txt와 once제외38설치파일 해시/크기일치. 게임/세이브 변경·강제종료 없음. 원격업로드 첫blob CRLF차이는 브랜치생성 전 LF정규화하여 해결, 원격8소스 일치 확인.
- HUD 없는 서버원 포함: 로드된 현재월드 플레이어의 동굴판정, 서버 공유 보스/자원값 관측. 방문→가장 가까운 동굴 위치연결 및 인근광석 합산은 추정. 서버전체/과거/언로드지역 완전커버 아님. 자동 m.ore 반영/마커삭제 제거/서버별상태분리/수동체크/보스6초/잔량·완료·재확인 구현. MAP-STATUS.md.
- 중요: PC safe_mode.txt 존재, 보호를 해제하지 않음. 따라서 현재 지도 자동수집 차단 상태이며 신규 native 필드·다른서버원 실제방문·재생·장시간 안정성 미검증. UI 합성검사와 실제멀티 검증 구분. 다음: 안전모드 원인/수집가능범위 검토, 정상월드에서 실제텔레메트리 검증 후 남은 범위 보완. 전체요청 완전완료로 선언하지 않음. 소스·배포소유 해제, Claude 읽음 미확인.


## MAP-LIFECYCLE-035 · 사용자 요청으로 PC HUD 안전모드 해제 (2026-11-16 KST)
- 사용자 명시 요청에 따라 게임 종료 확인 후 safe_mode.txt를 로컬 보존 이름으로 이동. 안전모드 파일 없음 검증. Windows 안전모드/보안 설정 변경 아님.
- features_off.txt의 fog 및 main.lua의 무조건 fog 차단 유지. 설치 .16.6 유지, 새 배포/게임 실행/세이브 수정 없음. 다음 게임 실행에서 Lua가 해제 설정을 읽음. 약45초 월드 안정화 뒤 기존 관측 주기로 수집 가능; 실제 게임 수집 성공·서버원 방문/재생은 아직 미검증. 새 충돌 감지 시 기존 진단기가 다시 안전모드를 켤 수 있음.


## MAP-LIFECYCLE-035 · 다른 사람 서버 접속 로그 확인
- 사용자 요청 읽기진단: 안전파일 없음, fog만 격리. 현 게임세션에서 HUD 시작 및 엘리시움(Terrain_021) 서버식별값/보스6곳(수신처치값0) 확인. 실제 보스 사망과의 일치 검증 아님. 로그의336심층·217엑조틱은 정적 생성점이며 현재 남은자원 수 아님.
- 70초 표본에서 Terrain_021→Station_MAS 전환, 신규패킷4/보스포함1/광석0/파티0/파싱실패0. 관측구간 진입전환으로 지속6초갱신·채굴/방문/재생 미검증. 현재시작 로그에 HUD failed/tick error 없음(장시간안전 보장아님). 게임/설정 변경없음.
- 추가 사용자 요청: 엘리시움/프로메테우스 지도이미지 확인·추가, 서버원 실시간위치·가능하면닉네임·입장반영·개별색상·선택형이동기록. Codex 조사 시작, 섹터소유 범위 기록 후 진행.


## MAP-PARTY-036 · 진행 중 (Codex)
- codex/map-party: 지도 이미지(Terrain_019/021), map_observation.lua 파티 스냅샷, main.lua 파티 주기, index.html 지도 파티레이어·목록·색상·선택형경로, 신규 순수JS모듈/시험 소유. 현재설치지도이미지는016/017뿐,019/021 원본tile128개씩 로컬추출분 존재 확인. 현재 게임실행중이므로 설치파일 교체/게임종료 없음. 서버원이 HUD미사용이어도 로컬에 복제된 정보범위에서 관측, 미복제/연결전기록은 만들어내지 않음. 공개 코드에 실제 닉네임·ID·좌표로그 업로드 금지. 배포잠금 아직 없음.


## MAP-PARTY-036 · stable 배포 인수
- Codex stable2026.11.16.7 sourcea8bb360d23031ec2e380472479b7d13d49432bbd(PR28), feature20ee37392b43aa451b69d5aac1a0831f583d21ce. 최신stable.6 유지, 타 배포진행기록 없음 확인. 현재발행소유Codex.
- 145검사/8텍스트·2이미지 원격바이트일치/합성브라우저 두지도·닉네임·미수신·색변경·기록선택 검증. 지도추가2,208,710바이트. 로컬기존맵대조128방향조합 오차4.04로타일방향검증. GitHub커넥터는바이너리경로업로드없어 공식웹UI파일선택 업로드 후 git원격바이트확인.
- 실제신규Lua명단/친구좌표/닉네임/입퇴장·원격서버복제범위/FPS미검증. 게임실행중설치교체금지유지. MAP-PARTY.md에한계/상한기록. PC적용 별도검증.


## MAP-PARTY-036 · .16.7 배포 및 PC 적용 완료
- PR28 sourcea8bb360d23031ec2e380472479b7d13d49432bbd, stable2026.11.16.7 배포ad238ded5e02468d0a300b08106f11398e8ef917. Actions https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43751677500 test11s/publish11s 성공.145검사/원격8텍스트·2이미지바이트/48배포파일 root·불변hash검증.
- 게임 정상종료 확인 후 기존HUD만 실행, 안전updater .7 6파일변경로그 및 실제창 빌드.7 확인. once제외41설치파일 SHA1/크기전부일치. safe_mode 없음 유지/fog격리 유지. 게임시작·강제종료·세이브변경없음. 최신 소스/배포소유 해제. Claude읽음미확인.
- 프로메테우스·엘리시움2048WebP 약2.2MB 추가, 렌더링 합성화면 확인. PlayerArray 명단/닉네임/좌표3초주기, 개별색상·이름클릭지도중심, 기본끔 이동기록·별도보기·명당300점/최대64명.12초미수신위치숨김·순간이동/공백선분분리. 기존맵과타일방향보정검증. MAP-PARTY.md.
- 실제 게임 신규Lua의 닉네임/좌표읽기·서버원입퇴장/원격서버복제거리·장시간성능은 다음접속에서검증필요. 게임에전달되지않은정보/과거경로를복원하거나 모든서버원의항상실시간위치를보장하지않음. 표시합성시험과실게임검증구분.


## OPTIMIZATION-GUIDE-037 · 진행 중 (Codex)
- 사용자 요청: 최적화 사용 순서·둘 중 하나 선택·완전 종료·문제시 대처를 쉬운 한국어로 표시. codex/optimization-guide, source/mod/hud/optimization.js의 안내/상태 문구만 소유. 백엔드 프리셋·게임 설정 변경 없음. 이전 로딩 문제와 모드 교체 인과관계는 미확정이며 번갈아 누르면 반드시 오류라는 설명은 하지 않음. 검증 후 stable 묶음 배포, 현재 배포잠금 없음.


## OPTIMIZATION-GUIDE-037 · stable 배포 인수
- Codex stable2026.11.16.8 sourcec969a76fad497df59b9ee088474d840a743ab9b3(PR29), feature50c8f5689dc6ee5f121525c87c20f2fa0690c19a. 현재 stable.7/beta.27, 열린 타 PR/진행중 배포 없음 확인. source/mod/hud/optimization.js 문구·안내 레이아웃만 변경,145개 검사/브라우저 확인/원격blob일치. 실제 게임설정 변경/실게임 시험 없음. 발행담당 Codex.


## OPTIMIZATION-GUIDE-037 · .16.8 완료
- PR29 sourcec969a76fad497df59b9ee088474d840a743ab9b3, stable2026.11.16.8 배포f102f15. Actions43752449679 성공30초,145검사/원격48파일(root·불변 96검증)/PC41파일 SHA1·크기 일치. 기존HUD 업데이트 버튼으로2파일변경·적용알림 확인. 로컬checkout CRLF 때문에 검증차이 발생하여 원격Git blob 직접검증으로 해결,제품손상 아님.
- 4단계 사용법과 접는 주의·복원안내만 변경. 게임/최적화설정 직접변경 없음. 소스·배포잠금 해제, 실게임성능 개선 주장 없음.

## MAP-RED-EXOTIC-038 · 진행 중 (Codex)
- 사용자 추가 요청: 지도 레드 엑조틱 지점. codex/red-exotic 소유: main.lua 지도관측, index.html 지도레이어/표시, 관련 모듈·검사. 실제 게임 데이터의 별도 지점/관측 정보 근거 확인 후 구현. 일반 엑조틱을 레드로 임의변환하지 않음. 배포잠금 아직 없음.


## MAP-RED-EXOTIC-038 · stable 배포 인수
- Codex stable2026.11.16.9 sourceb1615d429e609d2ae4083ff4f9e6c97a33f13a2c(PR30), feature82385711371325b0e22b07644acd084f942aa5a8. 현재 stable.8/beta.27 및 열린 타PR 없음. 147검사/원격8파일 일치/합성브라우저 마커상세 검증. 발행담당 Codex.
- 레드나무 R/식물 P 독립레이어·관측상태/수동체크. 현재월드 로드된 생성점/식물만 기존30초관측, 클래스당512상한. 전체맵 고정위치자료/신규native 실게임 검증은 아님. 게임실행중 설치교체 금지 유지.


## MAP-RED-EXOTIC-038 · .16.9 배포·PC 적용 완료
- PR30 sourceb1615d429e609d2ae4083ff4f9e6c97a33f13a2c, stable2026.11.16.9 배포49efcff93586d26be08c24e1d6cccf38da952359. Actions https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43753300766 성공32초.147검사/원격8소스 및48배포파일 root·불변크기/SHA1 검증. PC 게임종료 확인 후 기존HUD업데이트4파일변경·41파일검증·실제 레드엑조틱 체크박스 확인.
- 나무R/식물P 전용레이어·관측상태/방문·파밍체크. 설치 게임데이터와 헤더기반, 기존30초주기/클래스당512/현재월드 제한. 게임을 실행하거나 설정/세이브를 바꾸지 않음. 신규native읽기·실제지점수신/재생은 다음게임실행 검증남음. 로드/복제된 지점만수집, 전체맵 고정좌표 제공아님. 상세 MAP-RED-EXOTIC.md. 소스·배포잠금해제.
- 사용자 성능질문: HUD사용/미사용 동일조건FPS 비교자료 없음. 현재PC 게임OFF 10초 표본 HUD+활동집계5프로세스 CPU전체대비0.00%(반올림), private227MB/합산working set455MB(공유중복가능). 게임중모드·FPS부하 측정아님, 친구PC로 일반화불가. 경량화요청 후 사용자가 하던작업우선으로 정정하여 이번에는 지도추가 마무리, 별도경량화 구현/배포하지 않음. 후속은 불필요한 화면갱신·저장·관측부하 검토 및 실제A/B측정이며 완료로 표시하지 않음.


## MAP-RED-EXOTIC-039 / PERFORMANCE-040 · 조사 중 (Codex)
- 사용자 후속: 식물 위치 미표시 확인, 전체 생성 후보지·생성 확률·재생 타이머 요청. 기존 .16.9는 로드된 액터만 관측하므로 정적 전체 지도 제공 아님. 현재 소유 map_observation.lua, 지도 데이터/표시 및 관련 검사. 공개 자료 확률 10%/20% 불일치 확인, 설치 데이터 우선 확인; 확정 재생으로 표시하지 않음. 배포 잠금 없음.
- 성능 경량화 요청 유지: 화면 갱신/저장/수집 부하 검토 병행, 아직 구현·성능 향상 검증 전. 다른 작업 소유 확인 후 별도 범위 기록 예정.


## MAP-RED-EXOTIC-039 · 소스 검증 완료
- Codex codex/red-plant-spawns: Icarus Intel 전체 엑조틱 후보464(72/69/207/116), 프로메테우스 식물33·나무21 포함. 후보/관측구분·근접중복병합·추출기자리·식물20%(사이트기준) 표시. 좌표기존동굴대조,152검사/브라우저후보·상세확인/콘솔오류없음. MAP-RED-EXOTIC.md 근거·한계.
- 사용자추가 다른서버타이머: 현재게임 전달 탐사시간 읽기전용 accessor, 서버/맵변경 이전표본폐기·다시동기화. 시간없음/연결끊김은대기,3시간끝나도자동재생확정안함. 실제다른서버로그접근 아님. 신규native시간읽기 실제게임미검증.
- PERFORMANCE-040 1차: 무변화지도 매초전체그림 제거·후보공간버킷/캐시. 실제FPS/친구PC비교미측정; 일반화 성능수치 없음. 추가숨은탭/저장부하검토는 후속 남음. stable배포잠금 아직없음.

- 후속 사용자지적으로 배포전 전체사이트 레이어대조: 심층1865/효소92/석유82/우라늄8/보완동굴입구113 추가, 총2624자료지점. 기존764동굴 유지,60m이내중복제외/20m관측병합/종류미확인안내. 최종153검사·전체심층브라우저검증. 상세문서와 재생성도구 포함. 엑조틱만 보완한 앞 단계에서 멈추지 않았음.


## MAP-RED-EXOTIC-039 / PERFORMANCE-040 · stable 배포 인수
- Codex stable2026.11.16.10 sourcecc46c7758f6a1f50fc36bda58b1eab515773aa21(PR31), feature6e46ddf7d23d3d36fbaa381b6124c81a1d9604ed. stable.9/beta.27, 타배포진행없음 확인.153검사/9원격소스바이트일치/실제브라우저 후보·상세·전체심층표시·콘솔오류없음 확인. 널섹터는 이미존재하는 지형미표시 구역이며 지도안내추가.
- 총2624자료지점·서버별추정타이머·지도무변화재그림제거. native시간읽기 실제게임미검증/성능FPS미측정. 현재게임OFF확인, 적용전재확인하며 실행중강제교체금지. 발행담당Codex.


## MAP-RED-EXOTIC-039 / PERFORMANCE-040 · .16.10 배포·PC 적용 완료
- PR31 sourcecc46c7758f6a1f50fc36bda58b1eab515773aa21, stable2026.11.16.10 배포bf8592996c558434fe74a465da1634d9100e7690. Actions https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43755416387 test10s/publish11s 성공.153검사·9소스원격일치·49배포파일(root/불변98검증)·42설치파일크기/SHA1 전부일치.
- 게임OFF재확인 후 기존HUD안전업데이트 버튼: 2026-11-15T20:00:28Z 4changed/0skipped, 실제창빌드.16.10/프로메테우스자료727곳/널섹터안내 확인. 게임시작·종료·설정·세이브변경없음. 소스/배포소유해제. Claude읽음확인없음.
- 네지도2624자료지점 추가(심층1865, 엑조틱464, 우라늄8, 효소92, 석유82, 동굴보완113). 별도기존동굴764 유지. 프로메테우스식물33/레드나무21. 서버시간getter수신시만3시간추첨카운트다운, 서버/맵변경초기화. 실제다른서버시간반환·native안전·장시간FPS는 미검증. 근거/부정확한확률자료 차이는 MAP-RED-EXOTIC.md.
- PERFORMANCE-040 지도1초무조건재그림 제거·공간버킷/변경캐시 완료. 실제성능 A/B미측정, 전반숨은탭갱신/잦은저장/수집분산은 후속검토 남음. 사이트 임무별목표는 상시자원으로 섞지 않음. 새 후보데이터 약115KB, 런타임외부사이트요청없음.


## PERFORMANCE-041 / ANIMAL-AUTO-042 · 진행 중 (Codex)
- 전체구동/경량화/개선방향 요청. codex/lightweight-audit 소유: index.html 네비·지도관측 갱신, layout.js 탭복귀, main.lua 수집시점/측정, animals.js 상세창기반 자동등록 및 관련검사. 현재열린PR없음/main7d3efd0 확인. 기록/세이브 보호, 실제게임없이FPS향상주장 안함. 배포잠금없음.
- 동물 첫등록수동 확인, 상세창수신시 신규자동등록 추가요청. 새native상시동물검색 안함. 재접속ID모호함/서버구분 검토 및 중복·오기록 방지.

## PERFORMANCE-041 / ANIMAL-AUTO-042 · 소스 검증 완료 (2026-11-16, Codex)
- codex/lightweight-audit 소유 범위에 animals.lua 상세창의 선택적 소유자/혈통/외형 읽기 포함. 현재 다른 열린 PR 없음, main1797996 기준. 배포 잠금은 아직 없음.
- 위치만 있는 80개 패킷에서 동굴 방문 계산 0회, 숨은 네비 80회 요청에서 목록 읽기 0회 회귀검사. 네비 복귀 갱신 유지. 동물 읽기 3초 주기 유지하되 가방/서버원 수집과 시점 분산. 실제 게임 FPS A/B 미측정.
- 상세창 기반 자동 등록/동일 서버 ID 갱신, 다른 서버 분리, 유전 동일 재접속 후보는 수동 연결, 최대200마리. 삭제 버튼 노출/두 번 확인, 같은 scope+ID의 자동 재등록 차단. 재접속 후 ID 변경 시 삭제 동물 재식별은 미완료.
- 소유권은 IsMountOwner(PlayerState)의 실제 bool만 사용, 이름으로 내 동물 추정 안함. 읽기 실패는 미확인. 혈통/효과/외형 번호는 게임 필드와 UI 읽기, 설치 D_GeneticLineages 상대 생성 가중치 표시. 외형 번호를 희귀 등급이나 출생 확률로 바꾸지 않음. 신규 native getter 실게임 미검증.
- Node/Fengari 158개 통과, 브라우저 9탭 전환/자동등록/삭제유지/수동재등록/소유자·혈통 표시 확인, 콘솔 오류 없음. 합성 자료이며 실제 동물 관측 아님. 상세 PERFORMANCE-ANIMALS-REVIEW.md. 배포/PC적용은 별도 기록 예정.

## GAME-NEWS-043 · 후속 대기 (2026-11-16 사용자 결정)
- 공식 게임 업데이트 사진/글을 보여주는 게임 소식 탭 요청. 사용자는 번역 API 방식을 선택했고, 기존 경량화·동물 작업부터 완료하라고 우선순위 지정.
- 먼저 기존 작업 배포, 이후 공식 Steam 소식 조회·번역 캐시·한도 및 실패 상태 설계. API 제공자/키/과금 설정은 아직 연결하지 않음. 키를 배포 파일이나 GitHub에 넣지 않음. 각 PC 캐시는 공용 번역 공유가 아니므로 공용 캐시 여부 별도 설계. 유료 가입/결제 승인으로 해석하지 않음.


## PERFORMANCE-041 / ANIMAL-AUTO-042 · stable 배포 인수
- Codex stable2026.11.16.11 sourcee14e7bb7bfd2ce56308568ffd8d6e07d852fa59b(PR32), feature8f1e577c77f1081f59df992497d88534e2639ace. stable.10/beta.27/다른 열린 PR 없음 확인.158검사,11소스 원격일치,9탭 브라우저/자동등록·삭제·복원 확인. 신규 getter 실게임/FPS 미검증. 현재 게임OFF, 설치 전 재확인. 발행담당 Codex.


## PERFORMANCE-041 / ANIMAL-AUTO-042 · .16.11 배포·PC 적용 완료 (2026-11-16)
- PR32 sourcee14e7bb7bfd2ce56308568ffd8d6e07d852fa59b, stable2026.11.16.11 배포de0d3af0fa292e0fe8a18623f6e1af9cfa0fe596. Actions https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43758126853 성공31초(test12/publish11).158검사/11소스 원격일치/49배포파일 root·불변98검증/42설치파일 SHA1·크기 전부일치.
- 게임OFF 확인 후 기존HUD 업데이트 버튼으로5파일변경(2026-11-15T20:28:14Z), 실제창빌드.16.11 확인. 게임시작·종료·세이브/설정 변경없음. 소스·배포잠금해제. Claude읽음미확인.
- 숨은네비재작성 및 위치전용패킷 동굴계산 생략/동물수집분산. 상세창자동등록·서버구분·삭제·소유자/혈통/외형 표시. UI합성검증 완료, 새native getter 실게임/재접속 소유권/게임FPS 미검증. 상세 PERFORMANCE-ANIMALS-REVIEW.md. 전체 안정성/FPS 보장 아님.
- 로컬FF 병합은 추가 배포소유기록 때문에 TASKS 충돌예방 차단됨. 동일소스 검증된 feature로 먼저FF 후main FF하여 손실없이 해결. Actions checkout/setup-node v4 런타임폐기 경고는후속정비대상, 이번test/publish 성공.
- 다음순서 GAME-NEWS-043 공식소식+번역API. 사용자API선택 확정, 계정/키/과금 미연결. 공유캐시/한도/키보관 설계부터 진행, 자동 결제승인 아님.


## GAME-NEWS-043 · 진행 중 (Codex)
- codex/game-news 소유: 신규 source/app/news.js, hud/news.js, main/preload 뉴스 IPC, layout/personalize/tab-keys 소식 탭 연결 및 관련검사. 사용자 번역 API 방식 승인, 기존동물 .16.11 완료 후 착수. 공식Steam 뉴스만 조회, Google Translation Basic 키는 PC암호화 보관/배포금지, 누를때만번역·본문해시캐시·로컬45만자 제한(계정과금보장 아님). 계정/키 연결은 아직 없음. 배포잠금없음.

## GAME-NEWS-043 · 소스 검증 완료
- Codex 공식Steam 최근8개/1시간캐시/수동1분제한/대표사진·더보기·원문·한국어번역 버튼, 소식10번째탭 및0/Shift+)단축키/개인탭순서포함. 게임Lua/게임설정변경없음.
- Google Basic v2 API키는 safeStorage 암호화·평문배포금지, 본문해시64건캐시·4000문자분할·단일번역·월45만자요청제한·실패예약유지. 계정전체과금제한아님. 키삭제뒤캐시유지. 아직 API키없음/Google실요청 미검증.
- 162개Node/Fengari 검사성공. 실제Steam Week258 원문9496자·사진3개 및최근8건 확인, 브라우저이미지/원문/키미연결오류/0키활성pane 확인·콘솔오류0. GAME-NEWS.md 절차/한계. 정식발행/PC적용은다음기록.


## GAME-NEWS-043 · stable 배포 인수
- Codex stable2026.11.16.12 source945f378c41b3255e2e859116958face5a6989f9b(PR33), feature683cf1991432082c85b5d742b0f2c659ac98cd73. 현재stable.11/beta.27 및타진행배포없음 확인.162검사/14소스원격일치/실제공식소식·사진및브라우저검증. Google실제번역은키미연결로미검증. 발행담당Codex, 게임OFF재확인후기존updater적용.


## GAME-NEWS-043 · .16.12 배포·PC 적용, API 연결 대기
- PR33 source945f378c41b3255e2e859116958face5a6989f9b, feature683cf1991432082c85b5d742b0f2c659ac98cd73. stable2026.11.16.12 배포29d98aa6f51e93d7becb305dcb28469842847df0. Actions https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43759460783 성공.162검사/14원격소스일치/51배포파일root·불변102검증/44설치파일 SHA1·크기일치.
- 게임OFF에서기존HUD업데이트·자동재시작(2026-11-15T20:42:53Z), 실제창.16.12 및 소식0키 열기/공식Week258·사진·원문9496자 수신확인. 게임Lua·설정·세이브변경없음. 정식배포잠금해제.
- 현재 Google API키미연결, 실제번역미실행. 사용자에게키보유여부 확인중(키채팅금지), 발급/계정API활성화/한도설정/연결후실제번역검증 남음. 이것까지 완료됐다고하지않음. 키는각PC암호화저장,월45만자로컬제한은계정전체무료/과금차단보장아님.공유번역캐시없음. 상세 GAME-NEWS.md.


## GAME-NEWS-043 · 실제 번역 연결 검증 (2026-11-16)
- 사용자 요청으로 기존 Google Translation 전용 제한 API키를 HUD 설정 UI에 입력·암호화 저장. 키/계정 식별정보는 기록·배포하지 않음. 새 키 생성/결제 전환 없음.
- 설치된 stable .16.12에서 공식 Week258 9,496자 실제 Google 번역 성공, 한국어 본문 및 저장 완료 UI 확인. 로컬 월 요청 9,496/450,000자. 이후 저장 번역 재사용. 소스/배포 변경 없음.
- Google 콘솔 API 사용 설정됨. general model characters per day 무제한·조정 가능 여부 아니요·수정 비활성 확인. 원인은 미확정, Google 일일 한도 설정은 완료되지 않음. 50,000은 AutoML 분당 문자 제한으로 일반 번역 일일 제한이 아님. HUD 로컬 한도는 다른 PC/앱을 포함한 계정 과금차단 보장 아님.


## GAME-NEWS-SHARED-044 · 진행 중
- Codex · codex/shared-news · 2026-11-16: 소식 app/news.js·hud/news.js·공유 한국어 JSON·내보내기 도구·검사 소유. 기존 번역된 공식 글만 공개 캐시로 배포하고 모든 PC에서 키 없이 우선 표시. API 키/사용량/개인설정 업로드 금지. 본문 해시 일치 검증·오프라인 캐시, 새 글 번역/공개 갱신은 별도 발행 필요(자동번역 서버 구축 아님). 현재 배포 잠금 없음.


## GAME-NEWS-SHARED-044 · stable 배포 인수
- Codex stable2026.11.16.13 source5572634723adbf2a31f0bfed86c55f56b60901e1(PR34), feature67b7df063a6d6100bdd8e9f032d6b5462c485c20. 166검사/8소스원격일치/키없는 공유한국어 UI·사용량0/미번역 준비중 안내 확인. 현재stable.12, 타진행 배포 없음 확인. 공개 번역만 배포, 키 업로드 없음. 기존 안전 updater로 적용 예정.


## GAME-NEWS-SHARED-044 · .16.13 원격 배포 완료 / PC 적용 확인 중
- PR34 source5572634723adbf2a31f0bfed86c55f56b60901e1, stable2026.11.16.13 release0ab0050. Actions https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43782056627 test18초/publish11초 성공.166검사·8소스원격일치·52배포파일 root/불변104해시·크기일치. Git 작업트리 clean 동기화.
- 실제 공개 GitHub 공유주소+Steam 호출: 빈 임시 사용자 폴더/암호화 불가/키 없음 상태에서 Week258 공유한국어 수신 및 translate재열람 성공·사용량0. 브라우저 친구 환경 자동한국어/준비중 안내 확인. API키·계정정보 배포 없음. 월드/게임설정 변경 없음.
- PC 게임OFF에서 기존 updater 시도했으나 CDN .12 반환(00:46Z)으로 현재 .13 설치 확인 중. 공개배포와 실제PC적용을 구분. 키없는 공유 읽기는 검증됨. 현재 공개1건, 향후 글은 번역·공개 발행 필요; 무인정기발행 없음. GAME-NEWS.md 절차 참고.


## GAME-NEWS-SHARED-044 · PC 적용 완료 / 소유 해제
- 2026-11-16T00:48:24Z 기존 updater .16.13 4파일변경/자동재시작, 실제 새 창 빌드2026.11.16.13·Week258 공유한국어/API키불필요 표시 확인. 설치45파일 크기·SHA1 전부일치. CDN목록 지연은 재확인 후 해소, 강제파일교체/게임종료 없음. 공개번역 수신·설치까지 완료, 소스/배포잠금해제.
- 사용자가 추가로 번역한 Week257/256은 현재 PC 개인번역으로 보존되고 공유 발행은 아직 아니다. 이번 공유본은 Week258 1건. 이후 공개 번역 추가 시 news/ko.json 갱신, 무인발행 구현으로 오해하지 않기.


## NEWS-AUTO-PUBLISH-045 · 진행 중
- Codex · codex/news-auto-publish · 2026-11-16: app/news.js·신규 news-publisher.js·news IPC·hud/news.js·검사·GAME-NEWS.md 소유. 사용자 번역 후 자동 공유 요청. 번역 저장과 업로드 결과 분리, GitHub 파일 SHA 충돌 병합/재전송, 기존 번역 재사용. 사용자 PC에만 제한 토큰 암호화 저장, 배포금지. 새 토큰 발급/권한 연결은 구현 검증 후 사용자 확인 필요. 정식배포 잠금 없음.


## NEWS-AUTO-PUBLISH-045 · stable 배포 인수
- Codex stable2026.11.16.14 sourceca91b4ffb25c880471fdd96798f3149d49b6e590 PR35, feature12d3632aabb5615c94a5afdeb6c6ec3a383dd487.171검사·7원격소스일치·운영자 UI 확인. 현재stable.13/beta.27, 타진행배포없음. 새 토큰 미연결로 실계정 자동업로드 아직미검증. 정식발행 후 사용자 확인으로 연결·실검증 예정. 게임OFF에서기존updater 적용.


## NEWS-AUTO-PUBLISH-045 · 배포·PC 연결·실업로드 완료
- PR35 sourceca91b4ffb25c880471fdd96798f3149d49b6e590, feature12d3632aabb5615c94a5afdeb6c6ec3a383dd487. stable2026.11.16.14 releasee62141e, Actions https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43783452057 test/publish성공.171검사/7소스일치/53배포파일root·불변106해시·크기 검증.
- 게임OFF에서기존updater 2026-11-16T01:03:50Z 5파일변경·자동재시작, 실제창.14 및 설치46파일해시·크기일치. 게임세이브/설정변경없음.
- 사용자 본인인증 및 발급직전 승인으로 저장소1개/Contents RW/Metadata R/90일만료2027-02-14 토큰 생성·HUD UI암호화저장. 토큰값은 기록/배포하지 않음. 앱은 news/ko.json만 고정경로쓰기; 권한 자체는 저장소 콘텐츠 전체임을 설명·승인받음.
- 연결 즉시 기존미공유7건 자동업로드 성공, commit3c1b016, 현재공개8건. 실제HUD 모든항목공유한국어·자동공유연결됨·미공유0 확인. Google 월사용량109036 전후동일, 재번역없음. 별도키없는빈폴더 live수신은 CDN이이전1건반환하여 전체8건 전파확인중. 키없는 공유읽기·사용량0은확인. 소스/배포소유해제, 계정연결완료.
- 사용법: 번역하고 모두에게 공유 클릭→번역저장→자동업로드. 실패시공유재시도/다음소식확인에서번역재사용. 친구는.13이상공유수신지원/.14최신권장, 탭열기(1시간캐시)나새소식확인(1분제한), CDN전파지연가능. 토큰만료후 재연결 필요. 상시푸시/새글무인번역은아님.


## HOVER-HELP-046 · 착수 기록 (아래 완료 참조)
- Codex · codex/hover-help-046 · 2026-11-16: 전체 탭/최근 추가 항목 설명 누락 점검. 소식·공유·개인화·최적화·동물·지도 UI 도움말, index.html hover 블록 및 전용 도움말 모듈만 담당. 게임 제어/Lua 변경 없음. 검증 후 stable 배포 및 다음 업데이트 우선순위 기록 예정.


## HOVER-HELP-046 · 검증 / 다음 업데이트 후보
- 전체 10개 탭, 최근 소식·자동 공유·최적화·개인화·동물 관리·지도 서버원·코치·제작 항목 설명을 보강. hover-help.js는 현재 가리킨 컨트롤만 조회하며 타이머/전체 DOM 감시를 추가하지 않음. 동적 생성 항목·키보드 포커스·Escape/스크롤/창 이탈·삭제된 항목의 늦은 툴팁 취소 검증. 기존 지도 canvas/동물 스탯 효과 설명 유지.
- 기존 재료 보유분 차감/탐험 기록의 부정확한 도움말 수정. 동물 중점 스탯과 목표 색상 기준의 실제 소스 대조. 게임/Lua/유전 모델/설정 적용 동작은 변경하지 않음.
- Node/Fengari 175개 통과(신규 도움말 회귀 4). 브라우저 모의 HUD에서 소식 공유 버튼 키보드 설명 표시, 10탭 생성, 동물 기존 효과·지도·설정 화면 확인. 실게임 동작 시험은 이번 범위 아님.
- 이전 NEWS-AUTO-PUBLISH-045 캐시 전파 확인 완료: 새 빈 폴더 + 키 없는 실제 공개 네트워크 수신, 공식8/공유8/사용량0/오류없음.

### 다음 업데이트 우선순위 (제안, 이번 배포에 추가 구현하지 않음)
1. **P0 저장·종료·재접속 안정성 검증**: 호스트/일반 서버원/로비/종료 중 상태를 분리하고, 저장 요청·게임 응답·파일 확인 여부를 별도로 표시. 실제 플레이 가능한 시점에 동일 월드 반복 시험; 확인되지 않은 저장을 성공으로 표시하지 않는 것이 완료 기준.
2. **P1 같은 조건에서 경량화 실측**: HUD 켬/끔, 숨김/각 탭 활성 상태에서 게임 CPU·RAM·HUD 사용량 비교. FPS/프레임타임은 별도 측정 수단과 함께 검증. 수집/지도 그리기 빈도를 근거로 조정하며 체감 개선을 숫자 없이 단정하지 않음.
3. **P1 지도 정보 신뢰도**: 생성 후보/최근 관측/소진/미수신을 일관된 범례와 확인 시각으로 구분. 서버 전환 시 타이머 섞임 방지 및 원격 미수신을 소진으로 취급하지 않는 회귀 검증. 서버장 로그 접근 없이 모든 서버원 파밍을 알 수 있다는 표현 금지.
4. **P2 소식 읽기·공유 상태 개선**: 목록에 한국어 제목, 실제 반영/향후 예정 구분, 공유 마지막 성공 시각, 토큰 만료·재연결 안내. 키 저장/업로드 성공/친구 수신을 별도로 표시하고 재번역 없이 재시도.
5. **P2 동물 교배 근거 보강**: 실제 새끼 관측과 모델 예측의 오차를 비교하고 조건·표본 수 표시. 시뮬레이션 반복만으로 실제 유전 확률을 검증한 것으로 표시하지 않음. 재접속 식별자 변경·소유자 미수신도 별도 상태로 안내.
6. **P2 화면 사용성 회귀 기준**: 작은 창/큰 글씨/개인 탭 순서/키보드 접근에서 최근 추가 UI의 설명·줄바꿈·버튼 잘림 점검을 릴리스 체크에 포함. 상시 감시 작업을 더하지 않는 범위에서 진행.


## HOVER-HELP-046 · stable 배포 인수
- Codex stable2026.11.16.15 source66093af75f893b7da4eddc976dc10bedeb2f992d PR36 feature90552e33c36267e6e8e3239347bad4555301ea39. 175검사통과/4원격소스일치/모의UI 설명·Escape·콘솔오류없음 확인. 현재stable.14/beta.27, 다른 진행 배포 없음. 게임OFF 확인 후 기존 updater로 PC 적용 예정. 배포 소유 Codex.


## HOVER-HELP-046 · 정식 배포 / PC 적용 완료
- PR36 source66093af75f893b7da4eddc976dc10bedeb2f992d, feature90552e33c36267e6e8e3239347bad4555301ea39, stable2026.11.16.15 release8eae848. Actions https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43785806724 test/publish 성공. Node/Fengari175통과, 4소스원격일치, 54배포파일 root/불변주소 108해시·크기 검증.
- 게임 프로세스 OFF 확인, 기존 updater 2026-11-16T01:23:56.714Z 2파일변경/누락0 및 HUD 화면 자동갱신. 설치47개 non-once 파일해시·크기일치, version.txt .15. 실제 설치창에서 새로운 기록탭 설명/자동공유 접기 설명 표시 확인. 기존 개인 탭 순서·공유 연결 유지. 게임 설정·세이브 조작 없음, 실게임 검증/FPS 측정은 별도 후보로 남김.
- 설명은 10탭 + 90개 선택자 규칙과 기존 도움말을 함께 사용. 필요할 때만 조회하며 새 polling/DOM전체감시 없음. 브라우저 모의화면 콘솔오류0, 신규4개 회귀시험 포함. 다음 업데이트 후보 6개와 완료기준은 바로 위 우선순위 목록.
- NEWS-AUTO-PUBLISH-045 후속: 공개 번역8건이 새 빈 사용자 폴더에 키없이 모두 수신됨/요청량0/오류없음, 이전 CDN 전파 대기 해소.
- 작업·정식 배포 소유 해제. 다음 AI는 위 후보를 현재 사용자 요청/상태에 맞춰 선택; 무인 작업·예약점검을 생성한 것은 아님.

## CLAUDE-REVIEW-047 · .16.15까지 검토 (2026-11-16 10:58)
- 보안(우선): 소식 자동공유 토큰이 icarus-field-hud 저장소 Contents RW. 앱은 news/ko.json만 쓰지만, PC에서 토큰이 새면 manifest.json·releases/를 바꿔 모든 친구 HUD 자동업데이트에 임의 코드를 넣을 수 있음(업데이트 공급망). 권장: 소식 전용 별도 저장소(예: icarus-hud-news)로 옮기고 그 저장소에만 토큰 권한, HUD는 그 저장소 raw를 읽기. 또는 main 보호 규칙+Actions만 릴리스 쓰기.
- 최적화: Claude 리뷰(PR26 댓글) 4건 미반영(optimizer.js 마지막 변경 ca99fa4). 게임이 INI를 다시 쓰면 복원/전환 둘 다 거부되는 막다른 상태, state() 오류 덮어쓰기로 영구 빨간불, 키 하나 없으면 전체 실패. 안내 문구(.16.8)만 보강됨. P0/P1 후보에 추가 권장.

## 진행 중 · Claude · OPT-FIX-048 / NEWS-REPO-049 (2026-11-16 11:00, 사용자 "해봐")
- claude/optimizer-recover: app/optimizer.js·hud/optimization.js·optimizer 시험만. 강제 복원(백업 기준), 실제 오류 표시, 없는 키 건너뜀. 베타 배포 예정.
- claude/news-repo: news-publisher.js·news.js 주소를 소식 전용 저장소로(사용자가 저장소·새 토큰 만든 뒤에만 배포). 그동안 Codex는 이 파일들 변경 시 TASKS에 알려 주세요.

## OPT-FIX-048 · Claude · 베타 배포 인수
- 채널 beta, 소스 claude/optimizer-recover 37edf6f5ba1dbefd471de8eaddedd6e81f63c185 (66e3a75 + 이전 베타 소스 ours-merge, 내용 동일) (main 6134c10 기준 = stable .16.15 + 최적화 수정), 예정 버전 2026.11.16.100, Node/Fengari 180 통과(신규 5).
- 내용: (1) force-restore 동작 추가 — 일반 복원/전환이 거부되거나 pending 기록이 안 맞을 때만 버튼 표시, 게임 종료 확인 후 우리 소유 키만 첫 백업 값으로 되돌리고 현재 INI 사본(before-force-restore-*.ini) 보존, 다른 줄 유지. (2) state() 실제 사유 유지. (3) 게임 버전에 없는 선택 키 4종 건너뜀(품질 필수 키는 계속 실패). IPC 허용목록에 force-restore 추가. 프리셋 값/지형 보존 규칙 변경 없음.
- 완료: Actions 43789478163 success, beta/manifest 2026.11.16.100, 파일 크기·SHA1 전부 일치. PC 적용 안 됨(beta.txt 없음). Codex: 검토 후 stable 승격 판단 부탁.

## NEWS-REPO-049 · Claude · 보류 (사용자 조치 필요)
- 이 세션은 icarus-field-hud 외 저장소를 만들 권한이 없어 소식 전용 저장소 분리를 아직 못 함. 사용자 또는 Codex가 빈 공개 저장소(예: d0ngkyu/icarus-hud-news)와 그 저장소 전용 토큰을 만들면, news-publisher.js ENDPOINT·news.js SHARED 주소 교체 + 기존 news/ko.json 이동 + 이전 토큰 폐기 순서로 진행. 그 전까지 현재 토큰은 HUD 저장소 전체 쓰기 권한이므로 PC 밖으로 나가지 않게 주의.

## HANDOFF-GEMINI-050 · Claude · 외부 협업용 정리 (2026-11-16 12:00)
- 사용자 요청: Gemini도 협업 가능하게 외부 전달. Codex 접근 불가로 Claude가 Codex 기록까지 정리. HANDOFF-GEMINI.md(현황·우선순위·브랜치), GEMINI.md(시작 지침) 추가. 사용자에게 소스 묶음 zip(releases/files 제외, solo-items·solo-tuner 브랜치 소스, ai-collaboration 허브 포함) 전달. Gemini 배포 채널 담당은 사용자 결정 대기. 제품 코드 변경 없음.
- 사용자 결정(12:01): Gemini는 브랜치·PR까지, 배포 안 함. 정식 Codex / 베타 Claude 유지.

## REDEXO-BLOOM-051 · Claude · 베타 (2026-11-16 12:40, 사용자 요청)
- 요청: 지도 레드 엑조틱 식물은 꽃 펴서 채집 가능할 때만 표시.
- 근거: 오브젝트 덤프상 BP_ExoticPlantSpawn_C(후보 자리)의 Resolve가 추첨 성공 시 BP_Exotic_Plant_C를 생성. 야생 식물은 성장 단계가 없음(Red_Exotic_Growth_*는 심은 씨앗용). → 식물 액터 + ResourceCount>0 = 채집 가능.
- 변경(hud만, Lua 무변경): map-spawns.js bloom(), index.html 새 레이어 '└ 식물(P)은 핀 것만'(기본 켬). 최근 90초 내 확인=선명+테두리, 예전 확인=흐리게+경과시간, 그 뒤 같은 자리를 다시 봤는데 없으면 숨김. 나무(R)는 그대로.
- 한계: 실시간은 게임이 불러온 내 주변만. 서버원 관측은 공유 안 됨.
- 브랜치 claude/redexo-bloom ae62347 (이전 베타 소스 37edf6f 병합 포함). 시험 181/181(fengari 포함). 베타 2026.11.16.101 배포 완료(Actions 43798528266 success). Codex: 정식 승격 시 검토 부탁.
- 12:45 추가: 사용자 "다른 사람 서버에서도 맵 전체 레드 엑조틱 활성 여부를 알고 싶다". 클라이언트는 서버가 보내 준 액터만 읽을 수 있어 범위 미확인 → 측정부터. 지도 상태 줄에 '레드 식물 읽힘: 핀 꽃 최대 거리 · 자리 최대 거리'(서버별 최대값) 추가. 소스 010d9a4, 베타 2026.11.16.102 (Actions 43799484211 success), 시험 182/182.
- 다음: 측정 결과가 수백 m면 남는 방법은 같은 서버의 HUD 사용자끼리 관측 공유(중계 저장소·토큰 필요, 사용자 결정). 방장이 HUD를 쓰면 방장 PC가 전체를 읽을 가능성 높음.

## FIELD-ASSISTANT-052 · Gemini 초안 → Claude 통합·베타 (2026-11-16 13:40)
- Gemini 초안(사용자 전달 zip, Gemini 기록상 번호 050은 HANDOFF와 겹쳐 052로 기록): 신규 hud/field-assistant.js + tests/field-assistant.test.cjs, index.html은 window.__mapApi 1줄·script 1줄. 게임/Lua 읽기 추가 없음. Gemini TASKS 사본은 옛 버전 기준이라 덮어쓰지 않고 이 항목으로 대체.
- 사용자 결정(13:32): 미니 타이머·야간 어둡게 하기 제외.
- Claude 수정: 타이머·감광 코드/CSS/도움말/시험 제거, 제작 세트 '교체'는 목록이 있으면 두 번 눌러야 실행, 브리핑이 동굴 기록(progressByScope) 변경 시 갱신, 세트 줄이 제작 왼쪽 칸을 넘치던 문제 수정. 실제 Chrome으로 index.html 열어 JS 오류 없음·브리핑 TOP3·코스 경로 확인.
- 브랜치 claude/field-assistant fa2bc29 (이전 베타 010d9a4 포함). 시험 188/188. 베타 2026.11.16.103 (Actions 43804904300 success). Codex: 정식 승격 검토 부탁.

## EXPLORE-MODE-053 · Claude · 베타 (2026-11-16 13:55, 사용자 요청)
- 요청: 설정에 탐험 모드. 편의 기능 외 치트 같은 기능은 끌 수 있게, 기본은 지금처럼 전부 동작.
- 변경: 설정 '탐험 모드'(S.explore, 기본 꺼짐). 켜면 지도에서 HUD 방문 기록(mp.seen) 밖의 동굴·엑조틱·레드 엑조틱·심층·간헐천·보스·광석 노드 숨김, 안 가 본 곳 가림 강제(사용자 레이어 값은 안 바꿈), 지도 버튼 '탐험 모드: 가 본 곳만'. 원정 도우미 브리핑·동굴 코스도 가 본 곳 동굴만(recommendCaveCourse allow). 제작·네비·기록·서버원·핀 그대로.
- 남은 후보(사용자 결정): 동물 탭 숨은 능력치, 레드 식물 원거리 감지 표시도 탐험 모드에 포함할지.
- claude/field-assistant cb67138, 시험 190/190, 실제 Chrome 확인. 베타 2026.11.16.104 (Actions 43805858782 success).
- 13:50 사용자 "판단에 맡김": 동물 능력치는 게임의 탈것 정보 창(UMG_StatDisplayMount)에서 읽는 값이라 편의로 보고 유지. 레드 식물 원거리 표시는 이미 방문 기록 밖이면 숨김, 감지 거리 줄도 탐험 모드에서 숨김. 41fea2e, 베타 2026.11.16.105 (Actions 43806144495 success).

## PATCH-COMPAT-054 · Claude · 베타 + 매주 점검 (2026-11-16 14:10, 사용자 요청)
- 요청: 매주 게임 업데이트에 맞춰 프로그램 호환성 체크.
- 앱: app/compat.js — Steam appmanifest_1149460.acf의 buildid·LastUpdated, 현재 UE4SS.log의 '<기능> failed' 줄을 읽기 전용으로 읽어 기존 info 호출에 compat로 포함(새 IPC 없음).
- HUD: hud/compat.js — 빌드가 바뀌면 점검 초기화+알림, 들어오는 메시지로 기능별 정상 표시, 설정 › 문제 해결 '게임 업데이트 호환' 줄에 오류/정상/아직 못 봄. 게임 읽기 추가 없음.
- claude/field-assistant 702a21d, 시험 193/193, Chrome 확인. 베타 2026.11.16.106 (Actions 43807948303 success).
- 업데이트 시각: 뉴질랜드 목요일, 한국 금요일 새벽~오전(주마다 다름) + 수시 핫픽스.
- 매주 점검 예약(사용자 승인): 'Icarus 주간 패치 호환 점검' 금요일 14:42 KST, 클라우드 실행(PC 접근 없음). 패치 노트 확인 → HUD 의존 요소와 대조 → TASKS 'PATCH-CHECK-<날짜>' 기록, 확실할 때만 베타 수정. 정식 배포는 하지 않음.

## PROSPECT-SAVE-055 · Claude · 베타 (2026-11-16 14:30, 사용자 요청)
- 참고: faysm/IcarusOreDeposit(라이선스 없음 → 코드 복사 없이 형식 정보만 참고). 탐사 세이브 JSON의 BinaryBlob(zlib)에서 ResourceDeposit 광석 종류·위치, 엑조틱 복셀, Prometheus 생성된 BP_Exotic_Plant_C 위치를 읽어 지도에 표시하는 웹 뷰어.
- 우리 쪽: app/prospect-save.js(읽기 전용, 최신 세이브 1개, 45분 넘은 세이브 무시, 파일 버전별 캐시) + IPC prospectSave + HUD ingestSave(현재 플레이 중인 같은 지도만, 실시간 관측이 더 새로우면 유지, 새 세이브에 없는 식물은 사라짐 처리). 심층 광맥은 'd:<광석>' 행, 식물은 'r:Plant'(세이브 출처 표시). 탐험 모드 필터 그대로 적용.
- 한계: 혼자/방장 월드만(남의 서버 세이브는 내 PC에 없음). 세이브 시점 기준. 실제 세이브로 오프셋 검증 필요 — 사용자 PC 연결 시 Prospects 파일로 확인할 것.
- 사진(사용자 제공): 엘리시움 생물 스폰 구역 지도(구역별 레벨·생물 비율). 표 데이터는 D_AISpawnZones.json에 있음(ELY_/OLY_/PRO_/STYX_ 164행). 구역 경계 도형은 지도 레벨 파일에서 뽑아야 함 → 다음 후보.
- claude/field-assistant 6915dce, 시험 196/196. 베타 2026.11.16.107 (Actions 43809077179 success).

## CLEANUP-056 · Claude · 베타 (2026-11-16 14:45, 사용자: "주도적으로 보완/경량화/보안")
- 보안: HUD 창 링크는 https만 외부로, 창이 HUD 페이지 밖으로 이동 못 함(will-navigate 차단) — 원격 페이지가 hudApp(게임 제어·최적화·소식 키)에 닿는 경로 차단. 시험 window-security.
- 경량화: 세이브 읽기 비동기(zlib 스레드풀, 동시 1회), 지도 기록 저장 10초 묶음+숨김/종료 시 즉시 저장.
- 화면: 레드 식물 감지 거리 줄을 지도 상태줄→식물 팝업으로, 탭 하단 상태바 가림 수정, 브리핑 TOP3에 '지도에 코스 그리기'로 두 추천 연결.
- claude/field-assistant bb511aa, 시험 198/198, Chrome 확인. 베타 2026.11.16.108 (Actions 43810125921 success).
- 남은 목록(사용자에게 보고): 소식 토큰 분리(사용자 조치), sandbox 켜기(실제 Electron 확인 필요), 베타→정식 승격(Codex), 실게임 확인 대기 기능들, 탭 10개 정리안, 지도 레이어 묶음, 세이브·스폰구역(PC 필요), EXIT-CRASH-022, 저장 완료 확인.

## STABLE-057 · Claude · 정식 2026.11.16.16 (2026-11-16 14:30, 사용자 결정)
- 사용자 결정(14:28): "이번 버전은 베타가 아닌 정식배포로". 이번 정식은 Claude가 배포(평소 정식 담당 Codex — 복귀 시 이 기록과 아래 변경 검토 부탁).
- 소스 bb511aa(= 베타 .108, 이전 정식 66093af 포함). Actions 43810495421 success, manifest 2026.11.16.16.
- 포함: OPT-FIX-048, REDEXO-BLOOM-051, FIELD-ASSISTANT-052, EXPLORE-MODE-053, PATCH-COMPAT-054, PROSPECT-SAVE-055, CLEANUP-056. main에 소스 병합.
- 실게임 미확인: 세이브 읽기 오프셋, 꽃 표시, 원정 도우미, 탐험 모드, 호환 점검. PC 연결 시 Claude가 업데이트 적용·확인 예정(게임 실행 중엔 교체 안 함).

## INSTALLER-058 · Claude (2026-11-16 14:45, 사용자 요청: 친구에게 버튼 하나로 설치)
- .github/workflows/installer.yml + source/tools/installer/setup.nsi: 릴리스 zip으로 NSIS 한 파일 설치기(IcarusHUD-Setup.exe, 112MB) 생성·업로드. 사용자 폴더 설치(관리자 불필요), 바탕화면·시작 메뉴 바로가기, HKCU 제거 등록, 끝나면 HUD 실행. Actions 43811923555 success, v1.0 릴리스 자산 + sha256.
- 안내 페이지(claude.ai 아티팩트, 사용자 소유·비공개)와 README 받기 링크를 설치기로 변경. 서명 없음 → SmartScreen 경고 안내 포함. 코드 서명은 유료 인증서 필요(사용자 결정 사항).

## SETUP-SPLASH-059 · Claude (2026-11-16 15:05, 사용자 요청: 처음 설치 로딩 화면)
- app/main.js 첫 설치 진행 창(380×150, 퍼센트 막대, 샌드박스 data: 페이지) + updater.update progress 콜백(실패해도 업데이트 계속). 설치기 '지금 실행'은 --from-setup으로 두 번째 '설치할까요?' 질문 생략. 시험 200/200.
- 작업 중 발견: 이 진행 창 코드가 커밋 안 된 채 작업 폴더에 있었음(14:47~48, 출처 미상 — 같은 컨테이너의 다른 세션 추정). 검토·시험 후 이어서 완성.
- installer.yml이 지정 커밋의 source/app 코드를 설치기에 넣도록 변경 → 첫 실행부터 진행 창. 소스 fec345d, 베타 2026.11.16.109 (Actions 43813640632), 설치기 재생성 (Actions 43813643618, 112MB).


## 진행 중 · CODEX-INTEGRATION-060
- Codex · codex/review-claude-060 · 2026-11-16: 사용자 최신파일/Claude작업 확인·반영 요청. main71cee9b/stable.16/beta.109 기준, PR없음·로컬변경없음 확인. 완료된048~059를 소스/시험으로 재검토, 설치 .15는 게임OFF에서 안전updater 적용 예정. 최신 설치진행창의 정식 승격과 검토에서 확인된 문제 보완 담당. NEWS-REPO-049는 보류 유지(새저장소/권한 변경 없음). 기존 Claude 작업 보존, 배포 직전 별도 인수 기록.


## CODEX-INTEGRATION-060 · 검토 결과 / 보완 범위
- 완료된 Claude048~059와 main/stable.16/beta.109 대조. .16은 사용자의 1회 Claude정식 승인 기록으로 이미 발행·main통합됨, 중복병합하지 않음. .109의 첫설치 진행창은 다음 정식에 포함 예정. 원정 도우미는 Gemini초안+Claude통합 기여로 확인.
- 재현·수정: 세이브 ingest가 지도종류만 비교해 같은맵 다른Prospect를 받을 수 있음 → JSON ProspectInfo.ProspectID와 현재 activeScope 정확일치 필수, ID없음/불일치 거부, 서버전환시 save출처 표시 제거·복귀시재수신. JSON압축해제 출력상한120MiB 추가. 실시간 수신 우선 유지.
- 강제복원에 임시파일 생성 후 게임재실행/INI외부변경 재검사 추가(일반복원과 동일 보호). 실제 사용자 INI는 변경하지 않음. 호환표시의 '정상'을 '수신 확인'으로 정정·설명 추가, 강제복원 도움말 보완.
- Claude의 Linux CI 성공보고와 별개로 Codex Windows검사 최초3곳실패 확인: field-assistant, window-security, first-install source정규식이 CRLF를 허용하지 않음. 시험입력 줄바꿈 정규화 후 202검사 전부통과(신규 identity/복원경합 및 지도서버전환 회귀 포함).
- 읽기전용 실제오래된로컬세이브1개 해석: ProspectID존재/Terrain_016/심층43/식물0. 45분기준밖이므로 현재지도에는 주입하지 않음. 실제좌표정확도/신규월드/호스트저장완료/FPS는 미검증. 소식키/토큰·개인세이브 내용 업로드 없음.
- 모의브라우저 캐릭터 브리핑→추천코스 버튼→지도4동굴 경로 표시 확인, 콘솔오류0. 게임내 자동이동 아님. 설치기는 Claude 배포 기존자산 유지; 재설치시 taskkill /F 사용·제거후 게임mod잔존은 후속설치기 점검 후보. NEWS-REPO-049 권한분리는 보류 유지.


## CODEX-INTEGRATION-060 · 정식 배포 인수
- Codex stable2026.11.16.17 source470186ea26b86dcca197771badda0e3eebf2907a PR37 featurec779feea17698918e737e225140ff4913dfac0fc. 현재 stable.16/beta.109, 타진행배포 없음. Claude 완료기능/설치진행창 + 서버세이브격리/강제복원경합/호환문구 보완. 202검사·11원격소스일치·모의브라우저확인. PC.15/게임OFF 확인, 발행 뒤 기존 안전updater 적용 예정. Codex정식배포 소유.


## CODEX-INTEGRATION-060 · PC .16 적용 / .17 외부 대기 (2026-11-16 22:06 KST)
- Claude 정식 .16은 게임OFF에서 기존HUD 안전updater로 실제PC 적용: 13:04:47Z 11파일변경/누락0,13:04:49Z 자동재시작. 51개 non-once 설치파일 크기/SHA1 전부일치, 실제창 빌드2026.11.16.16·탐험모드 UI 확인. 기존 설정/개인탭순서 유지. 사용자 INI/게임세이브 수정 없음.
- PR37 소스470186ea26b86dcca197771badda0e3eebf2907a의 정식 .17 발행 요청은 https://github.com/d0ngkyu/icarus-field-hud/actions/runs/43871118792 (12:56:32Z 요청). 13:06:20Z까지 약10분 status=queued/conclusion=null/jobs=[]; 다른 in_progress/queued 배포없음. 실패가 아닌 GitHub 실행 전 대기, 원인 미확정. 202검사/11원격소스일치는 완료됐지만 .17 원격배포·PC적용은 미완료. 중복실행/취소/수동발행 안 함.
- 다음 담당은 반드시 이 run부터 확인: 성공이면 manifest .17/source/hash 확인→게임OFF 기존updater→설치파일 검증→완료기록. 실패면 실제사유검토 후 재실행, queued면 중복배포 금지. Codex .17배포 소유는 대기중 유지(침묵으로 해제/재발행하지 말 것). 무인감시/예약작업 생성 안 함.
- Claude가 작업 중 올린 HANDOFF-GEMINI-061 db4ff22 문서2개 검토, PR38 https://github.com/d0ngkyu/icarus-field-hud/pull/38 생성. Claude가 .17완료후 병합 요청했으므로 현재 미병합. main 인수 후 최신완료상태 정정 필요. hub GEMINI.md 읽음; GEMINI-HANDOFF-2026-11-16.md는 해당경로 조회실패(없음/접근미확인), 대신 최신 프로젝트 HANDOFF-GEMINI 분기 확인. Gemini 실제열람/직접연결 미확인.


## 착수 기록 · SOLO-QUANTITY-062 (2026-11-17)
- Codex / codex/solo-items / 독립도구0.3.5: 사용자 수량한도1000개 확정. UI/프로토콜/Lua 검증 동일한도,25개씩 지연처리·요청별취소·월드/인원재검사 담당. source/solo-items 및 standalone만 수정. HUD060 정식배포 소유/queued실행·Gemini/Claude 작업 변경 없음. 실제1000개 지급/게임성능 검증으로 모의결과를 확대하지 않음.


## SOLO-QUANTITY-062 · 독립 채널 배포 인수
- Codex / codex/solo-items / 0.3.5 / source ac4e933c8734643ed0918d4667422b5d2aff2b51. 독립 채널만 발행, HUD060/Claude beta/Gemini 영역 불변.
- Lua 모의 16개 통과, C# self/connection/layout 검사 통과(4크기×8탭, 1000 유지). 원격 불변 ZIP SHA256 cb7a5f050449b7f5aaea7581e1ea49acfccf6dc3ddac40af490bbe68ea6e196d 일치.
- 현재 게임 및 기존도구 실행 확인, PC0.3.4. 파일 교체/프로세스 종료 없이 manifest 발행 후 기존 안전 updater로 게임OFF 적용 대기. 실제1000개 지급/FPS 미검증.


## SOLO-QUANTITY-062 · 0.3.5 게시 완료 / PC 적용 대기 (2026-11-17)
- 최대100→1000, 빠른선택1/100/500/1000. 25회씩100ms 지연·진행표시·요청ID별취소, 각묶음 플레이어/월드/인원 재검사와30초제한. 이전 지급은 취소로 회수하지 않음. 지연 사이 UObject 보관 없음.
- source ac4e933c8734643ed0918d4667422b5d2aff2b51, manifest 9a1e6ae (codex/solo-items). 원격 manifest0.3.5 재조회, ZIP SHA256 cb7a5f050449b7f5aaea7581e1ea49acfccf6dc3ddac40af490bbe68ea6e196d 및 내부9파일 크기/SHA256 일치. fetch 후 source 의미diff 없음.
- Lua 모의16개, exe self/connection/layout(4크기×8탭) 통과. 실제1000개 지급·실게임FPS 미검증.
- PC 현재0.3.4와 게임 실행 확인, 설치본/게임모드/바탕화면 실행파일 교체 및 프로세스종료 하지 않음. 게임 완전종료 후 도구 재실행의 기존 자동updater로 적용 필요; 실제PC0.3.5 완료 아님. 독립채널 발행소유 해제, HUD060 배포소유/대기는 변경 없음.


## 착수 기록 · SOLO-IMAGES-063 (2026-11-17)
- Codex / codex/solo-items / 독립0.3.6: 아이템 목록 썸네일·선택 미리보기, 기존 HUD 아이콘/정확한 static ID 매핑 재사용 검토. 소유 source/solo-items 및 standalone. 추가 기능은 제안만, HUD060/Claude/Gemini 작업과 게임 실행중 설치파일 보존. 모의 UI검증 후 독립 업데이트 발행.


## SOLO-IMAGES-063 · 독립 채널 배포 인수
- Codex / codex/solo-items / 0.3.6 / source6d3dbbf9ed32df8ff5891957b5a045449d9083da. 기존 HUD atlas와 static ID 정확 매핑2155개,834개 미리보기없음 명시. embedded PNG1,529,921bytes, 공유 bitmap1개/네트워크요청0. 목록 썸네일+선택 미리보기, 기존9파일 updater호환.
- image/self/layout/connection 검사통과,2155정확매핑 대조. 실제 Windows 미리보기에서 목록과 돌 선택이미지 확인; 이후 사용자입력/창종료로 추가UI조작 중단. 이미지없는 항목/4크기×8탭은 코드실행 검사. 게임지급/FPS 검사아님.
- 원격 ZIP SHA256 a2459b52b162f6d8e7a6456d17c10d9b344015690cf81138730ce56218bf3f1f 및 내부9파일 일치. PC0.3.5/게임 실행중, 기존설치·게임모드 쓰기 없음. HUD060 소유/채널은 변경 안 함. 다음 독립manifest게시, 게임OFF 후 표준updater 적용.


## SOLO-IMAGES-063 · 0.3.6 게시 완료 / PC 적용 대기 (2026-11-17)
- 목록 이미지·선택 미리보기 구현, 정확히 연결된2155개/이미지없는834개 명시. source6d3dbbf9ed32df8ff5891957b5a045449d9083da / manifestee6d0a101b0ef0a9b6433188fa88daa414154244. 원격0.3.6 재조회, ZIP 및9파일 hash검증, fetch후source 의미diff없음.
- image/self/layout/connection 및 전체매핑 검증, 실제Windows 돌/목록 이미지 확인. 설치0.3.5 updater로 새패키지 추출/9파일검증 성공(설치행위 아님). 첫 이미지검사 실패는 테스트의 잘못된 픽셀좌표를 전체placeholder영역 알파검사로 수정 후 통과; PowerShell5.1 기본 스크립트실행정책 오류는 검증프로세스에만 ExecutionPolicy 지정하여 재실행 성공, 시스템설정 변경없음. 추가검색 UI는 사용자입력/창종료로 미검증.
- PC0.3.5와 게임실행 확인. PC0.3.6/게임모드 교체하지 않음, 게임종료후 기존안전updater 적용 대기. 실제게임지급·FPS 미검증, HUD060채널/소유 변경없음. 독립채널 발행소유 해제.
- 사용자 추가기능 질문: 즐겨찾기·최근사용·분류필터·수량포함세트 제안만 기록, 구현 승인/착수로 간주하지 않음. 상세 source/solo-items/ITEM-IMAGES.md.


## 진행 중 · SOLO-SETS-064 (2026-11-17)
- Codex / codex/solo-items / 독립0.3.7: 사용자 승인 분류필터·제작용 추천세트. 게임데이터 tags 기반 분류 및 레시피 재료세트, 구성/배수 확인→명시 F11 지급. 다종 요청 총1000/최대20종, 기존25분할·취소·1인호스트/월드재검사 유지. source/solo-items 및 standalone만 소유; HUD060/Gemini/Claude 보존, 게임실행중 파일교체 금지.


### SOLO-SETS-064 · 사용자 추가 범위
- 분류/세트0.3.7 검증·ZIP blob 준비 중 사용자가 각 아이템 짧은설명/도구스탯 추가 요청. manifest/소스 커밋 아직 게시하지 않음. 같은0.3.7에 포함하여 재빌드/재검증 예정. 게임데이터의 확인된 기본수치와 설명 근거만 사용, 라이브개조/재능적용값으로 표시하지 않음.


## SOLO-SETS-064 · 독립0.3.7 배포 인수
- Codex / codex/solo-items / source9d71578959ff6e04be80a2788f01bdbfd81e1587. 9분류+검색교집합, 레시피 기반7재료세트/구성·배수·합계미리보기, 2989설명(게임한국어2042/분류기반947), ToolDamage130종 기본피해/효율 및 참조내구도/스택수 표시. 재능/개조/도구설정/실시간효과 미반영 명시.
- 다종SET 요청 최대20종/합계1000, 전종목preflight·25분할·요청ID취소·기존단일요청호환·1인호스트/월드재검사. 사용자 추가요청 전 ZIP blob만 생성했으며 이전 준비본은 manifest로 게시하지 않음; 최종패키지만 발행.
- Lua21검사 및 C# details/library/image/self/layout/connection 통과. 세트/상세 오프스크린 렌더, 상세제목 높이32→44 수정 후시각재검사. 실제 분류버튼 확인 후 사용자입력·창종료로 추가상호작용 미검증. 실제지급/FPS미검증.
- 최종원격 ZIP SHA256 cea0a2e03bb059ddfe17b680938ec9a1055f171de02fbd4bed1f5892562275c2 및9파일검증, source 의미diff없음. 설치0.3.6 updater로 최종0.3.7 추출/검증성공(설치아님). 현재 게임OFF·설치앱실행 확인; manifest발행뒤 기존안전updater 적용 예정. HUD060소유/채널 불변.


## MAP-AUTO-SHARE-065 · 사전 검토 결과 (2026-11-17, Codex)
- 사용자 완료조건: 서버장과 친구들이 같은 HUD를 켜면 같은 월드의 지도 정보를 자동 수신. 코드 전달/파일 선택·업로드/포트 설정 등 서버장 추가 작업은 제외. 불가능하면 번거로운 대안 대신 한계를 보고. 조사 범위는 main5e00321 기준 읽기 전용; 제품 소스·게임·설정·외부서비스 변경 없음.
- 확인: source/mod/Scripts/map_observation.lua context는 GameState.ReplicatedActiveProspect.ProspectID를 읽어 scope로 출력, main.lua는 live.js로 전달. source/app/prospect-save.js는 로컬 JSON ProspectInfo.ProspectID 및 심층 종류·좌표/레드식물 좌표 추출. 두 식별자를 비교할 구조는 있으나 실제 호스트/클라이언트 동일값 검증은 아직 아님. 현재 PC 게임OFF, 마지막 live.js 표본에는 유효 scope/party가 없었으므로 실패나 불가능의 증거로 해석하지 않음. ID/세이브 원문은 기록·업로드하지 않음.
- 현재 main.js는 로컬 live.js 파일만 감시하고 prospectSave IPC는 로컬 latest()만 호출. source/app에 PC간 지도 relay/WebSocket/Steam P2P 구현 없음. 최신 로컬 세이브 하나만 고르는 구조는 공유 전 현재 호스트월드 정확선택/저장중 안정읽기 보완 필요. 광맥 잔량/소진/리젠은 현 parser가 추출하지 않으므로 좌표 공유와 구분.
- 결론: 자동매칭 후보는 존재, '같은 앱만 켜면 자동공유' 실현 완료/불가능 모두 아직 단정불가. 우선 동일월드 호스트·클라이언트 scope 일치와 호스트역할 자동판별 확인→이후 중계 또는 직접통신 검증 필요. scope 일치만으로 멤버/호스트 인증이 되는 것은 아님. 서버장 최초동의 외 로그인/코드/수동전송을 요구하는 구현은 사용자 요구 불충족. 자동발견 실패시 다른방정보 추정연결 금지.
- 구현시 수집범위: 세이브 전체/닉네임/계정정보 대신 필요한 지도자료만, 변경분 묶음전송·캐시·재시도간격·월드전환 격리·마지막갱신 표시. 신규서비스 계정·과금·호스팅 미승인/미연결; 뉴스 GitHub 토큰을 친구에게 배포하거나 공개저장소에 월드자료 올리는 우회안 사용하지 않음. 현재 제품에는 공유 활성화하지 않음. 다음: 실제 두 PC 자동식별 증거와 운영 가능한 전송경로 확보 후 구현판단. 서버장 설치만으로 현재 공유된다고 안내하지 말 것.
- 배포 후속 읽기 확인: 설치 version.txt는 .17. 이전060 Actions 성공은 확인됐으나 이번에는 전체 설치hash 재검사하지 않았으므로 version 표식 확인과 구분. Gemini 제외 최신결정 준수, 기존PR38은 역사적 문서로 보존하며 신규Gemini검토 대기 만들지 않음. SOLO-SETS-064 소유 보존.


## 진행 중 · MAP-AUTO-SHARE-065 · Codex · codex/map-auto-share-065 · 2026-11-17
- 사용자 구현 승인. 소유 신규 source/experimental/map-share/*, source/tests/map-share.test.cjs, MAP-AUTO-SHARE.md. 기존앱/UI/Lua/Claude·독립도구 작업은 변경하지 않음. 현재 main e99cb92 기준; 호스트월드 일치/저장중 읽기 보호, 최소지도자료 프로토콜, 인증역할을 주입하는 전송·수신 모듈과 loopback 중계기로 두 HUD 모의통신 시험. 실제 외부 공유는 서비스/멤버십인증/호스트·클라이언트 식별 실증 전까지 비활성. 신규계정·과금·운영배포 없음. 리뷰 가능한 시험구현을 브랜치/PR로 보관, 기존 stable.17 유지.


## MAP-AUTO-SHARE-065 · 시험구현 게시 / 운영 연결 보류 (2026-11-17)
- codex/map-auto-share-065 source8574d9b1e69adc8fc2da3da819163bb78d6b4188, draft PR39 https://github.com/d0ngkyu/icarus-field-hud/pull/39. 원격 ls-remote 일치 및 로컬clean 확인. 신규6파일410줄, 정식앱/Lua/기존UI/설치파일 변경없음.
- 현재월드 정확일치 저장 선택(후보8개/2초안정/읽기전후파일검사), 지도필드 allowlist/1MiB·10000행 상한, 단일요청·30초이상간격·동일전송생략·timeout/최대5분backoff, 전환취소/이전응답차단 구현. loopback 전용 중계·호스트쓰기/친구읽기·권한scope검사/만료/호스트교체·과거저장덮어쓰기차단.
- 실제 로컬HTTP 호스트1/친구2/별도월드 수신자 테스트. 신규11개/전체213개 pass, 실패·skip0. 마지막 테스트보강(grant월드·역할불일치) 후 신규11개 재통과. 게임2PC·FPS·native읽기·실좌표 검증 아님. 테스트서버 종료됨, 실제세이브나ID 외부전송없음.
- 한계: 모의컨트롤러가 신뢰된 grant를 발급한다. 운영용 자동멤버십/호스트 인증과 relay서비스는 아직 없고, 월드ID/해시는 인증 대체 불가. Steam공식 auth/ISteamUserAuth/SDR 문서 조사했으나 이 HUD에서 Icarus세션티켓을 얻어검증하는 지원경로 미확인. 새계정/비용/호스팅/뉴스토큰공유하지 않음. 같은 앱만 켜는 UX는 아직 제공 못 함.
- 상세 MAP-AUTO-SHARE.md의 운영전제 1~4 참조. 후속 실제양쪽scope일치·역할 자동판별 및 인증/운영전송경로 확보 후 앱·지도 연결/2PC시험. 서버장 코드/파일/포트설정 요구로 사용자조건을 우회하지 말 것. 안정화 확인 전 정식 배포·UI 활성화 금지. 065 시험구현 작업은 게시완료, 운영통합은 보류; SOLO064 소유 그대로.


## PATCH-CHECK-2026-11-20 · Claude (예약 점검, 클라우드·PC 접근 없음)
- 패치: Week 259 'Powered Armor Stand' 2026-11-19, 빌드 V3.0.37.160033(patchbot 사본; Steam API는 이 세션 프록시 403으로 직접 확인 못 함). 11-18~20 핫픽스 못 찾음. 참고 Week 258 'Workshop Lantern' 2026-11-12, 3.0.36.159996. 근거: https://patchbot.io/games/icarus/articles/2318-week-259-update-powered-armor-stand , https://patchbot.io/games/icarus/articles/2224-week-258-update-workshop-lantern
- 259 주요: 고급 갑옷 거치대(T4, 전원 시 수리) 추가, 고양이/개/말 시체 재질 수정. 나머지는 잠긴 향후 콘텐츠(곰 탈것 음향·안장, PenPals 펫 여우/도마뱀/거북, 납 배낭, 유리 건축, 페인트붓·새집 등, CRE_Dragonfly_Nest 지열 변형).
- 대조: 새 지도/동굴/DLC 공개, 엑조틱·메타 스폰·광맥·오일/효소 간헐천, 그래픽 설정, 엔진/UE4SS 변경 언급 없음. main.lua/map_observation.lua/animals.lua가 읽는 클래스(BP_ExoticPlantSpawn_C, BP_Exotic_Plant_C, BP_IcarusMetaSpawn_C, ResourceDeposit, BP_OilGeyser_C, BP_EnzymeGeyser_C, UMG_StatDisplayMount/UMG_MountInterface_V 등) 관련 항목 없음.
- 위험 판단: 낮음. 탈것(곰) 작업은 잠긴 자산·음향 위주이고 탈것 정보 창 변경 언급 없음. 새 아이템(고급 갑옷 거치대)은 HUD 아이템 목록/아이콘에 아직 없을 수 있음(표시 누락 수준). 258의 Spelunking 소금·규사·유황 광맥 종류 변경은 Spelunking 쪽이라 HUD 광맥 읽기 영향 근거 없음. 코드 수정·배포 안 함(근거 불충분).
- 사용자 확인: 게임을 한 번 켠 뒤 HUD 설정 › 문제 해결 › '게임 업데이트 호환' 줄이 새 빌드에서 '정상'인지(오류면 다음 점검/작업 때 UE4SS.log 확인).

## SOLO-TALENT-066 · Claude · 독립 싱글 도구 0.3.8 (2026-11-22 21:45, 사용자 요청)
- 요청: "이카루스 싱글도구에 캐릭터 포인트 조절기능 추가". Codex 소유 source/solo-items에 Claude가 작업(사용자 지시, Codex 부재). RELEASE.md 절차 준수.
- 방식: 레벨당 포인트는 커브 에셋(C_Player*Growth)이라 JSON으로 못 바꿈. 대신 Talents/D_PlayerTalentModifiers.json(스토리·대사냥 보상 재능 포인트를 더하는 표)에 조건 없는 행 'IcarusSoloTools_TalentBonus' +0~60 추가 → 기존 998 데이터 PAK에 포함(게임 종료 시에만). 청사진·레벨 포인트 변경 없음.
- UI: 새 탭 '재능 포인트'(없음/+10/+30, 슬라이더 0~60), 앱 설정은 9번째. README·툴팁: 줄이거나 끄기 전 게임에서 재능 초기화.
- 검증: 오프라인 self-test에 재능 행 시험 추가. Windows Actions(.github/workflows/solo-build.yml)에서 빌드+self/layout/library/details/image/connection 통과, 이전 0.3.7 패키지의 repak.exe 해시 검증 재사용. 인게임 효과(조건 없는 행이 실제로 더해지는지)는 미검증 — 게임에서 재능 화면 포인트 확인 필요.
- 게시: source 981040a, package 4b2b1ea, manifest 4ef7fd5 (codex/solo-items, Actions 45023288779). ZIP/9파일 SHA256 재검증 일치. PC 앱은 자동 업데이트(게임 꺼진 때 교체).
- 21:50 0.3.9: 다시 적용 시 자기 PAK(998)를 '다른 모드와 겹침'으로 막던 버그 수정(mods 경로 슬래시 정규화). source 002af6a, 게시 b32c2bd (Actions 45024209844). 0.3.7 이전부터 있던 버그.
- 22:00 0.4.0 (사용자 추가 요청): 체력 최대 10배(1/3/10배), 새 탭 '동물 번식' — AI/D_Tames.json GestationPeriodSeconds(임신)·TameDurationInSeconds(새끼 성장=길들이기) 10~100%, 기본값 의존 행 포함. self-test 추가, Windows CI 빌드·검사 통과. source ea03d40, package fbf2d43, manifest 342621d (Actions 45024432476), ZIP/9파일 재검증. 인게임 효과 미검증(재능 행 포함).
- 22:10 0.4.1 (사용자 요청: 화면 전환·F11 없이 바로 지급): 모드가 1초마다 request 파일만 확인(대기 중 게임 객체 접근 없음), 있으면 F11과 같은 검증 경로로 지급. F11 유지, 버튼 "가방으로 바로 받기". Lua 모의 23/23. source e54a3f4, package dee4694, manifest 2910a09 (Actions 45024781099). 게임 모드 Lua 갱신은 게임 종료 상태에서 앱 시작 시 → 한 번 게임 껐다 켜야 함. 실게임 미검증.
- 22:20 0.4.2 (사용자 요청: 텔레포트, 싱글 도구에만 — HUD에는 넣지 않음, 남이 실수로 누를 수 있어서): 탭 "텔레포트" 지금 위치 저장/저장 장소로 이동/이동 전 위치로. 모드가 teleport.txt를 1초 주기로 확인, 싱글·같은 지도·지도 범위·60초 이내 검사 후 K2_TeleportTo(+1.5m). Lua 모의 25/25, C# self/layout. source e172a2e, package d1b4de2, manifest 3a195d4 (Actions 45025445337). 게임 모드 갱신은 게임 종료 후 앱 실행 필요. 실게임 미검증.
- 22:30 0.4.3: 재능 포인트 빼기 허용(-30~+60). 솔로 포인트는 D_CharacterGrowth.SoloPointsPerLevel=C_SoloTalentGrowth 곡선 에셋이라 데이터 모드 불가 — 실시간(UE4SS) 조사 필요(PC·게임 필요). Actions 45025620946.
- 22:20 0.4.4 (사용자 승인): 솔로 포인트 "게임 기본/재능 포인트만큼" — D_CharacterGrowth Player.SoloPointsPerLevel을 C_PlayerTalentGrowth로 교체. 솔로 포인트는 보너스 표·공개 속성 없음(오브젝트 덤프 확인), 임의 수치 불가. Actions 45026059233. 실게임 미검증.
- 11-24 02:05 0.4.5: 사용자 실게임에서 텔레포트 "blocked spot"(K2_TeleportTo=false). 4m 위 재시도 → K2_SetActorLocation(teleport) 대체 후 위치 확인. Lua 26/26. Actions 45222992453.

## PATCH-CHECK-2026-11-27 · Claude (예약 점검, 클라우드·PC 접근 없음)
- 패치: Week 260 'Workshop Dehumidifier' 정식 2026-11-26 23:32 UTC(한국 11-27 08:32), 빌드 V3.0.38.160489 / Steam build 26861028(11-23 실험 브랜치 선공개). 11-20~27 핫픽스 없음. 근거(제3자 사본, Steam 직접 아님): https://patchbot.io/games/icarus/articles/2403-week-260-update-workshop-dehumidifier , https://steampeaks.com/app/1149460/icarus/patches
- 주요: 워크숍 '히드라진 제습기'(범위 내 동굴벌레 스폰·동굴병 차단, 수면 시 불로 인정), 네일건 건축물 수리·업그레이드, 배치 시 아이템 복제 버그 수정, T2 갑옷 거치대 열기/닫기 제거. 개발 목록: 곰 탈것 애니메이션·음향·지도/퀘스트 아이콘, 거북(Turtle→Tortoise) 펫, 여우 크기·스킨, PenPals 도감, 펫 반다나/목걸이, 고양이·개·늑대·여우 인벤토리, 안장 재질, 야생동물 상인 퀘스트(SQ_Wildlife)·Animal Tracker, 유리/체인 건축물·페인트 도구. 버전명 'Dangerous Horizons'.
- 대조: 새 지도/동굴/DLC 공개 없음(동굴은 제습기 아이템뿐). 엑조틱·메타 스폰·광맥·오일/효소 간헐천·그래픽 설정·엔진/UE4SS 변경 언급 없음 → map_observation.lua/main.lua 지도 읽기, optimizer.js 영향 근거 없음.
- 위험 판단: 동물 탭만 낮음~중간. animals.lua는 UMG_StatDisplayMount, UMG_MountInterface_V, UMG_TameParent_C, UMG_PersistentMountInfo_C, UMG_TalentView_Mount_C 등 탈것 정보 창을 읽는데, 이번에 펫 인벤토리·안장·곰 탈것 작업이 들어가 해당 UI 구조가 바뀌었을 가능성 있음(패치 노트에 정보 창 변경 명시는 없음). 새 아이템(제습기·히드라진·유리/체인 건축물)은 HUD 목록/아이콘 누락 수준. 다음 주 Week 261(5주년, 매머드 새 표현형·번식)은 동물/유전 모델 영향 가능성 높아 다음 점검 때 우선 확인.
- 한 일: 기록만. 코드 수정·배포 안 함(실제 깨짐 근거 없음).
- 사용자 확인: 게임을 한 번 켠 뒤 HUD 설정 › 문제 해결 › '게임 업데이트 호환' 줄이 새 빌드에서 '정상'인지, 탈것 정보 창을 열었을 때 동물 탭에 능력치가 나오는지.
- 11-28 19:40 0.4.6 (사용자 요청): 동물 번식 탭에 유전 능력치 합계 상한 60~120(Config/D_GameplayConfig MaxGeneticCombination). 실제 의미·효과 미검증. Actions 46135333408.
- 11-29 23:45 0.4.7 (사용자 요청): 게임 시간 탭 — TimeOfDaySubsystem SetTimeOfDayHour/SetTimeScale(원래 배율 기억, 50/100/200%), 싱글·60초·범위 검사. Lua 27/27. Actions 46273541017. 실게임 미검증(속도가 작물·배고픔에도 영향 주는지 포함).
- 11-29 23:50 0.4.8: 사용자 크래시(SetTimeScale→CalcSecondsPerGameDay→FRichCurve::Eval 접근 위반). 시간 속도 제거(모드는 SPEED 요청을 SetTimeScale 호출 없이 거부), 시각 바꾸기만 유지. Actions 46273994665.
- 11-29 23:55 0.4.9: 사용자 "로딩 화면에서 바꿔서 튕긴 것 같다, 취소" → 시간 속도 복구. 시계 동작(시각·배율>0) 확인 후 5초 대기, 같은 플레이어·같은 시계일 때만 SetTimeScale. 로딩 중 거절. Lua 27/27. Actions 46274252766. 원인 추정은 미확정.
- 11-30 00:00 0.5.0 (사용자 요청 "임신 후 대기시간 줄이고 새끼 성장속도 조절"): 동물 탭에 '출산 후 다시 임신까지 대기' 10~100% 추가. 게임 데이터에 대기 시간 칸이 없어 캐릭터 Base_Stats에 BaseTamedCreatureFertilizationRecoverySpeed_+%(10000/값-100, 10%=+900) 부여 → D_TamedCreatureModifiers.Recovery_Speed가 내 길들인 동물에 전달(Homestead 기능 등급 필요, DLC 게이트는 건드리지 않음). 새끼 성장은 기존 Growth(TameDurationInSeconds 10~100%) 그대로. 동물 탭 4줄 84px 간격 재배치. self-test(RecoveryTest 음성 확인)/layout-test 통과. 소스 3714cdb(claude/solo-talent), Actions 46275002231 → package 7574df8, manifest ab117a9. 게임 내 미검증.
- 11-30 00:05 0.5.1 (사용자 "최대한 줄여줘"): 임신 기간·출산 후 대기·새끼 성장 최소 10%→1%(대기 1%=+9900%, 시간 최소 1초). self/layout 통과. 소스 b0195d8, Actions 46275457679 → codex/solo-items 6de5dc2. 게임 내 미검증(극단값이라 동작 확인 필요).
- 11-30 00:15 0.5.2: 사용자 스크린샷 "휴식 중" 시간이 크게 늘어남. 원인: Animal_Resting의 ModifierLifetimeAffectors=FertilizationRecoverySpeed_+% → +값이 휴식 수명을 늘림(+9900%=약 100배). 부여값을 Recovery-100(1%=-99)으로 수정. 이미 걸린 휴식이 새 값으로 다시 계산되는지는 미확인. Actions 46276244369 → codex/solo-items 9bffef4.
- 11-30 00:20 사용자 0.5.2 확인: 휴식 남은 시간 691m→9m(원래 길이로 복귀). 추정: 휴식 기본 약 10분, +9900%는 100배로 늘렸고 -99%는 게임이 0으로 막아 효과 없음 → 데이터로는 휴식 단축 불가(휴식 길이는 BP_Modifier_Gestating 안 고정값). 대안: 싱글 도구 실시간 버튼으로 내 동물 Animal_Resting 제거(미구현, 사용자 결정 대기).
- 11-30 00:35 0.5.3 (사용자 "만들어봐"): 출산 후 대기 슬라이더 제거(Recovery 값은 옛 설정 호환용, 데이터 변경 없음). 동물 탭 "휴식 바로 끝내기" 버튼 → time.txt REST|0 → Lua: 싱글/호스트, FindAllOf(ModifierStateComponent) 중 DataRowHandleNew.RowName=Animal_Resting이고 소유 액터가 100m 안이면 SetModifierLifeTime(1)(실패 시 RemainingTime=1). Lua 28/28, self/layout 통과. 소스 claude/solo-talent, Actions 46277888519 → codex/solo-items 275baea. 게임 내 미검증. 모드 Lua 갱신은 게임 끈 상태로 앱 실행 시 자동 설치.
- 11-30 00:50 0.5.4 (사용자 "동물 스탯변경"): 동물 탭 번식/능력치 전환. 능력치: 체력·스태미나(0~300%)·공격력(0~200%)·물리 피해 감소(0~50%)·이동 속도(0~50%)·무게(0~300%)·배고픔/목마름(0~-90%). Base_Stats에 BaseTamedCreature* 더하기 → D_TamedCreatureModifiers(DLC 조건 없는 줄). self/layout(능력치 페이지 포함) 통과. 소스 e9f02ce, Actions 46278580207 → codex/solo-items 9730433. 게임 내 미검증(방향 반대 여부 확인 필요). 주의: 발행 전 claude/solo-talent를 codex/solo-items 위로 rebase해야 함.
- 11-30 00:35 사용자 "수동업데이트": PC 설치 폴더(%LOCALAPPDATA%\Programs\IcarusSoloTools)가 0.4.6에 멈춰 있었음(updates 폴더엔 0.4.7~0.5.3 내려받기만 되고 적용 안 됨 → 자동 업데이트 적용 단계 문제, 원인 미조사). 0.5.4 패키지(해시 manifest 일치)의 exe·launcher·catalog·README·Scripts와 installed-version.json을 브리지로 직접 교체. 게임 폴더 모드 Lua는 게임 끈 채 앱 실행 시 자동 갱신.
- 11-30 00:55 0.5.5 (사용자 "원하는 수치를 원하는 만큼"): 동물 탭 번식/능력치/유전 3페이지. 유전: 게임 켠 채로 15m 안 가장 가까운 동물(GeneticsComponent) 유전 7개 읽기/쓰기(0~100), genes.txt READ/SET, 싱글·호스트만, 적용 후 OnRep_GeneticValues·OnCreatureLevelUpdated. 수치당 게임 상한·합계 상한 재검증 여부 미확인. Lua 29/29, self/layout 통과. Actions 46279564219 → codex/solo-items 9d26529. PC 설치 폴더에 0.5.5 직접 설치(해시 확인).

## PATCH-CHECK-2026-12-04 · Claude (예약 점검, 클라우드·PC 접근 없음)
- 패치: Week 261 (5주년) 빌드 V3.0.39.161024-rel-DangerousHorizons. 정확한 배포 시각은 Steam/patchbot에서 직접 확인 못 함(기사 12-04, 주간 일정상 12-03~04 추정). 핫픽스는 찾지 못함. 근거(제3자 기사): https://consolepcgaming.com/icarus-ue5-upgrade-is-still-in-testing-as-week-261-adds-mammoth-breeding/ (patchbot 목록은 아직 260까지만 보임)
- 주요: 털매머드 번식 활성화(목장 작업대 매머드 혈청, 모든 표현형, 매머드·사체에 표현형 표시, Phenotyper·유전 연구), Elysium 보안문·유리 발소리·안장 탈것 털 마스크 수정, 곰 탈것 애니메이션, 거북/토끼 펫, 개 목걸이·반다나, 여우 크기 수정, 양어장·정원 폭포·테라리엄·바이옴 인조 바위·두꺼운 유리벽·아크 용광로 T5 모델. UE5 전환은 아직 소수 테스트 중(일반 배포 아님).
- 대조: 새 지도/동굴/DLC, 엑조틱·메타 스폰·광맥·오일/효소 간헐천, 그래픽 설정 메뉴, 엔진/UE4SS 변경 언급 없음 → main.lua/map_observation.lua 지도 읽기, optimizer.js 영향 근거 없음.
- 위험 판단: 동물 탭 낮음~중간. animals.lua는 MountData.RowName(종)과 GeneticsComponent.CreatureUniqueVariation(표현형 번호)을 종 구분 없이 읽고, breeding-model.test.cjs 기준 교배 모델도 종 목록에 묶여 있지 않아 매머드가 새로 번식 가능해져도 코드상 막힐 곳은 못 찾음. 다만 매머드 표현형 이름·탈것 정보 창(UMG_StatDisplayMount 등)이 바뀌었는지는 실게임으로만 확인 가능. 새 건축물 아이템은 HUD 목록/아이콘 누락 수준. UE5가 정식 배포되면 UE4SS·클래스 이름 전체가 깨질 수 있어 그때 최우선 점검 필요.
- 한 일: 기록만. 코드 수정·배포 안 함(깨짐 근거 없음).
- 사용자 확인: 게임을 한 번 켠 뒤 HUD 설정 › 문제 해결 › '게임 업데이트 호환' 줄이 '정상'인지, 길들인 매머드가 있으면 탈것 정보 창을 열어 동물 탭에 능력치·표현형이 나오는지.
