import React, { useMemo, useState } from 'react';
import { Plus, Search } from 'lucide-react';
import { SavedGame } from '../lib/data';
import { Modal } from '../components/Modal';

interface SavedGamesViewProps {
  savedGames: SavedGame[];
  onLoadSaved: (game: SavedGame) => void;
  onDeleteSaved: (id: string) => void;
  onNewBoard: () => void;
}

export const SavedGamesView: React.FC<SavedGamesViewProps> = ({
  savedGames,
  onLoadSaved,
  onDeleteSaved,
  onNewBoard,
}) => {
  const [query, setQuery] = useState('');
  const [pendingDelete, setPendingDelete] = useState<SavedGame | null>(null);

  const filtered = useMemo(() => {
    const q = query.trim().toLowerCase();
    return savedGames.filter(
      (i) =>
        !q ||
        i.title.toLowerCase().includes(q) ||
        i.opponent.toLowerCase().includes(q) ||
        i.mode.toLowerCase().includes(q)
    );
  }, [savedGames, query]);

  return (
    <main className="p-4 sm:p-6 max-w-6xl w-full mx-auto flex flex-col gap-6">
      <header className="flex flex-wrap items-center justify-between gap-4 pb-4 border-b border-light-outline-variant">
        <div className="flex flex-col gap-1">
          <h1 className="font-headline text-[28px] leading-[34px] font-bold tracking-tight text-light-on-surface">
            Ván Cờ Đã Lưu
          </h1>
          <p className="text-[14px] text-light-on-surface-variant">
            Khôi phục thế cờ đã lưu để tiếp tục thi đấu hoặc phân tích lại nước đi.
          </p>
        </div>

        <button
          type="button"
          onClick={onNewBoard}
          className="inline-flex items-center gap-2 px-4 py-2.5 rounded bg-light-primary text-light-on-primary text-[14px] font-semibold hover:bg-light-primary-container transition-colors whitespace-nowrap shrink-0 cursor-pointer"
        >
          <Plus className="w-[18px] h-[18px]" />
          <span>Mở bàn cờ mới</span>
        </button>
      </header>

      <div className="flex flex-wrap items-center justify-between gap-4">
        <div className="relative flex items-center w-full sm:w-80">
          <Search className="w-[18px] h-[18px] text-light-on-surface-variant absolute left-3 pointer-events-none" />
          <input
            type="search"
            value={query}
            onChange={(e) => setQuery(e.target.value)}
            placeholder="Tìm tên thế cờ hoặc đối thủ..."
            className="w-full rounded bg-light-surface-container-lowest border border-light-outline-variant pl-10 pr-3 py-2 text-[14px] text-light-on-surface placeholder:text-light-on-surface-variant focus:border-light-primary focus:outline-none focus:ring-1 focus:ring-light-primary"
          />
        </div>
        <span className="text-[12px] text-light-on-surface-variant tabular-nums">
          Đang lưu {filtered.length} bàn cờ
        </span>
      </div>

      <section aria-label="Danh sách bàn cờ đã lưu" className="grid grid-cols-1 md:grid-cols-2 gap-4 items-stretch">
        {filtered.length === 0 ? (
          <div className="col-span-full rounded-md bg-light-surface-container-lowest border border-light-outline-variant p-8 text-center text-[14px] text-light-on-surface-variant">
            Chưa có bàn cờ nào khớp với tìm kiếm của bạn.
          </div>
        ) : (
          filtered.map((item) => (
            <article
              key={item.id}
              className="h-full rounded-md bg-light-surface-container-lowest border border-light-outline-variant p-4 flex flex-col justify-between gap-4"
            >
              <div className="flex items-start justify-between gap-3">
                <div className="flex flex-col gap-1 min-w-0">
                  <h2 className="font-title text-[16px] leading-[22px] font-semibold text-light-on-surface">
                    {item.title}
                  </h2>
                  <span className="text-[12px] text-light-on-surface-variant">
                    {item.mode}
                  </span>
                </div>
                <span className="font-mono text-[12px] font-medium text-light-on-surface tabular-nums whitespace-nowrap shrink-0">
                  {item.movesCount} nước
                </span>
              </div>

              <div className="flex flex-wrap items-center justify-between gap-2 text-[12px] text-light-on-surface-variant">
                <span>
                  Đối thủ: <strong className="font-semibold text-light-on-surface">{item.opponent}</strong>
                </span>
                <span className="tabular-nums">
                  {item.turn === 'r' ? 'Lượt Đỏ' : 'Lượt Đen'} · {item.date}
                </span>
              </div>

              <footer className="flex items-center justify-end gap-2 pt-3 border-t border-light-outline-variant">
                <button
                  type="button"
                  onClick={() => setPendingDelete(item)}
                  className="px-3 py-1.5 rounded bg-light-surface-container text-light-on-surface text-[12px] font-semibold hover:bg-light-surface-container-high transition-colors cursor-pointer"
                >
                  Xóa
                </button>
                <button
                  type="button"
                  onClick={() => onLoadSaved(item)}
                  className="px-3 py-1.5 rounded bg-light-primary text-light-on-primary text-[12px] font-semibold hover:bg-light-primary-container transition-colors cursor-pointer"
                >
                  Tải bàn cờ
                </button>
              </footer>
            </article>
          ))
        )}
      </section>

      <Modal
        open={pendingDelete !== null}
        title="Xóa bản lưu này?"
        description={
          pendingDelete
            ? `Thế cờ "${pendingDelete.title}" sẽ bị xóa vĩnh viễn và không thể khôi phục.`
            : undefined
        }
        onClose={() => setPendingDelete(null)}
        maxWidthClass="max-w-sm"
      >
        <footer className="flex items-center justify-end gap-2 pt-2">
          <button
            type="button"
            onClick={() => setPendingDelete(null)}
            className="px-4 py-2 rounded bg-light-surface-container text-light-on-surface text-[12px] font-semibold hover:bg-light-surface-container-high cursor-pointer"
          >
            Hủy
          </button>
          <button
            type="button"
            onClick={() => {
              if (pendingDelete) onDeleteSaved(pendingDelete.id);
              setPendingDelete(null);
            }}
            className="px-4 py-2 rounded bg-light-error text-light-on-error text-[12px] font-semibold hover:opacity-90 cursor-pointer"
          >
            Xóa bản lưu
          </button>
        </footer>
      </Modal>
    </main>
  );
};
