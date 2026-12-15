namespace TicTacToe.Tests.Support;

/// <summary>
/// Convierte un tablero en la notación de la spec (<c>"X X _ / O O _ / _ _ _"</c>) en la
/// secuencia de jugadas alternadas X, O, X… que lo produce, empezando por X.
/// </summary>
public static class BoardScript
{
    public static IReadOnlyList<string> MovesFor(string notation)
    {
        var cells = Parse(notation);
        var xCells = new List<int>();
        var oCells = new List<int>();
        for (var i = 0; i < cells.Length; i++)
        {
            if (cells[i] == 'X')
            {
                xCells.Add(i + 1);
            }
            else if (cells[i] == 'O')
            {
                oCells.Add(i + 1);
            }
        }

        if (xCells.Count != oCells.Count && xCells.Count != oCells.Count + 1)
        {
            throw new ArgumentException(
                $"Tablero inválido: {xCells.Count} X y {oCells.Count} O no son alcanzables empezando con X.",
                nameof(notation));
        }

        var moves = new List<string>();
        for (var i = 0; i < xCells.Count; i++)
        {
            moves.Add(xCells[i].ToString(System.Globalization.CultureInfo.InvariantCulture));
            if (i < oCells.Count)
            {
                moves.Add(oCells[i].ToString(System.Globalization.CultureInfo.InvariantCulture));
            }
        }

        return moves;
    }

    /// <summary>Las 9 casillas en orden de lectura: 'X', 'O' o '_'.</summary>
    public static char[] Parse(string notation)
    {
        ArgumentNullException.ThrowIfNull(notation);
        var tokens = notation
            .Split(['/', ' '], StringSplitOptions.RemoveEmptyEntries)
            .Select(t => t.Trim())
            .ToArray();
        if (tokens.Length != 9 || tokens.Any(t => t is not ("X" or "O" or "_")))
        {
            throw new ArgumentException($"Notación de tablero inválida: '{notation}'.", nameof(notation));
        }

        return tokens.Select(t => t[0]).ToArray();
    }
}
