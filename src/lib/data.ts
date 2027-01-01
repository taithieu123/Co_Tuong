import { Board, MoveRecord, PieceCode, Side, applyMove, createInitialBoard, formatMoveNotation } from './xiangqi';

export type AppView = 'lobby' | 'arena' | 'ai' | 'live' | 'saved' | 'waiting' | 'profile' | 'auth';

export interface UserProfile {
  name: string;
  initials: string;
  email: string;
  bio: string;
  joinedDate: string;
  elo: number;
  wins: number;
  draws: number;
  losses: number;
  bestStreak: number;
  weeklyDelta: number;
}

export interface RoomItem {
  code: string;
  name: string;
  host: string;
  time: string;
  timeMinutes: number;
  players: '1/2' | '2/2';
  status: 'Đang chờ' | 'Đang đấu';
  isPrivate: boolean;
  password?: string;
}

export interface SavedGame {
  id: string;
  title: string;
  mode: string;
  modeType: 'pvp' | 'ai';
  opponent: string;
  movesCount: number;
  turn: Side;
  date: string;
  board: Board;
  moveHistory: MoveRecord[];
  capturedByRed: PieceCode[];
  capturedByBlack: PieceCode[];
  aiDifficulty?: 'easy' | 'medium' | 'hard';
}

export interface MatchHistoryRow {
  id: string;
  opponent: string;
  opponentElo: number;
  side: Side;
  movesCount: number;
  outcome: 'win' | 'draw' | 'loss';
  eloDelta: number;
  date: string;
}

export interface LiveTableData {
  id: number;
  roomCode: string;
  title: string;
  redName: string;
  redInitials: string;
  redElo: number;
  blackName: string;
  blackInitials: string;
  blackElo: number;
  redClock: number;
  blackClock: number;
  viewers: number;
  redAdvantagePct: number;
  evalText: string;
  statusNote: string;
  moves: { fr: number; fc: number; tr: number; tc: number }[];
  comments: { author: string; time: string; text: string; isCommentator?: boolean }[];
}

export const DEFAULT_USER: UserProfile = {
  name: 'Minh Khôi',
  initials: 'MK',
  email: 'minhkhoi@kydai.vn',
  bio: 'Yêu thích khai cuộc Pháo Đầu và Bình Phong Mã',
  joinedDate: 'tháng 10/2026',
  elo: 1640,
  wins: 42,
  draws: 9,
  losses: 17,
  bestStreak: 7,
  weeklyDelta: 28,
};

export const INITIAL_ROOMS: RoomItem[] = [
  { code: '#CT-4082', name: 'Kỳ đài giao hữu buổi tối', host: 'Trần Quốc Bảo', time: '15 phút', timeMinutes: 15, players: '1/2', status: 'Đang chờ', isPrivate: false },
  { code: '#CT-4095', name: 'Phòng tập luyện CLB Hà Nội', host: 'Nguyễn Hải Đăng', time: '30 phút', timeMinutes: 30, players: '1/2', status: 'Đang chờ', isPrivate: true, password: '1234' },
  { code: '#CT-4104', name: 'Cờ nhanh 10p tìm cao thủ', host: 'Phạm Tuấn Anh', time: '10 phút', timeMinutes: 10, players: '1/2', status: 'Đang chờ', isPrivate: false },
  { code: '#CT-3988', name: 'Tàn cuộc Pháo Mã đỉnh cao', host: 'Lê Hoàng Nam', time: '15 phút', timeMinutes: 15, players: '2/2', status: 'Đang đấu', isPrivate: false },
  { code: '#CT-4119', name: 'Giao lưu cuối tuần (Riêng tư)', host: 'Vũ Minh Hiếu', time: '15 phút', timeMinutes: 15, players: '1/2', status: 'Đang chờ', isPrivate: true, password: '1234' },
];

export const INITIAL_MATCH_HISTORY: MatchHistoryRow[] = [
  { id: 'm1', opponent: 'Trần Quốc Bảo', opponentElo: 1685, side: 'r', movesCount: 34, outcome: 'win', eloDelta: 14, date: '28/12/2026' },
  { id: 'm2', opponent: 'Lê Hoàng Nam', opponentElo: 1845, side: 'b', movesCount: 48, outcome: 'draw', eloDelta: 2, date: '27/12/2026' },
  { id: 'm3', opponent: 'Phạm Tuấn Anh', opponentElo: 1590, side: 'r', movesCount: 29, outcome: 'win', eloDelta: 12, date: '26/12/2026' },
];

function buildSequence(coords: [number, number, number, number][]): {
  board: Board;
  moveHistory: MoveRecord[];
  capturedByRed: PieceCode[];
  capturedByBlack: PieceCode[];
  turn: Side;
} {
  let board = createInitialBoard();
  const moveHistory: MoveRecord[] = [];
  const capturedByRed: PieceCode[] = [];
  const capturedByBlack: PieceCode[] = [];
  let turn: Side = 'r';

  for (const [fr, fc, tr, tc] of coords) {
    const piece = board[fr][fc];
    if (!piece) continue;
    const text = formatMoveNotation(board, fr, fc, tr, tc);
    const { board: next, captured } = applyMove(board, fr, fc, tr, tc);
    if (captured) {
      if (piece[0] === 'r') capturedByRed.push(captured);
      else capturedByBlack.push(captured);
    }
    moveHistory.push({ side: piece[0] as Side, text, fr, fc, tr, tc, captured });
    board = next;
    turn = turn === 'r' ? 'b' : 'r';
  }
  return { board, moveHistory, capturedByRed, capturedByBlack, turn };
}

