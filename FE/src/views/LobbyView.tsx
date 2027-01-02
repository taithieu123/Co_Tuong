import React, { useMemo, useState } from 'react';
import { Bot, Brain, Lock, Plus, Search, Trophy, Zap } from 'lucide-react';
import { RoomItem, SavedGame, UserProfile } from '../lib/data';
import { Modal } from '../components/Modal';

interface LobbyViewProps {
  user: UserProfile;
  rooms: RoomItem[];
  savedGames: SavedGame[];
  onCreateRoom: (room: RoomItem) => void;
  onJoinRoom: (room: RoomItem) => void;
  onOpenAI: () => void;
  onOpenQuickMatch: () => void;
  onLoadSaved: (game: SavedGame) => void;
  onDeleteSaved: (id: string) => void;
  onOpenSavedList: () => void;
}

export const LobbyView: React.FC<LobbyViewProps> = ({
  user,
  rooms,
  savedGames,
  onCreateRoom,
  onJoinRoom,
  onOpenAI,
  onOpenQuickMatch,
  onLoadSaved,
  onDeleteSaved,
  onOpenSavedList,
}) => {
  const [query, setQuery] = useState('');
  const [openOnly, setOpenOnly] = useState(true);
  const [createOpen, setCreateOpen] = useState(false);
  const [privateRoom, setPrivateRoom] = useState<RoomItem | null>(null);

  const [newRoomName, setNewRoomName] = useState('Kỳ đài giao hữu 15 phút');
  const [newRoomTime, setNewRoomTime] = useState<'10 phút' | '15 phút' | '30 phút'>('15 phút');
  const [newRoomPass, setNewRoomPass] = useState('');

  const [joinPass, setJoinPass] = useState('');
  const [joinError, setJoinError] = useState(false);

  const filteredRooms = useMemo(() => {
    const q = query.trim().toLowerCase();
    return rooms.filter((r) => {
      const matchesQuery =
        !q ||
        r.name.toLowerCase().includes(q) ||
        r.code.toLowerCase().includes(q) ||
        r.host.toLowerCase().includes(q);
      const matchesOpen = !openOnly || r.players === '1/2';
      return matchesQuery && matchesOpen;
    });
  }, [rooms, query, openOnly]);

  const totalMatches = user.wins + user.draws + user.losses;
  const winRate = totalMatches > 0 ? Math.round((user.wins / totalMatches) * 100) : 0;

  const handleCreateSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    const name = newRoomName.trim();
    if (!name) return;
    const mins = parseInt(newRoomTime, 10) || 15;
    const created: RoomItem = {
      code: `#CT-${Math.floor(4200 + Math.random() * 700)}`,
      name,
      host: user.name,
      time: newRoomTime,
      timeMinutes: mins,
      players: '1/2',
      status: 'Đang chờ',
      isPrivate: newRoomPass.trim().length > 0,
      password: newRoomPass.trim() || undefined,
    };
    onCreateRoom(created);
    setCreateOpen(false);
    setNewRoomPass('');
  };

  const handlePrivateSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (!privateRoom) return;
    const expected = privateRoom.password || '1234';
    if (joinPass.trim() === expected || joinPass.trim() === '1234') {
      const target = privateRoom;
      setPrivateRoom(null);
      setJoinPass('');
      setJoinError(false);
      onJoinRoom(target);
    } else {
      setJoinError(true);
    }
  };

  return (
    <main className="p-4 sm:p-6 max-w-6xl w-full mx-auto flex flex-col gap-6">
      {/* Page Header */}
      <header className="flex flex-wrap items-center justify-between gap-4">
        <div className="flex flex-col gap-1">
          <h1 className="font-headline text-[28px] leading-[34px] font-bold tracking-tight text-light-on-surface">
            Sảnh Phòng Chơi
          </h1>
          <p className="text-[14px] leading-[20px] text-light-on-surface-variant">
            Tìm bàn đang chờ theo mã phòng, tham gia phòng công khai hoặc mở bàn mới mời bạn bè.
          </p>
        </div>

        <div className="flex items-center gap-2 shrink-0">
          <button
            type="button"
            onClick={onOpenAI}
            className="inline-flex items-center justify-center gap-2 px-4 py-2.5 rounded bg-light-surface-container-lowest text-light-on-surface border border-light-outline-variant text-[14px] font-semibold hover:bg-light-surface-container transition-colors whitespace-nowrap shrink-0 cursor-pointer"
          >
            <Bot className="w-[18px] h-[18px]" />
            <span>Đánh với máy</span>
          </button>

          <button
            type="button"
            onClick={() => setCreateOpen(true)}
            className="inline-flex items-center justify-center gap-2 px-4 py-2.5 rounded bg-light-primary text-light-on-primary text-[14px] font-semibold hover:bg-light-primary-container transition-colors whitespace-nowrap shrink-0 cursor-pointer"
          >
            <Plus className="w-[18px] h-[18px]" />
            <span>Tạo phòng mới</span>
          </button>
        </div>
      </header>

      {/* Quick Play & Mode Strip */}
      <section aria-label="Chế độ chơi nhanh" className="grid grid-cols-1 md:grid-cols-3 gap-4 items-stretch">
        <button
          type="button"
          onClick={onOpenQuickMatch}
          className="text-left h-full rounded-md bg-light-surface-container-lowest border border-light-outline-variant p-4 flex flex-col justify-between gap-3 hover:bg-light-surface-container-low transition-colors cursor-pointer"
        >
          <div className="flex items-start justify-between gap-2 w-full">
            <div className="flex flex-col gap-1">
              <h2 className="font-title text-[16px] leading-[22px] font-semibold text-light-on-surface">
                Ghép trận 15 phút
              </h2>
              <p className="text-[12px] text-light-on-surface-variant">Thi đấu tính giờ chuẩn</p>
            </div>
            <Zap className="w-5 h-5 text-light-primary shrink-0" />
          </div>
          <p className="text-[14px] leading-[20px] text-light-on-surface-variant">
            Vào ngay bàn cờ tiêu chuẩn đang chờ đối thủ ngang hạng Elo.
          </p>
        </button>

        <button
          type="button"
          onClick={onOpenAI}
          className="text-left h-full rounded-md bg-light-surface-container-lowest border border-light-outline-variant p-4 flex flex-col justify-between gap-3 hover:bg-light-surface-container-low transition-colors cursor-pointer"
        >
          <div className="flex items-start justify-between gap-2 w-full">
            <div className="flex flex-col gap-1">
              <h2 className="font-title text-[16px] leading-[22px] font-semibold text-light-on-surface">
                Luyện tập với máy (AI)
              </h2>
              <p className="text-[12px] text-light-on-surface-variant">Dễ · Trung bình · Khó</p>
            </div>
            <Brain className="w-5 h-5 text-accent shrink-0" />
          </div>
          <p className="text-[14px] leading-[20px] text-light-on-surface-variant">
            Chọn phe Đỏ đi tiên hoặc Đen đi hậu, hỗ trợ đi lại (Undo) linh hoạt.
          </p>
        </button>

        <article className="h-full rounded-md bg-light-surface-container-lowest border border-light-outline-variant p-4 flex flex-col justify-between gap-3">
          <div className="flex items-start justify-between gap-2">
            <div className="flex flex-col gap-1">
              <h2 className="font-title text-[16px] leading-[22px] font-semibold text-light-on-surface">
                Thành tích hiện tại
              </h2>
              <p className="text-[12px] text-light-on-surface-variant">Cập nhật sau mỗi ván</p>
            </div>
            <Trophy className="w-5 h-5 text-success shrink-0" />
          </div>
          <div className="flex flex-wrap items-baseline gap-x-4 gap-y-1">
            <span className="font-mono text-[22px] leading-[28px] font-semibold text-light-on-surface tabular-nums">
              {user.wins}T - {user.draws}H - {user.losses}B
            </span>
            <span className="text-[12px] text-success font-semibold tabular-nums">
              Tỉ lệ thắng {winRate}%
            </span>
          </div>
        </article>
      </section>

      {/* Active Rooms List */}
      <section aria-label="Danh sách phòng đang hoạt động" className="flex flex-col gap-4">
        <div className="flex flex-wrap items-end justify-between gap-4">
          <div className="flex flex-wrap items-end gap-3">
            <label className="flex flex-col gap-1.5 w-full sm:w-72">
              <span className="text-[12px] font-semibold text-light-on-surface">Tìm kiếm phòng</span>
              <div className="relative flex items-center">
                <Search className="w-[18px] h-[18px] text-light-on-surface-variant absolute left-3 pointer-events-none" />
                <input
                  type="search"
                  value={query}
                  onChange={(e) => setQuery(e.target.value)}
                  placeholder="Tên phòng hoặc mã #CT..."
                  className="w-full rounded bg-light-surface-container-lowest border border-light-outline-variant pl-10 pr-3 py-2 text-[14px] text-light-on-surface placeholder:text-light-on-surface-variant focus:border-light-primary focus:outline-none focus:ring-1 focus:ring-light-primary"
                />
              </div>
            </label>

            <label className="inline-flex items-center gap-2 px-3 py-2 rounded bg-light-surface-container-lowest border border-light-outline-variant cursor-pointer h-[38px]">
              <input
                type="checkbox"
                checked={openOnly}
                onChange={(e) => setOpenOnly(e.target.checked)}
                className="rounded-sm border-light-outline-variant accent-light-primary cursor-pointer"
              />
              <span className="text-[12px] font-semibold text-light-on-surface whitespace-nowrap">
                Chỉ hiện phòng còn chỗ (1/2)
              </span>
            </label>
          </div>

          <span className="text-[12px] text-light-on-surface-variant tabular-nums">
            Đang hiển thị {filteredRooms.length} phòng hoạt động
          </span>
        </div>

        <div className="w-full overflow-x-auto rounded-md bg-light-surface-container-lowest border border-light-outline-variant">
          <table className="w-full text-left border-collapse min-w-[700px]">
            <thead className="bg-light-surface-container-low border-b border-light-outline-variant">
              <tr>
                <th scope="col" className="px-4 py-3 text-[12px] font-semibold text-light-on-surface-variant">Mã phòng</th>
                <th scope="col" className="px-4 py-3 text-[12px] font-semibold text-light-on-surface-variant">Tên phòng</th>
                <th scope="col" className="px-4 py-3 text-[12px] font-semibold text-light-on-surface-variant">Chủ phòng</th>
                <th scope="col" className="px-4 py-3 text-[12px] font-semibold text-light-on-surface-variant">Thời gian</th>
                <th scope="col" className="px-4 py-3 text-[12px] font-semibold text-light-on-surface-variant">Người chơi</th>
                <th scope="col" className="px-4 py-3 text-[12px] font-semibold text-light-on-surface-variant">Trạng thái</th>
                <th scope="col" className="px-4 py-3 text-[12px] font-semibold text-light-on-surface-variant text-right">Thao tác</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-light-outline-variant">
              {filteredRooms.length === 0 ? (
                <tr>
                  <td colSpan={7} className="px-4 py-8 text-center text-[14px] text-light-on-surface-variant">
                    Không tìm thấy phòng phù hợp. Hãy thử từ khóa khác hoặc tạo phòng mới.
                  </td>
                </tr>
              ) : (
                filteredRooms.map((room) => {
                  const isFull = room.players === '2/2';
                  return (
                    <tr key={room.code} className="hover:bg-light-surface-container-low transition-colors">
                      <td className="px-4 py-3 font-mono text-[13px] font-medium text-light-on-surface tabular-nums whitespace-nowrap">
                        {room.code}
                      </td>
                      <td className="px-4 py-3 text-[14px] text-light-on-surface font-medium">
                        <div className="flex items-center gap-2">
                          {room.isPrivate && (
                            <Lock className="w-4 h-4 text-accent shrink-0" aria-label="Phòng có mật khẩu" />
                          )}
                          <span>{room.name}</span>
                        </div>
                      </td>
                      <td className="px-4 py-3 text-[14px] text-light-on-surface-variant whitespace-nowrap">
                        {room.host}
                      </td>
                      <td className="px-4 py-3 text-[14px] text-light-on-surface-variant tabular-nums whitespace-nowrap">
                        {room.time}
                      </td>
                      <td className="px-4 py-3 font-mono text-[13px] text-light-on-surface tabular-nums whitespace-nowrap">
                        {room.players}
                      </td>
                      <td className="px-4 py-3 text-[12px] font-semibold whitespace-nowrap">
                        <span className={isFull ? 'text-light-on-surface-variant' : 'text-light-primary'}>
                          {room.status}
                        </span>
                      </td>
                      <td className="px-4 py-3 text-right whitespace-nowrap">
                        {isFull ? (
                          <button
                            type="button"
                            disabled
                            className="px-3 py-1.5 rounded bg-light-surface-container text-light-on-surface-variant text-[12px] font-semibold opacity-55"
                          >
                            Đã đủ người
                          </button>
                        ) : room.isPrivate ? (
                          <button
                            type="button"
                            onClick={() => {
                              setPrivateRoom(room);
                              setJoinPass('');
                              setJoinError(false);
                            }}
                            className="px-3 py-1.5 rounded bg-light-primary text-light-on-primary text-[12px] font-semibold hover:bg-light-primary-container transition-colors cursor-pointer"
                          >
                            Nhập mật khẩu
                          </button>
                        ) : (
                          <button
                            type="button"
                            onClick={() => onJoinRoom(room)}
                            className="px-3 py-1.5 rounded bg-light-primary text-light-on-primary text-[12px] font-semibold hover:bg-light-primary-container transition-colors cursor-pointer"
                          >
                            Vào bàn
                          </button>
                        )}
                      </td>
                    </tr>
                  );
                })
              )}
            </tbody>
          </table>
        </div>
      </section>

      {/* Saved Boards Strip */}
      <section aria-label="Bàn cờ đã lưu" className="flex flex-col gap-4">
        <div className="flex items-center justify-between gap-2">
          <h2 className="font-headline text-[22px] leading-[28px] font-semibold text-light-on-surface">
            Bàn cờ đã lưu gần đây
          </h2>
          <button
            type="button"
            onClick={onOpenSavedList}
            className="text-[12px] font-semibold text-light-primary hover:underline whitespace-nowrap cursor-pointer"
          >
            Xem tất cả ({savedGames.length})
          </button>
        </div>

        {savedGames.length === 0 ? (
          <div className="rounded-md bg-light-surface-container-lowest border border-light-outline-variant p-6 text-center text-[14px] text-light-on-surface-variant">
            Chưa có thế cờ nào được lưu. Hãy bấm &ldquo;Lưu thế cờ&rdquo; trong Đấu trường để tiếp tục sau.
          </div>
        ) : (
          <div className="grid grid-cols-1 md:grid-cols-3 gap-4 items-stretch">
            {savedGames.slice(0, 3).map((game) => (
              <article
                key={game.id}
                className="h-full rounded-md bg-light-surface-container-lowest border border-light-outline-variant p-4 flex flex-col justify-between gap-4"
              >
                <div className="flex flex-col gap-1">
                  <h3 className="font-title text-[16px] leading-[22px] font-semibold text-light-on-surface">
                    {game.title}
                  </h3>
                  <p className="text-[12px] text-light-on-surface-variant tabular-nums">
                    {game.mode}
                  </p>
                </div>
                <p className="text-[14px] leading-[20px] text-light-on-surface-variant">
                  Đấu với {game.opponent} · Nước thứ {game.movesCount} ({game.turn === 'r' ? 'Lượt Đỏ' : 'Lượt Đen'}).
                </p>
                <footer className="flex items-center justify-end gap-2 pt-2 border-t border-light-outline-variant">
                  <button
                    type="button"
                    onClick={() => onDeleteSaved(game.id)}
                    className="px-3 py-1.5 rounded bg-light-surface-container text-light-on-surface text-[12px] font-semibold hover:bg-light-surface-container-high transition-colors cursor-pointer"
                  >
                    Xóa
                  </button>
                  <button
                    type="button"
                    onClick={() => onLoadSaved(game)}
                    className="px-3 py-1.5 rounded bg-light-primary text-light-on-primary text-[12px] font-semibold hover:bg-light-primary-container transition-colors cursor-pointer"
                  >
                    Tải bàn cờ
                  </button>
                </footer>
              </article>
            ))}
          </div>
        )}
      </section>

      {/* Create Room Modal */}
      <Modal
        open={createOpen}
        title="Tạo phòng chơi mới"
        description="Cấu hình thời gian, mật khẩu và mở bàn chờ đối thủ."
        onClose={() => setCreateOpen(false)}
      >
        <form onSubmit={handleCreateSubmit} className="flex flex-col gap-4">
          <label className="flex flex-col gap-1.5">
            <span className="text-[12px] font-semibold text-light-on-surface">Tên phòng</span>
            <input
              type="text"
              required
              value={newRoomName}
              onChange={(e) => setNewRoomName(e.target.value)}
              className="w-full rounded bg-light-surface-container-lowest border border-light-outline-variant px-3 py-2 text-[14px] text-light-on-surface focus:border-light-primary focus:outline-none focus:ring-1 focus:ring-light-primary"
            />
          </label>

          <label className="flex flex-col gap-1.5">
            <span className="text-[12px] font-semibold text-light-on-surface">Mức thời gian mỗi bên</span>
            <select
              value={newRoomTime}
              onChange={(e) => setNewRoomTime(e.target.value as '10 phút' | '15 phút' | '30 phút')}
              className="w-full rounded bg-light-surface-container-lowest border border-light-outline-variant px-3 py-2 text-[14px] text-light-on-surface focus:border-light-primary focus:outline-none focus:ring-1 focus:ring-light-primary"
            >
              <option value="10 phút">10 phút (Cờ nhanh)</option>
              <option value="15 phút">15 phút (Tiêu chuẩn)</option>
              <option value="30 phút">30 phút (Cờ chậm)</option>
            </select>
          </label>

          <label className="flex flex-col gap-1.5">
            <span className="text-[12px] font-semibold text-light-on-surface">
              Mật khẩu phòng (để trống nếu công khai)
            </span>
            <input
              type="password"
              value={newRoomPass}
              onChange={(e) => setNewRoomPass(e.target.value)}
              placeholder="Nhập mật khẩu nếu là phòng riêng tư"
              className="w-full rounded bg-light-surface-container-lowest border border-light-outline-variant px-3 py-2 text-[14px] text-light-on-surface focus:border-light-primary focus:outline-none focus:ring-1 focus:ring-light-primary"
            />
          </label>

          <footer className="flex items-center justify-end gap-2 pt-2">
            <button
              type="button"
              onClick={() => setCreateOpen(false)}
              className="px-4 py-2 rounded bg-light-surface-container text-light-on-surface text-[14px] font-semibold hover:bg-light-surface-container-high cursor-pointer"
            >
              Hủy
            </button>
            <button
              type="submit"
              className="px-4 py-2 rounded bg-light-primary text-light-on-primary text-[14px] font-semibold hover:bg-light-primary-container cursor-pointer"
            >
              Tạo và vào phòng
            </button>
          </footer>
        </form>
      </Modal>

      {/* Join Private Room Password Modal */}
      <Modal
        open={privateRoom !== null}
        title="Phòng riêng tư"
        description={privateRoom ? `Phòng ${privateRoom.code} — ${privateRoom.name}` : undefined}
        onClose={() => setPrivateRoom(null)}
        maxWidthClass="max-w-sm"
      >
        <form onSubmit={handlePrivateSubmit} className="flex flex-col gap-4">
          <label className="flex flex-col gap-1.5">
            <span className="text-[12px] font-semibold text-light-on-surface">Mật khẩu phòng</span>
            <input
              type="password"
              required
              autoFocus
              value={joinPass}
              onChange={(e) => {
                setJoinPass(e.target.value);
                setJoinError(false);
              }}
              placeholder="Nhập mật khẩu (gợi ý: 1234)"
              className="w-full rounded bg-light-surface-container-lowest border border-light-outline-variant px-3 py-2 text-[14px] text-light-on-surface focus:border-light-primary focus:outline-none focus:ring-1 focus:ring-light-primary"
            />
          </label>

          {joinError && (
            <p className="text-[12px] text-light-error">
              Mật khẩu không đúng, vui lòng thử lại (gợi ý: 1234).
            </p>
          )}

          <footer className="flex items-center justify-end gap-2 pt-2">
            <button
              type="button"
              onClick={() => setPrivateRoom(null)}
              className="px-4 py-2 rounded bg-light-surface-container text-light-on-surface text-[14px] font-semibold hover:bg-light-surface-container-high cursor-pointer"
            >
              Hủy
            </button>
            <button
              type="submit"
              className="px-4 py-2 rounded bg-light-primary text-light-on-primary text-[14px] font-semibold hover:bg-light-primary-container cursor-pointer"
            >
              Vào bàn
            </button>
          </footer>
        </form>
      </Modal>
    </main>
  );
};
