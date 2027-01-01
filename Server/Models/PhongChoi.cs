namespace Server.Models;

public class PhongChoi
{
    public long Id { get; set; }
    public string MaPhong { get; set; } = null!;
    public string? TenPhong { get; set; }
    public long NguoiTaoId { get; set; }
    public LoaiPhong LoaiPhong { get; set; }
    public string? MatKhauHash { get; set; }
    public TrangThaiPhong TrangThai { get; set; } = TrangThaiPhong.WAITING;
    public int ThoiGianMoiBenGiay { get; set; }
    public short CongThemMoiNuocGiay { get; set; }
    public DateTime TaoLuc { get; set; }
    public DateTime? HetHanLuc { get; set; }
    public DateTime? DongLuc { get; set; }
}
