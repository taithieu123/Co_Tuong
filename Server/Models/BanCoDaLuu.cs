namespace Server.Models;

public class BanCoDaLuu
{
    public long Id { get; set; }
    public long NguoiDungId { get; set; }
    public long? TranCoGocId { get; set; }
    public long? PhongChoiId { get; set; }
    public string TieuDe { get; set; } = null!;
    public string? MoTa { get; set; }
    public string MaFen { get; set; } = null!;
    public BenCo BenDangDi { get; set; }
    public long? ThoiGianDoConLaiMs { get; set; }
    public long? ThoiGianDenConLaiMs { get; set; }
    public bool LaCongKhai { get; set; }
    public DateTime TaoLuc { get; set; }
    public DateTime CapNhatLuc { get; set; }
    public DateTime? XoaLuc { get; set; }
}
