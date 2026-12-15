using System.Diagnostics.Metrics;

namespace TicTacToe.Core.Observability;

/// <summary>Métricas del juego (contracts/observability.md, "Métricas").</summary>
public sealed class GameMetrics
{
    public const string MeterName = "TicTacToe";
    public const string GamesStartedName = "tictactoe.games.started";
    public const string GamesFinishedName = "tictactoe.games.finished";
    public const string MovesRejectedName = "tictactoe.moves.rejected";
    public const string ResultTag = "result";
    public const string ReasonTag = "reason";

    private readonly Counter<long> _gamesStarted;
    private readonly Counter<long> _gamesFinished;
    private readonly Counter<long> _movesRejected;

    public GameMetrics(IMeterFactory meterFactory)
    {
        ArgumentNullException.ThrowIfNull(meterFactory);
        var meter = meterFactory.Create(MeterName);
        _gamesStarted = meter.CreateCounter<long>(GamesStartedName, "{game}", "Partidas iniciadas");
        _gamesFinished = meter.CreateCounter<long>(GamesFinishedName, "{game}", "Partidas terminadas");
        _movesRejected = meter.CreateCounter<long>(MovesRejectedName, "{move}", "Jugadas rechazadas");
    }

    public void GameStarted() => _gamesStarted.Add(1);

    public void GameFinished(string result) =>
        _gamesFinished.Add(1, new KeyValuePair<string, object?>(ResultTag, result));

    public void MoveRejected(string reason) =>
        _movesRejected.Add(1, new KeyValuePair<string, object?>(ReasonTag, reason));
}