export function createInitialSavedGames(): SavedGame[] {
  const s1 = buildSequence([
    [7, 7, 7, 4], // Pháo 2 bình 5
    [0, 7, 2, 6], // Mã 8 tấn 7
    [9, 7, 7, 6], // Mã 2 tấn 3
    [0, 8, 0, 7], // Xe 9 bình 8
    [9, 8, 9, 7], // Xe 1 bình 2
    [0, 1, 2, 2], // Mã 2 tấn 3
    [6, 2, 5, 2], // Tốt 7 tấn 1
    [3, 6, 4, 6], // Tốt 7 tấn 1
  ]);

  const s2 = buildSequence([
    [7, 1, 7, 4], // Pháo đầu cánh trái
    [0, 1, 2, 2],
    [9, 1, 7, 2],
    [2, 7, 2, 4],
    [6, 4, 5, 4],
    [3, 2, 4, 2],
  ]);

  const s3 = buildSequence([
    [7, 7, 7, 4],
    [0, 7, 2, 6],
    [9, 7, 7, 6],
    [3, 6, 4, 6],
    [9, 8, 8, 8],
    [0, 1, 2, 2],
    [8, 8, 8, 3],
    [2, 1, 2, 0],
    [9, 1, 7, 2],
    [0, 0, 0, 1],
  ]);

  const s4 = buildSequence([
    [7, 7, 7, 4],
    [0, 7, 2, 6],
    [9, 7, 7, 6],
    [0, 1, 2, 2],
    [7, 1, 7, 3],
    [0, 0, 0, 1],
  ]);

  return [
    {
      id: 'saved-1',
      title: 'Khai cuộc Pháo Đầu',
      mode: 'Đấu trực tuyến · #CT-4082',
      modeType: 'pvp',
      opponent: 'Trần Quốc Bảo',
      movesCount: s1.moveHistory.length,
      date: '28/12/2026 · 09:40',
      ...s1,
    },
    {
      id: 'saved-2',
      title: 'Tàn cục Xe Pháo Tốt',
      mode: 'Đánh với máy · Mức Khó',
      modeType: 'ai',
      opponent: 'Máy Kỳ Đài AI',
      movesCount: s2.moveHistory.length,
      date: '27/12/2026 · 21:15',
      aiDifficulty: 'hard',
      ...s2,
    },
    {
      id: 'saved-3',
      title: 'Bình Phong Mã đối Trung Pháo',
      mode: 'Đấu trực tuyến · #CT-3910',
      modeType: 'pvp',
      opponent: 'Lê Hoàng Nam',
      movesCount: s3.moveHistory.length,
      date: '26/12/2026 · 19:30',
      ...s3,
    },
    {
      id: 'saved-4',
      title: 'Thế cờ Ngũ Thất Pháo',
      mode: 'Đánh với máy · Mức Trung bình',
      modeType: 'ai',
      opponent: 'Máy Kỳ Đài AI',
      movesCount: s4.moveHistory.length,
      date: '25/12/2026 · 14:20',
      aiDifficulty: 'medium',
      ...s4,
    },
  ];
}

