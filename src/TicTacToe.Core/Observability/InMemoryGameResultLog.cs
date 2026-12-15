namespace TicTacToe.Core.Observability;

/// <summary>
/// Almacén de auditoría en memoria durante la sesión. Su mutabilidad está justificada:
/// es el registro de la sesión (spec, Clarifications).
/// </summary>
public sealed class InMemoryGameResultLog
{
    private readonly List<GameResultRecord> _records = [];

    /// <summary>Registros en orden de inserción.</summary>
    public IReadOnlyList<GameResultRecord> Records => _records.AsReadOnly();

    public void Add(GameResultRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        _records.Add(record);
    }
}
