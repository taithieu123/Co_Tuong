export type Side = 'r' | 'b';
export type PieceType = 'K' | 'A' | 'E' | 'R' | 'C' | 'H' | 'P';
export type PieceCode = `${Side}${PieceType}`;
export type Board = (PieceCode | null)[][];

export interface MoveCoords {
  fr: number;
  fc: number;
  tr: number;
  tc: number;
}

export interface MoveRecord {
  side: Side;
  text: string;
  fr: number;
  fc: number;
  tr: number;
  tc: number;
  captured?: PieceCode | null;
}

export const PIECE_CHARS: Record<PieceCode, string> = {
  rK: '帥',
  rA: '仕',
  rE: '相',
  rR: '俥',
  rC: '炮',
  rH: '傌',
  rP: '兵',
  bK: '將',
  bA: '士',
  bE: '象',
  bR: '車',
  bC: '砲',
  bH: '馬',
  bP: '卒',
};

export const PIECE_NAMES: Record<PieceType, string> = {
  K: 'Tướng',
  A: 'Sĩ',
  E: 'Tượng',
  R: 'Xe',
  C: 'Pháo',
  H: 'Mã',
  P: 'Tốt',
};

export function createInitialBoard(): Board {
  const b: Board = Array.from({ length: 10 }, () => Array(9).fill(null));
  const back: PieceType[] = ['R', 'H', 'E', 'A', 'K', 'A', 'E', 'H', 'R'];
  for (let c = 0; c < 9; c++) {
    b[0][c] = `b${back[c]}` as PieceCode;
    b[9][c] = `r${back[c]}` as PieceCode;
  }
  b[2][1] = 'bC';
  b[2][7] = 'bC';
  b[7][1] = 'rC';
  b[7][7] = 'rC';
  for (let c = 0; c < 9; c += 2) {
    b[3][c] = 'bP';
    b[6][c] = 'rP';
  }
  return b;
}

export function cloneBoard(b: Board): Board {
  return b.map((row) => row.slice());
}

export function inBounds(r: number, c: number): boolean {
  return r >= 0 && r < 10 && c >= 0 && c < 9;
}

export function getPseudoMoves(b: Board, r: number, c: number): [number, number][] {
  const p = b[r]?.[c];
  if (!p) return [];
  const side = p[0] as Side;
  const type = p[1] as PieceType;
  const moves: [number, number][] = [];

  const addIfValid = (nr: number, nc: number) => {
    if (!inBounds(nr, nc)) return;
    if (!b[nr][nc] || b[nr][nc]![0] !== side) moves.push([nr, nc]);
  };

  if (type === 'K') {
    const rMin = side === 'r' ? 7 : 0;
    const rMax = side === 'r' ? 9 : 2;
    const dirs = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    for (const [dr, dc] of dirs) {
      const nr = r + dr;
      const nc = c + dc;
      if (nr >= rMin && nr <= rMax && nc >= 3 && nc <= 5) {
        addIfValid(nr, nc);
      }
    }
  } else if (type === 'A') {
    const rMin = side === 'r' ? 7 : 0;
    const rMax = side === 'r' ? 9 : 2;
    const dirs = [[1, 1], [1, -1], [-1, 1], [-1, -1]];
    for (const [dr, dc] of dirs) {
      const nr = r + dr;
      const nc = c + dc;
      if (nr >= rMin && nr <= rMax && nc >= 3 && nc <= 5) {
        addIfValid(nr, nc);
      }
    }
  } else if (type === 'E') {
    const dirs = [[2, 2], [2, -2], [-2, 2], [-2, -2]];
    for (const [dr, dc] of dirs) {
      const nr = r + dr;
      const nc = c + dc;
      const er = r + dr / 2;
      const ec = c + dc / 2;
      if (!inBounds(nr, nc)) continue;
      if (side === 'r' && nr < 5) continue;
      if (side === 'b' && nr > 4) continue;
      if (!b[er][ec]) addIfValid(nr, nc);
    }
  } else if (type === 'H') {
    const jumps = [
      [-2, -1, -1, 0],
      [-2, 1, -1, 0],
      [2, -1, 1, 0],
      [2, 1, 1, 0],
      [-1, -2, 0, -1],
      [1, -2, 0, -1],
      [-1, 2, 0, 1],
      [1, 2, 0, 1],
    ];
    for (const [dr, dc, lr, lc] of jumps) {
      const nr = r + dr;
      const nc = c + dc;
      if (inBounds(nr, nc) && !b[r + lr][c + lc]) {
        addIfValid(nr, nc);
      }
    }
  } else if (type === 'R') {
    const dirs = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    for (const [dr, dc] of dirs) {
      let nr = r + dr;
      let nc = c + dc;
      while (inBounds(nr, nc)) {
        if (!b[nr][nc]) {
          moves.push([nr, nc]);
        } else {
          if (b[nr][nc]![0] !== side) moves.push([nr, nc]);
          break;
        }
        nr += dr;
        nc += dc;
      }
    }
  } else if (type === 'C') {
    const dirs = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    for (const [dr, dc] of dirs) {
      let nr = r + dr;
      let nc = c + dc;
      let jumped = false;
      while (inBounds(nr, nc)) {
        if (!jumped) {
          if (!b[nr][nc]) {
            moves.push([nr, nc]);
          } else {
            jumped = true;
          }
        } else {
          if (b[nr][nc]) {
            if (b[nr][nc]![0] !== side) moves.push([nr, nc]);
            break;
          }
        }
        nr += dr;
        nc += dc;
      }
    }
  } else if (type === 'P') {
    const fwd = side === 'r' ? -1 : 1;
    addIfValid(r + fwd, c);
    const crossed = side === 'r' ? r <= 4 : r >= 5;
    if (crossed) {
      addIfValid(r, c - 1);
      addIfValid(r, c + 1);
    }
  }

  return moves;
}

