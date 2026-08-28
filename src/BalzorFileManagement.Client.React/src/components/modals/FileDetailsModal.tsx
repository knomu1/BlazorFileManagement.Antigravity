import React from 'react';
import { Info } from 'lucide-react';
import type { FileItemDto } from '../../types/fileTypes';

interface FileDetailsModalProps {
  isOpen: boolean;
  item: FileItemDto | null;
  onClosed: () => void;
}

/**
 * ファイル・フォルダーのプロパティ詳細モーダルです。
 */
export const FileDetailsModal: React.FC<FileDetailsModalProps> = ({
  isOpen,
  item,
  onClosed
}) => {
  if (!isOpen || !item) return null;

  return (
    <div className="modal fade show d-block" tabIndex={-1} style={{ backgroundColor: 'rgba(0, 0, 0, 0.5)' }}>
      <div className="modal-dialog modal-dialog-centered">
        <div className="modal-content shadow-lg border-0">
          <div className="modal-header bg-light py-2">
            <h5 className="modal-title fs-6 fw-bold d-flex align-items-center">
              <Info className="text-primary me-2" size={20} />
              プロパティ: {item.name}
            </h5>
            <button type="button" className="btn-close" onClick={onClosed} aria-label="閉じる"></button>
          </div>
          <div className="modal-body py-3">
            <table className="table table-bordered table-sm mb-0">
              <tbody>
                <tr>
                  <th className="bg-light text-secondary" style={{ width: '35%' }}>種類</th>
                  <td>
                    {item.isDirectory ? (
                      <span className="badge bg-warning text-dark">フォルダー</span>
                    ) : (
                      <span className="badge bg-secondary">
                        {item.extension ? item.extension.toUpperCase().replace('.', '') : 'FILE'}
                      </span>
                    )}
                  </td>
                </tr>
                <tr>
                  <th className="bg-light text-secondary">名前</th>
                  <td className="fw-semibold">{item.name}</td>
                </tr>
                <tr>
                  <th className="bg-light text-secondary">相対パス</th>
                  <td className="font-monospace small text-break">{item.relativePath || '(ルート)'}</td>
                </tr>
                {!item.isDirectory && (
                  <tr>
                    <th className="bg-light text-secondary">サイズ</th>
                    <td>{item.formattedSize} ({item.size?.toLocaleString() ?? 0} バイト)</td>
                  </tr>
                )}
                <tr>
                  <th className="bg-light text-secondary">最終更新日時</th>
                  <td>{new Date(item.lastModified).toLocaleString('ja-JP')}</td>
                </tr>
                <tr>
                  <th className="bg-light text-secondary">プレビュー対応</th>
                  <td>
                    {item.isMarkdown && <span className="badge bg-info text-dark">Markdown レンダリング対応</span>}
                    {item.isImage && <span className="badge bg-success">画像プレビュー対応</span>}
                    {item.isText && !item.isMarkdown && <span className="badge bg-primary">テキスト表示対応</span>}
                    {item.isPdf && <span className="badge bg-danger">PDF 表示対応</span>}
                    {!item.isImage && !item.isText && !item.isPdf && !item.isMarkdown && (
                      <span className="text-muted small">ダウンロードのみ</span>
                    )}
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
          <div className="modal-footer bg-light py-2">
            <button type="button" className="btn btn-sm btn-secondary" onClick={onClosed}>
              閉じる
            </button>
          </div>
        </div>
      </div>
    </div>
  );
};

