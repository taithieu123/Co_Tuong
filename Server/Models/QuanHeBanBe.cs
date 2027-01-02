namespace Server.Models;

public class QuanHeBanBe
{
    public long Id { get; set; }
    public long NguoiDungId1 { get; set; }
    public long NguoiDungId2 { get; set; }
    public long NguoiGuiId { get; set; }
    public TrangThaiQuanHe TrangThai { get; set; } = TrangThaiQuanHe.CHO_XAC_NHAN;
    public DateTime TaoLuc { get; set; }
    public DateTime? PhanHoiLuc { get; set; }
    public DateTime CapNhatLuc { get; set; }
}
