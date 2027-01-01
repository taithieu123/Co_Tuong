namespace Server.Models;

public class LoiMoiPhong
{
    public long Id { get; set; }
    public long PhongChoiId { get; set; }
    public long NguoiGuiId { get; set; }
    public long NguoiNhanId { get; set; }
    public TrangThaiMoiPhong TrangThai { get; set; } = TrangThaiMoiPhong.CHO_PHAN_HOI;
    public DateTime GuiLuc { get; set; }
    public DateTime? HetHanLuc { get; set; }
    public DateTime? PhanHoiLuc { get; set; }
}
