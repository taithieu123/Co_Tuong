namespace Server.Models;

public class NuocDi
{
    public long Id { get; set; }
    public long TranCoId { get; set; }
    public long NguoiChoiTranId { get; set; }
    public int SoThuTu { get; set; }
    public string MaQuanCo { get; set; } = null!;
    public byte HangXuatPhat { get; set; }
    public byte CotXuatPhat { get; set; }
    public byte HangDich { get; set; }
    public byte CotDich { get; set; }
    public string? MaQuanBiAn { get; set; }
    public long ThoiGianSuyNghiMs { get; set; }
    public long ThoiGianConLaiMs { get; set; }
    public DateTime TaoLuc { get; set; }
}
