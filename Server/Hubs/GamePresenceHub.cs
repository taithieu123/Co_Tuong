
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Server.Models;
using Server.Services;

namespace Server.Hubs;

[Authorize]
public class GamePresenceHub : Hub
{
    private readonly AppDbContext _dbContext;
    private readonly GameDisconnectTracker _disconnectTracker;

    public GamePresenceHub(
        AppDbContext dbContext,
        GameDisconnectTracker disconnectTracker)
    {
        _dbContext = dbContext;
        _disconnectTracker = disconnectTracker;
    }

    private long? GetCurrentUserId()
    {
        var userId =
            Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? Context.User?.FindFirst("sub")?.Value;

        return long.TryParse(userId, out var id) ? id : null;
    }

    public async Task JoinMatch(long matchId)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            throw new HubException("Không xác định được người dùng.");

        if (matchId <= 0)
            throw new HubException("Mã trận đấu không hợp lệ.");

        var isPlayer = await _dbContext.NguoiChoiTran
            .AnyAsync(p =>
                p.TranCoId == matchId &&
                p.NguoiDungId == userId.Value &&
                p.LoaiNguoiChoi == LoaiNguoiChoi.NGUOI);

        if (!isPlayer)
            throw new HubException("Bạn không thuộc trận đấu này.");

        var matchStatus = await _dbContext.TranCo
            .Where(t => t.Id == matchId)
            .Select(t => t.TrangThai)
            .FirstOrDefaultAsync();

        if (matchStatus != TrangThaiTran.DANG_DIEN_RA)
            throw new HubException("Trận đấu không còn diễn ra.");

        var registrationResult = _disconnectTracker.RegisterConnection(
            matchId,
            userId.Value,
            Context.ConnectionId);

        if (registrationResult == ConnectionRegistrationResult.MatchEnding)
        {
            throw new HubException(
                "Trận đấu đang được xử lý kết thúc. Không thể kết nối lại.");
        }

        bool reconnected =
            registrationResult == ConnectionRegistrationResult.Reconnected;

        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            GetMatchGroup(matchId));

        if (reconnected)
        {
            await Clients.OthersInGroup(GetMatchGroup(matchId))
                .SendAsync("PlayerReconnected", new
                {
                    MatchId = matchId,
                    UserId = userId.Value
                });
        }
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var disconnectedPlayers =
            _disconnectTracker.UnregisterConnection(Context.ConnectionId);

        foreach (var player in disconnectedPlayers)
        {
            await Clients.Group(GetMatchGroup(player.MatchId))
                .SendAsync("PlayerDisconnected", new
                {
                    MatchId = player.MatchId,
                    UserId = player.UserId,
                    ReconnectTimeoutSeconds = 30,
                    Deadline = player.Deadline
                });
        }

        await base.OnDisconnectedAsync(exception);
    }

    private static string GetMatchGroup(long matchId)
        => $"match_{matchId}";
}
