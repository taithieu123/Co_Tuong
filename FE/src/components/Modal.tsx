import React, { useEffect } from 'react';
import { X } from 'lucide-react';

interface ModalProps {
  open: boolean;
  title: string;
  description?: string;
  onClose: () => void;
  maxWidthClass?: string;
  hideCloseButton?: boolean;
  children: React.ReactNode;
}

export const Modal: React.FC<ModalProps> = ({
  open,
  title,
  description,
  onClose,
  maxWidthClass = 'max-w-md',
  hideCloseButton = false,
  children,
}) => {
  useEffect(() => {
    if (!open) return;
    const handleKey = (e: KeyboardEvent) => {
      if (e.key === 'Escape') onClose();
    };
    window.addEventListener('keydown', handleKey);
    return () => window.removeEventListener('keydown', handleKey);
  }, [open, onClose]);

  if (!open) return null;

  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-light-inverse-surface/45 backdrop-blur-[1px]"
      role="dialog"
      aria-modal="true"
      aria-labelledby="modal-title"
      onClick={(e) => {
        if (e.target === e.currentTarget) onClose();
      }}
    >
      <div className={`w-full ${maxWidthClass} rounded-md bg-light-surface-container-lowest border border-light-outline-variant p-6 text-light-on-surface shadow-xl`}>
        <header className="flex items-start justify-between gap-4 mb-4">
          <div className="min-w-0">
            <h2 id="modal-title" className="font-headline text-[22px] leading-[28px] font-semibold text-light-on-surface">
              {title}
            </h2>
            {description && (
              <p className="text-[12px] leading-[16px] text-light-on-surface-variant mt-1">
                {description}
              </p>
            )}
          </div>
          {!hideCloseButton && (
            <button
              type="button"
              onClick={onClose}
              aria-label="Đóng hộp thoại"
              className="inline-flex items-center justify-center w-8 h-8 rounded text-light-on-surface-variant hover:bg-light-surface-container shrink-0 cursor-pointer"
            >
              <X className="w-[18px] h-[18px]" />
            </button>
          )}
        </header>
        {children}
      </div>
    </div>
  );
};
