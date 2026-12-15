using TicTacToe.Core.Domain;

namespace TicTacToe.Core.Session;

/// <summary>Textos exactos de la pantalla (contracts/console-protocol.md).</summary>
public static class Messages
{
    public const string InvalidCell = "La casilla debe ser un número del 1 al 9.";
    public const string Draw = "Empate";
    public const string PlayAgain = "¿Jugar otra partida? (s/n)";
    public const string Goodbye = "¡Hasta luego!";

    public static string Turn(Player player) => $"Turno de {Name(player)}";

    public static string Win(Player player) => $"Ganó {Name(player)}";

    public static string Occupied(int cell) => $"La casilla {cell} ya está ocupada. Elegí otra.";

    private static string Name(Player player) => player == Player.X ? "X" : "O";
}
