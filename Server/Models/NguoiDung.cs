namespace Server.Models;

public class NguoiDung
{
    public long Id { get; set; }
    public string TenDangNhap { get; set; } = null!;
    public string? Email { get; set; }
    public string MatKhauHash { get; set; } = null!;
    public string TenHienThi { get; set; } = null!;
    public string? AnhDaiDienUrl { get; set; }
    public int DiemXepHang { get; set; } = 1200;
    public int TongSoTran { get; set; }
    public int SoTranThang { get; set; }
    public int SoTranHoa { get; set; }
    public int SoTranThua { get; set; }
    public TrangThaiNguoiDung TrangThai { get; set; } = TrangThaiNguoiDung.ACTIVE;
    public DateTime TaoLuc { get; set; }
    public DateTime CapNhatLuc { get; set; }
    public DateTime? DangNhapCuoiLuc { get; set; }
}
