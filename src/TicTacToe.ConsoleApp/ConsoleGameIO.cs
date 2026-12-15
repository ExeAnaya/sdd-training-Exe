using TicTacToe.Core.Session;

namespace TicTacToe.ConsoleApp;

/// <summary>Adaptador de <see cref="IGameIO"/> sobre la consola.</summary>
internal sealed class ConsoleGameIO : IGameIO
{
    public string? ReadLine() => Console.ReadLine();

    public void WriteLine(string line) => Console.WriteLine(line);
}
