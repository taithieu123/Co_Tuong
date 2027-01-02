import React from 'react';
import { Board, PIECE_CHARS, PIECE_NAMES, Side } from '../lib/xiangqi';

interface XiangqiBoardProps {
  board: Board;
  selected?: [number, number] | null;
  legalTargets?: [number, number][];
  lastMove?: { fr: number; fc: number; tr: number; tc: number } | null;
  checkedKing?: [number, number] | null;
  flipped?: boolean;
  interactive?: boolean;
  onSquareClick?: (r: number, c: number) => void;
  turn?: Side;
}

// Traditional small L-shaped markers around Cannon and Soldier starting intersections
const CROSS_POINTS: [number, number][] = [
  [2, 1], [2, 7], [7, 1], [7, 7],
  [3, 0], [3, 2], [3, 4], [3, 6], [3, 8],
  [6, 0], [6, 2], [6, 4], [6, 6], [6, 8],
];

function renderCrossMarker(r: number, c: number) {
  const cx = 50 + c * 100;
  const cy = 50 + r * 100;
  const g = 7;
  const len = 14;
  const lines: React.ReactElement[] = [];

  // Left side arms
  if (c > 0) {
    lines.push(
      <polyline
        key={`tl-${r}-${c}`}
        points={`${cx - g - len},${cy - g} ${cx - g},${cy - g} ${cx - g},${cy - g - len}`}
        fill="none"
      />,
      <polyline
        key={`bl-${r}-${c}`}
        points={`${cx - g - len},${cy + g} ${cx - g},${cy + g} ${cx - g},${cy + g + len}`}
        fill="none"
      />
    );
  }
  // Right side arms
  if (c < 8) {
    lines.push(
      <polyline
        key={`tr-${r}-${c}`}
        points={`${cx + g + len},${cy - g} ${cx + g},${cy - g} ${cx + g},${cy - g - len}`}
        fill="none"
      />,
      <polyline
        key={`br-${r}-${c}`}
        points={`${cx + g + len},${cy + g} ${cx + g},${cy + g} ${cx + g},${cy + g + len}`}
        fill="none"
      />
    );
  }
  return lines;
}

