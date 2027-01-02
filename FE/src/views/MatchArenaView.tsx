import React, { useCallback, useEffect, useRef, useState } from 'react';
import {
  BookmarkPlus,
  Flag,
  Handshake,
  Mic,
  MicOff,
  PhoneOff,
  RefreshCw,
  Send,
  Share2,
  Undo2,
  Video,
  VideoOff,
  Volume2,
  VolumeX,
} from 'lucide-react';
import { RoomItem, SavedGame, UserProfile } from '../lib/data';
import { AIDifficulty, chooseAIMove } from '../lib/ai';
import { playWoodClick } from '../lib/sound';
import {
  Board,
  MoveRecord,
  PIECE_CHARS,
  PieceCode,
  Side,
  applyMove,
  cloneBoard,
  createInitialBoard,
  findKing,
  formatMoveNotation,
  formatTime,
  getLegalMoves,
  hasAnyLegalMove,
  isKingInCheck,
} from '../lib/xiangqi';
import { XiangqiBoard } from '../components/XiangqiBoard';
import { Modal } from '../components/Modal';

interface Snapshot {
  board: Board;
  turn: Side;
  capturedByRed: PieceCode[];
  capturedByBlack: PieceCode[];
  moveHistory: MoveRecord[];
  lastMove: { fr: number; fc: number; tr: number; tc: number } | null;
}

interface ChatMessage {
  id: string;
  author: string;
  time: string;
  text: string;
  isMe: boolean;
}

interface MatchArenaViewProps {
  user: UserProfile;
  activeRoom: RoomItem | null;
  loadedGame: SavedGame | null;
  onConsumeLoadedGame: () => void;
  onSaveGame: (game: SavedGame) => void;
  onRecordMatch: (outcome: 'win' | 'draw' | 'loss', opponent: string, opponentElo: number, side: Side, movesCount: number) => void;
}

