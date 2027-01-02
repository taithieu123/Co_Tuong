namespace Server.Models;

public class MaXacThuc
{
    public long Id { get; set; }
    public long? NguoiDungId { get; set; }
    public string Email { get; set; } = null!;
    public string MaXacThucHash { get; set; } = null!;
    public LoaiMaXacThuc Loai { get; set; }
    public DateTime HetHanLuc { get; set; }
    public int SoLanSai { get; set; }
    public DateTime? LanGuiCuoiLuc { get; set; }
    public DateTime? DaSuDungLuc { get; set; }
    public DateTime TaoLuc { get; set; }
}
