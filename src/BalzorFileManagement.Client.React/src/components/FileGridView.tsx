import React from 'react';
import {
  Folder,
  FileText,
  FileCode,
  File as FileIcon,
  Eye,
  Download,
  Info,
  Edit2,
  Trash2
} from 'lucide-react';
import type { FileItemDto } from '../types/fileTypes';
import { getViewUrl, getDownloadUrl } from '../api/fileApiClient';

interface FileGridViewProps {
  items: FileItemDto[];
  selectedPaths: Set<string>;
  onToggleSelectItem: (path: string) => void;
  onItemClick: (item: FileItemDto) => void;
  onPreview: (item: FileItemDto) => void;
  onDetails: (item: FileItemDto) => void;
  onRename: (item: FileItemDto) => void;
  onDelete: (item: FileItemDto) => void;
}

/**
 * サムネイル・グリッド形式によるファイル一覧表示コンポーネントです。
 */
export const FileGridView: React.FC<FileGridViewProps> = ({
  items,
  selectedPaths,
  onToggleSelectItem,
  onItemClick,
  onPreview,
  onDetails,
  onRename,
  onDelete
}) => {
  return (
    <div className="row row-cols-2 row-cols-sm-3 row-cols-md-4 row-cols-lg-6 g-3">
      {items.map((item) => {
        const isSelected = selectedPaths.has(item.relativePath);
        return (
          <div key={item.relativePath} className="col">
            <div
              className={`card h-100 shadow-sm border position-relative ${
                isSelected ? 'border-primary bg-primary-subtle' : 'border-light-subtle'
              }`}
            >
              {/* 選択チェックボックス */}
              <div
                className="position-absolute top-0 start-0 m-2"
                style={{ zIndex: 2 }}
                onClick={(e) => e.stopPropagation()}
              >
                <input
                  type="checkbox"
                  className="form-check-input shadow-sm"
                  checked={isSelected}
                  onChange={() => onToggleSelectItem(item.relativePath)}
                />
              </div>

              {/* サムネイル / アイコン表示エリア */}
              <div
                className="card-body p-3 text-center d-flex flex-column justify-content-center align-items-center"
                style={{ height: '120px', cursor: 'pointer' }}
                onClick={() => onItemClick(item)}
              >
                {item.isDirectory ? (
                  <Folder size={64} className="text-warning" fill="#f59e0b" fillOpacity={0.4} />
                ) : item.isImage ? (
                  <img
                    src={getViewUrl(item.relativePath)}
                    alt={item.name}
                    className="img-thumbnail border-0 p-0"
                    style={{ maxHeight: '85px', maxWidth: '100%', objectFit: 'cover' }}
                  />
                ) : item.isMarkdown ? (
                  <FileCode size={56} className="text-info" />
                ) : item.isText ? (
                  <FileText size={56} className="text-secondary" />
                ) : (
                  <FileIcon size={56} className="text-muted" />
                )}
              </div>

              {/* フッター (名前 & アクション) */}
              <div className="card-footer bg-white border-top-0 pt-0 pb-2 px-2 text-center">
                <div className="small fw-semibold text-truncate mb-1" title={item.name}>
                  {item.name}
                </div>
                <div className="small text-muted mb-2" style={{ fontSize: '0.75rem' }}>
                  {item.isDirectory ? 'フォルダー' : item.formattedSize}
                </div>

                {/* 操作ボタングループ */}
                <div className="btn-group btn-group-sm w-100" role="group" onClick={(e) => e.stopPropagation()}>
                  {!item.isDirectory && (
                    <>
                      {(item.isImage || item.isText || item.isPdf || item.isMarkdown) && (
                        <button
                          type="button"
                          className="btn btn-light border btn-sm py-0"
                          onClick={() => onPreview(item)}
                          title="プレビュー"
                        >
                          <Eye size={12} />
                        </button>
                      )}
                      <a
                        href={getDownloadUrl(item.relativePath)}
                        className="btn btn-light border btn-sm py-0"
                        download
                        title="ダウンロード"
                      >
                        <Download size={12} />
                      </a>
                    </>
                  )}
                  <button
                    type="button"
                    className="btn btn-light border btn-sm py-0"
                    onClick={() => onDetails(item)}
                    title="プロパティ"
                  >
                    <Info size={12} />
                  </button>
                  <button
                    type="button"
                    className="btn btn-light border btn-sm py-0"
                    onClick={() => onRename(item)}
                    title="名前変更"
                  >
                    <Edit2 size={12} />
                  </button>
                  <button
                    type="button"
                    className="btn btn-light border btn-sm py-0 text-danger"
                    onClick={() => onDelete(item)}
                    title="削除"
                  >
                    <Trash2 size={12} />
                  </button>
                </div>
              </div>
            </div>
          </div>
        );
      })}
    </div>
  );
};

