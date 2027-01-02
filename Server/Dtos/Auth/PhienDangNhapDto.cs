namespace Server.Dtos.Auth;

public class PhienDangNhapDto
{
    public long Id { get; set; }
    public string? ThietBi { get; set; }
    public DateTime HetHanLuc { get; set; }
    public DateTime TaoLuc { get; set; }
    public bool DangHoatDong { get; set; }
}
