using TicTacToe.Core.Domain;

namespace TicTacToe.Core.Input;

/// <summary>Resultado de interpretar la entrada: una casilla o un motivo de rechazo.</summary>
public sealed record CellInput(int? Cell, MoveRejection? Rejection)
{
    public static CellInput Valid(int cell) => new(cell, null);

    public static CellInput Rejected(MoveRejection rejection) => new(null, rejection);
}

/// <summary>
/// Interpreta el texto ingresado como casilla (FR-008; research.md R3). Función pura, sin estado.
/// Un entero es <c>^[+-]?[0-9]+$</c> con dígitos ASCII, después de recortar espacios y tabulaciones.
/// El rango se compara por la forma del número, sin convertirlo a <see cref="int"/>, así que no
/// depende de la configuración regional ni desborda con enteros enormes.
/// </summary>
public static class CellInputParser
{
    public static CellInput Parse(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var text = input.Trim().AsSpan();
        var negative = false;
        if (text.Length > 0 && text[0] is '+' or '-')
        {
            negative = text[0] == '-';
            text = text[1..];
        }

        if (text.IsEmpty || text.ContainsAnyExceptInRange('0', '9'))
        {
            return CellInput.Rejected(MoveRejection.InvalidFormat);
        }

        var significant = text.TrimStart('0');
        return !negative && significant.Length == 1 && significant[0] != '0'
            ? CellInput.Valid(significant[0] - '0')
            : CellInput.Rejected(MoveRejection.OutOfRange);
    }
}
