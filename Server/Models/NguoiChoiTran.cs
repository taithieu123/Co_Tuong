namespace Server.Models;

public class NguoiChoiTran
{
    public long Id { get; set; }
    public long TranCoId { get; set; }
    public LoaiNguoiChoi LoaiNguoiChoi { get; set; }
    public long? NguoiDungId { get; set; }
    public BenCo BenCo { get; set; }
    public DoKhoMay? DoKhoMay { get; set; }
    public KetQuaTran? KetQua { get; set; }
}
