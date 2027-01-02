
using Server.Dtos;

namespace Server.Services;

public class FenParserService
{
    public List<ChessPieceResponse> Parse(string? fen)
    {
        var pieces = new List<ChessPieceResponse>();

        if (string.IsNullOrWhiteSpace(fen))
            return pieces;

        // FEN có thể chứa phần thông tin lượt đi sau dấu cách.
        var boardPart = fen.Trim().Split(' ')[0];

        var rows = boardPart.Split('/');

        if (rows.Length != 10)
            throw new FormatException("FEN phải có đúng 10 hàng.");

        for (int rowIndex = 0; rowIndex < 10; rowIndex++)
        {
            int column = 1;

            foreach (char symbol in rows[rowIndex])
            {
                if (char.IsDigit(symbol))
                {
                    int emptyCells = symbol - '0';

                    if (emptyCells < 1 || emptyCells > 9)
                        throw new FormatException("Ký hiệu ô trống trong FEN không hợp lệ.");

                    column += emptyCells;
                }
                else
                {
                    if (column > 9)
                        throw new FormatException("FEN có số cột vượt quá 9.");

                    string color = char.IsUpper(symbol) ? "RED" : "BLACK";

                    pieces.Add(new ChessPieceResponse
                    {
                        PieceCode = symbol.ToString(),
                        Color = color,
                        Row = rowIndex + 1,
                        Column = column
                    });

                    column++;
                }
            }

            if (column != 10)
                throw new FormatException(
                    $"Hàng {rowIndex + 1} của FEN không đủ 9 cột.");
        }

        return pieces;
    }
}