export const XiangqiBoard: React.FC<XiangqiBoardProps> = ({
  board,
  selected = null,
  legalTargets = [],
  lastMove = null,
  checkedKing = null,
  flipped = false,
  interactive = true,
  onSquareClick,
}) => {
  const toDisplayCoords = (r: number, c: number) => {
    const dr = flipped ? 9 - r : r;
    const dc = flipped ? 8 - c : c;
    return {
      xPct: ((50 + dc * 100) / 900) * 100,
      yPct: ((50 + dr * 100) / 1000) * 100,
    };
  };

  return (
    <div className="w-full max-w-[540px] rounded-md board-wood-surface border-2 border-board-line p-2.5 sm:p-4 select-none">
      <div className="relative w-full aspect-[9/10]">
        {/* Crisp SVG 9x10 Board Grid */}
        <svg viewBox="0 0 900 1000" className="w-full h-full block" aria-hidden="true">
          {/* Outer frame */}
          <rect x="42" y="42" width="816" height="916" fill="none" stroke="#4B3621" strokeWidth="2.5" opacity="0.65" />
          <rect x="50" y="50" width="800" height="900" fill="none" stroke="#4B3621" strokeWidth="4" />

          {/* 10 horizontal rank lines */}
          <g stroke="#4B3621" strokeWidth="2">
            {Array.from({ length: 10 }, (_, r) => (
              <line key={`h-${r}`} x1="50" y1={50 + r * 100} x2="850" y2={50 + r * 100} />
            ))}
          </g>

          {/* 9 vertical file lines (interior lines split across the River) */}
          <g stroke="#4B3621" strokeWidth="2">
            <line x1="50" y1="50" x2="50" y2="950" />
            <line x1="850" y1="50" x2="850" y2="950" />
            {[1, 2, 3, 4, 5, 6, 7].map((c) => {
              const x = 50 + c * 100;
              return (
                <React.Fragment key={`v-${c}`}>
                  <line x1={x} y1="50" x2={x} y2="450" />
                  <line x1={x} y1="550" x2={x} y2="950" />
                </React.Fragment>
              );
            })}
          </g>

          {/* Palaces (Cửu Cung) */}
          <g stroke="#4B3621" strokeWidth="2">
            <line x1="350" y1="50" x2="550" y2="250" />
            <line x1="550" y1="50" x2="350" y2="250" />
            <line x1="350" y1="750" x2="550" y2="950" />
            <line x1="550" y1="750" x2="350" y2="950" />
          </g>

          {/* Cannon & Soldier position marks */}
          <g stroke="#4B3621" strokeWidth="2" opacity="0.8">
            {CROSS_POINTS.map(([r, c]) => renderCrossMarker(r, c))}
          </g>

          {/* River inscriptions */}
          <text
            x="250"
            y="513"
            textAnchor="middle"
            fill="#4B3621"
            fontSize="33"
            fontFamily="'Plus Jakarta Sans', 'Be Vietnam Pro', serif"
            fontWeight="700"
            letterSpacing="4"
            opacity="0.72"
          >
            {flipped ? 'HÁN GIỚI' : 'SỞ HÀ'}
          </text>
          <text
            x="650"
            y="513"
            textAnchor="middle"
            fill="#4B3621"
            fontSize="33"
            fontFamily="'Plus Jakarta Sans', 'Be Vietnam Pro', serif"
            fontWeight="700"
            letterSpacing="4"
            opacity="0.72"
          >
            {flipped ? 'SỞ HÀ' : 'HÁN GIỚI'}
          </text>
        </svg>

        {/* Interactive Overlay Layer */}
        <div className="absolute inset-0">
          {/* Last move origin indicator */}
          {lastMove && (() => {
            const { xPct, yPct } = toDisplayCoords(lastMove.fr, lastMove.fc);
            return (
              <div
                aria-hidden="true"
                style={{ left: `${xPct}%`, top: `${yPct}%`, transform: 'translate(-50%, -50%)' }}
                className="absolute w-[6.5%] aspect-square rounded-full border-2 border-accent/70 bg-accent/15 pointer-events-none z-0"
              />
            );
          })()}

          {/* Pieces and legal targets */}
          {board.map((row, r) =>
            row.map((p, c) => {
              const isTarget = legalTargets.some(([tr, tc]) => tr === r && tc === c);
              const isSel = selected !== null && selected[0] === r && selected[1] === c;
              const isLastDest = lastMove !== null && lastMove.tr === r && lastMove.tc === c;
              const isChecked = checkedKing !== null && checkedKing[0] === r && checkedKing[1] === c;
              const { xPct, yPct } = toDisplayCoords(r, c);

              if (p) {
                const isRed = p[0] === 'r';
                const label = `${isRed ? 'Đỏ' : 'Đen'} ${PIECE_NAMES[p[1] as keyof typeof PIECE_NAMES]}`;
                return (
                  <button
                    key={`sq-${r}-${c}`}
                    type="button"
                    disabled={!interactive}
                    onClick={() => onSquareClick?.(r, c)}
                    aria-label={label}
                    style={{
                      left: `${xPct}%`,
                      top: `${yPct}%`,
                      transform: isSel ? 'translate(-50%, -50%) scale(1.1)' : 'translate(-50%, -50%)',
                    }}
                    className={`absolute w-[9.6%] aspect-square rounded-full piece-disc piece-animate flex items-center justify-center font-piece font-bold text-[clamp(14px,3.6vw,26px)] sm:text-[24px] leading-none border-2 ${
                      interactive ? 'cursor-pointer hover:scale-105' : 'cursor-default'
                    } ${
                      isRed
                        ? 'text-piece-red border-piece-red'
                        : 'text-piece-black border-piece-black'
                    } ${
                      isSel
                        ? 'ring-4 ring-accent z-30'
                        : isChecked
                          ? 'ring-4 ring-light-error z-25'
                          : isTarget
                            ? 'ring-4 ring-light-primary/80 z-25'
                            : isLastDest
                              ? 'ring-3 ring-accent/80 z-20'
                              : 'z-10'
                    }`}
                  >
                    <span
                      className={`w-[84%] h-[84%] rounded-full border flex items-center justify-center ${
                        isRed ? 'border-piece-red/35' : 'border-piece-black/30'
                      }`}
                    >
                      {PIECE_CHARS[p]}
                    </span>
                  </button>
                );
              }

              if (isTarget) {
                return (
                  <button
                    key={`target-${r}-${c}`}
                    type="button"
                    onClick={() => onSquareClick?.(r, c)}
                    aria-label={`Đi tới hàng ${10 - r} cột ${c + 1}`}
                    style={{
                      left: `${xPct}%`,
                      top: `${yPct}%`,
                      transform: 'translate(-50%, -50%)',
                    }}
                    className="absolute w-[6.5%] aspect-square rounded-full flex items-center justify-center z-20 cursor-pointer group"
                  >
                    <span className="w-[62%] h-[62%] rounded-full bg-light-primary opacity-80 group-hover:scale-125 transition-transform" />
                  </button>
                );
              }

              return null;
            })
          )}
        </div>
      </div>
    </div>
  );
};
