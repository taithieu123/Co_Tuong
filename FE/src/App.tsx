import { useCallback, useEffect, useState } from 'react';
import {
  AppView,
  DEFAULT_USER,
  INITIAL_MATCH_HISTORY,
  INITIAL_ROOMS,
  MatchHistoryRow,
  RoomItem,
  SavedGame,
  UserProfile,
  createInitialSavedGames,
} from './lib/data';
import { Side } from './lib/xiangqi';
import { AppShell } from './components/AppShell';
import { LobbyView } from './views/LobbyView';
import { MatchArenaView } from './views/MatchArenaView';
import { AIMatchView } from './views/AIMatchView';
import { LiveBroadcastView } from './views/LiveBroadcastView';
import { SavedGamesView } from './views/SavedGamesView';
import { WaitingRoomView } from './views/WaitingRoomView';
import { ProfileView } from './views/ProfileView';
import { AuthView } from './views/AuthView';

const STORAGE_KEYS = {
  user: 'kydai_user_v1',
  saved: 'kydai_saved_v1',
  history: 'kydai_history_v1',
  rooms: 'kydai_rooms_v1',
};

function readStorage<T>(key: string, fallback: T): T {
  try {
    const raw = window.localStorage.getItem(key);
    if (!raw) return fallback;
    return JSON.parse(raw) as T;
  } catch {
    return fallback;
  }
}

function getInitials(name: string): string {
  const parts = name.trim().split(/\s+/).filter(Boolean);
  if (parts.length === 0) return 'KT';
  if (parts.length === 1) return parts[0].slice(0, 2).toUpperCase();
  return (parts[parts.length - 2][0] + parts[parts.length - 1][0]).toUpperCase();
}

