import { useState, useEffect, useMemo, useCallback } from 'react';
import 'bootstrap/dist/css/bootstrap.min.css';
import 'bootstrap-icons/font/bootstrap-icons.css';
import { UploadCloud, CheckCircle2, AlertCircle } from 'lucide-react';
import type { FileItemDto, FolderContentDto } from './types/fileTypes';
import {
  getFolderContent,
  createFolder,
  renameItem,
  deleteItem,
  deleteMultipleItems,
  downloadZip,
  uploadFile
} from './api/fileApiClient';
import { Toolbar } from './components/Toolbar';
import { BatchActionBar } from './components/BatchActionBar';
import { FileListView } from './components/FileListView';
import { FileGridView } from './components/FileGridView';
import { CreateFolderModal } from './components/modals/CreateFolderModal';
import { RenameModal } from './components/modals/RenameModal';
import { FileDetailsModal } from './components/modals/FileDetailsModal';
import { FileViewerModal } from './components/modals/FileViewerModal';
import { ConfirmModal } from './components/modals/ConfirmModal';

interface BreadcrumbItem {
  name: string;
  path: string;
}

/**
 * ファイル管理システム React メインアプリケーションコンポーネントです。
 */
export function App() {
  // フォルダー状態
  const [currentFolder, setCurrentFolder] = useState<FolderContentDto | null>(null);
  const [isLoading, setIsLoading] = useState<boolean>(true);
  const [searchKeyword, setSearchKeyword] = useState<string>('');
  const [viewMode, setViewMode] = useState<'list' | 'grid'>('list');
  const [sortKey, setSortKey] = useState<'Name' | 'Size' | 'Date'>('Name');
  const [sortAscending, setSortAscending] = useState<boolean>(true);

  // 選択項目
  const [selectedPaths, setSelectedPaths] = useState<Set<string>>(new Set());

  // アップロード・処理中状態
  const [isUploading, setIsUploading] = useState<boolean>(false);
  const [uploadProgressText, setUploadProgressText] = useState<string>('');
  const [isProcessingBatch, setIsProcessingBatch] = useState<boolean>(false);
  const [isDragOver, setIsDragOver] = useState<boolean>(false);

  // 通知メッセージ
  const [notification, setNotification] = useState<{ message: string; isSuccess: boolean } | null>(null);

  // 各種モーダル状態
  const [isCreateFolderOpen, setIsCreateFolderOpen] = useState<boolean>(false);
  const [renameTarget, setRenameTarget] = useState<FileItemDto | null>(null);
  const [detailsTarget, setDetailsTarget] = useState<FileItemDto | null>(null);
  const [viewerTarget, setViewerTarget] = useState<FileItemDto | null>(null);
  const [deleteTarget, setDeleteTarget] = useState<FileItemDto | null>(null);
  const [isBatchDeleteOpen, setIsBatchDeleteOpen] = useState<boolean>(false);

  // 通知表示ヘルパー
  const showNotification = useCallback((message: string, isSuccess: boolean) => {
    setNotification({ message, isSuccess });
    setTimeout(() => {
      setNotification((prev) => (prev?.message === message ? null : prev));
    }, 4000);
  }, []);

  // フォルダー内容の読み込み
  const loadFolder = useCallback(async (relativePath: string = '') => {
    setIsLoading(true);
    setSelectedPaths(new Set());

    try {
      const data = await getFolderContent(relativePath);
      setCurrentFolder(data);
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'フォルダー読み込みエラー';
      showNotification(errorMsg, false);
    } finally {
      setIsLoading(false);
    }
  }, [showNotification]);

  useEffect(() => {
    loadFolder('');
  }, [loadFolder]);

  // パンくずリスト計算
  const breadcrumbs = useMemo<BreadcrumbItem[]>(() => {
    if (!currentFolder?.currentPath) return [];
    const parts = currentFolder.currentPath.split('/').filter(Boolean);
    let acc = '';
    return parts.map((part) => {
      acc = acc ? `${acc}/${part}` : part;
      return { name: part, path: acc };
    });
  }, [currentFolder]);

  // ソート & 検索適用済みファイル一覧
  const displayedItems = useMemo<FileItemDto[]>(() => {
    if (!currentFolder?.items) return [];

    let items = [...currentFolder.items];

    if (searchKeyword.trim()) {
      const keyword = searchKeyword.toLowerCase();
      items = items.filter((i) => i.name.toLowerCase().includes(keyword));
    }

    items.sort((a, b) => {
      // ディレクトリを常に先頭に配置
      if (a.isDirectory !== b.isDirectory) {
        return a.isDirectory ? -1 : 1;
      }

      let cmp = 0;
      if (sortKey === 'Size') {
        const sizeA = a.size ?? 0;
        const sizeB = b.size ?? 0;
        cmp = sizeA - sizeB;
      } else if (sortKey === 'Date') {
        cmp = new Date(a.lastModified).getTime() - new Date(b.lastModified).getTime();
      } else {
        cmp = a.name.localeCompare(b.name, 'ja');
      }

      return sortAscending ? cmp : -cmp;
    });

    return items;
  }, [currentFolder, searchKeyword, sortKey, sortAscending]);

  // ソート変更
  const handleSortChange = (key: 'Name' | 'Size' | 'Date') => {
    if (sortKey === key) {
      setSortAscending((prev) => !prev);
    } else {
      setSortKey(key);
      setSortAscending(true);
    }
  };

  // 選択操作
  const toggleSelectAll = (checked: boolean) => {
    if (checked) {
      setSelectedPaths(new Set(displayedItems.map((i) => i.relativePath)));
    } else {
      setSelectedPaths(new Set());
    }
  };

  const toggleSelectItem = (path: string) => {
    setSelectedPaths((prev) => {
      const next = new Set(prev);
      if (next.has(path)) {
        next.delete(path);
      } else {
        next.add(path);
      }
      return next;
    });
  };

  // 階層移動
  const handleNavigate = (path: string) => {
    setSearchKeyword('');
    loadFolder(path);
  };

  const handleGoToParent = () => {
    if (currentFolder?.parentPath !== undefined && currentFolder.parentPath !== null) {
      handleNavigate(currentFolder.parentPath);
    } else if (currentFolder?.currentPath) {
      handleNavigate('');
    }
  };

  // 項目クリック
  const handleItemClick = (item: FileItemDto) => {
    if (item.isDirectory) {
      handleNavigate(item.relativePath);
    } else if (item.isImage || item.isText || item.isPdf || item.isMarkdown) {
      setViewerTarget(item);
    }
  };

  // ファイルアップロード処理
  const handleUploadFiles = async (files: FileList | File[]) => {
    if (!files || files.length === 0) return;

    setIsUploading(true);
    let successCount = 0;
    const parentPath = currentFolder?.currentPath || '';

    try {
      for (let i = 0; i < files.length; i++) {
        const file = files[i];
        setUploadProgressText(`${i + 1} / ${files.length} 件: ${file.name}`);
        await uploadFile(parentPath, file);
        successCount++;
      }

      showNotification(`${successCount} 件のファイルをアップロードしました。`, true);
      loadFolder(parentPath);
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'アップロードエラー';
      showNotification(errorMsg, false);
    } finally {
      setIsUploading(false);
      setUploadProgressText('');
    }
  };

  // ドラッグ＆ドロップイベント
  const handleDragOver = (e: React.DragEvent) => {
    e.preventDefault();
    setIsDragOver(true);
  };

  const handleDragLeave = (e: React.DragEvent) => {
    e.preventDefault();
    setIsDragOver(false);
  };

  const handleDrop = (e: React.DragEvent) => {
    e.preventDefault();
    setIsDragOver(false);
    if (e.dataTransfer.files && e.dataTransfer.files.length > 0) {
      handleUploadFiles(e.dataTransfer.files);
    }
  };

  // 新規フォルダー作成
  const handleCreateFolder = async (folderName: string) => {
    setIsCreateFolderOpen(false);
    const parentPath = currentFolder?.currentPath || '';
    try {
      const created = await createFolder(parentPath, folderName);
      showNotification(`フォルダー「${created.name}」を作成しました。`, true);
      loadFolder(parentPath);
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'フォルダー作成エラー';
      showNotification(errorMsg, false);
    }
  };

  // リネーム
  const handleRename = async (newName: string) => {
    if (!renameTarget) return;
    const target = renameTarget;
    setRenameTarget(null);

    try {
      const result = await renameItem(target.relativePath, newName);
      showNotification(`名前を「${result.name}」に変更しました。`, true);
      loadFolder(currentFolder?.currentPath || '');
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : '名前変更エラー';
      showNotification(errorMsg, false);
    }
  };

  // 単一削除
  const handleDelete = async () => {
    if (!deleteTarget) return;
    const target = deleteTarget;
    setDeleteTarget(null);

    try {
      const result = await deleteItem(target.relativePath);
      showNotification(result.message, result.success);
      loadFolder(currentFolder?.currentPath || '');
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : '削除エラー';
      showNotification(errorMsg, false);
    }
  };

  // 一括削除
  const handleBatchDelete = async () => {
    setIsBatchDeleteOpen(false);
    if (selectedPaths.size === 0) return;

    setIsProcessingBatch(true);
    try {
      const result = await deleteMultipleItems(Array.from(selectedPaths));
      showNotification(result.message, result.success);
      loadFolder(currentFolder?.currentPath || '');
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : '一括削除エラー';
      showNotification(errorMsg, false);
    } finally {
      setIsProcessingBatch(false);
    }
  };

  // ZIP 一括ダウンロード
  const handleDownloadZip = async () => {
    if (selectedPaths.size === 0) return;

    setIsProcessingBatch(true);
    const folderName = currentFolder?.currentPath ? currentFolder.currentPath.split('/').pop() : 'root';
    const zipFileName = `${folderName}_files.zip`;

    try {
      const blob = await downloadZip(Array.from(selectedPaths), zipFileName);
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = zipFileName;
      document.body.appendChild(a);
      a.click();
      document.body.removeChild(a);
      window.URL.revokeObjectURL(url);
      showNotification(`${selectedPaths.size} 件の項目を ZIP ダウンロードしました。`, true);
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'ZIPダウンロードエラー';
      showNotification(errorMsg, false);
    } finally {
      setIsProcessingBatch(false);
    }
  };

  return (
    <div
      className="min-vh-100 bg-light position-relative"
      onDragOver={handleDragOver}
      onDragLeave={handleDragLeave}
      onDrop={handleDrop}
    >
      {/* ドラッグ＆ドロップ オーバーレイ */}
      {isDragOver && (
        <div
          className="position-fixed top-0 start-0 w-100 h-100 d-flex flex-column justify-content-center align-items-center bg-dark bg-opacity-75 text-white"
          style={{ zIndex: 1050, pointerEvents: 'none' }}
        >
          <UploadCloud size={80} className="text-primary mb-3 animate-bounce" />
          <h3 className="fw-bold">ファイルをドロップしてアップロード</h3>
          <p className="text-light">現在のフォルダーにアップロードされます</p>
        </div>
      )}

      {/* トップナビゲーションバー */}
      <header className="navbar navbar-expand navbar-dark bg-dark px-4 py-2 shadow-sm">
        <div className="container-fluid px-0 d-flex justify-content-between align-items-center">
          <div className="d-flex align-items-center">
            <span className="navbar-brand mb-0 h1 fw-bold fs-5 text-white">
              <i className="bi bi-folder2-open text-primary me-2"></i>
              Blazor File Management
            </span>
            <span className="badge bg-primary rounded-pill me-2">React + TypeScript 版</span>
            <span className="text-secondary small d-none d-md-inline">ASP.NET Core Web API 連携</span>
          </div>
          <div>
            <a href="/swagger" target="_blank" rel="noreferrer" className="btn btn-outline-light btn-sm">
              <i className="bi bi-code-slash me-1"></i>Swagger API
            </a>
          </div>
        </div>
      </header>

      {/* メインコンテンツエリア */}
      <main className="container-fluid px-4 py-3">
        {/* 通知アラート */}
        {notification && (
          <div
            className={`alert alert-${notification.isSuccess ? 'success' : 'danger'} alert-dismissible fade show py-2 mb-3 shadow-sm d-flex align-items-center`}
            role="alert"
          >
            {notification.isSuccess ? (
              <CheckCircle2 size={18} className="me-2 flex-shrink-0" />
            ) : (
              <AlertCircle size={18} className="me-2 flex-shrink-0" />
            )}
            <div className="flex-grow-1">{notification.message}</div>
            <button
              type="button"
              className="btn-close py-2"
              onClick={() => setNotification(null)}
              aria-label="閉じる"
            ></button>
          </div>
        )}

        {/* アップロード中表示 */}
        {isUploading && (
          <div className="alert alert-info py-2 mb-3 shadow-sm d-flex align-items-center">
            <div className="spinner-border spinner-border-sm text-info me-2" role="status"></div>
            <span>ファイルをアップロード中... ({uploadProgressText})</span>
          </div>
        )}

        {/* ツールバー */}
        <Toolbar
          currentPath={currentFolder?.currentPath || ''}
          breadcrumbs={breadcrumbs}
          searchKeyword={searchKeyword}
          viewMode={viewMode}
          isLoading={isLoading}
          onSearchChange={setSearchKeyword}
          onViewModeChange={setViewMode}
          onNavigate={handleNavigate}
          onGoToParent={handleGoToParent}
          onRefresh={() => loadFolder(currentFolder?.currentPath || '')}
          onCreateFolder={() => setIsCreateFolderOpen(true)}
          onFilesSelected={handleUploadFiles}
        />

        {/* 一括操作バー */}
        <BatchActionBar
          selectedCount={selectedPaths.size}
          isProcessing={isProcessingBatch}
          onDownloadZip={handleDownloadZip}
          onDeleteBatch={() => setIsBatchDeleteOpen(true)}
          onClearSelection={() => setSelectedPaths(new Set())}
        />

        {/* 一覧表示エリア */}
        {isLoading ? (
          <div className="card shadow-sm border-0 py-5 text-center">
            <div className="spinner-border text-primary mx-auto" role="status">
              <span className="visually-hidden">読み込み中...</span>
            </div>
            <p className="text-muted mt-2 mb-0">読み込んでいます...</p>
          </div>
        ) : displayedItems.length === 0 ? (
          <div className="card shadow-sm border-0 py-5 text-center text-muted">
            <i className="bi bi-inbox display-4 d-block mb-2 text-secondary"></i>
            {searchKeyword ? '条件に一致する項目が見つかりませんでした。' : 'このフォルダーは空です。'}
          </div>
        ) : viewMode === 'list' ? (
          <FileListView
            items={displayedItems}
            selectedPaths={selectedPaths}
            sortKey={sortKey}
            sortAscending={sortAscending}
            onSortChange={handleSortChange}
            onToggleSelectAll={toggleSelectAll}
            onToggleSelectItem={toggleSelectItem}
            onItemClick={handleItemClick}
            onPreview={(item) => setViewerTarget(item)}
            onDetails={(item) => setDetailsTarget(item)}
            onRename={(item) => setRenameTarget(item)}
            onDelete={(item) => setDeleteTarget(item)}
          />
        ) : (
          <FileGridView
            items={displayedItems}
            selectedPaths={selectedPaths}
            onToggleSelectItem={toggleSelectItem}
            onItemClick={handleItemClick}
            onPreview={(item) => setViewerTarget(item)}
            onDetails={(item) => setDetailsTarget(item)}
            onRename={(item) => setRenameTarget(item)}
            onDelete={(item) => setDeleteTarget(item)}
          />
        )}
      </main>

      {/* モーダル群 */}
      <CreateFolderModal
        isOpen={isCreateFolderOpen}
        onSubmitted={handleCreateFolder}
        onCancelled={() => setIsCreateFolderOpen(false)}
      />

      <RenameModal
        isOpen={!!renameTarget}
        item={renameTarget}
        onSubmitted={handleRename}
        onCancelled={() => setRenameTarget(null)}
      />

      <FileDetailsModal
        isOpen={!!detailsTarget}
        item={detailsTarget}
        onClosed={() => setDetailsTarget(null)}
      />

      <FileViewerModal
        isOpen={!!viewerTarget}
        item={viewerTarget}
        onClosed={() => setViewerTarget(null)}
      />

      <ConfirmModal
        isOpen={!!deleteTarget}
        title="削除の確認"
        message={`本当に「${deleteTarget?.name}」を削除してもよろしいですか？${
          deleteTarget?.isDirectory ? '（フォルダー内のすべてのファイルも削除されます）' : ''
        }`}
        confirmText="削除する"
        isDanger={true}
        onConfirm={handleDelete}
        onCancel={() => setDeleteTarget(null)}
      />

      <ConfirmModal
        isOpen={isBatchDeleteOpen}
        title="一括削除の確認"
        message={`選択された ${selectedPaths.size} 件のファイル・フォルダーをすべて削除してもよろしいですか？`}
        confirmText="一括削除する"
        isDanger={true}
        onConfirm={handleBatchDelete}
        onCancel={() => setIsBatchDeleteOpen(false)}
      />
    </div>
  );
}

export default App;
