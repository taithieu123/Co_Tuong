import { Board, MoveCoords, PieceType, Side, getAllLegalMoves, isKingInCheck } from './xiangqi';

export type AIDifficulty = 'easy' | 'medium' | 'hard';

const PIECE_VALUES: Record<PieceType, number> = {
  K: 10000,
  R: 900,
  C: 450,
  H: 400,
  E: 200,
  A: 200,
  P: 100,
};

function evaluateBoard(b: Board): number {
  let score = 0; // positive = Red advantage, negative = Black advantage
  for (let r = 0; r < 10; r++) {
    for (let c = 0; c < 9; c++) {
      const p = b[r][c];
      if (!p) continue;
      const side = p[0] as Side;
      const type = p[1] as PieceType;
      let val = PIECE_VALUES[type];

      // Positional bonuses
      if (type === 'P') {
        const crossed = side === 'r' ? r <= 4 : r >= 5;
        if (crossed) {
          val += 100;
          // Closer to center and deeper rank is better
          const advance = side === 'r' ? 4 - r : r - 5;
          val += advance * 18;
          val += (4 - Math.abs(4 - c)) * 8;
        }
      } else if (type === 'H' || type === 'C') {
        // Prefer central files and active ranks
        val += (4 - Math.abs(4 - c)) * 6;
        if (type === 'H') {
          const advance = side === 'r' ? 9 - r : r;
          val += Math.min(advance, 6) * 5;
        }
      } else if (type === 'R') {
        const advance = side === 'r' ? 9 - r : r;
        val += Math.min(advance, 7) * 4;
        if (c === 3 || c === 5) val += 10;
      }

      score += side === 'r' ? val : -val;
    }
  }
  return score;
}

function orderMoves(b: Board, moves: MoveCoords[]): MoveCoords[] {
  return moves.sort((a, z) => {
    const capA = b[a.tr][a.tc] ? PIECE_VALUES[b[a.tr][a.tc]![1] as PieceType] : 0;
    const capZ = b[z.tr][z.tc] ? PIECE_VALUES[b[z.tr][z.tc]![1] as PieceType] : 0;
    return capZ - capA;
  });
}

function minimax(
  b: Board,
  depth: number,
  alpha: number,
  beta: number,
  maximizingRed: boolean
): number {
  const side: Side = maximizingRed ? 'r' : 'b';
  const moves = getAllLegalMoves(b, side);

  if (moves.length === 0) {
    // No legal moves in Xiangqi is a loss for the side to move
    return maximizingRed ? -9999 - depth : 9999 + depth;
  }

  if (depth === 0) {
    return evaluateBoard(b);
  }

  orderMoves(b, moves);

  if (maximizingRed) {
    let maxEval = -Infinity;
    for (const m of moves) {
      const moved = b[m.fr][m.fc];
      const captured = b[m.tr][m.tc];
      b[m.tr][m.tc] = moved;
      b[m.fr][m.fc] = null;
      const evalScore = minimax(b, depth - 1, alpha, beta, false);
      b[m.fr][m.fc] = moved;
      b[m.tr][m.tc] = captured;
      if (evalScore > maxEval) maxEval = evalScore;
      if (evalScore > alpha) alpha = evalScore;
      if (beta <= alpha) break;
    }
    return maxEval;
  } else {
    let minEval = Infinity;
    for (const m of moves) {
      const moved = b[m.fr][m.fc];
      const captured = b[m.tr][m.tc];
      b[m.tr][m.tc] = moved;
      b[m.fr][m.fc] = null;
      const evalScore = minimax(b, depth - 1, alpha, beta, true);
      b[m.fr][m.fc] = moved;
      b[m.tr][m.tc] = captured;
      if (evalScore < minEval) minEval = evalScore;
      if (evalScore < beta) beta = evalScore;
      if (beta <= alpha) break;
    }
    return minEval;
  }
}

export function chooseAIMove(b: Board, side: Side, difficulty: AIDifficulty): MoveCoords | null {
  const work = b.map((r) => r.slice());
  const moves = getAllLegalMoves(work, side);
  if (moves.length === 0) return null;

  if (difficulty === 'easy') {
    // Prefer captures sometimes, otherwise random legal move
    const captures = moves.filter((m) => work[m.tr][m.tc] !== null);
    if (captures.length > 0 && Math.random() < 0.65) {
      return captures[Math.floor(Math.random() * captures.length)];
    }
    return moves[Math.floor(Math.random() * moves.length)];
  }

  const depth = difficulty === 'hard' ? 2 : 1; // Keep UI instant & snappy in browser JS
  const maximizingRed = side === 'r';
  orderMoves(work, moves);

  let bestMoves: MoveCoords[] = [];
  let bestScore = maximizingRed ? -Infinity : Infinity;

  for (const m of moves) {
    const moved = work[m.fr][m.fc];
    const captured = work[m.tr][m.tc];
    work[m.tr][m.tc] = moved;
    work[m.fr][m.fc] = null;

    let score = minimax(work, depth, -Infinity, Infinity, !maximizingRed);
    // Small check bonus on medium/hard
    const opp: Side = side === 'r' ? 'b' : 'r';
    if (isKingInCheck(work, opp)) {
      score += maximizingRed ? 35 : -35;
    }

    work[m.fr][m.fc] = moved;
    work[m.tr][m.tc] = captured;

    if (maximizingRed) {
      if (score > bestScore + 1) {
        bestScore = score;
        bestMoves = [m];
      } else if (Math.abs(score - bestScore) <= 1) {
        bestMoves.push(m);
      }
    } else {
      if (score < bestScore - 1) {
        bestScore = score;
        bestMoves = [m];
      } else if (Math.abs(score - bestScore) <= 1) {
        bestMoves.push(m);
      }
    }
  }

  // On medium, add slight variety from top moves
  if (difficulty === 'medium' && Math.random() < 0.2 && moves.length > 1) {
    return moves[Math.floor(Math.random() * Math.min(3, moves.length))];
  }

  return bestMoves[Math.floor(Math.random() * bestMoves.length)] || moves[0];
}

export function difficultyLabel(d: AIDifficulty): string {
  if (d === 'easy') return 'Dễ';
  if (d === 'hard') return 'Khó';
  return 'Trung bình';
}

export function difficultyDepthLabel(d: AIDifficulty): string {
  if (d === 'easy') return 'Depth 1';
  if (d === 'hard') return 'Depth 3';
  return 'Depth 2';
}