export default function App() {
  const [view, setView] = useState<AppView>('lobby');
  const [user, setUser] = useState<UserProfile>(() => readStorage(STORAGE_KEYS.user, DEFAULT_USER));
  const [rooms, setRooms] = useState<RoomItem[]>(() => readStorage(STORAGE_KEYS.rooms, INITIAL_ROOMS));
  const [savedGames, setSavedGames] = useState<SavedGame[]>(() =>
    readStorage(STORAGE_KEYS.saved, createInitialSavedGames())
  );
  const [matchHistory, setMatchHistory] = useState<MatchHistoryRow[]>(() =>
    readStorage(STORAGE_KEYS.history, INITIAL_MATCH_HISTORY)
  );

  const [activeRoom, setActiveRoom] = useState<RoomItem | null>(INITIAL_ROOMS[0]);
  const [arenaLoadedGame, setArenaLoadedGame] = useState<SavedGame | null>(null);
  const [aiLoadedGame, setAiLoadedGame] = useState<SavedGame | null>(null);

  useEffect(() => {
    try {
      window.localStorage.setItem(STORAGE_KEYS.user, JSON.stringify(user));
    } catch {
      // Ignore storage quota errors
    }
  }, [user]);

  useEffect(() => {
    try {
      window.localStorage.setItem(STORAGE_KEYS.saved, JSON.stringify(savedGames));
    } catch {
      // Ignore
    }
  }, [savedGames]);

  useEffect(() => {
    try {
      window.localStorage.setItem(STORAGE_KEYS.history, JSON.stringify(matchHistory));
    } catch {
      // Ignore
    }
  }, [matchHistory]);

  useEffect(() => {
    try {
      window.localStorage.setItem(STORAGE_KEYS.rooms, JSON.stringify(rooms));
    } catch {
      // Ignore
    }
  }, [rooms]);

  const handleCreateRoom = useCallback((room: RoomItem) => {
    setRooms((prev) => [room, ...prev]);
    setActiveRoom(room);
    setView('waiting');
  }, []);

  const handleJoinRoom = useCallback((room: RoomItem) => {
    setActiveRoom(room);
    setArenaLoadedGame(null);
    setView('arena');
  }, []);

  const handleSaveGame = useCallback((game: SavedGame) => {
    setSavedGames((prev) => [game, ...prev]);
  }, []);

  const handleDeleteSaved = useCallback((id: string) => {
    setSavedGames((prev) => prev.filter((g) => g.id !== id));
  }, []);

  const handleLoadSaved = useCallback((game: SavedGame) => {
    if (game.modeType === 'ai') {
      setAiLoadedGame(game);
      setView('ai');
    } else {
      setArenaLoadedGame(game);
      setView('arena');
    }
  }, []);

  const handleRecordMatch = useCallback(
    (outcome: 'win' | 'draw' | 'loss', opponent: string, opponentElo: number, side: Side, movesCount: number) => {
      const eloDelta = outcome === 'win' ? 14 : outcome === 'draw' ? 2 : -10;
      const now = new Date();
      const date = `${String(now.getDate()).padStart(2, '0')}/${String(now.getMonth() + 1).padStart(2, '0')}/${now.getFullYear()}`;
      setMatchHistory((prev) => [
        {
          id: `mh-${Date.now()}`,
          opponent,
          opponentElo,
          side,
          movesCount,
          outcome,
          eloDelta,
          date,
        },
        ...prev.slice(0, 19),
      ]);
      setUser((prev) => ({
        ...prev,
        elo: Math.max(800, prev.elo + eloDelta),
        wins: prev.wins + (outcome === 'win' ? 1 : 0),
        draws: prev.draws + (outcome === 'draw' ? 1 : 0),
        losses: prev.losses + (outcome === 'loss' ? 1 : 0),
        weeklyDelta: prev.weeklyDelta + eloDelta,
      }));
    },
    []
  );

  const handleUpdateProfile = useCallback((name: string, bio: string) => {
    setUser((prev) => ({
      ...prev,
      name,
      bio,
      initials: getInitials(name),
    }));
  }, []);

  const handleAuthenticated = useCallback((name: string, email: string) => {
    setUser((prev) => ({
      ...prev,
      name,
      email,
      initials: getInitials(name),
    }));
    setView('lobby');
  }, []);

  const consumeArenaLoaded = useCallback(() => setArenaLoadedGame(null), []);
  const consumeAiLoaded = useCallback(() => setAiLoadedGame(null), []);

  if (view === 'auth') {
    return (
      <AuthView
        defaultEmail={user.email}
        onAuthenticated={handleAuthenticated}
      />
    );
  }

  return (
    <AppShell currentView={view} onNavigate={setView} user={user}>
      {view === 'lobby' && (
        <LobbyView
          user={user}
          rooms={rooms}
          savedGames={savedGames}
          onCreateRoom={handleCreateRoom}
          onJoinRoom={handleJoinRoom}
          onOpenAI={() => setView('ai')}
          onOpenQuickMatch={() => {
            setActiveRoom(INITIAL_ROOMS[0]);
            setView('arena');
          }}
          onLoadSaved={handleLoadSaved}
          onDeleteSaved={handleDeleteSaved}
          onOpenSavedList={() => setView('saved')}
        />
      )}

      {view === 'waiting' && (
        <WaitingRoomView
          room={activeRoom ?? INITIAL_ROOMS[0]}
          user={user}
          onBackToLobby={() => setView('lobby')}
          onStartMatch={() => setView('arena')}
        />
      )}

      {view === 'arena' && (
        <MatchArenaView
          user={user}
          activeRoom={activeRoom}
          loadedGame={arenaLoadedGame}
          onConsumeLoadedGame={consumeArenaLoaded}
          onSaveGame={handleSaveGame}
          onRecordMatch={handleRecordMatch}
        />
      )}

      {view === 'ai' && (
        <AIMatchView
          loadedGame={aiLoadedGame}
          onConsumeLoadedGame={consumeAiLoaded}
          onSaveGame={handleSaveGame}
        />
      )}

      {view === 'live' && (
        <LiveBroadcastView
          user={user}
          onEnterArena={() => setView('arena')}
        />
      )}

      {view === 'saved' && (
        <SavedGamesView
          savedGames={savedGames}
          onLoadSaved={handleLoadSaved}
          onDeleteSaved={handleDeleteSaved}
          onNewBoard={() => setView('arena')}
        />
      )}

      {view === 'profile' && (
        <ProfileView
          user={user}
          matchHistory={matchHistory}
          onUpdateProfile={handleUpdateProfile}
          onLogout={() => setView('auth')}
        />
      )}
    </AppShell>
  );
}
