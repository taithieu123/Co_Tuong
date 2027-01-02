using Server.Models;

namespace Server.Dtos.Auth;

public class AuthResponse
{
    public string AccessToken { get; set; } = null!;
    public string RefreshToken { get; set; } = null!;
    public required NguoiDungDto NguoiDung { get; set; }
}

public class NguoiDungDto
{
    public long Id { get; set; }
    public string TenDangNhap { get; set; } = null!;
    public string? Email { get; set; }
    public string TenHienThi { get; set; } = null!;
    public string? AnhDaiDienUrl { get; set; }
    public int DiemXepHang { get; set; }
    public int TongSoTran { get; set; }
    public int SoTranThang { get; set; }
    public int SoTranHoa { get; set; }
    public int SoTranThua { get; set; }
    public double TyLeThang { get; set; }
    public string TrangThai { get; set; } = null!;
    public DateTime TaoLuc { get; set; }
    public DateTime CapNhatLuc { get; set; }
    public DateTime? DangNhapCuoiLuc { get; set; }

    public static NguoiDungDto From(NguoiDung u) => new()
    {
        Id = u.Id,
        TenDangNhap = u.TenDangNhap,
        Email = u.Email,
        TenHienThi = u.TenHienThi,
        AnhDaiDienUrl = u.AnhDaiDienUrl,
        DiemXepHang = u.DiemXepHang,
        TongSoTran = u.TongSoTran,
        SoTranThang = u.SoTranThang,
        SoTranHoa = u.SoTranHoa,
        SoTranThua = u.SoTranThua,
        TyLeThang = u.TongSoTran > 0 ? Math.Round(100.0 * u.SoTranThang / u.TongSoTran, 2) : 0,
        TrangThai = u.TrangThai.ToString(),
        TaoLuc = u.TaoLuc,
        CapNhatLuc = u.CapNhatLuc,
        DangNhapCuoiLuc = u.DangNhapCuoiLuc
    };
}
