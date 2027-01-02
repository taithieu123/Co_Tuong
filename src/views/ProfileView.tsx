import React, { useState } from 'react';
import { LogOut } from 'lucide-react';
import { MatchHistoryRow, UserProfile } from '../lib/data';

interface ProfileViewProps {
  user: UserProfile;
  matchHistory: MatchHistoryRow[];
  onUpdateProfile: (name: string, bio: string) => void;
  onLogout: () => void;
}

export const ProfileView: React.FC<ProfileViewProps> = ({
  user,
  matchHistory,
  onUpdateProfile,
  onLogout,
}) => {
  const [name, setName] = useState(user.name);
  const [bio, setBio] = useState(user.bio);
  const [profileSaved, setProfileSaved] = useState(false);

  const [oldPw, setOldPw] = useState('');
  const [newPw, setNewPw] = useState('');
  const [pwError, setPwError] = useState('');
  const [pwSaved, setPwSaved] = useState(false);

  const totalMatches = user.wins + user.draws + user.losses;
  const winRate = totalMatches > 0 ? ((user.wins / totalMatches) * 100).toFixed(1).replace('.', ',') : '0,0';

  const handleProfileSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (!name.trim()) return;
    onUpdateProfile(name.trim(), bio.trim());
    setProfileSaved(true);
    setTimeout(() => setProfileSaved(false), 3000);
  };

  const handlePasswordSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    setPwError('');
    setPwSaved(false);
    if (!oldPw.trim()) {
      setPwError('Vui lòng nhập mật khẩu hiện tại.');
      return;
    }
    if (newPw.length < 8) {
      setPwError('Mật khẩu mới phải có tối thiểu 8 ký tự.');
      return;
    }
    setOldPw('');
    setNewPw('');
    setPwSaved(true);
    setTimeout(() => setPwSaved(false), 3000);
  };

  return (
    <main className="p-4 sm:p-6 max-w-5xl w-full mx-auto flex flex-col gap-6">
      {/* Profile Header */}
      <header className="flex flex-wrap items-center justify-between gap-4 pb-4 border-b border-light-outline-variant">
        <div className="flex items-center gap-4">
          <div className="w-16 h-16 rounded-full bg-light-secondary text-light-on-secondary flex items-center justify-center font-headline text-[22px] font-bold shrink-0">
            {user.initials}
          </div>
          <div className="flex flex-col gap-1">
            <h1 className="font-headline text-[28px] leading-[34px] font-bold tracking-tight text-light-on-surface">
              {user.name}
            </h1>
            <p className="text-[14px] text-light-on-surface-variant tabular-nums">
              {user.email} · Thành viên từ {user.joinedDate}
            </p>
          </div>
        </div>
        <button
          type="button"
          onClick={onLogout}
          className="inline-flex items-center gap-1.5 px-4 py-2 rounded bg-light-surface-container-lowest text-light-on-surface border border-light-outline-variant text-[12px] font-semibold hover:bg-light-surface-container transition-colors whitespace-nowrap cursor-pointer"
        >
          <LogOut className="w-4 h-4" />
          <span>Đăng xuất</span>
        </button>
      </header>

      {/* Stats Row */}
      <section aria-label="Thống kê thi đấu" className="grid grid-cols-1 sm:grid-cols-3 gap-4 items-stretch">
        <article className="h-full rounded-md bg-light-surface-container-lowest border border-light-outline-variant p-4 flex flex-col gap-1">
          <span className="text-[12px] font-semibold text-light-on-surface-variant">Điểm xếp hạng Elo</span>
          <span className="font-mono text-[24px] leading-[28px] font-semibold text-light-primary tabular-nums">
            {user.elo.toLocaleString('vi-VN')}
          </span>
          <span className="text-[12px] text-success tabular-nums">
            {user.weeklyDelta >= 0 ? `+${user.weeklyDelta}` : user.weeklyDelta} điểm trong 7 ngày qua
          </span>
        </article>
        <article className="h-full rounded-md bg-light-surface-container-lowest border border-light-outline-variant p-4 flex flex-col gap-1">
          <span className="text-[12px] font-semibold text-light-on-surface-variant">Tổng số trận</span>
          <span className="font-mono text-[24px] leading-[28px] font-semibold text-light-on-surface tabular-nums">
            {totalMatches} ván
          </span>
          <span className="text-[12px] text-light-on-surface-variant tabular-nums">
            {user.wins} Thắng · {user.draws} Hòa · {user.losses} Thua
          </span>
        </article>
        <article className="h-full rounded-md bg-light-surface-container-lowest border border-light-outline-variant p-4 flex flex-col gap-1">
          <span className="text-[12px] font-semibold text-light-on-surface-variant">Chuỗi thắng tốt nhất</span>
          <span className="font-mono text-[24px] leading-[28px] font-semibold text-accent tabular-nums">
            {user.bestStreak} trận liên tiếp
          </span>
          <span className="text-[12px] text-light-on-surface-variant tabular-nums">
            Tỉ lệ thắng chung: {winRate}%
          </span>
        </article>
      </section>

      {/* 2-Column Forms */}
      <div className="grid grid-cols-1 md:grid-cols-2 gap-6 items-start">
        <section className="rounded-md bg-light-surface-container-lowest border border-light-outline-variant p-4 flex flex-col gap-4">
          <h2 className="font-headline text-[20px] leading-[26px] font-semibold text-light-on-surface">
            Cập nhật thông tin cá nhân
          </h2>
          <form onSubmit={handleProfileSubmit} className="flex flex-col gap-4">
            <label className="flex flex-col gap-1.5">
              <span className="text-[12px] font-semibold text-light-on-surface">Tên hiển thị</span>
              <input
                type="text"
                required
                value={name}
                onChange={(e) => setName(e.target.value)}
                className="w-full rounded bg-light-surface-container-lowest border border-light-outline-variant px-3 py-2 text-[14px] text-light-on-surface focus:border-light-primary focus:outline-none focus:ring-1 focus:ring-light-primary"
              />
            </label>
            <label className="flex flex-col gap-1.5">
              <span className="text-[12px] font-semibold text-light-on-surface">Giới thiệu ngắn</span>
              <input
                type="text"
                value={bio}
                onChange={(e) => setBio(e.target.value)}
                className="w-full rounded bg-light-surface-container-lowest border border-light-outline-variant px-3 py-2 text-[14px] text-light-on-surface focus:border-light-primary focus:outline-none focus:ring-1 focus:ring-light-primary"
              />
            </label>
            <div className="flex items-center justify-between gap-2">
              {profileSaved ? (
                <span className="text-[12px] text-success font-medium">Đã lưu hồ sơ!</span>
              ) : (
                <span />
              )}
              <button
                type="submit"
                className="px-4 py-2 rounded bg-light-primary text-light-on-primary text-[12px] font-semibold hover:bg-light-primary-container transition-colors cursor-pointer"
              >
                Lưu thay đổi
              </button>
            </div>
          </form>
        </section>

        <section className="rounded-md bg-light-surface-container-lowest border border-light-outline-variant p-4 flex flex-col gap-4">
          <h2 className="font-headline text-[20px] leading-[26px] font-semibold text-light-on-surface">
            Đổi mật khẩu
          </h2>
          <form onSubmit={handlePasswordSubmit} className="flex flex-col gap-4">
            <label className="flex flex-col gap-1.5">
              <span className="text-[12px] font-semibold text-light-on-surface">Mật khẩu hiện tại</span>
              <input
                type="password"
                value={oldPw}
                onChange={(e) => setOldPw(e.target.value)}
                placeholder="Nhập mật khẩu cũ"
                className="w-full rounded bg-light-surface-container-lowest border border-light-outline-variant px-3 py-2 text-[14px] text-light-on-surface focus:border-light-primary focus:outline-none focus:ring-1 focus:ring-light-primary"
              />
            </label>
            <label className="flex flex-col gap-1.5">
              <span className="text-[12px] font-semibold text-light-on-surface">Mật khẩu mới</span>
              <input
                type="password"
                value={newPw}
                onChange={(e) => setNewPw(e.target.value)}
                placeholder="Tối thiểu 8 ký tự"
                className="w-full rounded bg-light-surface-container-lowest border border-light-outline-variant px-3 py-2 text-[14px] text-light-on-surface focus:border-light-primary focus:outline-none focus:ring-1 focus:ring-light-primary"
              />
            </label>
            <div className="flex items-center justify-between gap-2">
              {pwError ? (
                <span className="text-[12px] text-light-error">{pwError}</span>
              ) : pwSaved ? (
                <span className="text-[12px] text-success font-medium">Đã cập nhật mật khẩu!</span>
              ) : (
                <span />
              )}
              <button
                type="submit"
                className="px-4 py-2 rounded bg-light-surface-container text-light-on-surface border border-light-outline-variant text-[12px] font-semibold hover:bg-light-surface-container-high transition-colors shrink-0 cursor-pointer"
              >
                Cập nhật mật khẩu
              </button>
            </div>
          </form>
        </section>
      </div>

      {/* Recent Matches Table */}
      <section aria-label="Lịch sử đấu gần đây" className="flex flex-col gap-3">
        <h2 className="font-headline text-[22px] leading-[28px] font-semibold text-light-on-surface">
          Lịch sử đấu gần đây
        </h2>
        <div className="w-full overflow-x-auto rounded-md bg-light-surface-container-lowest border border-light-outline-variant">
          <table className="w-full text-left border-collapse min-w-[540px]">
            <thead className="bg-light-surface-container-low border-b border-light-outline-variant">
              <tr>
                <th scope="col" className="px-4 py-3 text-[12px] font-semibold text-light-on-surface-variant">Đối thủ</th>
                <th scope="col" className="px-4 py-3 text-[12px] font-semibold text-light-on-surface-variant">Phe cầm</th>
                <th scope="col" className="px-4 py-3 text-[12px] font-semibold text-light-on-surface-variant">Số nước</th>
                <th scope="col" className="px-4 py-3 text-[12px] font-semibold text-light-on-surface-variant">Kết quả</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-light-outline-variant">
              {matchHistory.map((m) => (
                <tr key={m.id}>
                  <td className="px-4 py-3 text-[14px] text-light-on-surface tabular-nums">
                    {m.opponent} ({m.opponentElo.toLocaleString('vi-VN')})
                  </td>
                  <td className={`px-4 py-3 text-[14px] ${m.side === 'r' ? 'text-light-primary' : 'text-light-on-surface'}`}>
                    {m.side === 'r' ? 'Đỏ (Tiên)' : 'Đen (Hậu)'}
                  </td>
                  <td className="px-4 py-3 font-mono text-[13px] text-light-on-surface-variant tabular-nums">
                    {m.movesCount} nước
                  </td>
                  <td
                    className={`px-4 py-3 text-[12px] font-semibold tabular-nums ${
                      m.outcome === 'win'
                        ? 'text-success'
                        : m.outcome === 'loss'
                          ? 'text-light-error'
                          : 'text-light-on-surface-variant'
                    }`}
                  >
                    {m.outcome === 'win' ? 'Thắng' : m.outcome === 'loss' ? 'Thua' : 'Hòa'} ({m.eloDelta >= 0 ? `+${m.eloDelta}` : m.eloDelta} Elo)
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </section>
    </main>
  );
};
