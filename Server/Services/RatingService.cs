
using Microsoft.EntityFrameworkCore;
using Server.Models;

namespace Server.Services;

public sealed class RatingService
{
    private const double KFactor = 32.0;
    private readonly AppDbContext _context;

    public RatingService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ApplyMatchRatingAsync(
        TranCo match,
        CancellationToken cancellationToken = default)
    {
        // Service phải chạy bên trong transaction của luồng kết thúc trận.
        if (_context.Database.CurrentTransaction == null)
        {
            throw new InvalidOperationException(
                "RatingService phải được gọi bên trong transaction.");
        }

        if (match.CheDo != CheDoTran.PVP_ONLINE ||
            !match.CoTinhDiemXepHang ||
            match.SoNuocDi <= 0 ||
            match.TrangThai == TrangThaiTran.HUY ||
            (match.TrangThai != TrangThaiTran.DO_THANG &&
            match.TrangThai != TrangThaiTran.DEN_THANG &&
            match.TrangThai != TrangThaiTran.HOA))
        {
            return false;
        }

        var players = await _context.NguoiChoiTran
            .Where(x => x.TranCoId == match.Id)
            .ToListAsync(cancellationToken);

        if (players.Count != 2 ||
            players.Any(x =>
                x.LoaiNguoiChoi != LoaiNguoiChoi.NGUOI ||
                x.NguoiDungId == null))
        {
            return false;
        }

        var red = players.FirstOrDefault(x => x.BenCo == BenCo.RED);
        var black = players.FirstOrDefault(x => x.BenCo == BenCo.BLACK);

        if (red?.NguoiDungId == null ||
            black?.NguoiDungId == null ||
            red.NguoiDungId == black.NguoiDungId)
        {
            return false;
        }

        // Kiểm tra kết quả hai người chơi.
        bool validResult =
            (red.KetQua == KetQuaTran.THANG &&
             black.KetQua == KetQuaTran.THUA) ||
            (red.KetQua == KetQuaTran.THUA &&
             black.KetQua == KetQuaTran.THANG) ||
            (red.KetQua == KetQuaTran.HOA &&
             black.KetQua == KetQuaTran.HOA);

        if (!validResult)
            return false;

        // Không tính lại nếu trận đã có lịch sử điểm.
        bool alreadyRated = await _context.LichSuDiem
            .AnyAsync(
                x => x.TranCoId == match.Id,
                cancellationToken);

        if (alreadyRated)
            return false;

        var redUser = await _context.NguoiDung
            .FirstOrDefaultAsync(
                x => x.Id == red.NguoiDungId.Value,
                cancellationToken);

        var blackUser = await _context.NguoiDung
            .FirstOrDefaultAsync(
                x => x.Id == black.NguoiDungId.Value,
                cancellationToken);

        if (redUser == null || blackUser == null)
            return false;

        int redBefore = redUser.DiemXepHang;
        int blackBefore = blackUser.DiemXepHang;

        // Điểm kỳ vọng của bên đỏ.
        double expectedRed = 1.0 /
            (1.0 + Math.Pow(10.0,
                (blackBefore - redBefore) / 400.0));

        double actualRed = red.KetQua switch
        {
            KetQuaTran.THANG => 1.0,
            KetQuaTran.HOA => 0.5,
            _ => 0.0
        };

        // Tính điểm thay đổi theo công thức Elo.
        int redCalculatedDelta = (int)Math.Round(
            KFactor * (actualRed - expectedRed),
            MidpointRounding.AwayFromZero);

        int blackCalculatedDelta = -redCalculatedDelta;

        // Giới hạn điểm xếp hạng tối thiểu là 0.
        int redAfter = Math.Max(0, redBefore + redCalculatedDelta);
        int blackAfter = Math.Max(0, blackBefore + blackCalculatedDelta);

        // Tính mức thay đổi thực tế sau khi áp dụng giới hạn.
        int redDelta = redAfter - redBefore;
        int blackDelta = blackAfter - blackBefore;

        redUser.DiemXepHang = redAfter;
        blackUser.DiemXepHang = blackAfter;

        UpdateStatistics(redUser, red.KetQua!.Value);
        UpdateStatistics(blackUser, black.KetQua!.Value);

        var now = DateTime.UtcNow;

        _context.LichSuDiem.AddRange(
            new LichSuDiem
            {
                NguoiDungId = redUser.Id,
                TranCoId = match.Id,
                DiemTruoc = redBefore,
                ThayDoiDiem = redDelta,
                DiemSau = redUser.DiemXepHang,
                LyDo = GetRatingReason(red.KetQua.Value),
                TaoLuc = now
            },
            new LichSuDiem
            {
                NguoiDungId = blackUser.Id,
                TranCoId = match.Id,
                DiemTruoc = blackBefore,
                ThayDoiDiem = blackDelta,
                DiemSau = blackUser.DiemXepHang,
                LyDo = GetRatingReason(black.KetQua.Value),
                TaoLuc = now
            });

        // Không SaveChanges tại đây.
        // Luồng kết thúc trận sẽ lưu kết quả, điểm và lịch sử
        // trong cùng transaction.
        return true;
    }

    private static void UpdateStatistics(
        NguoiDung user,
        KetQuaTran result)
    {
        user.TongSoTran++;

        switch (result)
        {
            case KetQuaTran.THANG:
                user.SoTranThang++;
                break;

            case KetQuaTran.THUA:
                user.SoTranThua++;
                break;

            case KetQuaTran.HOA:
                user.SoTranHoa++;
                break;
        }

        user.CapNhatLuc = DateTime.UtcNow;
    }

    private static LyDoDiem GetRatingReason(KetQuaTran result)
    {
        return result switch
        {
            KetQuaTran.THANG => LyDoDiem.THANG,
            KetQuaTran.THUA => LyDoDiem.THUA,
            KetQuaTran.HOA => LyDoDiem.HOA,
            _ => throw new ArgumentOutOfRangeException(nameof(result))
        };
    }
}
