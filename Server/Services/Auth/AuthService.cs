using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Server.Dtos.Auth;
using Server.Dtos.Common;
using Server.Models;

namespace Server.Services;

public class AuthService(
    AppDbContext db,
    IOtpService otpService,
    IEmailService emailService,
    ITokenService tokenService) : IAuthService
{
    private static readonly Regex PasswordRegex = new(
        @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d]).{8,64}$",
        RegexOptions.Compiled);

    // ---------- DANG KY ----------
    public async Task<ServiceResult> RegisterAsync(RegisterRequest req)
    {
        var loi = ValidateDangKy(req);
        if (loi != null) return ServiceResult.Fail(400, loi.Value.maLoi, loi.Value.msg);

        var tenDangNhap = req.TenDangNhap.Trim();
        var email = req.Email.Trim().ToLowerInvariant();

        // don tai khoan chua xac thuc qua 24h
        var hanXoa = DateTime.UtcNow.AddHours(-24);
        var cu = await db.NguoiDung
            .Where(u => u.TrangThai == TrangThaiNguoiDung.CHUA_KICH_HOAT && u.TaoLuc < hanXoa)
            .ToListAsync();
        if (cu.Count > 0)
        {
            db.NguoiDung.RemoveRange(cu);
            await db.SaveChangesAsync();
        }

        if (await db.NguoiDung.AnyAsync(u => u.TenDangNhap == tenDangNhap))
            return ServiceResult.Fail(409, "TEN_DANG_NHAP_DA_TON_TAI", "Ten dang nhap da duoc su dung.");
        if (await db.NguoiDung.AnyAsync(u => u.Email == email))
            return ServiceResult.Fail(409, "EMAIL_DA_TON_TAI", "Email da duoc dang ky.");

        var bayGio = DateTime.UtcNow;
        var nguoiDung = new NguoiDung
        {
            TenDangNhap = tenDangNhap,
            Email = email,
            MatKhauHash = BCrypt.Net.BCrypt.HashPassword(req.MatKhau),
            TenHienThi = req.TenHienThi.Trim(),
            TrangThai = TrangThaiNguoiDung.CHUA_KICH_HOAT,
            TaoLuc = bayGio,
            CapNhatLuc = bayGio
        };
        db.NguoiDung.Add(nguoiDung);
        await db.SaveChangesAsync();

        var otp = await otpService.TaoMoiAsync(email, nguoiDung.Id, LoaiMaXacThuc.DANG_KY);
        if (!otp.Ok) return ServiceResult.Fail(429, otp.MaLoi!, otp.ThongBao!);

        await emailService.GuiMaXacThucAsync(email, otp.Ma!, "DANG_KY", nguoiDung.TenHienThi);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult<AuthResponse>> VerifyOtpAsync(VerifyOtpRequest req)
    {
        var email = req.Email.Trim().ToLowerInvariant();
        var ketQua = await otpService.KiemTraVaDanhDauAsync(email, LoaiMaXacThuc.DANG_KY, req.MaOtp);
        switch (ketQua)
        {
            case OtpCheckResult.KhongTonTai:
                return ServiceResult<AuthResponse>.Fail(400, "MA_KHONG_HOP_LE", "Khong tim thay ma xac thuc. Vui long dang ky lai.");
            case OtpCheckResult.HetHan:
                return ServiceResult<AuthResponse>.Fail(400, "MA_HET_HAN", "Ma xac thuc da het han. Vui long yeu cau ma moi.");
            case OtpCheckResult.HetLuot:
                return ServiceResult<AuthResponse>.Fail(429, "QUA_SO_LAN_SAI", "Nhap sai qua 5 lan. Vui long yeu cau ma moi.");
            case OtpCheckResult.SaiMa:
                return ServiceResult<AuthResponse>.Fail(400, "SAI_MA", "Ma xac thuc khong dung.");
        }

        var nguoiDung = await db.NguoiDung.FirstOrDefaultAsync(u => u.Email == email);
        if (nguoiDung == null)
            return ServiceResult<AuthResponse>.Fail(404, "KHONG_TIM_THAY", "Tai khoan khong ton tai.");

        nguoiDung.TrangThai = TrangThaiNguoiDung.ACTIVE;
        nguoiDung.DangNhapCuoiLuc = DateTime.UtcNow;
        nguoiDung.CapNhatLuc = DateTime.UtcNow;

        var token = await tokenService.TaoTokenAsync(nguoiDung, req.ThietBi);
        await db.SaveChangesAsync();

        return ServiceResult<AuthResponse>.Success(new AuthResponse
        {
            AccessToken = token.AccessToken,
            RefreshToken = token.RefreshToken,
            NguoiDung = NguoiDungDto.From(nguoiDung)
        });
    }

    public async Task<ServiceResult> ResendOtpAsync(ResendOtpRequest req)
    {
        var email = req.Email.Trim().ToLowerInvariant();
        var nguoiDung = await db.NguoiDung.FirstOrDefaultAsync(u => u.Email == email);
        if (nguoiDung == null || nguoiDung.TrangThai != TrangThaiNguoiDung.CHUA_KICH_HOAT)
            return ServiceResult.Success(); // khong lo thong tin tai khoan ton tai hay khong

        var otp = await otpService.TaoMoiAsync(email, nguoiDung.Id, LoaiMaXacThuc.DANG_KY);
        if (!otp.Ok) return ServiceResult.Fail(429, otp.MaLoi!, otp.ThongBao!);

        await emailService.GuiMaXacThucAsync(email, otp.Ma!, "DANG_KY", nguoiDung.TenHienThi);
        return ServiceResult.Success();
    }

    // ---------- DANG NHAP / PHIEN ----------
    public async Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest req)
    {
        var dinhDanh = req.DinhDanh.Trim();
        var nguoiDung = await db.NguoiDung.FirstOrDefaultAsync(u =>
            u.TenDangNhap == dinhDanh || u.Email == dinhDanh.ToLowerInvariant());

        if (nguoiDung == null || !BCrypt.Net.BCrypt.Verify(req.MatKhau, nguoiDung.MatKhauHash))
            return ServiceResult<AuthResponse>.Fail(401, "SAI_THONG_TIN", "Ten dang nhap/email hoac mat khau khong dung.");

        if (nguoiDung.TrangThai == TrangThaiNguoiDung.CHUA_KICH_HOAT)
            return ServiceResult<AuthResponse>.Fail(403, "CHUA_KICH_HOAT", "Tai khoan chua xac thuc. Vui long kiem tra email de nhap OTP.");
        if (nguoiDung.TrangThai == TrangThaiNguoiDung.LOCKED)
            return ServiceResult<AuthResponse>.Fail(403, "BI_KHOA", "Tai khoan da bi khoa.");
        if (nguoiDung.TrangThai == TrangThaiNguoiDung.BANNED)
            return ServiceResult<AuthResponse>.Fail(403, "BI_CAM", "Tai khoan da bi cam.");

        nguoiDung.DangNhapCuoiLuc = DateTime.UtcNow;
        nguoiDung.CapNhatLuc = DateTime.UtcNow;

        var token = await tokenService.TaoTokenAsync(nguoiDung, req.ThietBi);
        await db.SaveChangesAsync();

        return ServiceResult<AuthResponse>.Success(new AuthResponse
        {
            AccessToken = token.AccessToken,
            RefreshToken = token.RefreshToken,
            NguoiDung = NguoiDungDto.From(nguoiDung)
        });
    }

    public async Task<ServiceResult<AuthResponse>> RefreshAsync(RefreshRequest req)
    {
        var token = await tokenService.LamMoiAsync(req.RefreshToken);
        if (token == null)
            return ServiceResult<AuthResponse>.Fail(401, "PHIEN_HET_HAN", "Phien dang nhap khong hop le hoac da het han.");

        var phien = await db.PhienDangNhap.Include(p => p.NguoiDung)
            .FirstAsync(p => p.Id == token.PhienId);
        return ServiceResult<AuthResponse>.Success(new AuthResponse
        {
            AccessToken = token.AccessToken,
            RefreshToken = token.RefreshToken,
            NguoiDung = NguoiDungDto.From(phien.NguoiDung!)
        });
    }

    public async Task<ServiceResult> LogoutAsync(LogoutRequest req)
    {
        var hash = tokenService.HashRefreshToken(req.RefreshToken);
        var phien = await db.PhienDangNhap.FirstOrDefaultAsync(p => p.RefreshTokenHash == hash);
        if (phien != null && phien.ThuHoiLuc == null)
        {
            phien.ThuHoiLuc = DateTime.UtcNow;
            await db.SaveChangesAsync();
        }
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> LogoutAllAsync(long nguoiDungId)
    {
        var bayGio = DateTime.UtcNow;
        await db.PhienDangNhap
            .Where(p => p.NguoiDungId == nguoiDungId && p.ThuHoiLuc == null)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.ThuHoiLuc, bayGio));
        return ServiceResult.Success();
    }

    public async Task<ServiceResult<List<PhienDangNhapDto>>> GetSessionsAsync(long nguoiDungId)
    {
        var bayGio = DateTime.UtcNow;
        var ds = await db.PhienDangNhap
            .Where(p => p.NguoiDungId == nguoiDungId && p.ThuHoiLuc == null && p.HetHanLuc > bayGio)
            .OrderByDescending(p => p.TaoLuc)
            .Select(p => new PhienDangNhapDto
            {
                Id = p.Id,
                ThietBi = p.ThietBi,
                HetHanLuc = p.HetHanLuc,
                TaoLuc = p.TaoLuc,
                DangHoatDong = true
            })
            .ToListAsync();
        return ServiceResult<List<PhienDangNhapDto>>.Success(ds);
    }

    public async Task<ServiceResult> RevokeSessionAsync(long nguoiDungId, long phienId)
    {
        var phien = await db.PhienDangNhap
            .FirstOrDefaultAsync(p => p.Id == phienId && p.NguoiDungId == nguoiDungId);
        if (phien == null)
            return ServiceResult.Fail(404, "KHONG_TIM_THAY", "Phien dang nhap khong ton tai.");
        phien.ThuHoiLuc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return ServiceResult.Success();
    }

    // ---------- QUEN / DAT LAI / DOI MAT KHAU ----------
    public async Task<ServiceResult> ForgotPasswordAsync(ForgotPasswordRequest req)
    {
        var email = req.Email.Trim().ToLowerInvariant();
        var nguoiDung = await db.NguoiDung.FirstOrDefaultAsync(u => u.Email == email && u.TrangThai == TrangThaiNguoiDung.ACTIVE);
        if (nguoiDung == null)
            return ServiceResult.Success(); // khong lo thong tin email da dang ky

        var otp = await otpService.TaoMoiAsync(email, nguoiDung.Id, LoaiMaXacThuc.KHOI_PHUC);
        if (!otp.Ok) return ServiceResult.Fail(429, otp.MaLoi!, otp.ThongBao!);

        await emailService.GuiMaXacThucAsync(email, otp.Ma!, "KHOI_PHUC", nguoiDung.TenHienThi);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> ResetPasswordAsync(ResetPasswordRequest req)
    {
        var loi = ValidateMatKhau(req.MatKhauMoi, req.MatKhauXacNhan);
        if (loi != null) return ServiceResult.Fail(400, loi.Value.maLoi, loi.Value.msg);

        var email = req.Email.Trim().ToLowerInvariant();
        var ketQua = await otpService.KiemTraVaDanhDauAsync(email, LoaiMaXacThuc.KHOI_PHUC, req.MaXacThuc);
        if (ketQua != OtpCheckResult.ThanhCong)
            return ServiceResult.Fail(400, "MA_KHONG_HOP_LE", "Ma dat lai mat khau khong dung hoac da het han.");

        var nguoiDung = await db.NguoiDung.FirstOrDefaultAsync(u => u.Email == email);
        if (nguoiDung == null)
            return ServiceResult.Fail(404, "KHONG_TIM_THAY", "Tai khoan khong ton tai.");

        nguoiDung.MatKhauHash = BCrypt.Net.BCrypt.HashPassword(req.MatKhauMoi);
        nguoiDung.CapNhatLuc = DateTime.UtcNow;

        // dang xuat tat ca thiet bi vi mat khau da thay doi
        var bayGio = DateTime.UtcNow;
        await db.PhienDangNhap
            .Where(p => p.NguoiDungId == nguoiDung.Id && p.ThuHoiLuc == null)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.ThuHoiLuc, bayGio));

        await db.SaveChangesAsync();
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> ChangePasswordAsync(long nguoiDungId, long? phienId, ChangePasswordRequest req)
    {
        var loi = ValidateMatKhau(req.MatKhauMoi, req.MatKhauXacNhan);
        if (loi != null) return ServiceResult.Fail(400, loi.Value.maLoi, loi.Value.msg);

        var nguoiDung = await db.NguoiDung.FindAsync(nguoiDungId);
        if (nguoiDung == null)
            return ServiceResult.Fail(404, "KHONG_TIM_THAY", "Tai khoan khong ton tai.");
        if (!BCrypt.Net.BCrypt.Verify(req.MatKhauCu, nguoiDung.MatKhauHash))
            return ServiceResult.Fail(400, "SAI_MAT_KHAU_CU", "Mat khau hien tai khong dung.");

        nguoiDung.MatKhauHash = BCrypt.Net.BCrypt.HashPassword(req.MatKhauMoi);
        nguoiDung.CapNhatLuc = DateTime.UtcNow;

        // thu hoi moi phien khac, giu phien hien tai
        var bayGio = DateTime.UtcNow;
        await db.PhienDangNhap
            .Where(p => p.NguoiDungId == nguoiDungId && p.ThuHoiLuc == null && p.Id != phienId)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.ThuHoiLuc, bayGio));

        await db.SaveChangesAsync();
        return ServiceResult.Success();
    }

    // ---------- HO SO ----------
    public async Task<ServiceResult<NguoiDungDto>> GetProfileAsync(long nguoiDungId)
    {
        var u = await db.NguoiDung.FindAsync(nguoiDungId);
        return u == null
            ? ServiceResult<NguoiDungDto>.Fail(404, "KHONG_TIM_THAY", "Tai khoan khong ton tai.")
            : ServiceResult<NguoiDungDto>.Success(NguoiDungDto.From(u));
    }

    public async Task<ServiceResult<NguoiDungDto>> UpdateProfileAsync(long nguoiDungId, UpdateProfileRequest req)
    {
        var u = await db.NguoiDung.FindAsync(nguoiDungId);
        if (u == null)
            return ServiceResult<NguoiDungDto>.Fail(404, "KHONG_TIM_THAY", "Tai khoan khong ton tai.");

        if (!string.IsNullOrWhiteSpace(req.TenHienThi))
            u.TenHienThi = req.TenHienThi.Trim();
        if (req.AnhDaiDienUrl != null)
            u.AnhDaiDienUrl = string.IsNullOrWhiteSpace(req.AnhDaiDienUrl) ? null : req.AnhDaiDienUrl.Trim();
        u.CapNhatLuc = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return ServiceResult<NguoiDungDto>.Success(NguoiDungDto.From(u));
    }

    public async Task<ServiceResult<List<LichSuDiemDto>>> GetLichSuDiemAsync(long nguoiDungId, int limit, int offset)
    {
        limit = Math.Clamp(limit, 1, 100);
        offset = Math.Max(0, offset);
        var ds = await db.LichSuDiem
            .Where(x => x.NguoiDungId == nguoiDungId)
            .OrderByDescending(x => x.TaoLuc)
            .Skip(offset).Take(limit)
            .Select(x => new LichSuDiemDto
            {
                Id = x.Id,
                TranCoId = x.TranCoId,
                DiemTruoc = x.DiemTruoc,
                ThayDoiDiem = x.ThayDoiDiem,
                DiemSau = x.DiemSau,
                LyDo = x.LyDo.ToString(),
                TaoLuc = x.TaoLuc
            })
            .ToListAsync();
        return ServiceResult<List<LichSuDiemDto>>.Success(ds);
    }

    // ---------- VALIDATION ----------
    private static (string maLoi, string msg)? ValidateDangKy(RegisterRequest req)
    {
        var ten = req.TenDangNhap.Trim();
        if (ten.Length < 6 || ten.Length > 30)
            return ("TEN_DANG_NHAP_KHONG_HOP_LE", "Ten dang nhap phai tu 6 den 30 ky tu.");
        if (!Regex.IsMatch(ten, @"^[a-zA-Z0-9_]+$"))
            return ("TEN_DANG_NHAP_KHONG_HOP_LE", "Ten dang nhap chi gom chu, so va dau gach duoi.");
        if (req.TenHienThi.Trim().Length is < 1 or > 100)
            return ("TEN_HIEN_THI_KHONG_HOP_LE", "Ten hien thi phai tu 1 den 100 ky tu.");
        return ValidateMatKhau(req.MatKhau, req.MatKhauXacNhan);
    }

    private static (string maLoi, string msg)? ValidateMatKhau(string matKhau, string xacNhan)
    {
        if (matKhau.Length is < 8 or > 64 || !PasswordRegex.IsMatch(matKhau))
            return ("MAT_KHAU_KHONG_HOP_LE", "Mat khau phai 8-64 ky tu, gom chu hoa, chu thuong, so va ky tu dac biet.");
        if (matKhau != xacNhan)
            return ("MAT_KHAU_XAC_NHAN_SAI", "Xac nhan mat khau khong khop.");
        return null;
    }
}
