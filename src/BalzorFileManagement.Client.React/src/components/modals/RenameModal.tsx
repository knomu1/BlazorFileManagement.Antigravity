import React, { useState, useEffect } from 'react';
import { Edit2 } from 'lucide-react';
import type { FileItemDto } from '../../types/fileTypes';

interface RenameModalProps {
  isOpen: boolean;
  item: FileItemDto | null;
  onSubmitted: (newName: string) => void;
  onCancelled: () => void;
}

/**
 * ファイル・フォルダーの名前変更ダイアログコンポーネントです。
 */
export const RenameModal: React.FC<RenameModalProps> = ({
  isOpen,
  item,
  onSubmitted,
  onCancelled
}) => {
  const [newName, setNewName] = useState('');
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (isOpen && item) {
      setNewName(item.name);
      setError(null);
    }
  }, [isOpen, item]);

  if (!isOpen || !item) return null;

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (!newName.trim()) {
      setError('名前を入力してください。');
      return;
    }
    onSubmitted(newName.trim());
  };

  return (
    <div className="modal fade show d-block" tabIndex={-1} style={{ backgroundColor: 'rgba(0, 0, 0, 0.5)' }}>
      <div className="modal-dialog modal-dialog-centered">
        <div className="modal-content shadow-lg border-0">
          <form onSubmit={handleSubmit}>
            <div className="modal-header bg-light py-2">
              <h5 className="modal-title fs-6 fw-bold d-flex align-items-center">
                <Edit2 className="text-primary me-2" size={20} />
                名前の変更
              </h5>
              <button type="button" className="btn-close" onClick={onCancelled} aria-label="閉じる"></button>
            </div>
            <div className="modal-body py-3">
              <label className="form-label small text-muted">新しい名前：</label>
              <input
                type="text"
                className="form-control"
                value={newName}
                onChange={(e) => {
                  setNewName(e.target.value);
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
              <button type="submit" className="btn btn-sm btn-primary" disabled={!newName.trim()}>
                変更
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>
  );
};

