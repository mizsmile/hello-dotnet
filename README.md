# GreetingLibrary

[![NuGet version](https://img.shields.io/nuget/v/GreetingLibrary.svg?style=flat&logo=nuget)](https://www.nuget.org/packages/GreetingLibrary/)
[![NuGet downloads](https://img.shields.io/nuget/dt/GreetingLibrary.svg?style=flat&logo=nuget)](https://www.nuget.org/packages/GreetingLibrary/)

**name** 문자열 파라미터를 받아 인사말을 반환하는 간단하고 직관적인 .NET 라이브러리입니다.  
NuGet 패키지 제작 및 배포 연습, 기본 문자열 처리 학습에 유용합니다.

## ✨ 주요 기능
- **GetGreeting** : 이름이 있으면 `"Hello, {name}!"` 반환
- `null` / 빈 문자열 입력 시 `"Hello!"` 반환
- `.NET 6, .NET 7, .NET 8` 지원

## 📦 설치

**NuGet 패키지 관리자 콘솔**
```powershell
Install-Package GreetingLibrary
```

**.NET CLI**
```bash
dotnet add package GreetingLibrary
```

## 🚀 사용 예제
```csharp
using GreetingLibrary;

Console.WriteLine(GreetingHelper.GetGreeting("Mihee")); // Hello, Mihee!
Console.WriteLine(GreetingHelper.GetGreeting("John"));  // Hello, John!
Console.WriteLine(GreetingHelper.GetGreeting(""));      // Hello!
```

## 🛠 API 설명

### `GetGreeting(string name)`
이름을 받아 `"Hello, {name}!"` 형식의 인사말을 반환합니다.

| 매개변수 | 설명 |
|----------|------|
| `name` | 인사할 대상 이름. `null` 또는 빈 문자열이면 `"Hello!"` 반환 |

## 📁 프로젝트 구조
```
GreetingLibrary/
 ├── GreetingLibrary.cs         # 인사말 생성 기능 구현
 ├── GreetingLibrary.csproj     # 프로젝트 설정 및 NuGet 메타데이터
 ├── README.md                  # 라이브러리 설명
 ├── LICENSE                    # 라이선스 파일
 └── .github/workflows/         # GitHub Actions 자동 배포 설정
```

## 🚚 NuGet.org / GitHub Actions 자동 배포
1. 기능 수정 후 버전 변경 (예: `1.0.0` → `1.0.1`)
2. Git 태그 생성 및 푸시
```bash
git tag v1.0.1
git push origin v1.0.1
```
3. GitHub Actions 실행 → NuGet.org 업로드 완료 🎉

## 📜 라이선스
이 프로젝트는 [MIT License](LICENSE)를 따릅니다.

## 📬 문의 / 기여
- 버그 제보: [Issues](https://github.com/username/GreetingLibrary/issues)
- 기여 방법:
  1. 저장소 Fork
  2. 기능 구현 후 Pull Request 생성
