namespace Server.Models;

public class CuocGoiVideo
{
    public long Id { get; set; }
    public long PhongChoiId { get; set; }
    public long NguoiGoiId { get; set; }
    public long NguoiNhanId { get; set; }
    public TrangThaiCuocGoi TrangThai { get; set; } = TrangThaiCuocGoi.DANG_DO_CHUONG;
    public DateTime TaoLuc { get; set; }
    public DateTime? BatDauLuc { get; set; }
    public DateTime? KetThucLuc { get; set; }
}
