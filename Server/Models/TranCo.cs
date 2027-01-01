namespace Server.Models;

public class TranCo
{
    public long Id { get; set; }
    public long? PhongChoiId { get; set; }
    public long? BanCoDaLuuId { get; set; }
    public short SoVan { get; set; }
    public CheDoTran CheDo { get; set; }
    public TrangThaiTran TrangThai { get; set; } = TrangThaiTran.CHO_BAT_DAU;
    public bool CoTinhDiemXepHang { get; set; } = true;
    public BenCo BenDangDi { get; set; }
    public BenCo? BenThang { get; set; }
    public LyDoKetThuc? LyDoKetThuc { get; set; }
    public int ThoiGianBanDauMoiBenGiay { get; set; }
    public short CongThemMoiNuocGiay { get; set; }
    public long ThoiGianDoConLaiMs { get; set; }
    public long ThoiGianDenConLaiMs { get; set; }
    public DateTime? LuotBatDauLuc { get; set; }
    public string MaFenHienTai { get; set; } = null!;
    public int SoNuocDi { get; set; }
    public int PhienBan { get; set; } = 1;
    public DateTime? BatDauLuc { get; set; }
    public DateTime? KetThucLuc { get; set; }
    public DateTime TaoLuc { get; set; }
    public DateTime CapNhatLuc { get; set; }
}