export function findKing(b: Board, side: Side): [number, number] | null {
  const target = `${side}K` as PieceCode;
  for (let r = 0; r < 10; r++) {
    for (let c = 0; c < 9; c++) {
      if (b[r][c] === target) return [r, c];
    }
  }
  return null;
}

export function isKingInCheck(b: Board, side: Side): boolean {
  const opp: Side = side === 'r' ? 'b' : 'r';
  const kPos = findKing(b, side);
  const okPos = findKing(b, opp);
  if (!kPos) return true;
  const [kr, kc] = kPos;

  // Flying general rule (Lộ mặt tướng)
  if (okPos && kc === okPos[1]) {
    let blocked = false;
    const minR = Math.min(kr, okPos[0]);
    const maxR = Math.max(kr, okPos[0]);
    for (let r = minR + 1; r < maxR; r++) {
      if (b[r][kc]) {
        blocked = true;
        break;
      }
    }
    if (!blocked) return true;
  }

  for (let r = 0; r < 10; r++) {
    for (let c = 0; c < 9; c++) {
      const p = b[r][c];
      if (p && p[0] === opp) {
        const ms = getPseudoMoves(b, r, c);
        for (const [mr, mc] of ms) {
          if (mr === kr && mc === kc) return true;
        }
      }
    }
  }
  return false;
}

export function getLegalMoves(b: Board, r: number, c: number): [number, number][] {
  const p = b[r]?.[c];
  if (!p) return [];
  const side = p[0] as Side;
  return getPseudoMoves(b, r, c).filter(([nr, nc]) => {
    const prev = b[nr][nc];
    b[nr][nc] = p;
    b[r][c] = null;
    const inCheck = isKingInCheck(b, side);
    b[r][c] = p;
    b[nr][nc] = prev;
    return !inCheck;
  });
}

export function getAllLegalMoves(b: Board, side: Side): MoveCoords[] {
  const all: MoveCoords[] = [];
  for (let r = 0; r < 10; r++) {
    for (let c = 0; c < 9; c++) {
      const p = b[r][c];
      if (p && p[0] === side) {
        const targets = getLegalMoves(b, r, c);
        for (const [tr, tc] of targets) {
          all.push({ fr: r, fc: c, tr, tc });
        }
      }
    }
  }
  return all;
}

export function hasAnyLegalMove(b: Board, side: Side): boolean {
  for (let r = 0; r < 10; r++) {
    for (let c = 0; c < 9; c++) {
      const p = b[r][c];
      if (p && p[0] === side && getLegalMoves(b, r, c).length > 0) return true;
    }
  }
  return false;
}

/**
 * Generates traditional Vietnamese Xiangqi notation (e.g., "Pháo 2 bình 5", "Mã 8 tấn 7").
 */
export function formatMoveNotation(b: Board, fr: number, fc: number, tr: number, tc: number): string {
  const p = b[fr][fc];
  if (!p) return '';
  const side = p[0] as Side;
  const type = p[1] as PieceType;
  const name = PIECE_NAMES[type];

  // Columns are numbered 1..9 from each player's right
  const fromCol = side === 'r' ? 9 - fc : fc + 1;
  const toCol = side === 'r' ? 9 - tc : tc + 1;

  if (fr === tr) {
    return `${name} ${fromCol} bình ${toCol}`;
  }

  const movingForward = side === 'r' ? tr < fr : tr > fr;
  const action = movingForward ? 'tấn' : 'thoái';

  // Straight-line pieces (R, C, P, K) indicate step count on vertical move; diagonal pieces (H, E, A) indicate destination file
  if (type === 'R' || type === 'C' || type === 'P' || type === 'K') {
    const steps = Math.abs(tr - fr);
    return `${name} ${fromCol} ${action} ${steps}`;
  }
  return `${name} ${fromCol} ${action} ${toCol}`;
}

export function applyMove(b: Board, fr: number, fc: number, tr: number, tc: number): { board: Board; captured: PieceCode | null } {
  const next = cloneBoard(b);
  const captured = next[tr][tc];
  next[tr][tc] = next[fr][fc];
  next[fr][fc] = null;
  return { board: next, captured };
}

export function formatTime(sec: number): string {
  const safe = Math.max(0, Math.floor(sec));
  const m = Math.floor(safe / 60);
  const s = safe % 60;
  return `${String(m).padStart(2, '0')}:${String(s).padStart(2, '0')}`;
}
