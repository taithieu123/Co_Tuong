namespace Server.Models;

public class TinNhan
{
    public long Id { get; set; }
    public KenhChat KenhChat { get; set; }
    public long? PhongChoiId { get; set; }
    public long? TranCoId { get; set; }
    public long? NguoiNhanId { get; set; }
    public long NguoiGuiId { get; set; }
    public LoaiTinNhan LoaiTinNhan { get; set; } = LoaiTinNhan.TEXT;
    public string NoiDung { get; set; } = null!;
    public DateTime GuiLuc { get; set; }
    public DateTime? XoaLuc { get; set; }
}
