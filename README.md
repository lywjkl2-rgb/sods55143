# sods55143

**Dream30 v1.2**는 Shape of Dreams의 노트북용 비공식 모드입니다. 게임 창은 30FPS, 백그라운드는 15FPS로 제한합니다.

[설치 ZIP 다운로드](https://github.com/lywjkl2-rgb/sods55143/releases/download/v1.2/Dream30-1.2.zip) · [설정 및 복구 안내](docs/v1.2.txt) · [v1.1 백업](https://github.com/lywjkl2-rgb/sods55143/releases/tag/v1.1) · [v1.0](https://github.com/lywjkl2-rgb/sods55143/releases/tag/v1.0)

## 설치

게임을 종료하고 Steam의 로컬 파일 탐색에서 게임 폴더를 엽니다. ZIP 안의 Dream30 폴더를 Mods 아래에 넣고 타이틀 화면에서 Dream30 v1.2를 활성화합니다. 최종 경로는 Mods/Dream30/Dream30.dll입니다. 모드가 렌더링 비율을 조절하려면 게임 내 동적 해상도를 끕니다.

## 변경 사항

| 항목 | v1.1 | v1.2 |
|---|---:|---:|
| 렌더링 비율 상한 범위 | 60~90% | 50~80% |
| 그림자 거리 범위 | 65~100% | 0~70% |
| 반복 환경 파티클 방출률 | 30~100% | 10~55% |
| 16FPS 입력에서 최고 절감 진입 | 3프레임 | 2프레임 |
| 모의 테스트 통과 | 13개 | 23개 |

방 이동 중에만 비동기 로딩과 업로드에 시간을 더 배정하고, 진입 직후에는 그래픽 부하를 미리 낮춥니다. 환경 효과와 전투 파티클을 줄여도 안개와 빛 번짐 설정은 유지합니다. 전환 시간은 transitionMs에, 전환 외 프레임은 별도 구간에 기록합니다. 게임 시작 시간과 자동 저장은 조정하지 않습니다.

제어 로직 테스트는 프레임 입력과 모의 Unity 설정으로 수행했습니다. 실제 게임에서 로딩 시간 단축, 30FPS 유지, 공격 표시 가독성과 멀티플레이는 추가 검증이 필요합니다.

## 빌드 및 테스트

Windows, .NET 8 SDK, 설치된 게임이 필요합니다. 설치 경로가 다르면 GameDir을 수정하세요. 빌드 결과의 Dream30.dll과 about 폴더를 함께 배포합니다. 제어 로직 테스트만 실행할 때는 게임 파일이 필요 없습니다.

~~~powershell
dotnet build Dream30.csproj -c Release
dotnet run --project tests/Check12.csproj
~~~

이전 버전별 테스트 방법은 해당 Git 태그의 README를 참고하세요.
