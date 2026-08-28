# 1回の指示で本プロジェクトをゼロから完全再現するためのプロンプト

本ドキュメントは、AIアシスタントに対して**1回のプロンプト送信で本ファイル管理システム（Web API + Blazor WASM + Radzen UI版 + React TS版 + 自動テスト + F5デバッグ環境）をゼロから完全構築させるためのマスタープロンプト**です。

---

## 📋 コピー＆ペースト用 マスタープロンプト

以下のテキストブロック全体をコピーし、新しいチャットにそのまま送信してください。

```markdown
# C# .NET 8.0 & React/Blazor マルチフロントエンド サーバーファイル管理システム 完全構築指示書

C# .NET 8.0 による ASP.NET Core Web API をバックエンドとし、サーバーPC上のローカルファイルを管理するWebアプリケーションをゼロから構築してください。
フロントエンドは「Blazor WASM (標準版)」「Blazor WASM (Radzen UI版)」「React + TypeScript (Vite版)」の3種類を構築し、Web API 単体の起動（単一ポート）で配信画面を切り替えられる構成にしてください。

以下の要件、アーキテクチャ、仕様、およびコーディング規約を完全に遵守して、すべてのプロジェクト作成、コード実装、自動テスト、ビルド確認までノンストップで完了させてください。

---

## 1. ソリューション & プロジェクト構成

ルートフォルダー配下の `src/` ディレクトリに以下の .NET 8.0 ソリューションを構築してください。

```
src/
├── BalzorFileManagement.sln
├── Directory.Build.props                         # 全プロジェクトで XML ドキュメント出力を有効化
│
├── BalzorFileManagement.Shared/                  # [共通モデル]
│   └── Models/                                  # DTO (FileItemDto, FolderContentDto, Request/Result群)
│
├── BalzorFileManagement.Server/                  # [Web API & SPA/WASM ホスト]
│   ├── Controllers/FilesController.cs           # ファイル操作 REST API
│   ├── Services/FileStorageService.cs           # ローカルファイル・ZIP・セキュリティ操作
│   ├── ManagedStorage/                          # 管理対象ディレクトリ (初期サンプル画像・MD等を生成)
│   └── appsettings.json                         # "Frontend:Mode": "React" | "Blazor" で配信切替
│
├── BalzorFileManagement.Client/                  # [フロントエンド 1: Blazor WASM (標準Bootstrap)]
│   ├── Pages/Home.razor                         # リスト/グリッド、検索、ソート、DnD、一括操作
│   ├── Components/                              # 各種モーダル (Confirm, TextInput, Preview, Details)
│   └── Services/FileApiClient.cs
│
├── BalzorFileManagement.Client.Radzen/           # [フロントエンド 2: Blazor WASM (Radzen UI版)]
│   ├── Pages/Home.razor                         # RadzenDataGrid, RadzenCard, RadzenSelectBar
│   ├── Dialogs/                                 # DialogService によるモーダル群 & MD Viewer
│   └── Services/FileApiClient.cs
│
├── BalzorFileManagement.Client.React/            # [フロントエンド 3: React 18 + TypeScript + Vite]
│   ├── src/App.tsx                              # メイン画面 (Lucide React + Bootstrap 5)
│   ├── src/components/                          # Toolbar, ListView, GridView, Modals
│   ├── src/api/fileApiClient.ts                 # Axios API クライアント
│   └── dist/                                    # Vite ビルド成果物 (Serverから静的配信)
│
└── BalzorFileManagement.Tests/                   # [テスト基盤]
    └── FileStorageServiceTests.cs               # xUnit によるパストラバーサル・CRUD・ZIPテスト (13件)
