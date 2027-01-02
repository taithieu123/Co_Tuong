
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.Dtos;
using Server.Models;
using Server.Services;

namespace Server.Controllers;

[ApiController]
[Route("api/games")]
public class ChessMoveController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly FenParserService _fenParser;
    private readonly ChessMoveService _chessMoveService;

    public ChessMoveController(
        AppDbContext context,
        FenParserService fenParser,
        ChessMoveService chessMoveService)
    {
        _context = context;
        _fenParser = fenParser;
        _chessMoveService = chessMoveService;
    }

    [HttpGet("{gameId:long}/pieces/{row:int}/{column:int}/legal-moves")]
    public async Task<ActionResult<List<ChessPieceResponse>>> GetLegalMoves(
        long gameId,
        int row,
        int column,
        CancellationToken cancellationToken)
    {
        if (row < 1 || row > 10 || column < 1 || column > 9)
        {
            return BadRequest("Tọa độ không hợp lệ.");
        }

        var game = await _context.TranCo
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == gameId,
                cancellationToken);

        if (game == null)
        {
            return NotFound("Không tìm thấy trận đấu.");
        }

        var board = _fenParser.Parse(game.MaFenHienTai);

        var selectedPiece = board.FirstOrDefault(
            p => p.Row == row && p.Column == column);

        if (selectedPiece == null)
        {
            return BadRequest("Không có quân cờ tại vị trí đã chọn.");
        }

        var legalMoves = _chessMoveService.GetLegalMoves(
            selectedPiece,
            board);

        return Ok(legalMoves);
    }


    [HttpGet("{gameId:long}/pieces/{row:int}/{column:int}/validate-move")]
    public async Task<IActionResult> ValidateMove(
        long gameId,
        int row,
        int column,
        [FromQuery] int targetRow,
        [FromQuery] int targetColumn,
        CancellationToken cancellationToken)
    {
        if (row < 1 || row > 10 ||
            column < 1 || column > 9 ||
            targetRow < 1 || targetRow > 10 ||
            targetColumn < 1 || targetColumn > 9)
        {
            return BadRequest("Tọa độ không hợp lệ.");
        }

        var game = await _context.TranCo
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == gameId,
                cancellationToken);

        if (game == null)
        {
            return NotFound("Không tìm thấy trận đấu.");
        }

        var board = _fenParser.Parse(game.MaFenHienTai);

        var selectedPiece = board.FirstOrDefault(
            p => p.Row == row && p.Column == column);

        if (selectedPiece == null)
        {
            return BadRequest("Không có quân cờ tại vị trí đã chọn.");
        }

        bool isLegal = _chessMoveService.IsLegalMove(
            selectedPiece,
            targetRow,
            targetColumn,
            board);

        return Ok(new
        {
            IsValid = isLegal,
            Message = isLegal
                ? "Nước đi hợp lệ."
                : "Nước đi không hợp lệ."
        });
    }

}
