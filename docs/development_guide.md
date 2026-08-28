# Blazor WASM / React + ASP.NET Core Web API ファイル管理システム 開発ガイド

本ドキュメントは、**C# .NET 8.0 Web API** をバックエンドとし、**Blazor WebAssembly (標準版 / Radzen版)** および **React (TypeScript) 版** のマルチフロントエンド構成に対応したサーバーファイル管理Webアプリケーションのアーキテクチャおよび操作仕様書です。

---

## 1. 全体アーキテクチャ & マルチフロントエンド構成

```mermaid
graph TD
    subgraph ServerHost ["ASP.NET Core Web API (ポート: 5129)"]
        API["Web API Endpoints (/api/files...)"]
        Storage["FileStorageService (ローカルファイル操作)"]
        HostEngine["静的ファイル配信 & SPAフォールバック"]
    end

    subgraph Frontends ["選択可能なフロントエンド"]
        FE1["✨ React + TypeScript 版 (Lucide / react-markdown) ★現在有効"]
        FE2["🎨 Blazor WASM Radzen UI 版 (Radzen.Blazor)"]
        FE3["📋 Blazor WASM 標準 Bootstrap 版"]
    end

    HostEngine -->|"appsettings.json: Frontend:Mode"| FE1
    HostEngine -.-> FE2
    HostEngine -.-> FE3
    Storage <--> FS[("ManagedStorage フォルダー")]
```

### 1.1 フロントエンドの切り替え方法 (`appsettings.json`)

[`src/BalzorFileManagement.Server/appsettings.json`](file:///c:/Work/Git/Anitigravity/BalzorFileManagement/src/BalzorFileManagement.Server/appsettings.json) の `Frontend:Mode` で配信画面を即座に切り替え可能です：

```json
{
  "Frontend": {
    "Mode": "React"  // "React" または "Blazor" を指定
  }
}
```

- `"React"`: React + TypeScript (Vite ビルド成果物 `dist/`) を配信
- `"Blazor"`: Blazor WebAssembly (`Client.Radzen` または `Client`) を配信

---

## 2. 各フロントエンドの実装比較

| 機能 | React + TypeScript 版 | Blazor WASM Radzen 版 | Blazor WASM 標準版 |
| :--- | :--- | :--- | :--- |
| **言語・フレームワーク** | React 18 / TypeScript / Vite | C# / Blazor WebAssembly | C# / Blazor WebAssembly |
| **UI コンポーネント** | Lucide React + Bootstrap 5 | Radzen.Blazor (DataGrid/Card) | Bootstrap 5 + BI Icons |
| **Markdown Viewer** | `react-markdown` + `remark-gfm` | `Markdig` + Radzen Dialog | `Markdig` + 標準 Modal |
| **一括操作 / ZIP** | 一括選択 & ZIPダウンロード | 一括選択 & ZIPダウンロード | 一括選択 & ZIPダウンロード |
| **ドラッグ＆ドロップ** | 全画面ドロップゾーン | 全画面ドロップゾーン | 全画面ドロップゾーン |
| **配信方式** | Web API 単一ホスト | Web API 単一ホスト | Web API 単一ホスト |

---

## 3. 起動 & 開発手順

### 3.1 VS Code での F5 デバッグ起動
キーボードの **<kbd>F5</kbd>** を押下するだけで、Web API サーバーが起動し、自動的にブラウザが開きます。

### 3.2 React クライアントの単体ビルド
```powershell
cd src/BalzorFileManagement.Client.React
npm run build
```

### 3.3 ユニットテストの実行
```powershell
cd src
dotnet test BalzorFileManagement.sln
```
