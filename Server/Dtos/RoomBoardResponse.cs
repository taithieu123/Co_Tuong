
namespace Server.Dtos;

public class RoomBoardResponse
{
    public string RoomCode { get; set; } = null!;
    public string? RoomName { get; set; }

    public bool HasGame { get; set; }

    public long? GameId { get; set; }
    public string? GameStatus { get; set; }

    public string? CurrentFen { get; set; }
    public string? CurrentTurn { get; set; }

    public int? MoveCount { get; set; }
    public List<ChessPieceResponse> Pieces { get; set; } = new();
}
