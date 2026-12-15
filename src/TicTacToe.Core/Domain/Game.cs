namespace TicTacToe.Core.Domain;

/// <summary>Una partida inmutable (data-model.md).</summary>
public sealed record Game
{
    private Game(Board board, Player currentPlayer, GameStatus status, int moveCount)
    {
        Board = board;
        CurrentPlayer = currentPlayer;
        Status = status;
        MoveCount = moveCount;
    }

    public Board Board { get; private init; }

    /// <summary>Jugador en turno; al terminar la partida queda el que hizo la última jugada.</summary>
    public Player CurrentPlayer { get; private init; }

    public GameStatus Status { get; private init; }

    /// <summary>Cantidad de jugadas aceptadas.</summary>
    public int MoveCount { get; private init; }

    /// <summary>Partida nueva: tablero vacío y turno de X.</summary>
    public static Game New() => new(Board.Empty, Player.X, GameStatus.InProgress, 0);

    /// <summary>Juega la casilla para el jugador en turno.</summary>
    public PlayResult Play(int cell)
    {
        if (Status != GameStatus.InProgress)
        {
            throw new InvalidOperationException("La partida ya terminó.");
        }

        if (cell is < 1 or > 9)
        {
            return PlayResult.Rejected(this, MoveRejection.OutOfRange);
        }

        if (Board[cell] is not null)
        {
            return PlayResult.Rejected(this, MoveRejection.Occupied);
        }

        var board = Board.With(cell, CurrentPlayer);
        var moveCount = MoveCount + 1;

        if (board.Winner is Player winner)
        {
            var status = winner == Player.X ? GameStatus.XWon : GameStatus.OWon;
            return PlayResult.Accepted(this with { Board = board, MoveCount = moveCount, Status = status });
        }

        // FR-007: la victoria se evalúa antes que el empate (EC2).
        if (board.IsFull)
        {
            return PlayResult.Accepted(this with { Board = board, MoveCount = moveCount, Status = GameStatus.Draw });
        }

        return PlayResult.Accepted(this with { Board = board, MoveCount = moveCount, CurrentPlayer = CurrentPlayer.Other() });
    }
}
