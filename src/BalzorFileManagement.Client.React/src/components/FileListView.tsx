import React from 'react';
import {
  Folder,
  FileText,
  Image as ImageIcon,
  FileCode,
  File as FileIcon,
  Eye,
  Download,
  Info,
  Edit2,
  Trash2,
  ArrowUpDown,
  ArrowUp,
  ArrowDown
} from 'lucide-react';
import type { FileItemDto } from '../types/fileTypes';
import { getDownloadUrl } from '../api/fileApiClient';

interface FileListViewProps {
  items: FileItemDto[];
  selectedPaths: Set<string>;
  sortKey: 'Name' | 'Size' | 'Date';
  sortAscending: boolean;
  onSortChange: (key: 'Name' | 'Size' | 'Date') => void;
  onToggleSelectAll: (checked: boolean) => void;
  onToggleSelectItem: (path: string) => void;
  onItemClick: (item: FileItemDto) => void;
  onPreview: (item: FileItemDto) => void;
  onDetails: (item: FileItemDto) => void;
  onRename: (item: FileItemDto) => void;
  onDelete: (item: FileItemDto) => void;
}

/**
 * リスト形式（テーブル）によるファイル一覧表示コンポーネントです。
 */
export const FileListView: React.FC<FileListViewProps> = ({
  items,
  selectedPaths,
  sortKey,
  sortAscending,
  onSortChange,
  onToggleSelectAll,
  onToggleSelectItem,
  onItemClick,
  onPreview,
  onDetails,
  onRename,
  onDelete
}) => {
  const isAllSelected = items.length > 0 && items.every((i) => selectedPaths.has(i.relativePath));

  const renderSortIcon = (key: 'Name' | 'Size' | 'Date') => {
    if (sortKey !== key) {
      return <ArrowUpDown size={14} className="text-muted ms-1" />;
    }
    return sortAscending ? (
      <ArrowUp size={14} className="text-primary ms-1" />
    ) : (
      <ArrowDown size={14} className="text-primary ms-1" />
    );
  };

  const renderFileIcon = (item: FileItemDto) => {
    if (item.isDirectory) {
      return <Folder className="text-warning me-2 flex-shrink-0" size={20} fill="#f59e0b" fillOpacity={0.3} />;
    }
    if (item.isMarkdown) {
      return <FileCode className="text-info me-2 flex-shrink-0" size={20} />;
    }
    if (item.isImage) {
      return <ImageIcon className="text-success me-2 flex-shrink-0" size={20} />;
    }
    if (item.isText) {
      return <FileText className="text-secondary me-2 flex-shrink-0" size={20} />;
    }
    return <FileIcon className="text-muted me-2 flex-shrink-0" size={20} />;
  };

  return (
    <div className="card shadow-sm border-0">
      <div className="table-responsive">
        <table className="table table-hover align-middle mb-0">
          <thead className="table-light">
            <tr>
              <th scope="col" style={{ width: '40px' }} className="text-center">
                <input
                  type="checkbox"
                  className="form-check-input"
                  checked={isAllSelected}
                  onChange={(e) => onToggleSelectAll(e.target.checked)}
                />
              </th>
              <th scope="col" style={{ cursor: 'pointer' }} onClick={() => onSortChange('Name')}>
                <div className="d-flex align-items-center">
                  名前 {renderSortIcon('Name')}
                </div>
              </th>
              <th scope="col" style={{ width: '150px', cursor: 'pointer' }} onClick={() => onSortChange('Size')}>
                <div className="d-flex align-items-center">
                  サイズ {renderSortIcon('Size')}
                </div>
              </th>
              <th scope="col" style={{ width: '200px', cursor: 'pointer' }} onClick={() => onSortChange('Date')}>
                <div className="d-flex align-items-center">
                  最終更新日時 {renderSortIcon('Date')}
                </div>
              </th>
              <th scope="col" style={{ width: '180px' }} className="text-end pe-3">
                操作
              </th>
            </tr>
          </thead>
          <tbody>
            {items.map((item) => {
              const isSelected = selectedPaths.has(item.relativePath);
              return (
                <tr key={item.relativePath} className={isSelected ? 'table-primary' : ''}>
                  <td className="text-center" onClick={(e) => e.stopPropagation()}>
                    <input
                      type="checkbox"
                      className="form-check-input"
                      checked={isSelected}
                      onChange={() => onToggleSelectItem(item.relativePath)}
                    />
                  </td>
                  <td style={{ cursor: 'pointer' }} onClick={() => onItemClick(item)}>
                    <div className="d-flex align-items-center">
                      {renderFileIcon(item)}
                      <span className={item.isDirectory ? 'fw-semibold text-primary' : ''}>{item.name}</span>
                    </div>
                  </td>
                  <td className="text-muted small">{item.isDirectory ? '-' : item.formattedSize}</td>
                  <td className="text-muted small">{new Date(item.lastModified).toLocaleString('ja-JP')}</td>
                  <td className="text-end pe-2" onClick={(e) => e.stopPropagation()}>
                    <div className="btn-group btn-group-sm" role="group">
                      {!item.isDirectory && (
                        <>
                          {(item.isImage || item.isText || item.isPdf || item.isMarkdown) && (
                            <button
                              type="button"
                              className="btn btn-outline-secondary"
                              onClick={() => onPreview(item)}
                              title="プレビュー"
                            >
                              <Eye size={14} />
                            </button>
                          )}
                          <a
                            href={getDownloadUrl(item.relativePath)}
                            className="btn btn-outline-secondary"
                            download
                            title="ダウンロード"
                          >
                            <Download size={14} />
                          </a>
                        </>
                      )}
                      <button
                        type="button"
                        className="btn btn-outline-secondary"
                        onClick={() => onDetails(item)}
                        title="詳細情報"
                      >
                        <Info size={14} />
                      </button>
                      <button
                        type="button"
                        className="btn btn-outline-secondary"
                        onClick={() => onRename(item)}
                        title="名前変更"
                      >
                        <Edit2 size={14} />
                      </button>
                      <button
                        type="button"
                        className="btn btn-outline-danger"
                        onClick={() => onDelete(item)}
                        title="削除"
                      >
                        <Trash2 size={14} />
                      </button>
                    </div>
                  </td>
                </tr>
              );
            })}
          </tbody>
        </table>
      </div>
    </div>
  );
};

