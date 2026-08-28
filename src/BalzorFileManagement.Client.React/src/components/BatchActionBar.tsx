import React from 'react';
import { Archive, Trash2, CheckSquare } from 'lucide-react';

interface BatchActionBarProps {
  selectedCount: number;
  isProcessing: boolean;
  onDownloadZip: () => void;
  onDeleteBatch: () => void;
  onClearSelection: () => void;
}

/**
 * 複数選択時の ZIP ダウンロード・一括削除バーコンポーネントです。
 */
export const BatchActionBar: React.FC<BatchActionBarProps> = ({
  selectedCount,
  isProcessing,
  onDownloadZip,
  onDeleteBatch,
  onClearSelection
}) => {
  if (selectedCount === 0) return null;

  return (
    <div className="alert alert-primary py-2 px-3 mb-3 shadow-sm d-flex flex-wrap justify-content-between align-items-center gap-2">
      <div className="d-flex align-items-center">
        <CheckSquare className="me-2 text-primary" size={20} />
        <span className="fw-semibold">{selectedCount} 件選択中</span>
      </div>
      <div className="d-flex gap-2">
        <button
          type="button"
          className="btn btn-sm btn-outline-primary bg-white d-flex align-items-center"
          onClick={onDownloadZip}
          disabled={isProcessing}
        >
          <Archive size={16} className="me-1" />
          ZIP一括ダウンロード
        </button>
        <button
          type="button"
          className="btn btn-sm btn-danger d-flex align-items-center"
          onClick={onDeleteBatch}
          disabled={isProcessing}
        >
          <Trash2 size={16} className="me-1" />
          選択項目を一括削除
        </button>
        <button
          type="button"
          className="btn btn-sm btn-outline-secondary bg-white"
          onClick={onClearSelection}
        >
          選択解除
        </button>
      </div>
    </div>
  );
};

