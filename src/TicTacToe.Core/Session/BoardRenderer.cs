using System.Globalization;

using TicTacToe.Core.Domain;

namespace TicTacToe.Core.Session;

/// <summary>
/// Dibuja el tablero en 5 líneas (contracts/console-protocol.md, "Tablero"). Clase estática sin
/// estado: no se inyecta.
/// </summary>
public static class BoardRenderer
{
    private const string Separator = "---+---+---";

    public static IReadOnlyList<string> Render(Board board)
    {
        ArgumentNullException.ThrowIfNull(board);
        return [Row(board, 1), Separator, Row(board, 4), Separator, Row(board, 7)];
    }

    private static string Row(Board board, int first) =>
        $" {Cell(board, first)} | {Cell(board, first + 1)} | {Cell(board, first + 2)}";

    private static string Cell(Board board, int cell) => board[cell] switch
    {
        Player.X => "X",
        Player.O => "O",
        _ => cell.ToString(CultureInfo.InvariantCulture),
    };
}
