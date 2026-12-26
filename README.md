# sods55143

**Dream30**은 Shape of Dreams용 비공식 모드입니다. 노트북의 발열을 줄이기 위해 활성 창은 30FPS, 백그라운드는 15FPS로 제한합니다. 안개와 빛 번짐은 유지하면서 전투 부하에 따라 화질을 조절합니다.

[최신판 v1.1 다운로드](https://github.com/lywjkl2-rgb/sods55143/releases/download/v1.1/Dream30-1.1.zip) · [v1.1 사용 안내](docs/v1.1.txt) · [v1.0 복구용](https://github.com/lywjkl2-rgb/sods55143/releases/download/v1.0/Dream30.zip) · [v1.0 안내](docs/v1.0.txt)

## 설치와 복구

1. 게임을 종료하고 위 다운로드 링크에서 ZIP을 받아 압축을 풉니다.
2. Steam에서 로컬 파일을 열고 게임의 Mods 폴더에 압축 안의 Dream30 폴더만 넣습니다. 최종 경로는 Mods/Dream30/Dream30.dll입니다.
3. 타이틀 화면의 Mods에서 Dream30을 켭니다. 모드가 렌더링 비율을 조절하려면 게임 내 동적 해상도를 끕니다.
4. 문제가 생기면 모드를 끄고 재시작합니다. 이전 버전으로 돌아가려면 게임 종료 후 Dream30 폴더를 v1.0으로 교체합니다.

## 버전별 검증

v1.0에서 화염지대의 순간적인 16~17FPS 저하가 보고됐습니다. v1.1은 느린 프레임이 연속될 때 더 빨리 대응하고, 환경 파티클 방출량과 그림자 거리도 조절합니다.

| 항목 | v1.0 | v1.1 |
|---|---:|---:|
| 렌더링 비율 하한 설정 | 75% | 60% |
| 16FPS 입력에서 최대 절감까지 | 24프레임 | 3프레임 |
| 성능 기록 간격 | 60초 | 5초 |
| 모의 테스트 통과 | 9개 | 13개 |

테스트는 프레임 시간 입력에 따른 제어 로직을 검증합니다. v1.1의 실제 화염지대 성능과 멀티플레이 호환성은 아직 확인하지 않았습니다.

## 빌드 및 테스트

Windows에서 .NET 8 SDK와 설치된 게임이 필요합니다. 설치 경로가 다르면 Dream30.csproj의 GameDir을 조정하세요. 빌드한 DLL과 about 폴더를 Dream30 폴더에 함께 넣습니다. 게임 라이브러리는 포함하지 않습니다.

~~~powershell
dotnet build Dream30.csproj -c Release
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /out:bin\Check.exe Governor.cs tests\Check11.txt tests\Compare.txt
.\bin\Check.exe
~~~

v1.0 테스트는 v1.0 태그에서 Check11.txt와 Compare.txt 대신 tests/Check.txt를 사용합니다.
