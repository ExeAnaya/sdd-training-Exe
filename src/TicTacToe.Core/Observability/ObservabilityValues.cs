using TicTacToe.Core.Domain;

namespace TicTacToe.Core.Observability;

/// <summary>
/// Valores exactos que la spec fija para logs, métricas y auditoría.
/// Clase sin estado: solo constantes y funciones puras.
/// </summary>
public static class ObservabilityValues
{
    public const string ResultX = "x";
    public const string ResultO = "o";
    public const string ResultDraw = "draw";

    public const string ReasonOccupied = "occupied";
    public const string ReasonOutOfRange = "out_of_range";
    public const string ReasonInvalidFormat = "invalid_format";

    /// <summary>Resultado de una partida terminada: <c>x</c>, <c>o</c> o <c>draw</c>.</summary>
    public static string Result(GameStatus status) => status switch
    {
        GameStatus.XWon => ResultX,
        GameStatus.OWon => ResultO,
        GameStatus.Draw => ResultDraw,
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "La partida no terminó."),
    };

    /// <summary>Motivo de rechazo: <c>occupied</c>, <c>out_of_range</c> o <c>invalid_format</c>.</summary>
    public static string Reason(MoveRejection rejection) => rejection switch
    {
        MoveRejection.Occupied => ReasonOccupied,
        MoveRejection.OutOfRange => ReasonOutOfRange,
        MoveRejection.InvalidFormat => ReasonInvalidFormat,
        _ => throw new ArgumentOutOfRangeException(nameof(rejection), rejection, "Motivo desconocido."),
    };

    /// <summary>Jugador: <c>X</c> u <c>O</c>.</summary>
    public static string PlayerValue(Player player) => player == Player.X ? "X" : "O";
}
