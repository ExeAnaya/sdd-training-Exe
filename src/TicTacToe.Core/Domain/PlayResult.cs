namespace TicTacToe.Core.Domain;

/// <summary>
/// Resultado de una jugada: aceptada (<see cref="Rejection"/> es <c>null</c> y <see cref="Game"/>
/// es la partida nueva) o rechazada (<see cref="Game"/> es la misma instancia recibida).
/// </summary>
public sealed record PlayResult(Game Game, MoveRejection? Rejection)
{
    public bool IsAccepted => Rejection is null;

    public static PlayResult Accepted(Game game) => new(game, null);

    public static PlayResult Rejected(Game game, MoveRejection rejection) => new(game, rejection);
}
