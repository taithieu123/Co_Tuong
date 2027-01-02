
namespace Server.Dtos;

public class ChessPieceResponse
{
    public string PieceCode { get; set; } = null!;

    public string Color { get; set; } = null!;

    public int Row { get; set; }

    public int Column { get; set; }
}
