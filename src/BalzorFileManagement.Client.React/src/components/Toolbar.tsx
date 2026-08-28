import React, { useRef } from 'react';
import {
  FolderPlus,
  Upload,
  RefreshCw,
  Search,
  X,
  List as ListIcon,
  Grid as GridIcon,
  ArrowUp,
  HardDrive
} from 'lucide-react';

interface BreadcrumbItem {
  name: string;
  path: string;
}

interface ToolbarProps {
  currentPath: string;
  breadcrumbs: BreadcrumbItem[];
  searchKeyword: string;
  viewMode: 'list' | 'grid';
  isLoading: boolean;
  onSearchChange: (keyword: string) => void;
  onViewModeChange: (mode: 'list' | 'grid') => void;
  onNavigate: (path: string) => void;
  onGoToParent: () => void;
  onRefresh: () => void;
  onCreateFolder: () => void;
  onFilesSelected: (files: FileList) => void;
}

/**
 * ファイルマネージャー上部のナビゲーション & ツールバーコンポーネントです。
 */
export const Toolbar: React.FC<ToolbarProps> = ({
  currentPath,
  breadcrumbs,
  searchKeyword,
  viewMode,
  isLoading,
  onSearchChange,
  onViewModeChange,
  onNavigate,
  onGoToParent,
  onRefresh,
  onCreateFolder,
  onFilesSelected
}) => {
  const fileInputRef = useRef<HTMLInputElement>(null);

  const handleFileInputChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    if (e.target.files && e.target.files.length > 0) {
      onFilesSelected(e.target.files);
      e.target.value = '';
    }
  };

  return (
    <div className="card shadow-sm border-0 mb-3">
      <div className="card-body p-3">
        <div className="d-flex flex-wrap justify-content-between align-items-center gap-2">
          {/* 左側: 親へボタン & パンくず */}
          <div className="d-flex align-items-center gap-2 flex-grow-1">
            <button
              type="button"
              className="btn btn-sm btn-outline-secondary d-flex align-items-center"
              onClick={onGoToParent}
              disabled={!currentPath || isLoading}
              title="上の階層へ"
            >
              <ArrowUp size={16} className="me-1" />
              上へ
            </button>

            {/* パンくずリスト */}
            <nav aria-label="breadcrumb" className="mb-0 flex-grow-1">
              <ol className="breadcrumb mb-0 align-items-center">
                <li className="breadcrumb-item">
                  <button
                    type="button"
                    className="btn btn-link p-0 text-decoration-none fw-bold d-flex align-items-center"
                    onClick={() => onNavigate('')}
                  >
                    <HardDrive size={16} className="me-1 text-primary" />
                    ルート
                  </button>
                </li>
                {breadcrumbs.map((crumb, idx) => {
                  const isLast = idx === breadcrumbs.length - 1;
                  return isLast ? (
                    <li key={crumb.path} className="breadcrumb-item active fw-semibold" aria-current="page">
                      {crumb.name}
                    </li>
                  ) : (
                    <li key={crumb.path} className="breadcrumb-item">
                      <button
                        type="button"
                        className="btn btn-link p-0 text-decoration-none"
                        onClick={() => onNavigate(crumb.path)}
                      >
                        {crumb.name}
                      </button>
                    </li>
                  );
                })}
              </ol>
            </nav>
          </div>

          {/* 右側: 検索・表示切替・新規フォルダー・アップロード・更新 */}
          <div className="d-flex flex-wrap align-items-center gap-2">
            {/* 検索入力 */}
            <div className="input-group input-group-sm" style={{ width: '200px' }}>
              <span className="input-group-text bg-light">
                <Search size={14} />
              </span>
              <input
                type="text"
                className="form-control"
                placeholder="検索..."
                value={searchKeyword}
                onChange={(e) => onSearchChange(e.target.value)}
              />
              {searchKeyword && (
                <button className="btn btn-outline-secondary" type="button" onClick={() => onSearchChange('')}>
                  <X size={14} />
                </button>
              )}
            </div>

            {/* ビュー切り替えボタン */}
            <div className="btn-group btn-group-sm" role="group">
              <button
                type="button"
                className={`btn ${viewMode === 'list' ? 'btn-primary' : 'btn-outline-secondary'}`}
                onClick={() => onViewModeChange('list')}
                title="リスト表示"
              >
                <ListIcon size={16} />
              </button>
              <button
                type="button"
                className={`btn ${viewMode === 'grid' ? 'btn-primary' : 'btn-outline-secondary'}`}
                onClick={() => onViewModeChange('grid')}
                title="サムネイルグリッド表示"
              >
                <GridIcon size={16} />
              </button>
            </div>

            {/* 新規フォルダー作成 */}
            <button type="button" className="btn btn-sm btn-primary d-flex align-items-center" onClick={onCreateFolder}>
              <FolderPlus size={16} className="me-1" />
              新規フォルダー
            </button>

            {/* アップロードボタン */}
            <button
              type="button"
              className="btn btn-sm btn-success text-white d-flex align-items-center"
              onClick={() => fileInputRef.current?.click()}
            >
              <Upload size={16} className="me-1" />
              アップロード
            </button>
            <input
              type="file"
              ref={fileInputRef}
              style={{ display: 'none' }}
              multiple
              onChange={handleFileInputChange}
            />

            {/* 更新ボタン */}
            <button
              type="button"
              className="btn btn-sm btn-outline-secondary"
              onClick={onRefresh}
              disabled={isLoading}
              title="再読み込み"
            >
              <RefreshCw size={16} className={isLoading ? 'animate-spin' : ''} />
            </button>
          </div>
        </div>
      </div>
    </div>
  );
};

