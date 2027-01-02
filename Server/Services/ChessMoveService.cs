
using Server.Dtos;

namespace Server.Services;

public class ChessMoveService
{
    private const int MinRow = 1;
    private const int MaxRow = 10;
    private const int MinColumn = 1;
    private const int MaxColumn = 9;

    public List<ChessPieceResponse> GetLegalMoves(
        ChessPieceResponse selectedPiece,
        List<ChessPieceResponse> board)
    {
        var moves = new List<ChessPieceResponse>();

        if (selectedPiece == null || board == null)
            return moves;

        var piece = board.FirstOrDefault(p =>
            p.Row == selectedPiece.Row &&
            p.Column == selectedPiece.Column &&
            p.Color == selectedPiece.Color &&
            p.PieceCode == selectedPiece.PieceCode);

        if (piece == null)
            return moves;

        return piece.PieceCode.ToUpperInvariant() switch
        {
            "K" => GetGeneralMoves(piece, board),
            "A" => GetAdvisorMoves(piece, board),
            "B" or "E" => GetElephantMoves(piece, board),
            _ => moves
        };
    }

    public bool IsLegalMove(
        ChessPieceResponse selectedPiece,
        int targetRow,
        int targetColumn,
        List<ChessPieceResponse> board)
    {
        if (selectedPiece == null || board == null)
            return false;

        if (!IsInsideBoard(targetRow, targetColumn))
            return false;

        var legalMoves = GetLegalMoves(selectedPiece, board);

        return legalMoves.Any(move =>
            move.Row == targetRow &&
            move.Column == targetColumn);
    }

    private List<ChessPieceResponse> GetGeneralMoves(
        ChessPieceResponse piece,
        List<ChessPieceResponse> board)
    {
        var moves = new List<ChessPieceResponse>();

        int[,] directions =
        {
            { -1, 0 },
            { 1, 0 },
            { 0, -1 },
            { 0, 1 }
        };

        for (int i = 0; i < directions.GetLength(0); i++)
        {
            int row = piece.Row + directions[i, 0];
            int column = piece.Column + directions[i, 1];

            if (!IsInsidePalace(piece.Color, row, column))
                continue;

            if (IsOccupiedByOwnPiece(piece.Color, row, column, board))
                continue;

            var simulatedBoard = SimulateMove(piece, row, column, board);

            if (IsSquareAttacked(piece.Color, row, column, simulatedBoard))
                continue;

            moves.Add(CreateMove(piece, row, column));
        }

        return moves;
    }

    private List<ChessPieceResponse> GetAdvisorMoves(
        ChessPieceResponse piece,
        List<ChessPieceResponse> board)
    {
        var moves = new List<ChessPieceResponse>();

        int[,] directions =
        {
            { -1, -1 },
            { -1, 1 },
            { 1, -1 },
            { 1, 1 }
        };

        for (int i = 0; i < directions.GetLength(0); i++)
        {
            int row = piece.Row + directions[i, 0];
            int column = piece.Column + directions[i, 1];

            if (!IsInsidePalace(piece.Color, row, column))
                continue;

            if (IsOccupiedByOwnPiece(piece.Color, row, column, board))
                continue;

            moves.Add(CreateMove(piece, row, column));
        }

        return moves;
    }

    private List<ChessPieceResponse> GetElephantMoves(
        ChessPieceResponse piece,
        List<ChessPieceResponse> board)
    {
        var moves = new List<ChessPieceResponse>();

        int[,] directions =
        {
            { -2, -2 },
            { -2, 2 },
            { 2, -2 },
            { 2, 2 }
        };

        for (int i = 0; i < directions.GetLength(0); i++)
        {
            int row = piece.Row + directions[i, 0];
            int column = piece.Column + directions[i, 1];

            if (!IsInsideBoard(row, column))
                continue;

            if (!IsOnOwnSideOfRiver(piece.Color, row))
                continue;

            int eyeRow = piece.Row + directions[i, 0] / 2;
            int eyeColumn = piece.Column + directions[i, 1] / 2;

            if (IsOccupied(eyeRow, eyeColumn, board))
                continue;

            if (IsOccupiedByOwnPiece(piece.Color, row, column, board))
                continue;

            moves.Add(CreateMove(piece, row, column));
        }

        return moves;
    }

