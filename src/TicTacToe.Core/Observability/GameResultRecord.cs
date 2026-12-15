using TicTacToe.Core.Domain;

namespace TicTacToe.Core.Observability;

/// <summary>Registro de auditoría de una partida terminada (data-model.md).</summary>
/// <param name="GameNumber">Número de partida en la sesión, desde 1.</param>
/// <param name="Result">Valor exacto: <c>x</c>, <c>o</c> o <c>draw</c>.</param>
/// <param name="Winner">X, O o <c>null</c> si fue empate.</param>
/// <param name="MoveCount">Jugadas aceptadas.</param>
/// <param name="FinishedAt">Fecha y hora de finalización, en UTC (offset cero).</param>
public sealed record GameResultRecord(int GameNumber, string Result, Player? Winner, int MoveCount, DateTimeOffset FinishedAt);
