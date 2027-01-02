namespace Server.Models;

public class PhienDangNhap
{
    public long Id { get; set; }
    public long NguoiDungId { get; set; }
    public NguoiDung? NguoiDung { get; set; }
    public string RefreshTokenHash { get; set; } = null!;
    public string? ThietBi { get; set; }
    public DateTime HetHanLuc { get; set; }
    public DateTime? ThuHoiLuc { get; set; }
    public DateTime TaoLuc { get; set; }
}