export const LIVE_TABLES: LiveTableData[] = [
  {
    id: 0,
    roomCode: '#CT-3988',
    title: 'Tàn cuộc Pháo Mã đỉnh cao',
    redName: 'Lê Hoàng Nam',
    redInitials: 'HN',
    redElo: 1845,
    blackName: 'Phạm Đức Thịnh',
    blackInitials: 'ĐT',
    blackElo: 1810,
    redClock: 522,
    blackClock: 435,
    viewers: 148,
    redAdvantagePct: 58,
    evalText: 'Đánh giá: Đỏ ưu thế (+1.4)',
    statusNote: 'Đỏ đang tấn công cánh phải',
    moves: [
      { fr: 7, fc: 7, tr: 7, tc: 4 }, // R: Pháo 2 bình 5
      { fr: 0, fc: 7, tr: 2, tc: 6 }, // B: Mã 8 tấn 7
      { fr: 9, fc: 7, tr: 7, tc: 6 }, // R: Mã 2 tấn 3
      { fr: 0, fc: 8, tr: 0, tc: 7 }, // B: Xe 9 bình 8
      { fr: 9, fc: 8, tr: 9, tc: 7 }, // R: Xe 1 bình 2
      { fr: 0, fc: 1, tr: 2, tc: 2 }, // B: Mã 2 tấn 3
      { fr: 6, fc: 2, tr: 5, tc: 2 }, // R: Tốt 7 tấn 1
      { fr: 3, fc: 6, tr: 4, tc: 6 }, // B: Tốt 7 tấn 1
      { fr: 9, fc: 1, tr: 7, tc: 2 }, // R: Mã 8 tấn 7
      { fr: 2, fc: 7, tr: 2, tc: 8 }, // B: Pháo 8 bình 9
      { fr: 9, fc: 7, tr: 3, tc: 7 }, // R: Xe 2 tấn 6
      { fr: 0, fc: 2, tr: 2, tc: 4 }, // B: Tượng 3 tấn 5
      { fr: 7, fc: 1, tr: 7, tc: 3 }, // R: Pháo 8 bình 6
      { fr: 0, fc: 7, tr: 4, tc: 7 }, // B: Xe 8 tấn 4
      { fr: 9, fc: 5, tr: 8, tc: 4 }, // R: Sĩ 4 tấn 5
      { fr: 2, fc: 1, tr: 2, tc: 4 }, // B: Pháo 2 bình 5
      { fr: 9, fc: 0, tr: 9, tc: 1 }, // R: Xe 9 bình 8
      { fr: 0, fc: 0, tr: 0, tc: 1 }, // B: Xe 1 bình 2
      { fr: 7, fc: 2, tr: 5, tc: 3 }, // R: Mã 7 tấn 6
      { fr: 3, fc: 2, tr: 4, tc: 2 }, // B: Tốt 3 tấn 1
      { fr: 7, fc: 4, tr: 3, tc: 4 }, // R: Pháo 5 tấn 4
      { fr: 0, fc: 3, tr: 1, tc: 4 }, // B: Sĩ 4 tấn 5
      { fr: 3, fc: 7, tr: 3, tc: 6 }, // R: Xe 2 bình 3
      { fr: 2, fc: 6, tr: 0, tc: 5 }, // B: Mã 7 thoái 5
      { fr: 6, fc: 4, tr: 5, tc: 4 }, // R: Tốt 5 tấn 1
      { fr: 4, fc: 7, tr: 4, tc: 5 }, // B: Xe 8 bình 6
      { fr: 5, fc: 3, tr: 3, tc: 4 }, // R: Mã 6 tấn 4
    ],
    comments: [
      { author: 'Hoàng Tùng', time: '20:18', text: 'Nước Pháo 2 bình 5 khai cuộc rất chắc tay.' },
      { author: 'Đình Phước', time: '20:20', text: 'Đen chuẩn bị phản công bằng Xe 8 tấn 4 rồi!' },
      { author: 'Bình luận viên', time: '20:22', text: 'Thế trận đang nghiêng nhẹ về phía anh Nam nhờ Tốt đầu qua sông.', isCommentator: true },
    ],
  },
  {
    id: 1,
    roomCode: '#CT-4012',
    title: 'Đại chiến Thuận Pháo hoành xa',
    redName: 'Nguyễn Hải Đăng',
    redInitials: 'HĐ',
    redElo: 1720,
    blackName: 'Vũ Minh Hiếu',
    blackInitials: 'MH',
    blackElo: 1695,
    redClock: 615,
    blackClock: 590,
    viewers: 92,
    redAdvantagePct: 47,
    evalText: 'Đánh giá: Cân bằng (-0.3)',
    statusNote: 'Hai bên đang tranh chấp lộ 4 và lộ 6',
    moves: [
      { fr: 7, fc: 7, tr: 7, tc: 4 },
      { fr: 2, fc: 7, tr: 2, tc: 4 },
      { fr: 9, fc: 7, tr: 7, tc: 6 },
      { fr: 0, fc: 7, tr: 2, tc: 6 },
      { fr: 9, fc: 8, tr: 9, tc: 7 },
      { fr: 0, fc: 8, tr: 1, tc: 8 },
      { fr: 9, fc: 1, tr: 7, tc: 2 },
      { fr: 0, fc: 1, tr: 2, tc: 2 },
      { fr: 6, fc: 6, tr: 5, tc: 6 },
      { fr: 1, fc: 8, tr: 1, tc: 5 },
      { fr: 9, fc: 7, tr: 5, tc: 7 },
      { fr: 0, fc: 0, tr: 0, tc: 1 },
      { fr: 9, fc: 0, tr: 9, tc: 1 },
      { fr: 1, fc: 5, tr: 4, tc: 5 },
    ],
    comments: [
      { author: 'Tuấn Kiệt', time: '20:10', text: 'Thuận Pháo hoành xa đánh đối công rất đẹp mắt.' },
      { author: 'Bình luận viên', time: '20:15', text: 'Đen đang điều Xe sang lộ 6 gây sức ép lên Mã Đỏ.', isCommentator: true },
    ],
  },
];

export const ONLINE_FRIENDS = [
  { id: 'f1', name: 'Nguyễn Hải Đăng', initials: 'HĐ', elo: 1720, status: 'Đang ở sảnh' },
  { id: 'f2', name: 'Phạm Tuấn Anh', initials: 'TA', elo: 1590, status: 'Đang ở sảnh' },
  { id: 'f3', name: 'Lê Hoàng Nam', initials: 'HN', elo: 1845, status: 'Đang xem trực tiếp' },
];
