using TicTacToe.Core.Session;

namespace TicTacToe.Tests.Support;

/// <summary>
/// E/S guionada: devuelve las líneas de entrada en orden y luego <c>null</c> (fin de entrada);
/// captura todas las líneas de salida.
/// </summary>
public sealed class ScriptedGameIO : IGameIO
{
    private readonly Queue<string> _input;
    private readonly List<string> _output = [];

    public ScriptedGameIO(IEnumerable<string> input)
    {
        _input = new Queue<string>(input);
    }

    public IReadOnlyList<string> Output => _output;

    public string? ReadLine() => _input.TryDequeue(out var line) ? line : null;

    public void WriteLine(string line) => _output.Add(line);
}
