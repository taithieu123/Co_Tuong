namespace Server.Models;

public class ThanhVienPhong
{
    public long Id { get; set; }
    public long PhongChoiId { get; set; }
    public long NguoiDungId { get; set; }
    public VaiTroThanhVien VaiTro { get; set; }
    public BenCo? BenCoMongMuon { get; set; }
    public bool SanSang { get; set; }
    public TrangThaiThanhVien TrangThai { get; set; } = TrangThaiThanhVien.TRONG_PHONG;
    public DateTime VaoLuc { get; set; }
    public DateTime? RoiLuc { get; set; }
}
