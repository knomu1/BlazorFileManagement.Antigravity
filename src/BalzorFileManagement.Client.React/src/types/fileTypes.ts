/**
 * ファイルまたはフォルダーの項目情報を表す型定義です（C# FileItemDto と対応）。
 */
export interface FileItemDto {
  /** ファイルまたはフォルダー名 */
  name: string;
  /** ルート管理フォルダーからの相対パス */
  relativePath: string;
  /** フォルダーかどうか */
  isDirectory: boolean;
  /** ファイルサイズ（バイト単位、フォルダー時は null） */
  size?: number | null;
  /** ファイル拡張子（例: .txt、フォルダー時は空文字） */
  extension: string;
  /** 最終更新日時（ISO 8601 文字列） */
  lastModified: string;
  /** 人間が読みやすいフォーマット済みサイズ文字列 */
  formattedSize: string;
  /** 画像ファイルかどうか */
  isImage: boolean;
  /** テキストファイルかどうか */
  isText: boolean;
  /** PDFファイルかどうか */
  isPdf: boolean;
  /** Markdownファイルかどうか */
  isMarkdown: boolean;
}

/**
 * フォルダー内コンテンツの取得レスポンス型定義です（C# FolderContentDto と対応）。
 */
export interface FolderContentDto {
  /** 現在のフォルダー相対パス */
  currentPath: string;
  /** 親フォルダーの相対パス（ルート直下は空文字、ルート自体は null） */
  parentPath?: string | null;
  /** 含まれる項目一覧 */
  items: FileItemDto[];
}

/**
 * テキストファイル内容取得レスポンス型定義です（C# TextFileContentDto と対応）。
 */
export interface TextFileContentDto {
  /** 相対パス */
  relativePath: string;
  /** ファイル名 */
  fileName: string;
  /** テキスト内容 */
  content: string;
  /** ファイルサイズ（バイト単位） */
  size: number;
  /** 最終更新日時 */
  lastModified: string;
}

/**
 * フォルダー作成リクエスト型定義です。
 */
export interface CreateFolderRequest {
  /** 親フォルダー相対パス */
  parentPath: string;
  /** 作成するフォルダー名 */
  folderName: string;
}

/**
 * リネームリクエスト型定義です。
 */
export interface RenameItemRequest {
  /** 変更対象の相対パス */
  currentRelativePath: string;
  /** 新しい名前 */
  newName: string;
}

/**
 * 一括削除リクエスト型定義です。
 */
export interface BatchDeleteRequest {
  /** 削除対象の相対パス一覧 */
  relativePaths: string[];
}

/**
 * ZIP ダウンロードリクエスト型定義です。
 */
export interface ZipDownloadRequest {
  /** アーカイブ対象の相対パス一覧 */
  relativePaths: string[];
  /** 生成する ZIP ファイル名 */
  zipFileName: string;
}

/**
 * ファイル操作結果レスポンス型定義です。
 */
export interface FileOperationResult {
  /** 成功したかどうか */
  success: boolean;
  /** メッセージ */
  message: string;
  /** 影響を受けた項目数 */
  affectedCount: number;
}

