import React, { useState, useEffect } from 'react';
import { Download, Eye, Code as CodeIcon, AlertCircle, FileText, Image as ImageIcon, FileCode } from 'lucide-react';
import ReactMarkdown from 'react-markdown';
import remarkGfm from 'remark-gfm';
import type { FileItemDto } from '../../types/fileTypes';
import { getTextFileContent, getViewUrl, getDownloadUrl } from '../../api/fileApiClient';

interface FileViewerModalProps {
  isOpen: boolean;
  item: FileItemDto | null;
  onClosed: () => void;
}

/**
 * Markdown Viewer、画像、テキスト、PDF などのインラインプレビューモーダルです。
 */
export const FileViewerModal: React.FC<FileViewerModalProps> = ({
  isOpen,
  item,
  onClosed
}) => {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [textContent, setTextContent] = useState<string>('');
  const [mdViewMode, setMdViewMode] = useState<'preview' | 'raw'>('preview');

  useEffect(() => {
    if (!isOpen || !item) return;

    setLoading(true);
    setError(null);
    setTextContent('');
    setMdViewMode('preview');

    if (item.isText || item.isMarkdown) {
      getTextFileContent(item.relativePath)
        .then((data) => {
          setTextContent(data.content || '');
        })
        .catch((err) => {
          setError(err.message || 'ファイルの読み込みに失敗しました。');
        })
        .finally(() => {
          setLoading(false);
        });
    } else {
      setLoading(false);
    }
  }, [isOpen, item]);

  if (!isOpen || !item) return null;

  const viewUrl = getViewUrl(item.relativePath);
  const downloadUrl = getDownloadUrl(item.relativePath);

  return (
    <div className="modal fade show d-block" tabIndex={-1} style={{ backgroundColor: 'rgba(0, 0, 0, 0.65)' }}>
      <div className="modal-dialog modal-xl modal-dialog-centered modal-dialog-scrollable">
        <div className="modal-content shadow-lg border-0">
          {/* ヘッダー */}
          <div className="modal-header bg-dark text-white py-2 d-flex justify-content-between align-items-center">
            <div className="d-flex align-items-center text-truncate" style={{ maxWidth: '60%' }}>
              {item.isMarkdown ? (
                <FileCode className="text-info me-2 flex-shrink-0" size={20} />
              ) : item.isImage ? (
                <ImageIcon className="text-success me-2 flex-shrink-0" size={20} />
              ) : (
                <FileText className="text-warning me-2 flex-shrink-0" size={20} />
              )}
              <h5 className="modal-title fs-6 text-truncate mb-0">{item.name}</h5>
              {item.isMarkdown && <span className="badge bg-info text-dark ms-2">Markdown Viewer</span>}
            </div>

            <div className="d-flex align-items-center gap-2">
              {/* Markdown用 プレビュー / Raw 切り替えボタン */}
              {item.isMarkdown && !loading && !error && (
                <div className="btn-group btn-group-sm" role="group">
                  <button
                    type="button"
                    className={`btn ${mdViewMode === 'preview' ? 'btn-primary' : 'btn-outline-light'}`}
                    onClick={() => setMdViewMode('preview')}
                  >
                    <Eye size={14} className="me-1" />
                    プレビュー
                  </button>
                  <button
                    type="button"
                    className={`btn ${mdViewMode === 'raw' ? 'btn-primary' : 'btn-outline-light'}`}
                    onClick={() => setMdViewMode('raw')}
                  >
                    <CodeIcon size={14} className="me-1" />
                    Raw
                  </button>
                </div>
              )}
              <button type="button" className="btn-close btn-close-white" onClick={onClosed} aria-label="閉じる"></button>
            </div>
          </div>

          {/* 本文エリア */}
          <div className="modal-body p-3 bg-light" style={{ minHeight: '350px', maxHeight: '75vh', overflowY: 'auto' }}>
            {loading ? (
              <div className="py-5 text-center">
                <div className="spinner-border text-primary" role="status">
                  <span className="visually-hidden">読み込み中...</span>
                </div>
                <p className="text-muted mt-2">ファイルを読み込んでいます...</p>
              </div>
            ) : error ? (
              <div className="alert alert-warning my-4 d-flex align-items-center">
                <AlertCircle className="me-2" size={20} />
                <span>{error}</span>
              </div>
            ) : item.isMarkdown ? (
              mdViewMode === 'preview' ? (
                <div className="markdown-body bg-white p-4 rounded shadow-sm border text-start">
                  <ReactMarkdown remarkPlugins={[remarkGfm]}>{textContent}</ReactMarkdown>
                </div>
              ) : (
                <pre className="bg-white p-3 rounded border font-monospace small text-start" style={{ whiteSpace: 'pre-wrap', wordBreak: 'break-all' }}>
                  {textContent}
                </pre>
              )
            ) : item.isImage ? (
              <div className="d-flex justify-content-center align-items-center py-2">
                <img src={viewUrl} alt={item.name} className="img-fluid rounded shadow-sm" style={{ maxHeight: '65vh', objectFit: 'contain' }} />
              </div>
            ) : item.isText ? (
              <pre className="bg-white p-3 rounded border font-monospace small text-start" style={{ whiteSpace: 'pre-wrap', wordBreak: 'break-all' }}>
                {textContent}
              </pre>
            ) : item.isPdf ? (
              <iframe src={viewUrl} style={{ width: '100%', height: '65vh', border: 'none' }} title={item.name} />
            ) : (
              <div className="py-5 text-center text-muted">
                <FileText size={48} className="d-block mx-auto mb-3 opacity-50" />
                <p>このファイル形式のインラインプレビューはサポートされていません。</p>
                <a href={downloadUrl} className="btn btn-outline-primary btn-sm" download>
                  <Download size={16} className="me-1" />
                  ファイルをダウンロードして表示
                </a>
              </div>
            )}
          </div>

          {/* フッター */}
          <div className="modal-footer py-2 bg-white d-flex justify-content-between align-items-center">
            <div className="small text-muted">
              <span>サイズ: {item.formattedSize}</span>
              <span className="ms-3">更新日時: {new Date(item.lastModified).toLocaleString('ja-JP')}</span>
            </div>
            <div>
              <a href={downloadUrl} className="btn btn-primary btn-sm me-2" download>
                <Download size={16} className="me-1" />
                ダウンロード
              </a>
              <button type="button" className="btn btn-secondary btn-sm" onClick={onClosed}>
                閉じる
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