```

---

## 2. バックエンド (Web API) 要件

### 2.1 セキュリティ & パストラバーサル防止
- ルートフォルダー（`ManagedStorage`）の外側への遡りアクセス（例: `../../`, `..\..\Windows` 等）を厳密に遮断し、`UnauthorizedAccessException` をスローして 400 Bad Request を返すセキュアなパス解決メソッド（`ResolveSecurePath`）を実装すること。
- `appsettings.json` の `BlockedExtensions`（`.exe`, `.bat`, `.cmd`, `.sh` 等）に定義された危険な拡張子のアップロードおよびリネームを遮断すること。

### 2.2 API エンドポイント
1. `GET /api/files?path={relPath}&search={keyword}` : フォルダー内一覧取得
2. `GET /api/files/download?path={relPath}` : ファイル個別ダウンロード
3. `GET /api/files/view?path={relPath}` : インラインプレビュー配信（画像・PDF等）
4. `GET /api/files/text?path={relPath}` : テキスト内容取得（UTF-8）
5. `POST /api/files/upload` : マルチパートファイルアップロード
6. `POST /api/files/folder` : 新規フォルダー作成
7. `POST /api/files/rename` : ファイル・フォルダーの名前変更
8. `DELETE /api/files?path={relPath}` : ファイル・フォルダーの削除
9. `POST /api/files/download-zip` : 複数項目のサーバーサイド ZIP 圧縮ダウンロード
10. `POST /api/files/delete-multiple` : 複数項目の一括削除

### 2.3 単一ホスティング (SPA / WASM ハイブリッド配信)
`Server/Program.cs` にて、`appsettings.json` の `"Frontend": { "Mode": "React" }` の場合は `Client.React/dist` の静的ファイルを配信し、`"Blazor"` の場合は `UseBlazorFrameworkFiles()` を通じて Blazor WASM を配信する動的ルーティングを構成すること。

---

## 3. フロントエンド共通機能要件

3つのフロントエンド（Blazor標準 / Blazor Radzen / React TS）すべてで以下の同一機能を実装してください：

1. **📁 パンくずナビゲーション & 階層移動**: 階層パス表示、クリック移動、「上へ」ボタン
2. **🔄 ビュー切り替え**:
   - **詳細リスト表示 (テーブル)**: ソート（名前・サイズ・更新日時）、チェックボックス、アクションボタン
   - **サムネイル・カードグリッド表示**: 画像ファイル（PNG, JPG, SVG 等）を直接サムネイルとして埋め込み表示
3. **🔍 リアルタイム検索 & ソート**: ファイル名での絞り込み、項目タイプ（フォルダー優先）＋各種キーソート
4. **📦 複数選択 & 一括操作バー**: 全選択/個別選択、1件以上選択時の「ZIP一括ダウンロード」「一括削除」
5. **🎯 ドラッグ＆ドロップ**: ブラウザ画面へのファイルドロップによる直接アップロード（全画面ハイライト付き）
6. **👁️ Markdown Viewer**:
   - `.md` ファイルクリック時に GitHub 風の装飾スタイルで HTML レンダリング表示
   - 「プレビュー (HTML)」と「Raw (Markdownソース)」のワンクリック切り替え
   - Blazor 側は `Markdig`、React 側は `react-markdown` + `remark-gfm` を採用
7. **💬 モーダルダイアログ群**:
   - 新規フォルダー作成モーダル
   - 名前変更モーダル
   - ファイル詳細プロパティモーダル（パス、バイト数、更新日時、拡張子、プレビュー可否）
   - 削除・一括削除確認ダイアログ

---

## 4. テスト & 品質保証要件

1. `BalzorFileManagement.Tests` プロジェクトに `xUnit` + `Moq` による網羅的ユニットテストを作成すること。
2. 以下のテストケースを含め、すべて `dotnet test` でグリーン（合格）になること：
   - パストラバーサル防止（`../../` など複数パターン）
   - 初期コンテンツ取得
   - ファイル保存 & テキスト読み取り
   - 禁止拡張子アップロード拒否（`.exe`, `.bat`, `.cmd`）
   - フォルダー作成・リネーム・単一削除・一括削除
   - ZIP アーカイブ生成 & 展開整合性

---

## 5. コーディング規約 & 開発環境設定

1. **日本語ドキュメントコメント**:
   - C# のすべてのクラス、DTO、インターフェース、メソッド、コンポーネントパラメータに日本語の XML ドキュメントコメント（`/// <summary>...</summary>`）を記述すること。
   - TypeScript / React のすべての型定義、API関数、コンポーネントに日本語 JSDoc / コメントを記述すること。
2. **VS Code F5 デバッグ環境**:
   - `.vscode/launch.json` および `.vscode/tasks.json` を構成し、F5 キー押下で Web API が起動し、ブラウザが自動で開いてアプリを確認できるようにすること。
3. **初期確認用サンプルデータ**:
   - 起動時に `ManagedStorage` 内に「ドキュメント（MDファイル含む）」、「画像（サンプルSVG・PNG）」、「ようこそ.txt」を自動生成すること。

すべてのプロジェクト作成からコード実装、Reactのビルド (`npm run build`)、.NETのビルド (`dotnet build`)、テスト実行 (`dotnet test`) まで自動で完了させてください。
```

