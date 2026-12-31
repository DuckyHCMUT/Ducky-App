# Ducky-App
DuckyHCMUT向けの多目的アプリケーション。自身のさらなる成長と、日本でのIT職への就職を目指し、「.NET応用」および「日本のIT」を学習するために開発しました。

## 構成

| 場所 | 内容 |
| --- | --- |
| `src/DuckyApp.RestServices` | ASP.NET Core Web API(.NET 10、Minimal API) |
| `src/DuckyApp.Web` | React + TypeScript(Vite) |

どちらも機能ごとにフォルダーを分けています(API は `Features/`、画面は `src/features/`)。

## 起動方法

必要なもの: .NET 10 SDK、Node.js 24 以降

リポジトリのルートで実行します。API と画面がまとめて起動し、ブラウザーが開きます。

```powershell
.\start.cmd
```

`Ctrl+C` で両方とも停止します。「バッチ ジョブを終了しますか (Y/N)?」(Terminate batch job)と表示されたら `Y` を入力します。

### 別々に起動する場合

ターミナルを2つ開いて、リポジトリのルートで実行します。

```powershell
dotnet run --project src/DuckyApp.RestServices
```

```powershell
npm install --prefix src/DuckyApp.Web
npm run dev --prefix src/DuckyApp.Web
```

ブラウザーで http://localhost:5173 を開きます。`/api` へのリクエストは Vite が API(http://localhost:5199)へ転送します。

## コードチェック

ESLint で画面側のコードを確認します。末尾に `-- --fix` を付けると、直せるものは自動で修正されます。

```powershell
npm run lint --prefix src/DuckyApp.Web
```
