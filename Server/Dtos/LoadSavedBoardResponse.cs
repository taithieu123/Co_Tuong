using Server.Models;

namespace Server.Dtos;

public class LoadSavedBoardResponse
{
    public long SavedBoardId { get; set; }
    public long GameId { get; set; }
    public string MaPhong { get; set; } = null!;
    public string MaFen { get; set; } = null!;
    public BenCo BenDangDi { get; set; }
    public long ThoiGianDoConLaiMs { get; set; }
    public long ThoiGianDenConLaiMs { get; set; }
    public string TrangThai { get; set; } = null!;
    public List<ChessPieceResponse> Pieces { get; set; } = new();
}