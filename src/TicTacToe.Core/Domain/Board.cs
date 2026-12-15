using System.Collections.Immutable;

namespace TicTacToe.Core.Domain;

/// <summary>Tablero inmutable de 3x3; casillas 1–9 en orden de lectura (data-model.md).</summary>
public sealed record Board
{
    private const int Size = 9;

    /// <summary>Las 8 líneas ganadoras: 3 filas, 3 columnas y 2 diagonales.</summary>
    private static readonly ImmutableArray<(int A, int B, int C)> Lines =
    [
        (1, 2, 3), (4, 5, 6), (7, 8, 9),
        (1, 4, 7), (2, 5, 8), (3, 6, 9),
        (1, 5, 9), (3, 5, 7),
    ];

    private Board(ImmutableArray<Player?> cells)
    {
        Cells = cells;
    }

    /// <summary>Tablero con las 9 casillas vacías.</summary>
    public static Board Empty { get; } = new(ImmutableArray.CreateRange(Enumerable.Repeat<Player?>(null, Size)));

    /// <summary>Las 9 casillas; <c>null</c> es una casilla vacía.</summary>
    public ImmutableArray<Player?> Cells { get; }

    /// <summary>Contenido de la casilla 1–9.</summary>
    public Player? this[int cell] => Cells[Index(cell)];

    /// <summary>El jugador que ocupa por completo alguna línea, o <c>null</c>.</summary>
    public Player? Winner
    {
        get
        {
            foreach (var (a, b, c) in Lines)
            {
                if (this[a] is Player player && this[b] == player && this[c] == player)
                {
                    return player;
                }
            }

            return null;
        }
    }

    /// <summary><c>true</c> si las 9 casillas están ocupadas.</summary>
    public bool IsFull => Cells.All(cell => cell is not null);

    /// <summary>Nuevo tablero con la casilla marcada por el jugador.</summary>
    public Board With(int cell, Player player) => new(Cells.SetItem(Index(cell), player));

    private static int Index(int cell) =>
        cell is >= 1 and <= Size
            ? cell - 1
            : throw new ArgumentOutOfRangeException(nameof(cell), cell, "La casilla debe estar entre 1 y 9.");
}
