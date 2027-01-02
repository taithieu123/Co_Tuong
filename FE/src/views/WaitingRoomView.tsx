import React, { useState } from 'react';
import { Link2, LogOut, Play } from 'lucide-react';
import { ONLINE_FRIENDS, RoomItem, UserProfile } from '../lib/data';

interface WaitingRoomViewProps {
  room: RoomItem;
  user: UserProfile;
  onBackToLobby: () => void;
  onStartMatch: () => void;
}

export const WaitingRoomView: React.FC<WaitingRoomViewProps> = ({
  room,
  user,
  onBackToLobby,
  onStartMatch,
}) => {
  const [isReady, setIsReady] = useState(true);
  const [copied, setCopied] = useState(false);
  const [invitedIds, setInvitedIds] = useState<string[]>([]);

  const totalMatches = user.wins + user.draws + user.losses;
  const winRate = totalMatches > 0 ? Math.round((user.wins / totalMatches) * 100) : 0;

  const handleCopyInvite = () => {
    const url = `${window.location.origin}/?room=${room.code.replace('#', '')}`;
    if (navigator.clipboard) {
      navigator.clipboard.writeText(url).catch(() => {});
    }
    setCopied(true);
    setTimeout(() => setCopied(false), 3000);
  };

  const handleInvite = (id: string) => {
    setInvitedIds((prev) => (prev.includes(id) ? prev : [...prev, id]));
  };

  return (
    <main className="p-4 sm:p-6 max-w-5xl w-full mx-auto flex flex-col gap-6">
      <header className="flex flex-wrap items-center justify-between gap-4 pb-4 border-b border-light-outline-variant">
        <div className="flex flex-col gap-1">
          <div className="flex flex-wrap items-center gap-2.5">
            <span className="font-mono text-[13px] font-medium px-2.5 py-1 rounded bg-light-surface-container text-light-on-surface tabular-nums">
              {room.code}
            </span>
            <h1 className="font-headline text-[28px] leading-[34px] font-bold tracking-tight text-light-on-surface">
              Phòng Chờ Thi Đấu
            </h1>
          </div>
          <p className="text-[14px] text-light-on-surface-variant">
            {room.name} · {room.time} · {room.isPrivate ? 'Riêng tư' : 'Công khai'} · Chờ hai kỳ thủ xác nhận sẵn sàng
          </p>
        </div>

        <div className="flex items-center gap-2">
          <button
            type="button"
            onClick={handleCopyInvite}
            className="inline-flex items-center gap-1.5 px-4 py-2 rounded bg-light-surface-container-lowest text-light-on-surface border border-light-outline-variant text-[12px] font-semibold hover:bg-light-surface-container transition-colors whitespace-nowrap cursor-pointer"
          >
            <Link2 className="w-4 h-4" />
            <span>Sao chép link mời</span>
          </button>
          <button
            type="button"
            onClick={onBackToLobby}
            className="inline-flex items-center gap-1.5 px-4 py-2 rounded bg-light-error-container text-light-on-error-container border border-light-outline-variant text-[12px] font-semibold hover:bg-light-error hover:text-light-on-error transition-colors whitespace-nowrap cursor-pointer"
          >
            <LogOut className="w-4 h-4" />
            <span>Rời phòng</span>
          </button>
        </div>
      </header>

      {copied && (
        <div className="px-4 py-2 rounded bg-light-surface-container-low border border-light-outline-variant text-[13px] font-medium text-success">
          Đã sao chép đường dẫn mời vào phòng {room.code}!
        </div>
      )}

      {/* 2 Player Seats */}
      <section aria-label="Vị trí hai kỳ thủ" className="grid grid-cols-1 md:grid-cols-2 gap-6 items-stretch">
        {/* Red Seat (Host) */}
        <article
          className={`h-full rounded-md bg-light-surface-container-lowest p-6 flex flex-col justify-between gap-5 transition-colors ${
            isReady ? 'border-2 border-light-primary' : 'border border-light-outline-variant'
          }`}
        >
          <div className="flex items-center justify-between gap-2 text-[12px] font-semibold">
            <span className="text-light-primary">Phe Đỏ (Đi tiên)</span>
            <span className={isReady ? 'text-success' : 'text-light-on-surface-variant'}>
              {isReady ? 'Đã sẵn sàng' : 'Chưa sẵn sàng'}
            </span>
          </div>
          <div className="flex items-center gap-4">
            <div className="w-14 h-14 rounded-full bg-piece-red text-light-on-primary flex items-center justify-center font-headline text-[20px] font-bold shrink-0">
              {user.initials}
            </div>
            <div className="flex flex-col gap-0.5 min-w-0">
              <h2 className="font-title text-[16px] font-semibold text-light-on-surface truncate">
                {user.name} (Chủ phòng)
              </h2>
              <span className="font-mono text-[13px] text-light-on-surface-variant tabular-nums">
                Elo {user.elo.toLocaleString('vi-VN')} · Tỉ lệ thắng {winRate}%
              </span>
            </div>
          </div>
          <button
            type="button"
            onClick={() => setIsReady((r) => !r)}
            className="w-full py-2.5 rounded bg-light-surface-container text-light-on-surface border border-light-outline-variant text-[14px] font-semibold hover:bg-light-surface-container-high transition-colors cursor-pointer"
          >
            {isReady ? 'Hủy sẵn sàng' : 'Xác nhận sẵn sàng'}
          </button>
        </article>

        {/* Black Seat (Opponent) */}
        <article className="h-full rounded-md bg-light-surface-container-lowest border border-light-outline-variant p-6 flex flex-col justify-between gap-5">
          <div className="flex items-center justify-between gap-2 text-[12px] font-semibold">
            <span className="text-light-on-surface">Phe Đen (Đi hậu)</span>
            <span className="text-success">Đã sẵn sàng</span>
          </div>
          <div className="flex items-center gap-4">
            <div className="w-14 h-14 rounded-full bg-piece-black text-light-on-primary flex items-center justify-center font-headline text-[20px] font-bold shrink-0">
              QB
            </div>
            <div className="flex flex-col gap-0.5 min-w-0">
              <h2 className="font-title text-[16px] font-semibold text-light-on-surface truncate">
                Trần Quốc Bảo
              </h2>
              <span className="font-mono text-[13px] text-light-on-surface-variant tabular-nums">
                Elo 1.685 · Tỉ lệ thắng 59%
              </span>
            </div>
          </div>
          <button
            type="button"
            onClick={onStartMatch}
            disabled={!isReady}
            className="w-full inline-flex items-center justify-center gap-2 py-2.5 rounded bg-light-primary text-light-on-primary text-[14px] font-semibold hover:bg-light-primary-container disabled:opacity-50 transition-colors cursor-pointer"
          >
            <Play className="w-4 h-4 fill-current" />
            <span>Bắt đầu ván đấu</span>
          </button>
        </article>
      </section>

      {/* Online Friends Invite List */}
      <section aria-label="Mời bạn bè trực tuyến" className="flex flex-col gap-3">
        <h2 className="font-headline text-[22px] leading-[28px] font-semibold text-light-on-surface">
          Mời bạn bè đang trực tuyến
        </h2>
        <div className="rounded-md bg-light-surface-container-lowest border border-light-outline-variant divide-y divide-light-outline-variant">
          {ONLINE_FRIENDS.map((friend) => {
            const invited = invitedIds.includes(friend.id);
            return (
              <div key={friend.id} className="p-4 flex items-center justify-between gap-4">
                <div className="flex items-center gap-3 min-w-0">
                  <div className="w-9 h-9 rounded-full bg-light-surface-container text-light-on-surface flex items-center justify-center text-[12px] font-semibold shrink-0">
                    {friend.initials}
                  </div>
                  <div className="flex flex-col min-w-0">
                    <span className="text-[13px] font-semibold text-light-on-surface truncate">
                      {friend.name}
                    </span>
                    <span className="text-[12px] text-light-on-surface-variant tabular-nums">
                      Elo {friend.elo.toLocaleString('vi-VN')} · {friend.status}
                    </span>
                  </div>
                </div>
                <button
                  type="button"
                  disabled={invited}
                  onClick={() => handleInvite(friend.id)}
                  className="px-3 py-1.5 rounded bg-light-primary text-light-on-primary text-[12px] font-semibold hover:bg-light-primary-container disabled:opacity-55 whitespace-nowrap shrink-0 transition-colors cursor-pointer"
                >
                  {invited ? 'Đã gửi lời mời' : 'Mời vào bàn'}
                </button>
              </div>
            );
          })}
        </div>
      </section>
    </main>
  );
};