export const MatchArenaView: React.FC<MatchArenaViewProps> = ({
  user,
  activeRoom,
  loadedGame,
  onConsumeLoadedGame,
  onSaveGame,
  onRecordMatch,
}) => {
  const initialSeconds = (activeRoom?.timeMinutes ?? 15) * 60;

  const [mode, setMode] = useState<'pvp' | 'ai-easy' | 'ai-medium' | 'ai-hard'>('pvp');
  const [board, setBoard] = useState<Board>(() => createInitialBoard());
  const [turn, setTurn] = useState<Side>('r');
  const [selected, setSelected] = useState<[number, number] | null>(null);
  const [legalTargets, setLegalTargets] = useState<[number, number][]>([]);
  const [moveHistory, setMoveHistory] = useState<MoveRecord[]>([]);
  const [snapshots, setSnapshots] = useState<Snapshot[]>([]);
  const [capturedByRed, setCapturedByRed] = useState<PieceCode[]>([]);
  const [capturedByBlack, setCapturedByBlack] = useState<PieceCode[]>([]);
  const [lastMove, setLastMove] = useState<{ fr: number; fc: number; tr: number; tc: number } | null>(null);
  const [gameOver, setGameOver] = useState(false);
  const [soundEnabled, setSoundEnabled] = useState(true);

  const [redSeconds, setRedSeconds] = useState(initialSeconds);
  const [blackSeconds, setBlackSeconds] = useState(initialSeconds);

  const [activeTab, setActiveTab] = useState<'moves' | 'chat'>('moves');
  const [micOn, setMicOn] = useState(true);
  const [camOn, setCamOn] = useState(true);
  const [callActive, setCallActive] = useState(true);
  const [chatInput, setChatInput] = useState('');
  const [chatMessages, setChatMessages] = useState<ChatMessage[]>([
    { id: 'c1', author: 'Trần Quốc Bảo', time: '20:14', text: 'Chào bạn, chúc bạn một ván cờ hay!', isMe: false },
    { id: 'c2', author: user.name, time: '20:14', text: 'Chào anh Bảo, mời anh giao lưu.', isMe: true },
  ]);

  const [toast, setToast] = useState<string | null>(null);
  const [summary, setSummary] = useState<{ open: boolean; title: string; body: string }>({
    open: false,
    title: '',
    body: '',
  });

  const moveListRef = useRef<HTMLDivElement>(null);
  const chatBoxRef = useRef<HTMLDivElement>(null);
  const recordedRef = useRef(false);

  const roomCode = activeRoom?.code ?? '#CT-4082';
  const roomTitle = activeRoom?.name ?? 'Kỳ đài giao hữu 15 phút';
  const isAI = mode.startsWith('ai-');
  const blackName = isAI ? 'Máy Kỳ Đài AI' : activeRoom && activeRoom.host !== user.name ? activeRoom.host : 'Trần Quốc Bảo';
  const blackInitials = isAI ? 'AI' : blackName.split(' ').slice(-2).map((w) => w[0]).join('').toUpperCase();
  const blackElo = isAI ? (mode === 'ai-hard' ? 1850 : mode === 'ai-medium' ? 1550 : 1200) : 1685;

  const showToast = useCallback((msg: string) => {
    setToast(msg);
    window.setTimeout(() => {
      setToast((prev) => (prev === msg ? null : prev));
    }, 3000);
  }, []);

  // Load saved game when routed from SavedGamesView or Lobby
  useEffect(() => {
    if (!loadedGame) return;
    setBoard(cloneBoard(loadedGame.board));
    setTurn(loadedGame.turn);
    setMoveHistory([...loadedGame.moveHistory]);
    setCapturedByRed([...loadedGame.capturedByRed]);
    setCapturedByBlack([...loadedGame.capturedByBlack]);
    setSnapshots([]);
    setSelected(null);
    setLegalTargets([]);
    setGameOver(false);
    recordedRef.current = false;
    const last = loadedGame.moveHistory[loadedGame.moveHistory.length - 1];
    setLastMove(last ? { fr: last.fr, fc: last.fc, tr: last.tr, tc: last.tc } : null);
    if (loadedGame.modeType === 'ai') {
      setMode(loadedGame.aiDifficulty === 'hard' ? 'ai-hard' : loadedGame.aiDifficulty === 'easy' ? 'ai-easy' : 'ai-medium');
    } else {
      setMode('pvp');
    }
    showToast(`Đã tải thế cờ "${loadedGame.title}"`);
    onConsumeLoadedGame();
  }, [loadedGame, onConsumeLoadedGame, showToast]);

  const finishGame = useCallback(
    (title: string, body: string, outcome: 'win' | 'draw' | 'loss', movesCount: number) => {
      setGameOver(true);
      setSummary({ open: true, title, body });
      playWoodClick('win', soundEnabled);
      if (!recordedRef.current) {
        recordedRef.current = true;
        onRecordMatch(outcome, blackName, blackElo, 'r', movesCount);
      }
    },
    [blackElo, blackName, onRecordMatch, soundEnabled]
  );

  const resetGame = useCallback(() => {
    const secs = (activeRoom?.timeMinutes ?? 15) * 60;
    setBoard(createInitialBoard());
    setTurn('r');
    setSelected(null);
    setLegalTargets([]);
    setMoveHistory([]);
    setSnapshots([]);
    setCapturedByRed([]);
    setCapturedByBlack([]);
    setLastMove(null);
    setGameOver(false);
    setRedSeconds(secs);
    setBlackSeconds(secs);
    setSummary({ open: false, title: '', body: '' });
    recordedRef.current = false;
  }, [activeRoom?.timeMinutes]);

  const executeMove = useCallback(
    (fr: number, fc: number, tr: number, tc: number) => {
      const moving = board[fr][fc];
      if (!moving) return;

      const notation = formatMoveNotation(board, fr, fc, tr, tc);
      const { board: nextBoard, captured } = applyMove(board, fr, fc, tr, tc);

      setSnapshots((prev) => [
        ...prev,
        {
          board: cloneBoard(board),
          turn,
          capturedByRed: [...capturedByRed],
          capturedByBlack: [...capturedByBlack],
          moveHistory: [...moveHistory],
          lastMove,
        },
      ]);

      const nextCapRed = captured && moving[0] === 'r' ? [...capturedByRed, captured] : capturedByRed;
      const nextCapBlack = captured && moving[0] === 'b' ? [...capturedByBlack, captured] : capturedByBlack;
      const nextHistory: MoveRecord[] = [
        ...moveHistory,
        { side: moving[0] as Side, text: notation, fr, fc, tr, tc, captured },
      ];
      const nextTurn: Side = turn === 'r' ? 'b' : 'r';

      setBoard(nextBoard);
      setCapturedByRed(nextCapRed);
      setCapturedByBlack(nextCapBlack);
      setMoveHistory(nextHistory);
      setLastMove({ fr, fc, tr, tc });
      setSelected(null);
      setLegalTargets([]);
      setTurn(nextTurn);

      const inCheck = isKingInCheck(nextBoard, nextTurn);
      const canMove = hasAnyLegalMove(nextBoard, nextTurn);

      if (!canMove) {
        const winnerIsRed = nextTurn === 'b';
        finishGame(
          `Phe ${winnerIsRed ? 'Đỏ' : 'Đen'} chiến thắng!`,
          `Ván đấu kết thúc sau ${nextHistory.length} nước đi bằng đòn chiếu bí.`,
          winnerIsRed ? 'win' : 'loss',
          nextHistory.length
        );
      } else if (inCheck) {
        playWoodClick('check', soundEnabled);
      } else {
        playWoodClick(captured ? 'capture' : 'move', soundEnabled);
      }
    },
    [board, capturedByBlack, capturedByRed, finishGame, lastMove, moveHistory, soundEnabled, turn]
  );

  // Timer tick (pure state decrement)
  useEffect(() => {
    if (gameOver) return;
    const id = window.setInterval(() => {
      if (turn === 'r') {
        setRedSeconds((prev) => (prev <= 1 ? 0 : prev - 1));
      } else {
        setBlackSeconds((prev) => (prev <= 1 ? 0 : prev - 1));
      }
    }, 1000);
    return () => window.clearInterval(id);
  }, [gameOver, turn]);

  // Handle clock timeout safely outside state updaters
  useEffect(() => {
    if (gameOver) return;
    if (redSeconds === 0) {
      finishGame('Hết giờ — Phe Đen thắng!', 'Đồng hồ phe Đỏ đã chạm 00:00.', 'loss', moveHistory.length);
    } else if (blackSeconds === 0) {
      finishGame('Hết giờ — Phe Đỏ thắng!', 'Đồng hồ phe Đen đã chạm 00:00.', 'win', moveHistory.length);
    }
  }, [blackSeconds, finishGame, gameOver, moveHistory.length, redSeconds]);

  // AI auto-turn when in AI mode
  useEffect(() => {
    if (gameOver || !isAI || turn !== 'b') return;
    const diff: AIDifficulty = mode === 'ai-hard' ? 'hard' : mode === 'ai-easy' ? 'easy' : 'medium';
    const timer = window.setTimeout(() => {
      const move = chooseAIMove(board, 'b', diff);
      if (move) {
        executeMove(move.fr, move.fc, move.tr, move.tc);
      }
    }, 450);
    return () => window.clearTimeout(timer);
  }, [board, executeMove, gameOver, isAI, mode, turn]);

  // Auto scroll move history & chat
  useEffect(() => {
    if (moveListRef.current) moveListRef.current.scrollTop = moveListRef.current.scrollHeight;
  }, [moveHistory]);

  useEffect(() => {
    if (chatBoxRef.current) chatBoxRef.current.scrollTop = chatBoxRef.current.scrollHeight;
  }, [chatMessages, activeTab]);

  const handleSquareClick = (r: number, c: number) => {
    if (gameOver) return;
    if (isAI && turn === 'b') return;

    if (selected && legalTargets.some(([tr, tc]) => tr === r && tc === c)) {
      executeMove(selected[0], selected[1], r, c);
      return;
    }

    const p = board[r][c];
    if (p && p[0] === turn) {
      setSelected([r, c]);
      setLegalTargets(getLegalMoves(board, r, c));
    } else {
      setSelected(null);
      setLegalTargets([]);
    }
  };

  const handleUndo = () => {
    if (snapshots.length === 0 || gameOver) return;
    // In AI mode, pop two plies if it's player's turn so they don't immediately get blocked by AI
    const steps = isAI && turn === 'r' && snapshots.length >= 2 ? 2 : 1;
    const targetIdx = snapshots.length - steps;
    const snap = snapshots[targetIdx];
    setBoard(cloneBoard(snap.board));
    setTurn(snap.turn);
    setCapturedByRed([...snap.capturedByRed]);
    setCapturedByBlack([...snap.capturedByBlack]);
    setMoveHistory([...snap.moveHistory]);
    setLastMove(snap.lastMove);
    setSnapshots(snapshots.slice(0, targetIdx));
    setSelected(null);
    setLegalTargets([]);
  };

  const handleSaveBoard = () => {
    const now = new Date();
    const dateStr = `${String(now.getDate()).padStart(2, '0')}/${String(now.getMonth() + 1).padStart(2, '0')}/${now.getFullYear()} · ${String(now.getHours()).padStart(2, '0')}:${String(now.getMinutes()).padStart(2, '0')}`;
    const game: SavedGame = {
      id: `saved-${Date.now()}`,
      title: `Ván cờ ${roomCode} (${moveHistory.length} nước)`,
      mode: isAI ? `Đánh với máy · ${mode === 'ai-hard' ? 'Khó' : mode === 'ai-easy' ? 'Dễ' : 'Trung bình'}` : `Đấu trực tuyến · ${roomCode}`,
      modeType: isAI ? 'ai' : 'pvp',
      opponent: blackName,
      movesCount: moveHistory.length,
      turn,
      date: dateStr,
      board: cloneBoard(board),
      moveHistory: [...moveHistory],
      capturedByRed: [...capturedByRed],
      capturedByBlack: [...capturedByBlack],
      aiDifficulty: isAI ? (mode === 'ai-hard' ? 'hard' : mode === 'ai-easy' ? 'easy' : 'medium') : undefined,
    };
    onSaveGame(game);
    showToast('Đã lưu thế cờ thành công!');
  };

  const handleCopyInvite = () => {
    const url = `${window.location.origin}/?room=${roomCode.replace('#', '')}`;
    if (navigator.clipboard) navigator.clipboard.writeText(url).catch(() => {});
    showToast(`Đã sao chép liên kết mời bạn (${roomCode})!`);
  };

  const handleSendChat = (e: React.FormEvent) => {
    e.preventDefault();
    const text = chatInput.trim();
    if (!text) return;
    const now = new Date();
    const time = `${String(now.getHours()).padStart(2, '0')}:${String(now.getMinutes()).padStart(2, '0')}`;
    setChatMessages((prev) => [
      ...prev,
      { id: `m-${Date.now()}`, author: user.name, time, text, isMe: true },
    ]);
    setChatInput('');
  };

  const inCheck = !gameOver && isKingInCheck(board, turn);
  const checkedKing = inCheck ? findKing(board, turn) : null;

  const statusText = gameOver
    ? summary.title
    : inCheck
      ? `CHIẾU TƯỚNG! Lượt ${turn === 'r' ? 'Đỏ' : 'Đen'} giải chiếu.`
      : isAI && turn === 'b'
        ? 'Máy đang suy nghĩ nước đi...'
        : `Lượt ${turn === 'r' ? 'Đỏ đi (Tiên)' : 'Đen đi (Hậu)'} — Chọn quân để xem nước đi hợp lệ`;

  return (
    <main className="p-4 sm:p-6 max-w-6xl w-full mx-auto flex flex-col gap-4">
      {/* Match Top Bar */}
      <header className="flex flex-wrap items-center justify-between gap-3 pb-3 border-b border-light-outline-variant">
        <div className="flex flex-wrap items-center gap-2.5">
          <span className="font-mono text-[13px] font-medium px-2.5 py-1 rounded bg-light-surface-container text-light-on-surface tabular-nums">
            {roomCode}
          </span>
          <h1 className="font-headline text-[22px] leading-[28px] font-semibold text-light-on-surface">
            {roomTitle}
          </h1>
          <select
            aria-label="Chế độ đấu"
            value={mode}
            onChange={(e) => {
              setMode(e.target.value as 'pvp' | 'ai-easy' | 'ai-medium' | 'ai-hard');
              resetGame();
            }}
            className="rounded bg-light-surface-container-lowest border border-light-outline-variant px-2.5 py-1.5 text-[12px] font-semibold text-light-on-surface focus:border-light-primary focus:outline-none focus:ring-1 focus:ring-light-primary cursor-pointer"
          >
            <option value="pvp">Đấu trực tuyến (2 người)</option>
            <option value="ai-easy">Đánh với máy (Dễ)</option>
            <option value="ai-medium">Đánh với máy (Trung bình)</option>
            <option value="ai-hard">Đánh với máy (Khó)</option>
          </select>
        </div>

        <div className="flex flex-wrap items-center gap-2">
          <button
            type="button"
            onClick={() => setSoundEnabled((s) => !s)}
            aria-label={soundEnabled ? 'Tắt âm thanh' : 'Bật âm thanh'}
            title={soundEnabled ? 'Tắt âm thanh' : 'Bật âm thanh'}
            className="inline-flex items-center justify-center w-9 h-9 rounded bg-light-surface-container-lowest text-light-on-surface border border-light-outline-variant hover:bg-light-surface-container cursor-pointer"
          >
            {soundEnabled ? <Volume2 className="w-4 h-4" /> : <VolumeX className="w-4 h-4 text-light-on-surface-variant" />}
          </button>
          <button
            type="button"
            onClick={handleSaveBoard}
            className="inline-flex items-center gap-1.5 px-3 py-2 rounded bg-light-surface-container-lowest text-light-on-surface border border-light-outline-variant text-[12px] font-semibold hover:bg-light-surface-container transition-colors whitespace-nowrap cursor-pointer"
          >
            <BookmarkPlus className="w-4 h-4" />
            <span>Lưu thế cờ</span>
          </button>
          <button
            type="button"
            onClick={handleCopyInvite}
            className="inline-flex items-center gap-1.5 px-3 py-2 rounded bg-light-surface-container-lowest text-light-on-surface border border-light-outline-variant text-[12px] font-semibold hover:bg-light-surface-container transition-colors whitespace-nowrap cursor-pointer"
          >
            <Share2 className="w-4 h-4" />
            <span>Mời bạn</span>
          </button>
          <button
            type="button"
            onClick={resetGame}
            className="inline-flex items-center gap-1.5 px-3 py-2 rounded bg-light-primary text-light-on-primary text-[12px] font-semibold hover:bg-light-primary-container transition-colors whitespace-nowrap cursor-pointer"
          >
            <RefreshCw className="w-4 h-4" />
            <span>Ván mới</span>
          </button>
        </div>
      </header>

      {/* Status / Check Banner */}
      <div
        className={`flex flex-wrap items-center justify-between gap-2 px-4 py-2 rounded border ${
          inCheck
            ? 'bg-light-error-container border-light-error/50 text-light-on-error-container'
            : 'bg-light-surface-container-low border-light-outline-variant text-light-on-surface'
        }`}
      >
        <div className="flex items-center gap-2.5">
          <span
            className={`inline-block w-3 h-3 rounded-full shrink-0 ${
              turn === 'r' ? 'bg-piece-red' : 'bg-piece-black'
            }`}
            aria-hidden="true"
          />
          <span className="text-[14px] font-semibold">{statusText}</span>
        </div>
        {toast && <span className="text-[12px] font-medium text-success">{toast}</span>}
      </div>

      {/* 2-Column Arena Layout */}
      <div className="grid grid-cols-1 xl:grid-cols-[1fr_340px] gap-6 items-start">
        {/* Left: Clocks + 9x10 Board + Match Controls */}
        <section aria-label="Bàn cờ Cờ Tướng" className="flex flex-col items-center gap-2.5">
          {/* Top Player (Black) */}
          <div
            className={`w-full max-w-[540px] rounded-md bg-light-surface-container-lowest px-4 py-2.5 flex items-center justify-between gap-4 ${
              turn === 'b' && !gameOver
                ? 'border-2 border-light-primary'
                : 'border border-light-outline-variant'
            }`}
          >
            <div className="flex items-center gap-2.5 min-w-0">
              <div className="w-9 h-9 rounded-full bg-piece-black text-light-on-primary flex items-center justify-center text-[12px] font-semibold shrink-0">
                {blackInitials}
              </div>
              <div className="flex flex-col min-w-0">
                <span className="text-[14px] font-semibold text-light-on-surface truncate">
                  {blackName} (Đen)
                </span>
                <span className="text-[12px] text-light-on-surface-variant tabular-nums truncate">
                  Elo {blackElo.toLocaleString('vi-VN')} · Quân ăn:{' '}
                  <span className="font-piece text-piece-red">
                    {capturedByBlack.length ? capturedByBlack.map((p) => PIECE_CHARS[p]).join(' ') : 'Chưa có'}
                  </span>
                </span>
              </div>
            </div>
            <div
              className={`px-3 py-1.5 rounded font-mono text-[22px] leading-[26px] font-semibold tabular-nums shrink-0 ${
                turn === 'b' && !gameOver
                  ? blackSeconds < 60
                    ? 'bg-light-error-container text-light-on-error-container'
                    : 'bg-light-surface-variant text-light-primary'
                  : 'bg-light-surface-container text-light-on-surface'
              }`}
            >
              {formatTime(blackSeconds)}
            </div>
          </div>

          <XiangqiBoard
            board={board}
            selected={selected}
            legalTargets={legalTargets}
            lastMove={lastMove}
            checkedKing={checkedKing}
            interactive={!gameOver && !(isAI && turn === 'b')}
            onSquareClick={handleSquareClick}
            turn={turn}
          />

          {/* Bottom Player (Red) */}
          <div
            className={`w-full max-w-[540px] rounded-md bg-light-surface-container-lowest px-4 py-2.5 flex items-center justify-between gap-4 ${
              turn === 'r' && !gameOver
                ? 'border-2 border-light-primary'
                : 'border border-light-outline-variant'
            }`}
          >
            <div className="flex items-center gap-2.5 min-w-0">
              <div className="w-9 h-9 rounded-full bg-piece-red text-light-on-primary flex items-center justify-center text-[12px] font-semibold shrink-0">
                {user.initials}
              </div>
              <div className="flex flex-col min-w-0">
                <span className="text-[14px] font-semibold text-light-on-surface truncate">
                  {user.name} (Đỏ · Bạn)
                </span>
                <span className="text-[12px] text-light-on-surface-variant tabular-nums truncate">
                  Elo {user.elo.toLocaleString('vi-VN')} · Quân ăn:{' '}
                  <span className="font-piece text-piece-black">
                    {capturedByRed.length ? capturedByRed.map((p) => PIECE_CHARS[p]).join(' ') : 'Chưa có'}
                  </span>
                </span>
              </div>
            </div>
            <div
              className={`px-3 py-1.5 rounded font-mono text-[22px] leading-[26px] font-semibold tabular-nums shrink-0 ${
                turn === 'r' && !gameOver
                  ? redSeconds < 60
                    ? 'bg-light-error-container text-light-on-error-container'
                    : 'bg-light-surface-variant text-light-primary'
                  : 'bg-light-surface-container text-light-on-surface'
              }`}
            >
              {formatTime(redSeconds)}
            </div>
          </div>

          {/* Match Action Controls */}
          <div className="w-full max-w-[540px] flex flex-wrap items-center justify-between gap-2 pt-1">
            <div className="flex items-center gap-2">
              <button
                type="button"
                disabled={snapshots.length === 0 || gameOver}
                onClick={handleUndo}
                className="inline-flex items-center gap-1.5 px-3 py-2 rounded bg-light-surface-container-lowest text-light-on-surface border border-light-outline-variant text-[12px] font-semibold hover:bg-light-surface-container disabled:opacity-45 cursor-pointer"
              >
                <Undo2 className="w-4 h-4" />
                <span>Đi lại</span>
              </button>
              <button
                type="button"
                disabled={gameOver}
                onClick={() =>
                  finishGame('Ván đấu hòa', 'Hai kỳ thủ đã đồng ý hòa cờ.', 'draw', moveHistory.length)
                }
                className="inline-flex items-center gap-1.5 px-3 py-2 rounded bg-light-surface-container-lowest text-light-on-surface border border-light-outline-variant text-[12px] font-semibold hover:bg-light-surface-container disabled:opacity-45 cursor-pointer"
              >
                <Handshake className="w-4 h-4" />
                <span>Xin hòa</span>
              </button>
            </div>
            <button
              type="button"
              disabled={gameOver}
              onClick={() => {
                const winnerIsBlack = turn === 'r';
                finishGame(
                  `Phe ${winnerIsBlack ? 'Đen' : 'Đỏ'} chiến thắng`,
                  'Đối phương đã xác nhận đầu hàng.',
                  winnerIsBlack ? 'loss' : 'win',
                  moveHistory.length
                );
              }}
              className="inline-flex items-center gap-1.5 px-3 py-2 rounded bg-light-error-container text-light-on-error-container border border-light-outline-variant text-[12px] font-semibold hover:bg-light-error hover:text-light-on-error disabled:opacity-45 transition-colors cursor-pointer"
            >
              <Flag className="w-4 h-4" />
              <span>Đầu hàng</span>
            </button>
          </div>
        </section>

        {/* Right Inspector Rail */}
        <aside aria-label="Thông tin ván đấu" className="w-full rounded-md bg-light-surface-container-lowest border border-light-outline-variant flex flex-col overflow-hidden">
          <div role="tablist" className="grid grid-cols-2 border-b border-light-outline-variant bg-light-surface-container-low">
            <button
              role="tab"
              aria-selected={activeTab === 'moves'}
              type="button"
              onClick={() => setActiveTab('moves')}
              className={`px-3 py-3 text-[12px] font-semibold whitespace-nowrap transition-colors cursor-pointer ${
                activeTab === 'moves'
                  ? 'text-light-primary border-b-2 border-light-primary bg-light-surface-container-lowest'
                  : 'text-light-on-surface-variant hover:text-light-on-surface'
              }`}
            >
              Lịch sử nước đi
            </button>
            <button
              role="tab"
              aria-selected={activeTab === 'chat'}
              type="button"
              onClick={() => setActiveTab('chat')}
              className={`px-3 py-3 text-[12px] font-semibold whitespace-nowrap transition-colors cursor-pointer ${
                activeTab === 'chat'
                  ? 'text-light-primary border-b-2 border-light-primary bg-light-surface-container-lowest'
                  : 'text-light-on-surface-variant hover:text-light-on-surface'
              }`}
            >
              Trò chuyện &amp; Video
            </button>
          </div>

          {activeTab === 'moves' ? (
            <div role="tabpanel" className="flex flex-col h-[540px]">
              <div className="grid grid-cols-[40px_1fr_1fr] px-4 py-2 bg-light-surface-container-low border-b border-light-outline-variant text-[12px] font-semibold text-light-on-surface-variant">
                <span>#</span>
                <span>Đỏ (Tiên)</span>
                <span>Đen (Hậu)</span>
              </div>
              <div ref={moveListRef} className="flex-1 overflow-y-auto divide-y divide-light-outline-variant">
                {moveHistory.length === 0 ? (
                  <div className="px-4 py-8 text-center text-[12px] text-light-on-surface-variant">
                    Chưa có nước đi nào. Hãy chọn quân Đỏ để khai cuộc.
                  </div>
                ) : (
                  Array.from({ length: Math.ceil(moveHistory.length / 2) }, (_, pairIdx) => {
                    const red = moveHistory[pairIdx * 2];
                    const black = moveHistory[pairIdx * 2 + 1];
                    return (
                      <div key={pairIdx} className="grid grid-cols-[40px_1fr_1fr] px-4 py-2 text-[12px] items-center gap-1">
                        <span className="font-mono text-light-on-surface-variant tabular-nums">
                          {pairIdx + 1}.
                        </span>
                        <span className="font-mono text-light-primary truncate">{red?.text || ''}</span>
                        <span className="font-mono text-light-on-surface truncate">{black?.text || '—'}</span>
                      </div>
                    );
                  })
                )}
              </div>
            </div>
          ) : (
            <div role="tabpanel" className="flex flex-col h-[540px]">
              {/* Video Chat Strip */}
              <div className="p-2.5 border-b border-light-outline-variant bg-light-surface-container-low flex flex-col gap-2">
                <div className="grid grid-cols-2 gap-2">
                  <div
                    className={`relative h-24 rounded bg-piece-black text-light-on-primary flex flex-col items-center justify-center overflow-hidden border border-light-outline-variant transition-opacity ${
                      callActive ? 'opacity-100' : 'opacity-45'
                    }`}
                  >
                    <div className="w-9 h-9 rounded-full bg-light-surface-container-high text-light-on-surface flex items-center justify-center text-[12px] font-semibold">
                      {blackInitials}
                    </div>
                    <span className="mt-1 text-[11px] font-medium truncate max-w-[90%]">{blackName}</span>
                    {callActive && (
                      <span className="absolute top-1.5 left-1.5 px-1.5 py-0.5 rounded bg-success text-on-success text-[10px] font-semibold">
                        Live
                      </span>
                    )}
                  </div>
                  <div
                    className={`relative h-24 rounded flex flex-col items-center justify-center overflow-hidden border border-light-outline-variant transition-all ${
                      callActive ? 'opacity-100' : 'opacity-45'
                    } ${
                      camOn
                        ? 'bg-light-primary text-light-on-primary'
                        : 'bg-light-surface-container-high text-light-on-surface-variant'
                    }`}
                  >
                    <div className="w-9 h-9 rounded-full bg-light-surface-container-lowest text-light-primary flex items-center justify-center text-[12px] font-semibold">
                      {user.initials}
                    </div>
                    <span className="mt-1 text-[11px] font-medium">
                      {camOn ? `${user.name} (Bạn)` : 'Camera đang tắt'}
                    </span>
                    <span className="absolute top-1.5 right-1.5 w-5 h-5 rounded-full bg-light-surface-container-lowest/90 text-light-on-surface flex items-center justify-center">
                      {micOn ? <Mic className="w-3 h-3" /> : <MicOff className="w-3 h-3 text-light-primary" />}
                    </span>
                  </div>
                </div>
                <div className="flex items-center justify-between gap-1.5">
                  <div className="flex items-center gap-1.5">
                    <button
                      type="button"
                      aria-pressed={micOn}
                      onClick={() => setMicOn((v) => !v)}
                      className={`inline-flex items-center gap-1 px-2.5 py-1.5 rounded border text-[11px] font-semibold cursor-pointer ${
                        micOn
                          ? 'bg-light-surface-container-lowest text-light-on-surface border-light-outline-variant hover:bg-light-surface-container'
                          : 'bg-light-surface-variant text-light-primary border-light-primary'
                      }`}
                    >
                      {micOn ? <Mic className="w-3.5 h-3.5" /> : <MicOff className="w-3.5 h-3.5" />}
                      <span>Micro</span>
                    </button>
                    <button
                      type="button"
                      aria-pressed={camOn}
                      onClick={() => setCamOn((v) => !v)}
                      className={`inline-flex items-center gap-1 px-2.5 py-1.5 rounded border text-[11px] font-semibold cursor-pointer ${
                        camOn
                          ? 'bg-light-surface-container-lowest text-light-on-surface border-light-outline-variant hover:bg-light-surface-container'
                          : 'bg-light-surface-variant text-light-primary border-light-primary'
                      }`}
                    >
                      {camOn ? <Video className="w-3.5 h-3.5" /> : <VideoOff className="w-3.5 h-3.5" />}
                      <span>Camera</span>
                    </button>
                  </div>
                  <button
                    type="button"
                    onClick={() => setCallActive((v) => !v)}
                    className={`inline-flex items-center gap-1 px-2.5 py-1.5 rounded border text-[11px] font-semibold cursor-pointer ${
                      callActive
                        ? 'bg-light-error-container text-light-on-error-container border-light-outline-variant hover:bg-light-error hover:text-light-on-error'
                        : 'bg-light-primary text-light-on-primary border-light-primary hover:bg-light-primary-container'
                    }`}
                  >
                    {callActive ? <PhoneOff className="w-3.5 h-3.5" /> : <Video className="w-3.5 h-3.5" />}
                    <span>{callActive ? 'Tắt video' : 'Gọi video'}</span>
                  </button>
                </div>
              </div>

              <div ref={chatBoxRef} className="flex-1 overflow-y-auto p-3 flex flex-col gap-2.5">
                {chatMessages.map((msg) => (
                  <div key={msg.id} className={`flex flex-col gap-0.5 ${msg.isMe ? 'items-end' : 'items-start'}`}>
                    <span className={`text-[11px] font-semibold ${msg.isMe ? 'text-light-primary' : 'text-light-on-surface-variant'}`}>
                      {msg.author} · {msg.time}
                    </span>
                    <p
                      className={`px-3 py-2 rounded text-[13px] max-w-[88%] ${
                        msg.isMe
                          ? 'bg-light-surface-variant text-light-on-surface'
                          : 'bg-light-surface-container text-light-on-surface'
                      }`}
                    >
                      {msg.text}
                    </p>
                  </div>
                ))}
              </div>

              <form onSubmit={handleSendChat} className="p-2.5 border-t border-light-outline-variant flex items-center gap-2 bg-light-surface-container-low">
                <input
                  type="text"
                  value={chatInput}
                  onChange={(e) => setChatInput(e.target.value)}
                  placeholder="Nhập tin nhắn trong phòng..."
                  className="flex-1 rounded bg-light-surface-container-lowest border border-light-outline-variant px-3 py-2 text-[13px] text-light-on-surface focus:border-light-primary focus:outline-none focus:ring-1 focus:ring-light-primary"
                />
                <button
                  type="submit"
                  aria-label="Gửi tin nhắn"
                  className="inline-flex items-center justify-center w-9 h-9 rounded bg-light-primary text-light-on-primary hover:bg-light-primary-container shrink-0 cursor-pointer"
                >
                  <Send className="w-4 h-4" />
                </button>
              </form>
            </div>
          )}
        </aside>
      </div>

      {/* Match Summary Modal */}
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
            Xem lại bàn cờ
          </button>
          <button
            type="button"
            onClick={resetGame}
            className="px-4 py-2 rounded bg-light-primary text-light-on-primary text-[14px] font-semibold hover:bg-light-primary-container cursor-pointer"
          >
            Chơi ván mới
          </button>
        </footer>
      </Modal>
    </main>
  );
};
