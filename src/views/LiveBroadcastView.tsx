import React, { useEffect, useMemo, useState } from 'react';
import { ChevronLeft, ChevronRight, Eye, Radio, RefreshCw, Send, Swords } from 'lucide-react';
import { LIVE_TABLES, UserProfile } from '../lib/data';
import {
  Board,
  PIECE_CHARS,
  PieceCode,
  Side,
  applyMove,
  createInitialBoard,
  formatMoveNotation,
  formatTime,
} from '../lib/xiangqi';
import { XiangqiBoard } from '../components/XiangqiBoard';

interface LiveBroadcastViewProps {
  user: UserProfile;
  onEnterArena: () => void;
}

interface ReplayStep {
  board: Board;
  redNotation?: string;
  blackNotation?: string;
  lastMove: { fr: number; fc: number; tr: number; tc: number } | null;
  turn: Side;
  capturedByRed: PieceCode[];
  capturedByBlack: PieceCode[];
}

export const LiveBroadcastView: React.FC<LiveBroadcastViewProps> = ({ user, onEnterArena }) => {
  const [tableIdx, setTableIdx] = useState(0);
  const table = LIVE_TABLES[tableIdx];

  // Precompute every step board state accurately so stepping forward/backward actually moves pieces
  const { steps, pairs } = useMemo(() => {
    const built: ReplayStep[] = [];
    const movePairs: { r: string; b: string }[] = [];
    let currentBoard = createInitialBoard();
    let capRed: PieceCode[] = [];
    let capBlack: PieceCode[] = [];
    let currentTurn: Side = 'r';

    built.push({
      board: currentBoard,
      lastMove: null,
      turn: 'r',
      capturedByRed: [],
      capturedByBlack: [],
    });

    table.moves.forEach((m, i) => {
      const piece = currentBoard[m.fr]?.[m.fc];
      if (!piece) return;
      const notation = formatMoveNotation(currentBoard, m.fr, m.fc, m.tr, m.tc);
      const { board: next, captured } = applyMove(currentBoard, m.fr, m.fc, m.tr, m.tc);
      if (captured) {
        if (piece[0] === 'r') capRed = [...capRed, captured];
        else capBlack = [...capBlack, captured];
      }
      if (i % 2 === 0) {
        movePairs.push({ r: notation, b: 'Đang suy nghĩ...' });
      } else if (movePairs.length > 0) {
        movePairs[movePairs.length - 1].b = notation;
      }
      currentBoard = next;
      currentTurn = currentTurn === 'r' ? 'b' : 'r';
      built.push({
        board: currentBoard,
        lastMove: m,
        turn: currentTurn,
        capturedByRed: capRed,
        capturedByBlack: capBlack,
      });
    });

    return { steps: built, pairs: movePairs };
  }, [table]);

  const [stepIdx, setStepIdx] = useState(steps.length - 1);
  const [activeTab, setActiveTab] = useState<'moves' | 'chat'>('moves');
  const [redSec, setRedSec] = useState(table.redClock);
  const [blackSec, setBlackSec] = useState(table.blackClock);
  const [comments, setComments] = useState(table.comments);
  const [commentInput, setCommentInput] = useState('');

  useEffect(() => {
    setStepIdx(steps.length - 1);
    setRedSec(table.redClock);
    setBlackSec(table.blackClock);
    setComments(table.comments);
  }, [steps.length, table]);

  useEffect(() => {
    const timer = window.setInterval(() => {
      const turn = steps[steps.length - 1]?.turn ?? 'b';
      if (turn === 'r') setRedSec((s) => Math.max(0, s - 1));
      else setBlackSec((s) => Math.max(0, s - 1));
    }, 1000);
    return () => window.clearInterval(timer);
  }, [steps]);

  const currentStep = steps[Math.min(stepIdx, steps.length - 1)];
  const currentPairCount = Math.ceil(stepIdx / 2);

  const handleSendComment = (e: React.FormEvent) => {
    e.preventDefault();
    const text = commentInput.trim();
    if (!text) return;
    setComments((prev) => [...prev, { author: user.name, time: 'Vừa xong', text }]);
    setCommentInput('');
  };

  return (
    <main className="p-4 sm:p-6 max-w-6xl w-full mx-auto flex flex-col gap-4">
      {/* Header */}
      <header className="flex flex-wrap items-center justify-between gap-3 pb-3 border-b border-light-outline-variant">
        <div className="flex flex-wrap items-center gap-2.5">
          <span className="inline-flex items-center gap-1.5 text-[12px] font-semibold text-light-primary">
            <Radio className="w-4 h-4" />
            <span>Trực tiếp</span>
          </span>
          <span aria-hidden="true" className="text-light-outline-variant">·</span>
          <span className="font-mono text-[13px] font-medium px-2.5 py-1 rounded bg-light-surface-container text-light-on-surface tabular-nums">
            {table.roomCode}
          </span>
          <h1 className="font-headline text-[22px] leading-[28px] font-semibold text-light-on-surface">
            {table.title}
          </h1>
        </div>

        <div className="flex flex-wrap items-center gap-2">
          <span className="inline-flex items-center gap-1.5 px-3 py-1.5 text-[12px] text-light-on-surface tabular-nums">
            <Eye className="w-4 h-4 text-light-primary" />
            <span>{table.viewers} người đang xem</span>
          </span>
          <select
            aria-label="Chọn bàn đang phát trực tiếp"
            value={tableIdx}
            onChange={(e) => setTableIdx(Number(e.target.value))}
            className="rounded bg-light-surface-container-lowest border border-light-outline-variant px-3 py-1.5 text-[12px] font-semibold text-light-on-surface focus:border-light-primary focus:outline-none focus:ring-1 focus:ring-light-primary cursor-pointer"
          >
            {LIVE_TABLES.map((t, idx) => (
              <option key={t.id} value={idx}>
                Bàn {idx + 1}: {t.redName} vs {t.blackName}
              </option>
            ))}
          </select>
          <button
            type="button"
            onClick={onEnterArena}
            className="inline-flex items-center gap-1.5 px-3 py-1.5 rounded bg-light-primary text-light-on-primary text-[12px] font-semibold hover:bg-light-primary-container whitespace-nowrap cursor-pointer"
          >
            <Swords className="w-4 h-4" />
            <span>Vào đấu trường</span>
          </button>
        </div>
      </header>

      {/* Live Status Strip */}
      <div className="flex flex-wrap items-center justify-between gap-2 px-4 py-2 rounded bg-light-surface-container-low border border-light-outline-variant">
        <div className="flex items-center gap-2.5">
          <span
            className={`inline-block w-3 h-3 rounded-full shrink-0 ${
              currentStep.turn === 'r' ? 'bg-piece-red' : 'bg-piece-black'
            }`}
            aria-hidden="true"
          />
          <span className="text-[14px] font-semibold text-light-on-surface">
            Nước thứ {currentPairCount} · {stepIdx === steps.length - 1 ? table.statusNote : `Đang xem lại nước ${stepIdx}/${steps.length - 1}`}
          </span>
        </div>
        <span className="font-mono text-[13px] font-medium text-light-primary tabular-nums">
          {table.evalText}
        </span>
      </div>

      {/* 2-Column Live Grid */}
      <div className="grid grid-cols-1 xl:grid-cols-[1fr_340px] gap-6 items-start">
        <section aria-label="Bàn cờ truyền hình trực tiếp" className="flex flex-col items-center gap-2.5">
          {/* Top Player (Black) */}
          <div className="w-full max-w-[540px] rounded-md bg-light-surface-container-lowest border border-light-outline-variant px-4 py-2.5 flex items-center justify-between gap-4">
            <div className="flex items-center gap-2.5 min-w-0">
              <div className="w-9 h-9 rounded-full bg-piece-black text-light-on-primary flex items-center justify-center text-[12px] font-semibold shrink-0">
                {table.blackInitials}
              </div>
              <div className="flex flex-col min-w-0">
                <span className="text-[14px] font-semibold text-light-on-surface truncate">
                  {table.blackName} (Đen)
                </span>
                <span className="text-[12px] text-light-on-surface-variant tabular-nums truncate">
                  Elo {table.blackElo.toLocaleString('vi-VN')} · Đã ăn:{' '}
                  <span className="font-piece text-piece-red">
                    {currentStep.capturedByBlack.length ? currentStep.capturedByBlack.map((p) => PIECE_CHARS[p]).join(' ') : 'Chưa có'}
                  </span>
                </span>
              </div>
            </div>
            <div className="px-3 py-1.5 rounded bg-light-surface-container font-mono text-[22px] leading-[26px] font-semibold text-light-on-surface tabular-nums shrink-0">
              {formatTime(blackSec)}
            </div>
          </div>

          <XiangqiBoard
            board={currentStep.board}
            lastMove={currentStep.lastMove}
            interactive={false}
          />

          {/* Bottom Player (Red) */}
          <div className="w-full max-w-[540px] rounded-md bg-light-surface-container-lowest border-2 border-light-primary px-4 py-2.5 flex items-center justify-between gap-4">
            <div className="flex items-center gap-2.5 min-w-0">
              <div className="w-9 h-9 rounded-full bg-piece-red text-light-on-primary flex items-center justify-center text-[12px] font-semibold shrink-0">
                {table.redInitials}
              </div>
              <div className="flex flex-col min-w-0">
                <span className="text-[14px] font-semibold text-light-on-surface truncate">
                  {table.redName} (Đỏ · Tiên)
                </span>
                <span className="text-[12px] text-light-on-surface-variant tabular-nums truncate">
                  Elo {table.redElo.toLocaleString('vi-VN')} · Đã ăn:{' '}
                  <span className="font-piece text-piece-black">
                    {currentStep.capturedByRed.length ? currentStep.capturedByRed.map((p) => PIECE_CHARS[p]).join(' ') : 'Chưa có'}
                  </span>
                </span>
              </div>
            </div>
            <div className="px-3 py-1.5 rounded bg-light-surface-variant font-mono text-[22px] leading-[26px] font-semibold text-light-primary tabular-nums shrink-0">
              {formatTime(redSec)}
            </div>
          </div>

          {/* Spectator Playback Controls */}
          <div className="w-full max-w-[540px] flex flex-wrap items-center justify-between gap-2 pt-1">
            <div className="flex items-center gap-2">
              <button
                type="button"
                disabled={stepIdx <= 0}
                onClick={() => setStepIdx((i) => Math.max(0, i - 1))}
                className="inline-flex items-center gap-1 px-3 py-2 rounded bg-light-surface-container-lowest text-light-on-surface border border-light-outline-variant text-[12px] font-semibold hover:bg-light-surface-container disabled:opacity-45 cursor-pointer"
              >
                <ChevronLeft className="w-4 h-4" />
                <span>Lùi 1 nước</span>
              </button>
              <button
                type="button"
                disabled={stepIdx >= steps.length - 1}
                onClick={() => setStepIdx((i) => Math.min(steps.length - 1, i + 1))}
                className="inline-flex items-center gap-1 px-3 py-2 rounded bg-light-surface-container-lowest text-light-on-surface border border-light-outline-variant text-[12px] font-semibold hover:bg-light-surface-container disabled:opacity-45 cursor-pointer"
              >
                <span>Tiến 1 nước</span>
                <ChevronRight className="w-4 h-4" />
              </button>
            </div>
            <button
              type="button"
              onClick={() => setStepIdx(steps.length - 1)}
              className="inline-flex items-center gap-1.5 px-3 py-2 rounded bg-light-primary text-light-on-primary text-[12px] font-semibold hover:bg-light-primary-container cursor-pointer"
            >
              <RefreshCw className="w-4 h-4" />
              <span>Theo dõi trực tiếp</span>
            </button>
          </div>
        </section>

        {/* Right Rail */}
        <aside aria-label="Diễn biến và bình luận trực tiếp" className="w-full rounded-md bg-light-surface-container-lowest border border-light-outline-variant flex flex-col overflow-hidden">
          <div className="p-4 border-b border-light-outline-variant bg-light-surface-container-low flex flex-col gap-1.5">
            <div className="flex items-center justify-between text-[12px] font-semibold text-light-on-surface-variant">
              <span>Thế trận Đỏ / Đen</span>
              <span className="font-mono text-light-primary tabular-nums">
                {table.redAdvantagePct}% — {100 - table.redAdvantagePct}%
              </span>
            </div>
            <div className="w-full h-2 rounded-full bg-piece-black overflow-hidden">
              <div className="h-full bg-piece-red transition-all duration-300" style={{ width: `${table.redAdvantagePct}%` }} />
            </div>
          </div>

          <div role="tablist" className="grid grid-cols-2 border-b border-light-outline-variant bg-light-surface-container-low">
            <button
              role="tab"
              aria-selected={activeTab === 'moves'}
              type="button"
              onClick={() => setActiveTab('moves')}
              className={`px-3 py-3 text-[12px] font-semibold whitespace-nowrap cursor-pointer ${
                activeTab === 'moves'
                  ? 'text-light-primary border-b-2 border-light-primary bg-light-surface-container-lowest'
                  : 'text-light-on-surface-variant hover:text-light-on-surface'
              }`}
            >
              Diễn biến ({currentPairCount})
            </button>
            <button
              role="tab"
              aria-selected={activeTab === 'chat'}
              type="button"
              onClick={() => setActiveTab('chat')}
              className={`px-3 py-3 text-[12px] font-semibold whitespace-nowrap cursor-pointer ${
                activeTab === 'chat'
                  ? 'text-light-primary border-b-2 border-light-primary bg-light-surface-container-lowest'
                  : 'text-light-on-surface-variant hover:text-light-on-surface'
              }`}
            >
              Bình luận ({comments.length})
            </button>
          </div>

          {activeTab === 'moves' ? (
            <div role="tabpanel" className="flex flex-col h-[476px]">
              <div className="grid grid-cols-[40px_1fr_1fr] px-4 py-2 bg-light-surface-container-low border-b border-light-outline-variant text-[12px] font-semibold text-light-on-surface-variant">
                <span>#</span>
                <span>Đỏ (Tiên)</span>
                <span>Đen (Hậu)</span>
              </div>
              <div className="flex-1 overflow-y-auto divide-y divide-light-outline-variant">
                {pairs.slice(0, Math.max(0, currentPairCount)).map((m, idx) => (
                  <button
                    key={idx}
                    type="button"
                    onClick={() => setStepIdx(Math.min(steps.length - 1, (idx + 1) * 2))}
                    className={`w-full text-left grid grid-cols-[40px_1fr_1fr] px-4 py-2 text-[12px] items-center gap-1 hover:bg-light-surface-container-low cursor-pointer ${
                      idx === currentPairCount - 1 ? 'bg-light-surface-container-low font-semibold' : ''
                    }`}
                  >
                    <span className="font-mono text-light-on-surface-variant tabular-nums">{idx + 1}.</span>
                    <span className="font-mono text-light-primary truncate">{m.r}</span>
                    <span className="font-mono text-light-on-surface truncate">{m.b}</span>
                  </button>
                ))}
                {currentPairCount === 0 && (
                  <div className="px-4 py-8 text-center text-[12px] text-light-on-surface-variant">
                    Vị trí khai cuộc ban đầu. Bấm &ldquo;Tiến 1 nước&rdquo; để xem diễn biến.
                  </div>
                )}
              </div>
            </div>
          ) : (
            <div role="tabpanel" className="flex flex-col h-[476px]">
              <div className="flex-1 overflow-y-auto p-3 flex flex-col gap-2.5">
                {comments.map((c, idx) => (
                  <div key={idx} className={`flex flex-col gap-0.5 ${c.author === user.name ? 'items-end' : 'items-start'}`}>
                    <span
                      className={`text-[11px] font-semibold ${
                        c.isCommentator
                          ? 'text-accent'
                          : c.author === user.name
                            ? 'text-light-primary'
                            : 'text-light-on-surface-variant'
                      }`}
                    >
                      {c.author} · {c.time}
                    </span>
                    <p
                      className={`px-3 py-2 rounded text-[13px] max-w-[90%] ${
                        c.isCommentator
                          ? 'bg-light-surface-container-low border border-light-outline-variant text-light-on-surface'
                          : c.author === user.name
                            ? 'bg-light-surface-variant text-light-on-surface'
                            : 'bg-light-surface-container text-light-on-surface'
                      }`}
                    >
                      {c.text}
                    </p>
                  </div>
                ))}
              </div>
              <form onSubmit={handleSendComment} className="p-2.5 border-t border-light-outline-variant flex items-center gap-2 bg-light-surface-container-low">
                <input
                  type="text"
                  value={commentInput}
                  onChange={(e) => setCommentInput(e.target.value)}
                  placeholder="Gửi bình luận trận đấu..."
                  className="flex-1 rounded bg-light-surface-container-lowest border border-light-outline-variant px-3 py-2 text-[13px] text-light-on-surface focus:border-light-primary focus:outline-none focus:ring-1 focus:ring-light-primary"
                />
                <button
                  type="submit"
                  aria-label="Gửi bình luận"
                  className="inline-flex items-center justify-center w-9 h-9 rounded bg-light-primary text-light-on-primary hover:bg-light-primary-container shrink-0 cursor-pointer"
                >
                  <Send className="w-4 h-4" />
                </button>
              </form>
            </div>
          )}
        </aside>
      </div>
    </main>
  );
};
