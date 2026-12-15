using Microsoft.Extensions.Logging;

using TicTacToe.Core.Domain;
using TicTacToe.Core.Input;
using TicTacToe.Core.Observability;

namespace TicTacToe.Core.Session;

/// <summary>
/// Bucle de la sesión de juego (contracts/console-protocol.md, "Secuencia").
/// </summary>
public sealed class GameSession
{
    private readonly IGameIO _io;
    private readonly ILogger<GameSession> _logger;
    private readonly GameMetrics _metrics;
    private readonly InMemoryGameResultLog _resultLog;
    private readonly TimeProvider _time;
    private int _gameNumber;

    public GameSession(
        IGameIO io,
        ILogger<GameSession> logger,
        GameMetrics metrics,
        InMemoryGameResultLog resultLog,
        TimeProvider time)
    {
        _io = io ?? throw new ArgumentNullException(nameof(io));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _metrics = metrics ?? throw new ArgumentNullException(nameof(metrics));
        _resultLog = resultLog ?? throw new ArgumentNullException(nameof(resultLog));
        _time = time ?? throw new ArgumentNullException(nameof(time));
    }

    /// <summary>
    /// Ejecuta la sesión: juega partidas mientras se responda "s" a la pregunta de jugar otra.
    /// Termina con "¡Hasta luego!" ante "n", o sin despedida si la entrada se cierra.
    /// </summary>
    public void Run()
    {
        while (PlayGame())
        {
            switch (AskPlayAgain())
            {
                case true:
                    continue;
                case false:
                    _io.WriteLine(Messages.Goodbye);
                    return;
                case null:
                    return;
            }
        }
    }

    /// <summary>
    /// Pregunta si se juega otra hasta obtener "s" o "n" (sin distinguir mayúsculas y con
    /// espacios recortados). Devuelve <c>null</c> si la entrada se cierra (EC8).
    /// </summary>
    private bool? AskPlayAgain()
    {
        while (true)
        {
            _io.WriteLine(Messages.PlayAgain);
            var answer = _io.ReadLine()?.Trim();
            if (answer is null)
            {
                return null;
            }

            if (answer.Equals("s", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (answer.Equals("n", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }
    }

    /// <summary>Juega una partida; devuelve <c>false</c> si la entrada se cerró antes del final.</summary>
    private bool PlayGame()
    {
        var gameNumber = ++_gameNumber;
        _logger.GameStarted(gameNumber);
        _metrics.GameStarted();

        var game = Game.New();
        while (true)
        {
            WriteBoard(game.Board);
            _io.WriteLine(Messages.Turn(game.CurrentPlayer));

            var line = _io.ReadLine();
            if (line is null)
            {
                _logger.GameAbandoned(gameNumber, game.MoveCount);
                return false;
            }

            var input = CellInputParser.Parse(line);
            if (input.Cell is not int cell)
            {
                Reject(gameNumber, game, input.Rejection ?? MoveRejection.InvalidFormat, cell: null);
                continue;
            }

            var result = game.Play(cell);
            if (result.Rejection is MoveRejection rejection)
            {
                Reject(gameNumber, game, rejection, cell);
                continue;
            }

            _logger.MoveAccepted(gameNumber, ObservabilityValues.PlayerValue(game.CurrentPlayer), cell);
            game = result.Game;

            if (game.Status != GameStatus.InProgress)
            {
                Finish(gameNumber, game);
                return true;
            }
        }
    }

    /// <summary>
    /// Muestra el mensaje del rechazo y registra log y métrica solo con el motivo (nunca con el texto
    /// ingresado). El tablero y el turno se vuelven a mostrar en la siguiente vuelta del bucle.
    /// </summary>
    private void Reject(int gameNumber, Game game, MoveRejection rejection, int? cell)
    {
        _io.WriteLine(rejection == MoveRejection.Occupied && cell is int occupied
            ? Messages.Occupied(occupied)
            : Messages.InvalidCell);

        var reason = ObservabilityValues.Reason(rejection);
        _logger.MoveRejected(gameNumber, ObservabilityValues.PlayerValue(game.CurrentPlayer), reason);
        _metrics.MoveRejected(reason);
    }

    private void Finish(int gameNumber, Game game)
    {
        WriteBoard(game.Board);

        Player? winner = game.Status switch
        {
            GameStatus.XWon => Player.X,
            GameStatus.OWon => Player.O,
            _ => null,
        };
        if (winner is Player player)
        {
            _io.WriteLine(Messages.Win(player));
        }
        else
        {
            _io.WriteLine(Messages.Draw);
        }

        var result = ObservabilityValues.Result(game.Status);
        _logger.GameFinished(gameNumber, result, game.MoveCount);
        _metrics.GameFinished(result);
        _resultLog.Add(new GameResultRecord(gameNumber, result, winner, game.MoveCount, _time.GetUtcNow()));
    }

    private void WriteBoard(Board board)
    {
        foreach (var line in BoardRenderer.Render(board))
        {
            _io.WriteLine(line);
        }
    }
}
