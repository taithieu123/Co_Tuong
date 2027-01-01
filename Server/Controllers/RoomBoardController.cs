
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.Dtos;
using Server.Models;
using Server.Services;

namespace Server.Controllers;

[ApiController]
[Route("api/rooms")]
public class RoomBoardController : ControllerBase
{
    private const string DefaultFen =
    "rnbakabnr/9/1c5c1/p1p1p1p1p/9/9/P1P1P1P1P/1C5C1/9/RNBAKABNR";
    private readonly AppDbContext _context;
    private readonly FenParserService _fenParser;

    public RoomBoardController(
        AppDbContext context,
        FenParserService fenParser)
    {
        _context = context;
        _fenParser = fenParser;
    }

    // GET: api/rooms/{roomCode}/board
    [HttpGet("{roomCode}/board")]
    public async Task<ActionResult<RoomBoardResponse>> GetBoard(
        string roomCode,
        CancellationToken cancellationToken)
    {
        // 1. Tìm phòng theo mã phòng
        var room = await _context.PhongChoi
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.MaPhong == roomCode,
                cancellationToken);

        if (room == null)
        {
            return Ok(new RoomBoardResponse
            {
                RoomCode = roomCode,
                RoomName = "Phòng mặc định",
                HasGame = false,
                CurrentFen = DefaultFen,
                Pieces = _fenParser.Parse(DefaultFen)
            });
        }

        // 2. Tìm ván đấu mới nhất thuộc phòng
        var game = await _context.TranCo
            .AsNoTracking()
            .Where(x => x.PhongChoiId == room.Id)
            .OrderByDescending(x => x.SoVan)
            .ThenByDescending(x => x.TaoLuc)
            .FirstOrDefaultAsync(cancellationToken);

        // 3. Trả thông tin nếu phòng chưa có ván đấu
        if (game == null)
        {
            return Ok(new RoomBoardResponse
            {
                RoomCode = room.MaPhong,
                RoomName = room.TenPhong,
                HasGame = false,
                CurrentFen = DefaultFen,
                Pieces = _fenParser.Parse(DefaultFen)
            });
        }

        // 4. Trả thông tin bàn cờ hiện tại
        var response = new RoomBoardResponse
        {
            RoomCode = room.MaPhong,
            RoomName = room.TenPhong,
            HasGame = true,
            GameId = game.Id,
            GameStatus = game.TrangThai.ToString(),
            CurrentFen = game.MaFenHienTai,
            CurrentTurn = game.BenDangDi.ToString(),
            MoveCount = game.SoNuocDi,
            Pieces = _fenParser.Parse(game.MaFenHienTai)
        };

        return Ok(response);
    }
}
