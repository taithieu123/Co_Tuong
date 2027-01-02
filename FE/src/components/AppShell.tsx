import React from 'react';
import { Bookmark, DoorOpen, Grid3X3, Radio, Bot } from 'lucide-react';
import { AppView, UserProfile } from '../lib/data';

interface AppShellProps {
  currentView: AppView;
  onNavigate: (view: AppView) => void;
  user: UserProfile;
  children: React.ReactNode;
}

const NAV_ITEMS: { view: AppView; label: string; icon: React.FC<{ className?: string }> }[] = [
  { view: 'lobby', label: 'Sảnh phòng chơi', icon: DoorOpen },
  { view: 'arena', label: 'Đấu trường', icon: Grid3X3 },
  { view: 'ai', label: 'Đánh với máy', icon: Bot },
  { view: 'live', label: 'Trực tiếp', icon: Radio },
  { view: 'saved', label: 'Ván đã lưu', icon: Bookmark },
];

export const AppShell: React.FC<AppShellProps> = ({ currentView, onNavigate, user, children }) => {
  const isNavActive = (view: AppView) => {
    if (view === 'lobby' && currentView === 'waiting') return true;
    return currentView === view;
  };

  return (
    <div className="min-h-screen grid grid-cols-1 lg:grid-cols-[224px_1fr] bg-light-surface text-light-on-surface">
      {/* Left Slim Rail (Shared App Shell) */}
      <aside className="min-h-0 lg:min-h-screen lg:sticky lg:top-0 lg:h-screen bg-light-surface-container-low border-b lg:border-b-0 lg:border-r border-light-outline-variant p-4 flex flex-col justify-between gap-6 z-20">
        <div className="flex flex-col gap-6">
          {/* Brand Mark */}
          <div className="flex items-center justify-between gap-2">
            <button
              type="button"
              onClick={() => onNavigate('lobby')}
              className="flex items-center gap-2 px-2 py-1 rounded text-left hover:bg-light-surface-container transition-colors cursor-pointer"
            >
              <div className="w-9 h-9 rounded-full bg-light-primary text-light-on-primary flex items-center justify-center font-piece text-lg font-bold shrink-0">
                將
              </div>
              <div className="flex flex-col min-w-0">
                <span className="font-headline text-[16px] leading-[20px] font-bold text-light-on-surface whitespace-nowrap">
                  Kỳ Đài
                </span>
                <span className="text-[12px] leading-[14px] font-medium text-light-on-surface-variant whitespace-nowrap">
                  Cờ Tướng Chuẩn
                </span>
              </div>
            </button>

            {/* Mobile compact profile avatar */}
            <button
              type="button"
              onClick={() => onNavigate('profile')}
              aria-label="Hồ sơ kỳ thủ"
              className="lg:hidden w-9 h-9 rounded-full bg-light-secondary text-light-on-secondary flex items-center justify-center text-[12px] font-semibold shrink-0 cursor-pointer"
            >
              {user.initials}
            </button>
          </div>

          {/* Primary Navigation */}
          <nav aria-label="Điều hướng chính" className="flex flex-row lg:flex-col gap-1 overflow-x-auto pb-1 lg:pb-0">
            {NAV_ITEMS.map(({ view, label, icon: Icon }) => {
              const active = isNavActive(view);
              return (
                <button
                  key={view}
                  type="button"
                  onClick={() => onNavigate(view)}
                  aria-current={active ? 'page' : undefined}
                  className={`flex items-center gap-2.5 px-3 py-2.5 rounded text-[14px] leading-[20px] font-semibold whitespace-nowrap shrink-0 transition-colors cursor-pointer ${
                    active
                      ? 'bg-light-surface-variant text-light-on-surface'
                      : 'text-light-on-surface-variant hover:bg-light-surface-container hover:text-light-on-surface'
                  }`}
                >
                  <Icon
                    className={`w-[18px] h-[18px] shrink-0 ${active ? 'text-light-primary' : ''}`}
                  />
                  <span>{label}</span>
                </button>
              );
            })}
          </nav>
        </div>

        {/* User Profile Footer Card */}
        <div className="hidden lg:flex flex-col gap-2 pt-4 border-t border-light-outline-variant">
          <button
            type="button"
            onClick={() => onNavigate('profile')}
            aria-current={currentView === 'profile' ? 'page' : undefined}
            className={`w-full flex items-center gap-2.5 p-2 rounded border text-left transition-colors cursor-pointer ${
              currentView === 'profile'
                ? 'bg-light-surface-variant border-light-outline-variant'
                : 'bg-light-surface-container-lowest border-light-outline-variant hover:bg-light-surface-container'
            }`}
          >
            <div className="w-9 h-9 rounded-full bg-light-secondary text-light-on-secondary flex items-center justify-center text-[12px] font-semibold shrink-0">
              {user.initials}
            </div>
            <div className="flex flex-col min-w-0">
              <span className="text-[12px] leading-[16px] font-semibold text-light-on-surface truncate">
                {user.name}
              </span>
              <span className="font-mono text-[11px] leading-[14px] font-medium text-light-on-surface-variant tabular-nums truncate">
                Elo {user.elo.toLocaleString('vi-VN')} · {user.wins}T
              </span>
            </div>
          </button>
        </div>
      </aside>

      {/* Main Content */}
      <div className="min-w-0 flex flex-col">
        {children}
      </div>
    </div>
  );
};
