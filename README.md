# Ducky-App
DuckyHCMUT向けの多目的アプリケーション。自身のさらなる成長と、日本でのIT職への就職を目指し、「.NET応用」および「日本のIT」を学習するために開発しました。

## 構成

| 場所 | 内容 |
| --- | --- |
| `src/DuckyApp.RestServices` | ASP.NET Core Web API(.NET 10、Minimal API) |
| `src/DuckyApp.Web` | React + TypeScript(Vite) |

どちらも機能ごとにフォルダーを分けています(API は `Features/`、画面は `src/features/`)。

## 起動方法

必要なもの: .NET 10 SDK、Node.js

ターミナルを2つ開いて、リポジトリのルートで実行します。

```powershell
dotnet run --project src/DuckyApp.RestServices
```

```powershell
npm install --prefix src/DuckyApp.Web
npm run dev --prefix src/DuckyApp.Web
```

ブラウザーで http://localhost:5173 を開きます。`/api` へのリクエストは Vite が API(http://localhost:5199)へ転送します。
