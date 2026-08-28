import axios from 'axios';
import type {
  FolderContentDto,
  TextFileContentDto,
  FileItemDto,
  FileOperationResult,
  CreateFolderRequest,
  RenameItemRequest,
  BatchDeleteRequest,
  ZipDownloadRequest
} from '../types/fileTypes';

/**
 * 拡張子からファイル種別を判定し、DTOのプレビュープロパティを補完します。
 */
function enrichFileItem(item: FileItemDto): FileItemDto {
  const ext = (item.extension || '').toLowerCase();
  const isImage = !item.isDirectory && ['.jpg', '.jpeg', '.png', '.gif', '.bmp', '.webp', '.svg'].includes(ext);
  const isMarkdown = !item.isDirectory && ext === '.md';
  const isText = !item.isDirectory && (isMarkdown || ['.txt', '.log', '.json', '.xml', '.csv', '.cs', '.js', '.ts', '.html', '.css', '.yml', '.yaml'].includes(ext));
  const isPdf = !item.isDirectory && ext === '.pdf';

  return {
    ...item,
    isImage,
    isMarkdown,
    isText,
    isPdf
  };
}

/**
 * フォルダー内コンテンツ一覧を取得します。
 * @param relativePath ルートからの相対パス
 * @param searchPattern 検索キーワード
 */
export async function getFolderContent(relativePath?: string, searchPattern?: string): Promise<FolderContentDto> {
  const params = new URLSearchParams();
  if (relativePath) params.append('path', relativePath);
  if (searchPattern) params.append('search', searchPattern);

  const query = params.toString() ? `?${params.toString()}` : '';
  const response = await axios.get<FolderContentDto>(`/api/files${query}`);
  const data = response.data;
  data.items = (data.items || []).map(enrichFileItem);
  return data;
}

/**
 * テキストファイルの内容を取得します。
 * @param relativePath 対象ファイルの相対パス
 */
export async function getTextFileContent(relativePath: string): Promise<TextFileContentDto> {
  const response = await axios.get<TextFileContentDto>(`/api/files/text?path=${encodeURIComponent(relativePath)}`);
  return response.data;
}

/**
 * 新しいフォルダーを作成します。
 * @param parentPath 親フォルダーの相対パス
 * @param folderName 新規フォルダー名
 */
export async function createFolder(parentPath: string, folderName: string): Promise<FileItemDto> {
  const request: CreateFolderRequest = { parentPath, folderName };
  const response = await axios.post<FileItemDto>('/api/files/folder', request);
  return enrichFileItem(response.data);
}

/**
 * ファイルまたはフォルダーの名前を変更します。
 * @param currentRelativePath 変更対象の相対パス
 * @param newName 新しい名前
 */
export async function renameItem(currentRelativePath: string, newName: string): Promise<FileItemDto> {
  const request: RenameItemRequest = { currentRelativePath, newName };
  const response = await axios.post<FileItemDto>('/api/files/rename', request);
  return enrichFileItem(response.data);
}

/**
 * ファイルまたはフォルダーを削除します。
 * @param relativePath 削除対象の相対パス
 */
export async function deleteItem(relativePath: string): Promise<FileOperationResult> {
  const response = await axios.delete<FileOperationResult>(`/api/files?path=${encodeURIComponent(relativePath)}`);
  return response.data;
}

/**
 * 複数項目を一括削除します。
 * @param relativePaths 削除対象の相対パス一覧
 */
export async function deleteMultipleItems(relativePaths: string[]): Promise<FileOperationResult> {
  const request: BatchDeleteRequest = { relativePaths };
  const response = await axios.post<FileOperationResult>('/api/files/delete-multiple', request);
  return response.data;
}

/**
 * 選択項目を ZIP 圧縮してダウンロードします。
 * @param relativePaths アーカイブ対象の相対パス一覧
 * @param zipFileName ZIP ファイル名
 */
export async function downloadZip(relativePaths: string[], zipFileName: string = 'archive.zip'): Promise<Blob> {
  const request: ZipDownloadRequest = { relativePaths, zipFileName };
  const response = await axios.post('/api/files/download-zip', request, { responseType: 'blob' });
  return response.data;
}

/**
 * ファイルをアップロードします。
 * @param parentPath アップロード先の親フォルダー相対パス
 * @param file アップロードする File オブジェクト
 * @param overwrite 上書きするかどうか
 */
export async function uploadFile(parentPath: string, file: File, overwrite: boolean = false): Promise<FileItemDto> {
  const formData = new FormData();
  formData.append('file', file);
  formData.append('parentPath', parentPath || '');
  formData.append('overwrite', String(overwrite));

  const response = await axios.post<FileItemDto>('/api/files/upload', formData);
  return enrichFileItem(response.data);
}

/**
 * ファイルダウンロード URL を取得します。
 * @param relativePath 相対パス
 */
export function getDownloadUrl(relativePath: string): string {
  return `/api/files/download?path=${encodeURIComponent(relativePath)}`;
}

/**
 * プレビュー配信用 URL を取得します。
 * @param relativePath 相対パス
 */
export function getViewUrl(relativePath: string): string {
  return `/api/files/view?path=${encodeURIComponent(relativePath)}`;
}

