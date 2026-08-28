import React from 'react';
import { AlertTriangle } from 'lucide-react';

interface ConfirmModalProps {
  isOpen: boolean;
  title: string;
  message: string;
  confirmText?: string;
  cancelText?: string;
  isDanger?: boolean;
  onConfirm: () => void;
  onCancel: () => void;
}

/**
 * 操作確認用の汎用ダイアログコンポーネントです。
 */
export const ConfirmModal: React.FC<ConfirmModalProps> = ({
  isOpen,
  title,
  message,
  confirmText = 'OK',
  cancelText = 'キャンセル',
  isDanger = false,
  onConfirm,
  onCancel
}) => {
  if (!isOpen) return null;

  return (
    <div className="modal fade show d-block" tabIndex={-1} style={{ backgroundColor: 'rgba(0, 0, 0, 0.5)' }}>
      <div className="modal-dialog modal-dialog-centered">
        <div className="modal-content shadow-lg border-0">
          <div className="modal-header bg-light py-2">
            <h5 className="modal-title fs-6 fw-bold d-flex align-items-center">
              {isDanger && <AlertTriangle className="text-danger me-2" size={20} />}
              {title}
            </h5>
            <button type="button" className="btn-close" onClick={onCancel} aria-label="閉じる"></button>
          </div>
          <div className="modal-body py-4">
            <p className="mb-0 text-secondary">{message}</p>
          </div>
          <div className="modal-footer bg-light py-2">
            <button type="button" className="btn btn-sm btn-outline-secondary" onClick={onCancel}>
              {cancelText}
            </button>
            <button
              type="button"
              className={`btn btn-sm ${isDanger ? 'btn-danger' : 'btn-primary'}`}
              onClick={onConfirm}
            >
              {confirmText}
            </button>
          </div>
        </div>
      </div>
    </div>
  );
};

