# CLAUDE.md

Claude Code がこのリポジトリで作業するときのルールです。構成と起動方法は [README.md](README.md) を参照してください。

## 進め方

- DB と API のコードは、学習のためリポジトリの持ち主が自分で書く。Claude は説明とレビューを担当し、頼まれたときだけコードを書く。
- 説明、コミットメッセージ、プルリクエストは日本語で書く。
- 日本語の添削は、プルリクエストを作る前に [docs/japanese-notes.md](docs/japanese-notes.md) に追記する。語彙と簡単な文法だけにし、入力ミスや変換ミス、個人や会社の情報は書かない。

## コードの置き場所

| プロジェクト | 置くもの |
| --- | --- |
| `DuckyApp.RestServices` | コントローラー、`Bootstrapper`(サービスの登録) |
| `DuckyApp.Business` | 業務の処理(サービス) |
| `DuckyApp.Dtos` | API で受け渡す DTO |
| `DuckyApp.Infrastructure` | `DuckyDbContext`、マッピング(`Configurations/`)、マイグレーション |
| `DuckyApp.Domain` | エンティティ、enum |
| `DuckyApp.Web` | 画面(React + TypeScript) |

- まだないプロジェクトは、必要になったときに作る。
- コントローラーは HTTP の処理だけを行い、業務の処理は `DuckyApp.Business` に書く。
- エンティティを API から直接返さず、DTO に変換する。

## C#

- 1ファイルにつき型は1つだけにする(class、record、interface、enum)。ファイル名は型の名前と同じにする。
- 名前空間はファイルスコープで書く(`namespace X { }` ではなく `namespace X;`)。EF Core が自動で作る `Migrations/` のファイルは、そのままにする。
- 受け取る DTO の名前は `RequestDto`、返す DTO の名前は `ResponseDto` で終わる(例: `CreatePurchaseOrderRequestDto`、`PurchaseOrderResponseDto`)。
- DTO とエンティティは、プロパティだけのクラスにする。引数のあるコンストラクターや位置指定の record は使わず、`new PurchaseOrder { ... }` の形で作る。
- DTO とエンティティの変換には AutoMapper を使い、`Profile` クラスは `DuckyApp.Business` に置く。ライセンスキーはリポジトリに入れない。
- 金額は `int` にする(円だけを扱うため)。
- 合計は DB に保存せず、毎回計算する。

## .csproj

- 空行を入れない。
- インデントはタブにする。

## 画面(TypeScript / React)

- 文末にセミコロンを付ける。
- `if` には必ず波かっこを付け、中身は別の行に書く。
- いろいろな場所で使える小さな関数をまとめたファイル(ヘルパー)の名前は、`-helper` で終わる(例: `money-helper.ts`)。

セミコロンと波かっこは、ESLint で確認できる。

## 共通

- コメントは日本語で書く。すでにある英語のコメントはそのままでよい。
- `.cmd` と `.bat` は ASCII 文字だけで書く(日本語を入れると正しく動かないため)。
- 日本語を含む `.ps1` は、BOM 付きの UTF-8 で保存する。
- パッケージのバージョンは固定する。`^`、`~`、`10.0.*` のような範囲指定は使わない。
- 省略記号は「…」ではなく、ピリオド3つの「...」を使う。

## Git

- `develop` から作業用のブランチを作る。`develop` に直接コミットしない。
- プルリクエストは `develop` に向けて作り、マージコミットでマージする。

## 確認コマンド

リポジトリのルートで実行する。

```powershell
dotnet build DuckyApp.slnx
npm run lint --prefix src/DuckyApp.Web
npm run build --prefix src/DuckyApp.Web
```
