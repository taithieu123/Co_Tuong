
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.Dtos;
using Server.Models;

namespace Server.Controllers;

[ApiController]
[Route("api/ranking")]
[Authorize]
public class RatingController : ControllerBase
{
    private readonly AppDbContext _context;

    public RatingController(AppDbContext context)
    {
        _context = context;
    }

    private long? GetCurrentUserId()
    {
        var userId =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        return long.TryParse(userId, out var id) ? id : null;
    }

    // GET: api/ranking?page=1&pageSize=20
    [HttpGet]
    public async Task<ActionResult<object>> GetRanking(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100)
        {
            return BadRequest(new
            {
                message = "Thông tin phân trang không hợp lệ."
            });
        }

        var query = _context.NguoiDung
            .AsNoTracking()
            .Where(x => x.TrangThai == TrangThaiNguoiDung.ACTIVE);

        var totalItems = await query.CountAsync(cancellationToken);

        var users = await query
            .OrderByDescending(x => x.DiemXepHang)
            .ThenByDescending(x => x.SoTranThang)
            .ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new
            {
                x.Id,
                x.TenDangNhap,
                x.TenHienThi,
                x.AnhDaiDienUrl,
                x.DiemXepHang,
                x.TongSoTran,
                x.SoTranThang,
                x.SoTranHoa,
                x.SoTranThua
            })
            .ToListAsync(cancellationToken);

        var items = users.Select((x, index) =>
            new RankingResponse
            {
                Rank = (page - 1) * pageSize + index + 1,
                NguoiDungId = x.Id,
                TenDangNhap = x.TenDangNhap,
                TenHienThi = x.TenHienThi,
                AnhDaiDienUrl = x.AnhDaiDienUrl,
                DiemXepHang = x.DiemXepHang,
                TongSoTran = x.TongSoTran,
                SoTranThang = x.SoTranThang,
                SoTranHoa = x.SoTranHoa,
                SoTranThua = x.SoTranThua,
                TyLeThang = x.TongSoTran == 0
                    ? 0
                    : Math.Round(
                        x.SoTranThang * 100.0 / x.TongSoTran, 2)
            }).ToList();

        return Ok(new
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages = (int)Math.Ceiling(
                totalItems / (double)pageSize)
        });
    }

    // GET: api/ranking/me
    [HttpGet("me")]
    public async Task<ActionResult<PlayerStatisticsResponse>>
        GetMyStatistics(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        return await GetPlayerStatistics(
            userId.Value, cancellationToken);
    }

    // GET: api/ranking/{userId}/stats
    [HttpGet("{userId:long}/stats")]
    public async Task<ActionResult<PlayerStatisticsResponse>>
        GetPlayerStatistics(
            long userId,
            CancellationToken cancellationToken)
    {
        var user = await _context.NguoiDung
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == userId &&
                     x.TrangThai == TrangThaiNguoiDung.ACTIVE,
                cancellationToken);

        if (user == null)
        {
            return NotFound(new
            {
                message = "Không tìm thấy người chơi."
            });
        }

        var response = new PlayerStatisticsResponse
        {
            NguoiDungId = user.Id,
            TenDangNhap = user.TenDangNhap,
            TenHienThi = user.TenHienThi,
            AnhDaiDienUrl = user.AnhDaiDienUrl,
            DiemXepHang = user.DiemXepHang,
            TongSoTran = user.TongSoTran,
            SoTranThang = user.SoTranThang,
            SoTranHoa = user.SoTranHoa,
            SoTranThua = user.SoTranThua,
            TyLeThang = user.TongSoTran == 0
                ? 0
                : Math.Round(
                    user.SoTranThang * 100.0 / user.TongSoTran, 2)
        };

        return Ok(response);
    }

    // GET: api/ranking/me/history?page=1&pageSize=20
    [HttpGet("me/history")]
    public async Task<IActionResult> GetMyRatingHistory(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        if (page < 1 || pageSize < 1 || pageSize > 100)
        {
            return BadRequest(new
            {
                message = "Thông tin phân trang không hợp lệ."
            });
        }

        var query = _context.LichSuDiem
            .AsNoTracking()
            .Where(x =>
                x.NguoiDungId == userId.Value &&
                x.TranCoId != null);

        var totalItems = await query.CountAsync(cancellationToken);

        var history = await query
            .OrderByDescending(x => x.TaoLuc)
            .ThenByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new RatingHistoryResponse
            {
                Id = x.Id,
                TranCoId = x.TranCoId!.Value,
                NguoiDungId = x.NguoiDungId,
                DiemTruoc = x.DiemTruoc,
                ThayDoiDiem = x.ThayDoiDiem,
                DiemSau = x.DiemSau,
                LyDo = x.LyDo,
                TaoLuc = x.TaoLuc,

                TenDoiThu = (
                    from opponentPlayer in _context.NguoiChoiTran
                    join opponent in _context.NguoiDung
                        on opponentPlayer.NguoiDungId equals opponent.Id
                    where opponentPlayer.TranCoId == x.TranCoId.Value
                        && opponentPlayer.NguoiDungId != userId.Value
                        && opponentPlayer.LoaiNguoiChoi == LoaiNguoiChoi.NGUOI
                    select opponent.TenHienThi
                ).FirstOrDefault() ?? "Không xác định"
            })
            .ToListAsync(cancellationToken);

        return Ok(new
        {
            Items = history,
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages = (int)Math.Ceiling(
                totalItems / (double)pageSize)
        });
    }
}