    private bool IsSquareAttacked(
        string movingColor,
        int row,
        int column,
        List<ChessPieceResponse> board)
    {
        string opponentColor =
            movingColor == "RED" ? "BLACK" : "RED";

        foreach (var opponent in board.Where(
            p => p.Color == opponentColor))
        {
            string code = opponent.PieceCode.ToUpperInvariant();

            int rowDistance = Math.Abs(opponent.Row - row);
            int columnDistance = Math.Abs(opponent.Column - column);

            switch (code)
            {
                case "K":
                    // Tướng đi một ô ngang hoặc dọc trong cung.
                    if (rowDistance + columnDistance == 1 &&
                        IsInsidePalace(opponentColor, row, column))
                        return true;

                    // Hai Tướng không được đối mặt trên cùng một cột.
                    if (opponent.Column == column &&
                        IsPathClear(
                            opponent.Row,
                            opponent.Column,
                            row,
                            column,
                            board))
                        return true;

                    break;

                case "A":
                    if (rowDistance == 1 &&
                        columnDistance == 1 &&
                        IsInsidePalace(opponentColor, row, column))
                        return true;

                    break;

                case "E":
                case "B":
                    if (rowDistance == 2 &&
                        columnDistance == 2 &&
                        IsOnOwnSideOfRiver(opponentColor, row))
                    {
                        int eyeRow =
                            opponent.Row + (row - opponent.Row) / 2;

                        int eyeColumn =
                            opponent.Column + (column - opponent.Column) / 2;

                        if (!IsOccupied(eyeRow, eyeColumn, board))
                            return true;
                    }

                    break;

                case "R":
                    // Xe kiểm soát theo hàng hoặc cột nếu đường đi trống.
                    if ((opponent.Row == row ||
                         opponent.Column == column) &&
                        IsPathClear(
                            opponent.Row,
                            opponent.Column,
                            row,
                            column,
                            board))
                        return true;

                    break;

                case "C":
                    // Pháo cần đúng một quân làm ngòi giữa Pháo và ô đích.
                    if ((opponent.Row == row ||
                         opponent.Column == column) &&
                        CountPiecesBetween(
                            opponent.Row,
                            opponent.Column,
                            row,
                            column,
                            board) == 1)
                        return true;

                    break;

                case "H":
                case "N":
                    // Mã đi hình chữ L và không bị cản chân.
                    if (rowDistance == 2 && columnDistance == 1)
                    {
                        int legRow = opponent.Row +
                            Math.Sign(row - opponent.Row);

                        if (!IsOccupied(legRow, opponent.Column, board))
                            return true;
                    }
                    else if (rowDistance == 1 && columnDistance == 2)
                    {
                        int legColumn = opponent.Column +
                            Math.Sign(column - opponent.Column);

                        if (!IsOccupied(opponent.Row, legColumn, board))
                            return true;
                    }

                    break;

                case "P":
                    // Tốt Đỏ đi lên, Tốt Đen đi xuống.
                    int forwardDirection =
                        opponentColor == "RED" ? -1 : 1;

                    if (row == opponent.Row + forwardDirection &&
                        column == opponent.Column)
                        return true;

                    // Sau khi qua sông, Tốt được đi ngang.
                    bool crossedRiver =
                        opponentColor == "RED"
                            ? opponent.Row <= 5
                            : opponent.Row >= 6;

                    if (crossedRiver &&
                        row == opponent.Row &&
                        columnDistance == 1)
                        return true;

                    break;
            }
        }

        return false;
    }

    private List<ChessPieceResponse> SimulateMove(
        ChessPieceResponse piece,
        int targetRow,
        int targetColumn,
        List<ChessPieceResponse> board)
    {
        var simulatedBoard = board
            .Where(p =>
                !ReferenceEquals(p, piece) &&
                !(p.Row == targetRow &&
                  p.Column == targetColumn))
            .ToList();

        simulatedBoard.Add(CreateMove(piece, targetRow, targetColumn));

        return simulatedBoard;
    }

    private bool IsPathClear(
        int startRow,
        int startColumn,
        int endRow,
        int endColumn,
        List<ChessPieceResponse> board)
    {
        return CountPiecesBetween(
            startRow,
            startColumn,
            endRow,
            endColumn,
            board) == 0;
    }

    private int CountPiecesBetween(
        int startRow,
        int startColumn,
        int endRow,
        int endColumn,
        List<ChessPieceResponse> board)
    {
        if (startRow != endRow && startColumn != endColumn)
            return int.MaxValue;

        int rowStep = Math.Sign(endRow - startRow);
        int columnStep = Math.Sign(endColumn - startColumn);

        int row = startRow + rowStep;
        int column = startColumn + columnStep;

        int count = 0;

        while (row != endRow || column != endColumn)
        {
            if (IsOccupied(row, column, board))
                count++;

            row += rowStep;
            column += columnStep;
        }

        return count;
    }

    private bool IsInsidePalace(string color, int row, int column)
    {
        if (column < 4 || column > 6)
            return false;

        return color == "RED"
            ? row >= 8 && row <= 10
            : row >= 1 && row <= 3;
    }

    private bool IsOnOwnSideOfRiver(string color, int row)
    {
        return color == "RED"
            ? row >= 6
            : row <= 5;
    }

    private bool IsInsideBoard(int row, int column)
    {
        return row >= MinRow && row <= MaxRow &&
               column >= MinColumn && column <= MaxColumn;
    }

    private bool IsOccupied(
        int row,
        int column,
        List<ChessPieceResponse> board)
    {
        return board.Any(p =>
            p.Row == row && p.Column == column);
    }

    private bool IsOccupiedByOwnPiece(
        string color,
        int row,
        int column,
        List<ChessPieceResponse> board)
    {
        return board.Any(p =>
            p.Row == row &&
            p.Column == column &&
            p.Color == color);
    }

    private ChessPieceResponse CreateMove(
        ChessPieceResponse piece,
        int row,
        int column)
    {
        return new ChessPieceResponse
        {
            PieceCode = piece.PieceCode,
            Color = piece.Color,
            Row = row,
            Column = column
        };
    }
}
