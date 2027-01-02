
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.Dtos;
using Server.Models;
using Server.Services;
using Microsoft.AspNetCore.SignalR;
using Server.Hubs;

namespace Server.Controllers;

[ApiController]
[Route("api/saved-boards")]
[Authorize]
public class SavedBoardController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly FenParserService _fenParser;
    private readonly IHubContext<GamePresenceHub> _hubContext;

    public SavedBoardController(
        AppDbContext context,
        FenParserService fenParser,
        IHubContext<GamePresenceHub> hubContext)
    {
        _context = context;
        _fenParser = fenParser;
        _hubContext = hubContext;
    }

    private long? GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        return long.TryParse(userId, out var id) ? id : null;
    }

    // POST: api/saved-boards
    [HttpPost]
    public async Task<IActionResult> SaveBoard(
        [FromBody] SaveBoardRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized(new { message = "Không xác định được người dùng." });

        if (!Enum.IsDefined(typeof(BenCo), request.BenDangDi))
            return BadRequest(new { message = "Bên đang đi không hợp lệ." });

        try
        {
            _fenParser.Parse(request.MaFen);
        }
        catch (FormatException ex)
        {
            return BadRequest(new { message = ex.Message });
        }

        var room = await _context.PhongChoi
            .FirstOrDefaultAsync(
                x => x.MaPhong == request.MaPhong,
                cancellationToken);

        if (room == null)
        {
            return NotFound(new
            {
                message = "Không tìm thấy phòng."
            });
        }

        if (room.TrangThai == TrangThaiPhong.FINISHED ||
            room.TrangThai == TrangThaiPhong.CLOSED)
        {
            return BadRequest(new
            {
                message = "Không thể tải bàn cờ vào phòng đã kết thúc hoặc đóng."
            });
        }

        var isPlayer = await _context.ThanhVienPhong.AnyAsync(x =>
            x.PhongChoiId == room.Id &&
            x.NguoiDungId == userId.Value &&
            x.TrangThai == TrangThaiThanhVien.TRONG_PHONG &&
            (x.VaiTro == VaiTroThanhVien.CHU_PHONG ||
             x.VaiTro == VaiTroThanhVien.NGUOI_CHOI),
            cancellationToken);

        if (!isPlayer)
            return Forbid();

        var game = await _context.TranCo.FirstOrDefaultAsync(x =>
            x.Id == request.TranCoId &&
            x.PhongChoiId == room.Id,
            cancellationToken);

        if (game == null)
            return NotFound(new { message = "Không tìm thấy ván đấu trong phòng." });

        if (game.TrangThai != TrangThaiTran.DANG_DIEN_RA)
            return BadRequest(new { message = "Chỉ có thể lưu bàn cờ của ván đang diễn ra." });

        var now = DateTime.UtcNow;

        var savedBoard = new BanCoDaLuu
        {
            NguoiDungId = userId.Value,
            TranCoGocId = game.Id,
            PhongChoiId = room.Id,
            TieuDe = request.TieuDe.Trim(),
            MoTa = request.MoTa?.Trim(),
            MaFen = request.MaFen.Trim(),
            BenDangDi = request.BenDangDi,
            ThoiGianDoConLaiMs = request.ThoiGianDoConLaiMs,
            ThoiGianDenConLaiMs = request.ThoiGianDenConLaiMs,
            LaCongKhai = request.LaCongKhai,
            TaoLuc = now,
            CapNhatLuc = now
        };

        _context.BanCoDaLuu.Add(savedBoard);
        await _context.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(
            nameof(PreviewBoard),
            new { id = savedBoard.Id },
            new
            {
                message = "Lưu bàn cờ thành công.",
                data = new SavedBoardResponse
                {
                    Id = savedBoard.Id,
                    TieuDe = savedBoard.TieuDe,
                    MoTa = savedBoard.MoTa,
                    MaFen = savedBoard.MaFen,
                    BenDangDi = savedBoard.BenDangDi,
                    ThoiGianDoConLaiMs = savedBoard.ThoiGianDoConLaiMs,
                    ThoiGianDenConLaiMs = savedBoard.ThoiGianDenConLaiMs,
                    MaPhong = room.MaPhong,
                    TranCoGocId = savedBoard.TranCoGocId,
                    LaCongKhai = savedBoard.LaCongKhai,
                    TaoLuc = savedBoard.TaoLuc
                }
            });
    }

    // GET: api/saved-boards?maPhong=...
    [HttpGet]
    public async Task<IActionResult> GetSavedBoards(
        [FromQuery] string? maPhong,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var query = _context.BanCoDaLuu
            .AsNoTracking()
            .Where(x => x.NguoiDungId == userId.Value &&
                        x.XoaLuc == null);

        if (!string.IsNullOrWhiteSpace(maPhong))
        {
            query = query.Where(x =>
                x.PhongChoiId != null &&
                _context.PhongChoi.Any(r =>
                    r.Id == x.PhongChoiId &&
                    r.MaPhong == maPhong));
        }

        var boards = await query
            .OrderByDescending(x => x.CapNhatLuc)
            .ToListAsync(cancellationToken);

        var roomIds = boards
            .Where(x => x.PhongChoiId.HasValue)
            .Select(x => x.PhongChoiId!.Value)
            .Distinct()
            .ToList();

        var rooms = await _context.PhongChoi
            .AsNoTracking()
            .Where(x => roomIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.MaPhong, cancellationToken);

        var result = boards.Select(x => new SavedBoardResponse
        {
            Id = x.Id,
            TieuDe = x.TieuDe,
            MoTa = x.MoTa,
            MaFen = x.MaFen,
            BenDangDi = x.BenDangDi,
            ThoiGianDoConLaiMs = x.ThoiGianDoConLaiMs,
            ThoiGianDenConLaiMs = x.ThoiGianDenConLaiMs,
            MaPhong = x.PhongChoiId.HasValue &&
                      rooms.TryGetValue(x.PhongChoiId.Value, out var code)
                ? code : null,
            TranCoGocId = x.TranCoGocId,
            LaCongKhai = x.LaCongKhai,
            TaoLuc = x.TaoLuc
        }).ToList();

        return Ok(result);
    }

    // GET: api/saved-boards/{id}/preview
    [HttpGet("{id:long}/preview")]
    public async Task<IActionResult> PreviewBoard(
        long id,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var board = await _context.BanCoDaLuu
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.Id == id &&
                x.XoaLuc == null &&
                (x.NguoiDungId == userId.Value || x.LaCongKhai),
                cancellationToken);

        if (board == null)
            return NotFound(new { message = "Không tìm thấy bàn cờ đã lưu." });

        List<ChessPieceResponse> pieces;

        try
        {
            pieces = _fenParser.Parse(board.MaFen);
        }
        catch (FormatException ex)
        {
            return BadRequest(new { message = ex.Message });
        }

        var roomCode = board.PhongChoiId.HasValue
            ? await _context.PhongChoi
                .Where(x => x.Id == board.PhongChoiId.Value)
                .Select(x => x.MaPhong)
                .FirstOrDefaultAsync(cancellationToken)
            : null;

        return Ok(new
        {
            board.Id,
            board.TieuDe,
            board.MoTa,
            board.MaFen,
            board.BenDangDi,
            board.ThoiGianDoConLaiMs,
            board.ThoiGianDenConLaiMs,
            MaPhong = roomCode,
            board.TranCoGocId,
            board.LaCongKhai,
            board.TaoLuc,
            Pieces = pieces
        });
    }

    // PUT: api/saved-boards/{id}/rename
    [HttpPut("{id:long}/rename")]
    public async Task<IActionResult> RenameBoard(
        long id,
        [FromBody] RenameSavedBoardRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var board = await _context.BanCoDaLuu.FirstOrDefaultAsync(x =>
            x.Id == id &&
            x.NguoiDungId == userId.Value &&
            x.XoaLuc == null,
            cancellationToken);

        if (board == null)
            return NotFound(new { message = "Không tìm thấy bàn cờ hoặc bạn không có quyền chỉnh sửa." });

        board.TieuDe = request.TieuDe.Trim();
        board.CapNhatLuc = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            message = "Đổi tên bàn cờ thành công.",
            board.Id,
            board.TieuDe
        });
    }

    // DELETE: api/saved-boards/{id}
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> DeleteBoard(
        long id,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var board = await _context.BanCoDaLuu.FirstOrDefaultAsync(x =>
            x.Id == id &&
            x.NguoiDungId == userId.Value &&
            x.XoaLuc == null,
            cancellationToken);

        if (board == null)
            return NotFound(new { message = "Không tìm thấy bàn cờ hoặc bạn không có quyền xóa." });

        var now = DateTime.UtcNow;
        board.XoaLuc = now;
        board.CapNhatLuc = now;

        await _context.SaveChangesAsync(cancellationToken);

        return Ok(new { message = "Xóa bàn cờ thành công." });
    }


    // POST: api/saved-boards/{id}/load
    [HttpPost("{id:long}/load")]
    public async Task<IActionResult> LoadSavedBoard(
        long id,
        [FromBody] LoadSavedBoardRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var savedBoard = await _context.BanCoDaLuu
            .FirstOrDefaultAsync(x =>
                x.Id == id &&
                x.XoaLuc == null &&
                (x.NguoiDungId == userId.Value || x.LaCongKhai),
                cancellationToken);

        if (savedBoard == null)
            return NotFound(new
            {
                message = "Không tìm thấy bàn cờ hoặc bàn cờ đã bị xóa."
            });

        List<ChessPieceResponse> pieces;

        try
        {
            pieces = _fenParser.Parse(savedBoard.MaFen);
        }
        catch (FormatException ex)
        {
            return BadRequest(new { message = ex.Message });
        }

        var room = await _context.PhongChoi
            .FirstOrDefaultAsync(
                x => x.MaPhong == request.MaPhong,
                cancellationToken);

        if (room.TrangThai == TrangThaiPhong.FINISHED ||
            room.TrangThai == TrangThaiPhong.CLOSED)
        {
            return BadRequest(new
            {
                message = "Không thể tải bàn cờ vào phòng đã kết thúc hoặc đóng."
            });
        }

        // Chỉ thành viên đang là người chơi mới được tải bàn cờ.
        var members = await _context.ThanhVienPhong
            .Where(x =>
                x.PhongChoiId == room.Id &&
                x.TrangThai == TrangThaiThanhVien.TRONG_PHONG &&
                (x.VaiTro == VaiTroThanhVien.CHU_PHONG ||
                 x.VaiTro == VaiTroThanhVien.NGUOI_CHOI))
            .OrderBy(x => x.VaiTro == VaiTroThanhVien.CHU_PHONG ? 0 : 1)
            .ThenBy(x => x.VaoLuc)
            .ToListAsync(cancellationToken);

        if (!members.Any(x => x.NguoiDungId == userId.Value))
            return Forbid();

        if (members.Count != 2 ||
            members.Count(x => x.VaiTro == VaiTroThanhVien.CHU_PHONG) != 1)
        {
            return BadRequest(new
            {
                message = "Phòng phải có đủ chủ phòng và một người chơi để tải bàn cờ."
            });
        }

        var owner = members.Single(
            x => x.VaiTro == VaiTroThanhVien.CHU_PHONG);

        var secondPlayer = members.Single(
            x => x.VaiTro == VaiTroThanhVien.NGUOI_CHOI);

        // Phân màu theo lựa chọn của hai thành viên.
        BenCo ownerColor;
        BenCo secondColor;

        if (owner.BenCoMongMuon == null)
        {
            if (secondPlayer.BenCoMongMuon == BenCo.RED)
            {
                ownerColor = BenCo.BLACK;
                secondColor = BenCo.RED;
            }
            else
            {
                ownerColor = BenCo.RED;
                secondColor = BenCo.BLACK;
            }
        }
        else
        {
            ownerColor = owner.BenCoMongMuon.Value;
            secondColor = ownerColor == BenCo.RED
                ? BenCo.BLACK
                : BenCo.RED;
        }

        var maxRound = await _context.TranCo
            .Where(x => x.PhongChoiId == room.Id)
            .MaxAsync(
                x => (short?)x.SoVan,
                cancellationToken) ?? 0;

        if (maxRound == short.MaxValue)
            return BadRequest(new { message = "Số ván đấu đã đạt giới hạn." });

        var now = DateTime.UtcNow;

        var redTime = savedBoard.ThoiGianDoConLaiMs
            ?? (long)room.ThoiGianMoiBenGiay * 1000;

        var blackTime = savedBoard.ThoiGianDenConLaiMs
            ?? (long)room.ThoiGianMoiBenGiay * 1000;

        if (redTime < 0 || blackTime < 0)
            return BadRequest(new { message = "Thời gian bàn cờ không hợp lệ." });

        await using var transaction =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            // Kết thúc ván cũ nếu phòng đang có ván diễn ra.
            var oldGames = await _context.TranCo
                .Where(x =>
                    x.PhongChoiId == room.Id &&
                    x.TrangThai == TrangThaiTran.DANG_DIEN_RA)
                .ToListAsync(cancellationToken);

            foreach (var oldGame in oldGames)
            {
                oldGame.TrangThai = TrangThaiTran.HUY;
                oldGame.LyDoKetThuc = LyDoKetThuc.KHAC;
                oldGame.KetThucLuc = now;
                oldGame.CoTinhDiemXepHang = false;
                oldGame.CapNhatLuc = now;
            }

            var game = new TranCo
            {
                PhongChoiId = room.Id,
                BanCoDaLuuId = savedBoard.Id,
                SoVan = (short)(maxRound + 1),
                CheDo = CheDoTran.PVP_ONLINE,
                TrangThai = TrangThaiTran.DANG_DIEN_RA,
                CoTinhDiemXepHang = false,
                BenDangDi = savedBoard.BenDangDi,
                ThoiGianBanDauMoiBenGiay = room.ThoiGianMoiBenGiay,
                CongThemMoiNuocGiay = room.CongThemMoiNuocGiay,
                ThoiGianDoConLaiMs = redTime,
                ThoiGianDenConLaiMs = blackTime,
                LuotBatDauLuc = now,
                MaFenHienTai = savedBoard.MaFen,
                SoNuocDi = 0,
                PhienBan = 1,
                BatDauLuc = now,
                TaoLuc = now,
                CapNhatLuc = now
            };

            _context.TranCo.Add(game);
            await _context.SaveChangesAsync(cancellationToken);

            var redPlayer = ownerColor == BenCo.RED
                ? owner
                : secondPlayer;

            var blackPlayer = ownerColor == BenCo.BLACK
                ? owner
                : secondPlayer;

            _context.NguoiChoiTran.AddRange(
                new NguoiChoiTran
                {
                    TranCoId = game.Id,
                    LoaiNguoiChoi = LoaiNguoiChoi.NGUOI,
                    NguoiDungId = redPlayer.NguoiDungId,
                    BenCo = BenCo.RED
                },
                new NguoiChoiTran
                {
                    TranCoId = game.Id,
                    LoaiNguoiChoi = LoaiNguoiChoi.NGUOI,
                    NguoiDungId = blackPlayer.NguoiDungId,
                    BenCo = BenCo.BLACK
                });

            room.TrangThai = TrangThaiPhong.PLAYING;

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            var response = new LoadSavedBoardResponse
            {
                SavedBoardId = savedBoard.Id,
                GameId = game.Id,
                MaPhong = room.MaPhong,
                MaFen = game.MaFenHienTai,
                BenDangDi = game.BenDangDi,
                ThoiGianDoConLaiMs = game.ThoiGianDoConLaiMs,
                ThoiGianDenConLaiMs = game.ThoiGianDenConLaiMs,
                TrangThai = game.TrangThai.ToString(),
                Pieces = pieces
            };

            // Thông báo đến cả hai người chơi qua SignalR.
            var notificationSent = true;

            var notification = new
            {
                message = "Bàn cờ đã lưu được tải lại.",
                response,
                RedPlayerId = redPlayer.NguoiDungId,
                BlackPlayerId = blackPlayer.NguoiDungId
            };

            try
            {
                await Task.WhenAll(
                    _hubContext.Clients
                        .User(redPlayer.NguoiDungId.ToString())
                        .SendAsync("SavedBoardLoaded", notification, cancellationToken),

                    _hubContext.Clients
                        .User(blackPlayer.NguoiDungId.ToString())
                        .SendAsync("SavedBoardLoaded", notification, cancellationToken)
                );
            }
            catch
            {
                // Ván đấu đã lưu vào DB; lỗi thông báo không được làm API báo tải thất bại.
                notificationSent = false;
            }

            return Ok(new
            {
                notificationSent,
                notification
            });
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

}
