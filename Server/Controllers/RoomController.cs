
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.Dtos;
using Server.Models;

namespace Server.Controllers;

[ApiController]
[Route("api/rooms")]
[Authorize]
public class RoomController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly PasswordHasher<NguoiDung> _passwordHasher = new();

    public RoomController(AppDbContext context)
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

    // POST: api/rooms
    [HttpPost]
    public async Task<IActionResult> CreateRoom(
        [FromBody] CreateRoomRequest request)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized(new { message = "Không xác định được người dùng." });

        var user = await _context.NguoiDung
            .FirstOrDefaultAsync(x => x.Id == userId.Value);

        if (user == null)
            return Unauthorized(new { message = "Tài khoản không tồn tại." });

        if (user.TrangThai != TrangThaiNguoiDung.ACTIVE)
            return Forbid();

        if (request.LoaiPhong != LoaiPhong.PUBLIC &&
            request.LoaiPhong != LoaiPhong.PRIVATE)
        {
            return BadRequest(new
            {
                message = "Loại phòng không hợp lệ."
            });
        }

        if (request.LoaiPhong == LoaiPhong.PRIVATE &&
            string.IsNullOrWhiteSpace(request.MatKhau))
        {
            return BadRequest(new
            {
                message = "Phòng riêng phải có mật khẩu."
            });
        }

        if (request.BenCoMongMuon != null &&
            !Enum.IsDefined(typeof(BenCo), request.BenCoMongMuon.Value))
        {
            return BadRequest(new
            {
                message = "Bên cờ không hợp lệ."
            });
        }

        var phong = new PhongChoi
        {
            MaPhong = await GenerateRoomCodeAsync(),
            TenPhong = string.IsNullOrWhiteSpace(request.TenPhong)
                ? null
                : request.TenPhong.Trim(),
            NguoiTaoId = userId.Value,
            LoaiPhong = request.LoaiPhong,
            MatKhauHash = request.LoaiPhong == LoaiPhong.PRIVATE
                ? _passwordHasher.HashPassword(user, request.MatKhau!)
                : null,
            TrangThai = TrangThaiPhong.WAITING,
            ThoiGianMoiBenGiay = request.ThoiGianMoiBenGiay,
            CongThemMoiNuocGiay = request.CongThemMoiNuocGiay,
            TaoLuc = DateTime.UtcNow
        };

        var thanhVien = new ThanhVienPhong
        {
            PhongChoiId = phong.Id,
            NguoiDungId = userId.Value,
            VaiTro = VaiTroThanhVien.CHU_PHONG,
            BenCoMongMuon = request.BenCoMongMuon,
            SanSang = false,
            TrangThai = TrangThaiThanhVien.TRONG_PHONG,
            VaoLuc = DateTime.UtcNow
        };

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            _context.PhongChoi.Add(phong);
            await _context.SaveChangesAsync();

            thanhVien.PhongChoiId = phong.Id;
            _context.ThanhVienPhong.Add(thanhVien);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();

            return Conflict(new
            {
                message = "Không thể tạo phòng. Vui lòng thử lại."
            });
        }

        var response = await BuildRoomResponseAsync(phong.Id);

        return CreatedAtAction(
            nameof(GetRoomByCode),
            new { roomCode = phong.MaPhong },
            response);
    }

    // GET: api/rooms
    [HttpGet]
    public async Task<IActionResult> GetRooms(
        [FromQuery] RoomListRequest request)
    {
        var query = _context.PhongChoi
            .AsNoTracking()
            .Where(x =>
                x.LoaiPhong == LoaiPhong.PUBLIC &&
                x.TrangThai == TrangThaiPhong.WAITING);

        if (!string.IsNullOrWhiteSpace(request.TuKhoa))
        {
            var keyword = request.TuKhoa.Trim();

            query = query.Where(x =>
                (x.TenPhong != null && x.TenPhong.Contains(keyword)) ||
                x.MaPhong.Contains(keyword));
        }

        var totalItems = await query.CountAsync();

        var rooms = await query
            .OrderByDescending(x => x.TaoLuc)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        var items = new List<RoomResponse>();

        foreach (var room in rooms)
        {
            var response = await BuildRoomResponseAsync(room.Id);

            if (response != null)
                items.Add(response);
        }

        return Ok(new PagedRoomResponse
        {
            Items = items,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalItems = totalItems,
            TotalPages = (int)Math.Ceiling(
                totalItems / (double)request.PageSize)
        });
    }

    // GET: api/rooms/{roomCode}
    [HttpGet("{roomCode}")]
    public async Task<IActionResult> GetRoomByCode(string roomCode)
    {
        var room = await _context.PhongChoi
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.MaPhong == roomCode);

        if (room == null)
        {
            return NotFound(new
            {
                message = "Không tìm thấy phòng."
            });
        }

        var userId = GetCurrentUserId();

        // Phòng riêng chỉ cho thành viên hiện tại xem thông tin.
        if (room.LoaiPhong == LoaiPhong.PRIVATE)
        {
            var isMember = userId != null &&
                await _context.ThanhVienPhong.AnyAsync(x =>
                    x.PhongChoiId == room.Id &&
                    x.NguoiDungId == userId.Value &&
                    x.TrangThai == TrangThaiThanhVien.TRONG_PHONG);

            if (!isMember)
                return NotFound(new { message = "Không tìm thấy phòng." });
        }

        var response = await BuildRoomResponseAsync(room.Id);

        return Ok(response);
    }

    // POST: api/rooms/{roomCode}/join
    [HttpPost("{roomCode}/join")]
    public async Task<IActionResult> JoinRoom(
        string roomCode,
        [FromBody] JoinRoomRequest request)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized(new { message = "Không xác định được người dùng." });

        var user = await _context.NguoiDung
            .FirstOrDefaultAsync(x => x.Id == userId.Value);

        if (user == null || user.TrangThai != TrangThaiNguoiDung.ACTIVE)
            return Unauthorized(new { message = "Tài khoản không hợp lệ." });

        var room = await _context.PhongChoi
            .FirstOrDefaultAsync(x => x.MaPhong == roomCode);

        if (room == null)
            return NotFound(new { message = "Không tìm thấy phòng." });

        if (room.TrangThai != TrangThaiPhong.WAITING)
            return BadRequest(new { message = "Phòng không còn nhận người tham gia." });

        if (room.LoaiPhong == LoaiPhong.PRIVATE)
        {
            if (string.IsNullOrWhiteSpace(request.MatKhau))
                return BadRequest(new { message = "Vui lòng nhập mật khẩu phòng." });

            if (string.IsNullOrWhiteSpace(room.MatKhauHash))
                return BadRequest(new { message = "Phòng chưa được cấu hình mật khẩu." });

            var passwordResult = _passwordHasher.VerifyHashedPassword(
                user,
                room.MatKhauHash,
                request.MatKhau);

            if (passwordResult == PasswordVerificationResult.Failed)
                return BadRequest(new { message = "Mật khẩu phòng không chính xác." });
        }

        if (request.BenCoMongMuon != null &&
            !Enum.IsDefined(typeof(BenCo), request.BenCoMongMuon.Value))
        {
            return BadRequest(new { message = "Bên cờ không hợp lệ." });
        }

        var existingMember = await _context.ThanhVienPhong
            .FirstOrDefaultAsync(x =>
                x.PhongChoiId == room.Id &&
                x.NguoiDungId == userId.Value);

        if (existingMember != null &&
            existingMember.TrangThai == TrangThaiThanhVien.TRONG_PHONG)
        {
            return Conflict(new { message = "Bạn đã ở trong phòng này." });
        }

        var currentPlayerCount = await _context.ThanhVienPhong
            .CountAsync(x =>
                x.PhongChoiId == room.Id &&
                x.TrangThai == TrangThaiThanhVien.TRONG_PHONG &&
                (x.VaiTro == VaiTroThanhVien.CHU_PHONG ||
                x.VaiTro == VaiTroThanhVien.NGUOI_CHOI));

        var isSpectator = currentPlayerCount >= 2;

        var memberRole = isSpectator
            ? VaiTroThanhVien.KHAN_GIA
            : VaiTroThanhVien.NGUOI_CHOI;

        // Cho phép người từng rời phòng tham gia lại.
        var desiredSide = memberRole == VaiTroThanhVien.NGUOI_CHOI
            ? request.BenCoMongMuon
            : null;

        if (existingMember != null)
        {
            existingMember.VaiTro = memberRole;
            existingMember.BenCoMongMuon = desiredSide;
            existingMember.SanSang = false;
            existingMember.TrangThai = TrangThaiThanhVien.TRONG_PHONG;
            existingMember.VaoLuc = DateTime.UtcNow;
            existingMember.RoiLuc = null;
        }
        else
        {
            var member = new ThanhVienPhong
            {
                PhongChoiId = room.Id,
                NguoiDungId = userId.Value,
                VaiTro = memberRole,
                BenCoMongMuon = desiredSide,
                SanSang = false,
                TrangThai = TrangThaiThanhVien.TRONG_PHONG,
                VaoLuc = DateTime.UtcNow
            };

            _context.ThanhVienPhong.Add(member);
        }

        await _context.SaveChangesAsync();

        var response = await BuildRoomResponseAsync(room.Id);

        return Ok(new
        {
            message = memberRole == VaiTroThanhVien.KHAN_GIA
                ? "Tham gia phòng với tư cách khán giả thành công."
                : "Tham gia phòng thành công.",
            room = response
        });
    }

    private async Task<string> GenerateRoomCodeAsync()
    {
        const string characters = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

        while (true)
        {
            var bytes = RandomNumberGenerator.GetBytes(6);
            var code = new string(
                bytes.Select(b => characters[b % characters.Length])
                    .ToArray());

            var exists = await _context.PhongChoi
                .AnyAsync(x => x.MaPhong == code);

            if (!exists)
                return code;
        }
    }

    private async Task<RoomResponse?> BuildRoomResponseAsync(long roomId)
    {
        var room = await _context.PhongChoi
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == roomId);

        if (room == null)
            return null;

        var creator = await _context.NguoiDung
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == room.NguoiTaoId);

        var members = await (
            from member in _context.ThanhVienPhong.AsNoTracking()
            join user in _context.NguoiDung.AsNoTracking()
                on member.NguoiDungId equals user.Id
            where member.PhongChoiId == roomId &&
                  member.TrangThai == TrangThaiThanhVien.TRONG_PHONG
            select new RoomMemberResponse
            {
                NguoiDungId = user.Id,
                TenHienThi = user.TenHienThi,
                AnhDaiDienUrl = user.AnhDaiDienUrl,
                VaiTro = member.VaiTro,
                BenCoMongMuon = member.BenCoMongMuon,
                SanSang = member.SanSang
            }
        ).ToListAsync();

        return new RoomResponse
        {
            Id = room.Id,
            MaPhong = room.MaPhong,
            TenPhong = room.TenPhong,
            NguoiTaoId = room.NguoiTaoId,
            TenNguoiTao = creator?.TenHienThi ?? "Không xác định",
            LoaiPhong = room.LoaiPhong,
            TrangThai = room.TrangThai,
            ThoiGianMoiBenGiay = room.ThoiGianMoiBenGiay,
            CongThemMoiNuocGiay = room.CongThemMoiNuocGiay,
            TaoLuc = room.TaoLuc,
            HetHanLuc = room.HetHanLuc,
            ThanhVien = members
        };
    }
}
