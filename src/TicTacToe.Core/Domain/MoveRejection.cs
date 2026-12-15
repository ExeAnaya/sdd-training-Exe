namespace TicTacToe.Core.Domain;

/// <summary>Motivo por el que se rechaza una jugada.</summary>
public enum MoveRejection
{
    Occupied,
    OutOfRange,
    InvalidFormat,
}
