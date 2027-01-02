
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using Server.Models;
using Server.Hubs;

namespace Server.Services;

public sealed class DisconnectTimeoutService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly GameDisconnectTracker _tracker;
    private readonly ILogger<DisconnectTimeoutService> _logger;
    private readonly IHubContext<GamePresenceHub> _hubContext;

    public DisconnectTimeoutService(
        IServiceScopeFactory scopeFactory,
        GameDisconnectTracker tracker,
        ILogger<DisconnectTimeoutService> logger,
        IHubContext<GamePresenceHub> hubContext)
    {
        _scopeFactory = scopeFactory;
        _tracker = tracker;
        _logger = logger;
        _hubContext = hubContext;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                var expiredPlayers = _tracker.ClaimExpiredDisconnects();

                foreach (var expired in expiredPlayers)
                {
                    if (stoppingToken.IsCancellationRequested)
                        break;

                    await ProcessExpiredPlayerAsync(
                        expired, stoppingToken);
                }
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Loi khi xu ly het han mat ket noi.");
            }
        }
    }

    private async Task ProcessExpiredPlayerAsync(
        ExpiredDisconnect expired,
        CancellationToken cancellationToken)
    {
        bool matchCommitted = false;

        try
        {
            // Người chơi đã kết nối lại thì không xử thua.
            if (_tracker.IsConnected(expired.MatchId, expired.UserId))
                return;

            using var scope = _scopeFactory.CreateScope();

            var db = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            var ratingService = scope.ServiceProvider
                .GetRequiredService<RatingService>();

            await using var transaction =
                await db.Database.BeginTransactionAsync(cancellationToken);

            var match = await db.Set<TranCo>()
                .FromSqlInterpolated(
                    $"SELECT * FROM tran_co WHERE id = {expired.MatchId} FOR UPDATE")
                .FirstOrDefaultAsync(cancellationToken);

            if (match == null ||
                match.TrangThai != TrangThaiTran.DANG_DIEN_RA)
            {
                await transaction.RollbackAsync(cancellationToken);
                _tracker.ClearMatch(expired.MatchId);
                return;
            }

            var players = await db.Set<NguoiChoiTran>()
                .Where(x =>
                    x.TranCoId == expired.MatchId &&
                    x.LoaiNguoiChoi == LoaiNguoiChoi.NGUOI &&
                    x.NguoiDungId != null)
                .ToListAsync(cancellationToken);

            if (players.Count != 2)
            {
                await transaction.RollbackAsync(cancellationToken);

                _logger.LogWarning(
                    "Tran {MatchId} khong co dung 2 nguoi choi.",
                    expired.MatchId);

                return;
            }

            var absentPlayer = players.FirstOrDefault(
                x => x.NguoiDungId == expired.UserId);

            if (absentPlayer == null)
            {
                await transaction.RollbackAsync(cancellationToken);
                return;
            }

            var opponent = players.First(
                x => x.Id != absentPlayer.Id);

            long opponentId = opponent.NguoiDungId!.Value;

            // Kiểm tra và khóa trạng thái kết thúc trận một cách đồng bộ.
            if (!_tracker.TryBeginMatchEnding(
                    expired.MatchId,
                    expired.UserId,
                    opponentId,
                    out bool draw))
            {
                await transaction.RollbackAsync(cancellationToken);
                return;
            }

            var now = DateTime.UtcNow;

            match.LyDoKetThuc = LyDoKetThuc.MAT_KET_NOI;
            match.KetThucLuc = now;
            match.CapNhatLuc = now;

            if (draw)
            {
                match.TrangThai = TrangThaiTran.HOA;
                match.BenThang = null;

                absentPlayer.KetQua = KetQuaTran.HOA;
                opponent.KetQua = KetQuaTran.HOA;
            }
            else
            {
                match.BenThang = opponent.BenCo;

                match.TrangThai = opponent.BenCo == BenCo.RED
                    ? TrangThaiTran.DO_THANG
                    : TrangThaiTran.DEN_THANG;

                absentPlayer.KetQua = KetQuaTran.THUA;
                opponent.KetQua = KetQuaTran.THANG;
            }
            // Cập nhật điểm và thống kê nếu trận đủ điều kiện xếp hạng.
            await ratingService.ApplyMatchRatingAsync(
                match,
                cancellationToken);

            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            matchCommitted = true;
            _tracker.ClearMatch(expired.MatchId);

            // Thông báo kết quả trận đấu cho các client.
            await _hubContext.Clients
                .Group($"match_{expired.MatchId}")
                .SendAsync("MatchEnded", new
                {
                    MatchId = expired.MatchId,
                    IsDraw = draw,
                    WinnerUserId = draw ? (long?)null : opponentId,
                    LoserUserId = draw ? (long?)null : expired.UserId,
                    Reason = LyDoKetThuc.MAT_KET_NOI.ToString()
                }, cancellationToken);


            _logger.LogInformation(
                "Tran {MatchId} ket thuc do mat ket noi. Hoa: {IsDraw}",
                expired.MatchId,
                draw);
        }
        finally
        {
            if (!matchCommitted)
            {
                _tracker.CancelMatchEnding(expired.MatchId);
            }

            _tracker.ReleaseExpiredDisconnect(
                expired.MatchId,
                expired.UserId);
        }
    }
}
