using Microsoft.Extensions.Logging;

namespace TicTacToe.Core.Observability;

/// <summary>
/// Eventos de log de la sesión (contracts/observability.md, "Logs").
/// Ningún método recibe el texto ingresado por el usuario.
/// </summary>
public static partial class GameSessionLog
{
    [LoggerMessage(EventId = 1, EventName = "GameStarted", Level = LogLevel.Information,
        Message = "Partida {GameNumber} iniciada")]
    public static partial void GameStarted(this ILogger logger, int gameNumber);

    [LoggerMessage(EventId = 2, EventName = "MoveAccepted", Level = LogLevel.Information,
        Message = "Partida {GameNumber}: {Player} jugó en {Cell}")]
    public static partial void MoveAccepted(this ILogger logger, int gameNumber, string player, int cell);

    [LoggerMessage(EventId = 3, EventName = "MoveRejected", Level = LogLevel.Warning,
        Message = "Partida {GameNumber}: jugada de {Player} rechazada ({Reason})")]
    public static partial void MoveRejected(this ILogger logger, int gameNumber, string player, string reason);

    [LoggerMessage(EventId = 4, EventName = "GameFinished", Level = LogLevel.Information,
        Message = "Partida {GameNumber} terminada: {Result} en {MoveCount} jugadas")]
    public static partial void GameFinished(this ILogger logger, int gameNumber, string result, int moveCount);

    [LoggerMessage(EventId = 5, EventName = "GameAbandoned", Level = LogLevel.Warning,
        Message = "Partida {GameNumber} abandonada; jugadas aceptadas: {MoveCount}")]
    public static partial void GameAbandoned(this ILogger logger, int gameNumber, int moveCount);
}
