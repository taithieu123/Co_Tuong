import React, { useCallback, useEffect, useRef, useState } from 'react';
import { BookmarkPlus, RefreshCw, Undo2, Volume2, VolumeX } from 'lucide-react';
import { SavedGame } from '../lib/data';
import { AIDifficulty, chooseAIMove, difficultyDepthLabel, difficultyLabel } from '../lib/ai';
import { playWoodClick } from '../lib/sound';
import {
  Board,
  MoveRecord,
  PieceCode,
  Side,
  applyMove,
  cloneBoard,
  createInitialBoard,
  findKing,
  formatMoveNotation,
  getLegalMoves,
  hasAnyLegalMove,
  isKingInCheck,
} from '../lib/xiangqi';
import { XiangqiBoard } from '../components/XiangqiBoard';
import { Modal } from '../components/Modal';

interface AISnapshot {
  board: Board;
  turn: Side;
  moves: MoveRecord[];
  lastMove: { fr: number; fc: number; tr: number; tc: number } | null;
}

interface AIMatchViewProps {
  loadedGame: SavedGame | null;
  onConsumeLoadedGame: () => void;
  onSaveGame: (game: SavedGame) => void;
}

export const AIMatchView: React.FC<AIMatchViewProps> = ({
  loadedGame,
  onConsumeLoadedGame,
  onSaveGame,
}) => {
  const [difficulty, setDifficulty] = useState<AIDifficulty>('medium');
  const [playerSide, setPlayerSide] = useState<Side>('r');
  const [board, setBoard] = useState<Board>(() => createInitialBoard());
  const [turn, setTurn] = useState<Side>('r');
  const [selected, setSelected] = useState<[number, number] | null>(null);
  const [legalTargets, setLegalTargets] = useState<[number, number][]>([]);
  const [moves, setMoves] = useState<MoveRecord[]>([]);
  const [snapshots, setSnapshots] = useState<AISnapshot[]>([]);
  const [lastMove, setLastMove] = useState<{ fr: number; fc: number; tr: number; tc: number } | null>(null);
  const [gameOver, setGameOver] = useState(false);
  const [soundEnabled, setSoundEnabled] = useState(true);
  const [saveToast, setSaveToast] = useState(false);
  const [summary, setSummary] = useState<{ open: boolean; title: string; body: string }>({
    open: false,
    title: '',
    body: '',
  });

  const aiSide: Side = playerSide === 'r' ? 'b' : 'r';
  const moveListRef = useRef<HTMLDivElement>(null);

  const resetAI = useCallback((nextPlayerSide?: Side) => {
    setBoard(createInitialBoard());
    setTurn('r');
    setSelected(null);
    setLegalTargets([]);
    setMoves([]);
    setSnapshots([]);
    setLastMove(null);
    setGameOver(false);
    setSaveToast(false);
    setSummary({ open: false, title: '', body: '' });
    if (nextPlayerSide) setPlayerSide(nextPlayerSide);
  }, []);

  useEffect(() => {
    if (!loadedGame) return;
    setBoard(cloneBoard(loadedGame.board));
    setTurn(loadedGame.turn);
    setMoves([...loadedGame.moveHistory]);
    setSnapshots([]);
    setSelected(null);
    setLegalTargets([]);
    setGameOver(false);
    if (loadedGame.aiDifficulty) setDifficulty(loadedGame.aiDifficulty);
    const last = loadedGame.moveHistory[loadedGame.moveHistory.length - 1];
    setLastMove(last ? { fr: last.fr, fc: last.fc, tr: last.tr, tc: last.tc } : null);
    onConsumeLoadedGame();
  }, [loadedGame, onConsumeLoadedGame]);

  const executeMove = useCallback(
    (fr: number, fc: number, tr: number, tc: number) => {
      const p = board[fr][fc];
      if (!p) return;
      const notation = formatMoveNotation(board, fr, fc, tr, tc);
      const { board: nextBoard, captured } = applyMove(board, fr, fc, tr, tc);

      setSnapshots((prev) => [
        ...prev,
        { board: cloneBoard(board), turn, moves: [...moves], lastMove },
      ]);
      const nextMoves: MoveRecord[] = [
        ...moves,
        { side: p[0] as Side, text: notation, fr, fc, tr, tc, captured },
      ];
      const nextTurn: Side = turn === 'r' ? 'b' : 'r';

      setBoard(nextBoard);
      setMoves(nextMoves);
      setLastMove({ fr, fc, tr, tc });
      setSelected(null);
      setLegalTargets([]);
      setTurn(nextTurn);

      const inCheck = isKingInCheck(nextBoard, nextTurn);
      const canMove = hasAnyLegalMove(nextBoard, nextTurn);

      if (!canMove) {
        setGameOver(true);
        const winnerIsRed = nextTurn === 'b';
        const playerWon = (winnerIsRed && playerSide === 'r') || (!winnerIsRed && playerSide === 'b');
        setSummary({
          open: true,
          title: playerWon ? 'Bạn đã chiến thắng!' : 'Máy Kỳ Đài chiến thắng!',
          body: `Ván đấu kết thúc sau ${nextMoves.length} nước đi bằng đòn chiếu bí.`,
        });
        playWoodClick('win', soundEnabled);
      } else if (inCheck) {
        playWoodClick('check', soundEnabled);
      } else {
        playWoodClick(captured ? 'capture' : 'move', soundEnabled);
      }
    },
    [board, lastMove, moves, playerSide, soundEnabled, turn]
  );

  // Trigger AI move automatically whenever it is AI's turn
  useEffect(() => {
    if (gameOver || turn !== aiSide) return;
    const timer = window.setTimeout(() => {
      const move = chooseAIMove(board, aiSide, difficulty);
      if (move) {
        executeMove(move.fr, move.fc, move.tr, move.tc);
      }
    }, 450);
    return () => window.clearTimeout(timer);
  }, [aiSide, board, difficulty, executeMove, gameOver, turn]);

  useEffect(() => {
    if (moveListRef.current) moveListRef.current.scrollTop = moveListRef.current.scrollHeight;
  }, [moves]);

  const handleSquareClick = (r: number, c: number) => {
    if (gameOver || turn !== playerSide) return;
    if (selected && legalTargets.some(([tr, tc]) => tr === r && tc === c)) {
      executeMove(selected[0], selected[1], r, c);
      return;
    }
    const p = board[r][c];
    if (p && p[0] === playerSide) {
      setSelected([r, c]);
      setLegalTargets(getLegalMoves(board, r, c));
    } else {
      setSelected(null);
      setLegalTargets([]);
    }
  };

  const handleUndo = () => {
    if (!snapshots.length || gameOver) return;
    const steps = turn === playerSide && snapshots.length >= 2 ? 2 : 1;
    const idx = Math.max(0, snapshots.length - steps);
    const snap = snapshots[idx];
    setBoard(cloneBoard(snap.board));
    setTurn(snap.turn);
    setMoves([...snap.moves]);
    setLastMove(snap.lastMove);
    setSnapshots(snapshots.slice(0, idx));
    setSelected(null);
    setLegalTargets([]);
  };

  const handleSave = () => {
    const now = new Date();
    const dateStr = `${String(now.getDate()).padStart(2, '0')}/${String(now.getMonth() + 1).padStart(2, '0')}/${now.getFullYear()} · ${String(now.getHours()).padStart(2, '0')}:${String(now.getMinutes()).padStart(2, '0')}`;
    const capRed: PieceCode[] = [];
    const capBlack: PieceCode[] = [];
    moves.forEach((m) => {
      if (m.captured) {
        if (m.side === 'r') capRed.push(m.captured);
        else capBlack.push(m.captured);
      }
    });
    onSaveGame({
      id: `ai-${Date.now()}`,
      title: `Luyện tập AI (${difficultyLabel(difficulty)})`,
      mode: `Đánh với máy · Mức ${difficultyLabel(difficulty)}`,
      modeType: 'ai',
      opponent: 'Máy Kỳ Đài AI',
      movesCount: moves.length,
      turn,
      date: dateStr,
      board: cloneBoard(board),
      moveHistory: [...moves],
      capturedByRed: capRed,
      capturedByBlack: capBlack,
      aiDifficulty: difficulty,
    });
    setSaveToast(true);
    setTimeout(() => setSaveToast(false), 3000);
  };

  const inCheck = !gameOver && isKingInCheck(board, turn);
  const checkedKing = inCheck ? findKing(board, turn) : null;

  return (
    <main className="p-4 sm:p-6 max-w-6xl w-full mx-auto flex flex-col gap-5">
      <header className="flex flex-wrap items-center justify-between gap-4 pb-4 border-b border-light-outline-variant">
        <div className="flex flex-col gap-0.5">
          <h1 className="font-headline text-[28px] leading-[34px] font-bold tracking-tight text-light-on-surface">
            Đánh Với Máy (AI)
          </h1>
          <p className="text-[14px] text-light-on-surface-variant">
            Chọn cấp độ AI, phe cầm quân và luyện tập khai cuộc hoặc tàn cuộc không giới hạn thời gian.
          </p>
        </div>
        <div className="flex items-center gap-2">
          <button
            type="button"
            onClick={() => setSoundEnabled((s) => !s)}
            aria-label={soundEnabled ? 'Tắt âm thanh' : 'Bật âm thanh'}
            className="inline-flex items-center justify-center w-9 h-9 rounded bg-light-surface-container-lowest text-light-on-surface border border-light-outline-variant hover:bg-light-surface-container cursor-pointer"
          >
            {soundEnabled ? <Volume2 className="w-4 h-4" /> : <VolumeX className="w-4 h-4 text-light-on-surface-variant" />}
          </button>
          <button
            type="button"
            onClick={handleSave}
            className="inline-flex items-center gap-1.5 px-3 py-2 rounded bg-light-surface-container-lowest text-light-on-surface border border-light-outline-variant text-[12px] font-semibold hover:bg-light-surface-container whitespace-nowrap cursor-pointer"
          >
            <BookmarkPlus className="w-4 h-4" />
            <span>Lưu thế cờ</span>
          </button>
          <button
            type="button"
            onClick={() => resetAI()}
            className="inline-flex items-center gap-1.5 px-4 py-2 rounded bg-light-primary text-light-on-primary text-[12px] font-semibold hover:bg-light-primary-container whitespace-nowrap cursor-pointer"
          >
            <RefreshCw className="w-4 h-4" />
            <span>Bắt đầu ván mới</span>
          </button>
        </div>
      </header>

      <div className="grid grid-cols-1 xl:grid-cols-[1fr_340px] gap-6 items-start">
        {/* Left: 9x10 Board */}
        <section aria-label="Bàn cờ luyện tập với máy" className="flex flex-col items-center gap-3">
          <div className="w-full max-w-[540px] rounded-md bg-light-surface-container-lowest border border-light-outline-variant px-4 py-2.5 flex items-center justify-between gap-3">
            <div className="flex items-center gap-2.5 min-w-0">
              <div
                className={`w-9 h-9 rounded-full text-light-on-primary flex items-center justify-center text-[12px] font-semibold shrink-0 ${
                  aiSide === 'b' ? 'bg-piece-black' : 'bg-piece-red'
                }`}
              >
                AI
              </div>
              <div className="flex flex-col min-w-0">
                <span className="text-[14px] font-semibold text-light-on-surface truncate">
                  Máy Kỳ Đài · Mức {difficultyLabel(difficulty)}
                </span>
                <span className={`text-[12px] ${inCheck ? 'text-light-error font-semibold' : 'text-light-on-surface-variant'}`}>
                  {gameOver
                    ? summary.title
                    : inCheck
                      ? `CHIẾU TƯỚNG! Lượt ${turn === playerSide ? 'bạn' : 'máy'} giải chiếu.`
                      : turn === aiSide
                        ? 'Máy đang tính nước đi...'
                        : 'Đang chờ lượt của bạn'}
                </span>
              </div>
            </div>
            <span className="px-2.5 py-1 rounded bg-light-surface-container font-mono text-[13px] font-medium text-light-on-surface tabular-nums shrink-0">
              {difficultyDepthLabel(difficulty)}
            </span>
          </div>

          <XiangqiBoard
            board={board}
            selected={selected}
            legalTargets={legalTargets}
            lastMove={lastMove}
            checkedKing={checkedKing}
            flipped={playerSide === 'b'}
            interactive={!gameOver && turn === playerSide}
            onSquareClick={handleSquareClick}
            turn={turn}
          />

          <div className="w-full max-w-[540px] flex items-center justify-between gap-3 pt-1">
            <button
              type="button"
              disabled={!snapshots.length || gameOver}
              onClick={handleUndo}
              className="inline-flex items-center gap-1.5 px-4 py-2 rounded bg-light-surface-container-lowest text-light-on-surface border border-light-outline-variant text-[12px] font-semibold hover:bg-light-surface-container disabled:opacity-45 cursor-pointer"
            >
              <Undo2 className="w-4 h-4" />
              <span>Đi lại (Undo)</span>
            </button>
            {saveToast && (
              <span className="text-[12px] font-medium text-success">
                Đã lưu vào danh sách Ván đã lưu!
              </span>
            )}
          </div>
        </section>

        {/* Right Rail: Config & Move History */}
        <aside aria-label="Thiết lập AI và nước đi" className="w-full flex flex-col gap-4">
          <section className="rounded-md bg-light-surface-container-lowest border border-light-outline-variant p-4 flex flex-col gap-4">
            <h2 className="font-title text-[16px] font-semibold text-light-on-surface">
              Cấu hình trận đấu
            </h2>

            <div className="flex flex-col gap-1.5">
              <span className="text-[12px] font-semibold text-light-on-surface">Cấp độ khó của máy</span>
              <div className="grid grid-cols-3 gap-2">
                {(['easy', 'medium', 'hard'] as AIDifficulty[]).map((d) => {
                  const active = difficulty === d;
                  return (
                    <button
                      key={d}
                      type="button"
                      onClick={() => setDifficulty(d)}
                      className={`whitespace-nowrap px-2 py-2 rounded text-[12px] font-semibold transition-colors cursor-pointer ${
                        active
                          ? 'border-2 border-light-primary bg-light-surface-variant text-light-primary'
                          : 'border border-light-outline-variant bg-light-surface-container-lowest text-light-on-surface hover:bg-light-surface-container'
                      }`}
                    >
                      {difficultyLabel(d)}
                    </button>
                  );
                })}
              </div>
            </div>

            <div className="flex flex-col gap-1.5">
              <span className="text-[12px] font-semibold text-light-on-surface">Chọn phe của bạn</span>
              <div className="grid grid-cols-2 gap-2">
                <button
                  type="button"
                  onClick={() => resetAI('r')}
                  className={`whitespace-nowrap px-3 py-2 rounded text-[12px] font-semibold transition-colors cursor-pointer ${
                    playerSide === 'r'
                      ? 'border-2 border-light-primary bg-light-surface-variant text-light-primary'
                      : 'border border-light-outline-variant bg-light-surface-container-lowest text-light-on-surface hover:bg-light-surface-container'
                  }`}
                >
                  Cầm Đỏ (Tiên)
                </button>
                <button
                  type="button"
                  onClick={() => resetAI('b')}
                  className={`whitespace-nowrap px-3 py-2 rounded text-[12px] font-semibold transition-colors cursor-pointer ${
                    playerSide === 'b'
                      ? 'border-2 border-light-primary bg-light-surface-variant text-light-primary'
                      : 'border border-light-outline-variant bg-light-surface-container-lowest text-light-on-surface hover:bg-light-surface-container'
                  }`}
                >
                  Cầm Đen (Hậu)
                </button>
              </div>
            </div>
          </section>

          <section className="rounded-md bg-light-surface-container-lowest border border-light-outline-variant flex flex-col overflow-hidden h-[380px]">
            <header className="px-4 py-3 bg-light-surface-container-low border-b border-light-outline-variant">
              <h2 className="font-title text-[16px] font-semibold text-light-on-surface">
                Lịch sử nước đi
              </h2>
            </header>
            <div ref={moveListRef} className="flex-1 overflow-y-auto divide-y divide-light-outline-variant">
              {moves.length === 0 ? (
                <div className="px-4 py-8 text-center text-[12px] text-light-on-surface-variant">
                  {playerSide === 'r'
                    ? 'Chọn quân Đỏ trên bàn cờ để bắt đầu ván đấu với máy.'
                    : 'Máy đang cầm Đỏ đi trước...'}
                </div>
              ) : (
                Array.from({ length: Math.ceil(moves.length / 2) }, (_, pairIdx) => {
                  const rMove = moves[pairIdx * 2];
                  const bMove = moves[pairIdx * 2 + 1];
                  return (
                    <div key={pairIdx} className="grid grid-cols-[40px_1fr_1fr] px-4 py-2 text-[12px] gap-1">
                      <span className="font-mono text-light-on-surface-variant tabular-nums">{pairIdx + 1}.</span>
                      <span className="font-mono text-light-primary truncate">{rMove?.text || ''}</span>
                      <span className="font-mono text-light-on-surface truncate">{bMove?.text || '—'}</span>
                    </div>
                  );
                })
              )}
            </div>
          </section>
        </aside>
      </div>

      <Modal
        open={summary.open}
        title={summary.title}
        onClose={() => setSummary((s) => ({ ...s, open: false }))}
        maxWidthClass="max-w-sm"
      >
        <p className="text-[14px] text-light-on-surface-variant mb-6">{summary.body}</p>
        <footer className="flex items-center justify-end gap-2">
          <button
            type="button"
            onClick={() => setSummary((s) => ({ ...s, open: false }))}
            className="px-4 py-2 rounded bg-light-surface-container text-light-on-surface text-[14px] font-semibold hover:bg-light-surface-container-high cursor-pointer"
          >
            Xem lại
          </button>
          <button
            type="button"
            onClick={() => resetAI()}
            className="px-4 py-2 rounded bg-light-primary text-light-on-primary text-[14px] font-semibold hover:bg-light-primary-container cursor-pointer"
          >
            Chơi ván mới
          </button>
        </footer>
      </Modal>
    </main>
  );
};
