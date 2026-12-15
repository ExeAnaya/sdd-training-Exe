namespace TicTacToe.Core.Domain;

/// <summary>Jugador de una partida: X u O.</summary>
public enum Player
{
    X,
    O,
}

/// <summary>Operaciones sobre <see cref="Player"/>.</summary>
public static class PlayerExtensions
{
    /// <summary>Devuelve el otro jugador (X ↔ O).</summary>
    public static Player Other(this Player player) => player == Player.X ? Player.O : Player.X;
}
