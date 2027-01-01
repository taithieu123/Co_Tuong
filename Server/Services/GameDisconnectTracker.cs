
namespace Server.Services;

public sealed class GameDisconnectTracker
{
    private sealed class PlayerConnection
    {
        public HashSet<string> ConnectionIds { get; } = new();
        public DateTimeOffset? DisconnectedAt { get; set; }
        public DateTimeOffset? Deadline { get; set; }
        public bool IsProcessing { get; set; }
    }

    private readonly object _lock = new();
    private readonly HashSet<long> _endingMatches = new();

    private readonly Dictionary<(long MatchId, long UserId), PlayerConnection>
        _players = new();

    private readonly Dictionary<string, HashSet<(long MatchId, long UserId)>>
        _connections = new();

    private static readonly TimeSpan ReconnectTimeout =
        TimeSpan.FromSeconds(30);

    public ConnectionRegistrationResult RegisterConnection(
        long matchId,
        long userId,
        string connectionId)
    {
        lock (_lock)
        {
            // Không cho kết nối khi trận đấu đang chốt kết quả.
            if (_endingMatches.Contains(matchId))
                return ConnectionRegistrationResult.MatchEnding;

            var key = (matchId, userId);

            if (!_players.TryGetValue(key, out var player))
            {
                player = new PlayerConnection();
                _players[key] = player;
            }

            // Người chơi đã hết thời gian kết nối lại.
            if (player.IsProcessing ||
                (player.Deadline.HasValue &&
                DateTimeOffset.UtcNow >= player.Deadline.Value))
            {
                return ConnectionRegistrationResult.MatchEnding;
            }

            bool wasDisconnected = player.Deadline.HasValue;

            player.ConnectionIds.Add(connectionId);
            player.DisconnectedAt = null;
            player.Deadline = null;

            if (!_connections.TryGetValue(connectionId, out var matches))
            {
                matches = new HashSet<(long MatchId, long UserId)>();
                _connections[connectionId] = matches;
            }

            matches.Add(key);

            return wasDisconnected
                ? ConnectionRegistrationResult.Reconnected
                : ConnectionRegistrationResult.Connected;
        }
    }

    public IReadOnlyList<DisconnectedPlayer> UnregisterConnection(string connectionId)
    {
        lock (_lock)
        {
            var result = new List<DisconnectedPlayer>();

            if (!_connections.Remove(connectionId, out var matches))
                return result;

            foreach (var key in matches)
            {
                if (!_players.TryGetValue(key, out var player))
                    continue;

                player.ConnectionIds.Remove(connectionId);

                if (player.ConnectionIds.Count > 0)
                    continue;

                var now = DateTimeOffset.UtcNow;
                var deadline = now.Add(ReconnectTimeout);

                player.DisconnectedAt = now;
                player.Deadline = deadline;

                result.Add(new DisconnectedPlayer(
                    key.MatchId, key.UserId, now, deadline));
            }

            return result;
        }
    }

    public IReadOnlyList<ExpiredDisconnect> ClaimExpiredDisconnects()
    {
        lock (_lock)
        {
            var now = DateTimeOffset.UtcNow;
            var result = new List<ExpiredDisconnect>();

            foreach (var entry in _players)
            {
                var player = entry.Value;

                if (player.ConnectionIds.Count != 0 ||
                    !player.Deadline.HasValue ||
                    now < player.Deadline.Value ||
                    player.IsProcessing)
                {
                    continue;
                }

                player.IsProcessing = true;

                result.Add(new ExpiredDisconnect(
                    entry.Key.MatchId,
                    entry.Key.UserId,
                    player.DisconnectedAt!.Value,
                    player.Deadline.Value));
            }

            return result;
        }
    }

    public bool IsConnected(long matchId, long userId)
    {
        lock (_lock)
        {
            return _players.TryGetValue((matchId, userId), out var player)
                && player.ConnectionIds.Count > 0;
        }
    }

    public DateTimeOffset? GetDisconnectDeadline(long matchId, long userId)
    {
        lock (_lock)
        {
            if (!_players.TryGetValue((matchId, userId), out var player))
                return null;

            return player.Deadline;
        }
    }
    public bool IsDisconnectExpired(long matchId, long userId)
    {
        lock (_lock)
        {
            if (!_players.TryGetValue((matchId, userId), out var player))
                return false;

            return player.ConnectionIds.Count == 0
                && player.Deadline.HasValue
                && DateTimeOffset.UtcNow >= player.Deadline.Value;
        }
    }
    public bool TryBeginMatchEnding(
        long matchId,
        long absentUserId,
        long opponentUserId,
        out bool draw)
    {
        lock (_lock)
        {
            draw = false;

            if (_endingMatches.Contains(matchId))
                return false;

            if (!_players.TryGetValue((matchId, absentUserId), out var absent))
                return false;

            // Người hết hạn phải thực sự mất kết nối và đã quá deadline.
            if (absent.ConnectionIds.Count > 0 ||
                !absent.Deadline.HasValue ||
                DateTimeOffset.UtcNow < absent.Deadline.Value)
            {
                return false;
            }

            if (!_players.TryGetValue((matchId, opponentUserId), out var opponent))
                return false;

            if (opponent.ConnectionIds.Count == 0)
            {
                if (!opponent.Deadline.HasValue ||
                    DateTimeOffset.UtcNow < opponent.Deadline.Value)
                {
                    return false;
                }

                draw = true;
            }

            _endingMatches.Add(matchId);
            return true;
        }
    }

    public void CancelMatchEnding(long matchId)
    {
        lock (_lock)
        {
            _endingMatches.Remove(matchId);
        }
    }

    public void ReleaseExpiredDisconnect(long matchId, long userId)
    {
        lock (_lock)
        {
            if (_players.TryGetValue((matchId, userId), out var player))
                player.IsProcessing = false;
        }
    }

    public void ClearMatch(long matchId)
    {
        lock (_lock)
        {
            _endingMatches.Add(matchId);
            var keys = _players.Keys
                .Where(x => x.MatchId == matchId)
                .ToList();

            foreach (var key in keys)
            {
                var player = _players[key];

                foreach (var connectionId in player.ConnectionIds)
                {
                    if (_connections.TryGetValue(connectionId, out var matches))
                    {
                        matches.Remove(key);

                        if (matches.Count == 0)
                            _connections.Remove(connectionId);
                    }
                }

                _players.Remove(key);
            }
        }
    }
}

public sealed record DisconnectedPlayer(
    long MatchId,
    long UserId,
    DateTimeOffset DisconnectedAt,
    DateTimeOffset Deadline);

public sealed record ExpiredDisconnect(
    long MatchId,
    long UserId,
    DateTimeOffset DisconnectedAt,
    DateTimeOffset Deadline);

public enum ConnectionRegistrationResult
{
    Connected,
    Reconnected,
    MatchEnding
}