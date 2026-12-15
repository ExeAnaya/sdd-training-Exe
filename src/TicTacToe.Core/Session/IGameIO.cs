namespace TicTacToe.Core.Session;

/// <summary>Puerto de entrada/salida del juego, de a una línea por vez.</summary>
public interface IGameIO
{
    /// <summary>Lee una línea; devuelve <c>null</c> cuando se cerró la entrada.</summary>
    string? ReadLine();

    /// <summary>Escribe una línea de salida.</summary>
    void WriteLine(string line);
}
