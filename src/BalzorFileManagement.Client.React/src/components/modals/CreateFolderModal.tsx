import React, { useState, useEffect } from 'react';
import { FolderPlus } from 'lucide-react';

interface CreateFolderModalProps {
  isOpen: boolean;
  onSubmitted: (folderName: string) => void;
  onCancelled: () => void;
}

/**
 * 新規フォルダー作成ダイアログコンポーネントです。
 */
export const CreateFolderModal: React.FC<CreateFolderModalProps> = ({
  isOpen,
  onSubmitted,
  onCancelled
}) => {
  const [folderName, setFolderName] = useState('新規フォルダー');
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (isOpen) {
      setFolderName('新規フォルダー');
      setError(null);
    }
  }, [isOpen]);

  if (!isOpen) return null;

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (!folderName.trim()) {
      setError('フォルダー名を入力してください。');
      return;
    }
    onSubmitted(folderName.trim());
  };

  return (
    <div className="modal fade show d-block" tabIndex={-1} style={{ backgroundColor: 'rgba(0, 0, 0, 0.5)' }}>
      <div className="modal-dialog modal-dialog-centered">
        <div className="modal-content shadow-lg border-0">
          <form onSubmit={handleSubmit}>
            <div className="modal-header bg-light py-2">
              <h5 className="modal-title fs-6 fw-bold d-flex align-items-center">
                <FolderPlus className="text-primary me-2" size={20} />
                新規フォルダー作成
              </h5>
              <button type="button" className="btn-close" onClick={onCancelled} aria-label="閉じる"></button>
            </div>
            <div className="modal-body py-3">
              <label className="form-label small text-muted">フォルダー名：</label>
              <input
                type="text"
                className="form-control"
                value={folderName}
                onChange={(e) => {
                  setFolderName(e.target.value);
                  setError(null);
                }}
                autoFocus
              />
              {error && <div className="text-danger small mt-2">{error}</div>}
            </div>
            <div className="modal-footer bg-light py-2">
              <button type="button" className="btn btn-sm btn-outline-secondary" onClick={onCancelled}>
                キャンセル
              </button>
              <button type="submit" className="btn btn-sm btn-primary" disabled={!folderName.trim()}>
                作成
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>
  );
};

