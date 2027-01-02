using Server.Models;

namespace Server.Dtos;

public class SavedBoardResponse
{
    public long Id { get; set; }
    public string TieuDe { get; set; } = null!;
    public string? MoTa { get; set; }
    public string MaFen { get; set; } = null!;
    public BenCo BenDangDi { get; set; }
    public long? ThoiGianDoConLaiMs { get; set; }
    public long? ThoiGianDenConLaiMs { get; set; }
    public string? MaPhong { get; set; }
    public long? TranCoGocId { get; set; }
    public bool LaCongKhai { get; set; }
    public DateTime TaoLuc { get; set; }
}