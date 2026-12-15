using TicTacToe.Core.Domain;
using TicTacToe.Tests.Support;

using static TicTacToe.Tests.Support.Assertions;

namespace TicTacToe.Tests.Feature001;

/// <summary>US4 — Jugar otra partida.</summary>
public sealed class US4_JugarOtraPartidaTests
{
    /// <summary>Partida que termina con "Ganó X" en la quinta jugada (X hace la última jugada).</summary>
    private static readonly string[] XWins = [.. BoardScript.MovesFor("X X _ / O O _ / _ _ _"), "3"];

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "US4-AS1")]
    public void ResponderS_EmpiezaUnaPartidaNuevaConTableroVacio()
    {
        using var host = new TestHost([.. XWins, "s"]);

        host.Run();

        ContainsInOrder(
            host.Output,
            ["Ganó X", "¿Jugar otra partida? (s/n)"],
            [.. Board("_ _ _ / _ _ _ / _ _ _"), "Turno de X"]);
        var started = LogsWithEvent(host.Logs, GameStartedEvent);
        Assert.Equal(2, started.Count);
        Assert.Equal("2", Prop(started[1], "GameNumber"));
        Assert.Equal(2, Total(host.GamesStarted));
    }

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "US4-AS2")]
    public void ResponderN_SeDespideYTermina()
    {
        using var host = new TestHost([.. XWins, "n"]);

        host.Run();

        EndsWith(host.Output, "¿Jugar otra partida? (s/n)", "¡Hasta luego!");
        Assert.Single(LogsWithEvent(host.Logs, GameStartedEvent));
        Assert.Equal(1, Total(host.GamesStarted));
        Assert.Empty(LogsWithEvent(host.Logs, GameAbandonedEvent));
    }

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "US4-AS3")]
    public void SegundaPartidaDespuesDeGanarX_EmpiezaConTurnoDeX()
    {
        using var host = new TestHost([.. XWins, "s", "5", "n"]);

        host.Run();

        ContainsInOrder(
            host.Output,
            ["Ganó X", "¿Jugar otra partida? (s/n)"],
            [.. Board("_ _ _ / _ _ _ / _ _ _"), "Turno de X"],
            [.. Board("_ _ _ / _ X _ / _ _ _"), "Turno de O"]);
        var accepted = LogsWithEvent(host.Logs, MoveAcceptedEvent);
        Assert.Equal("2", Prop(accepted[^1], "GameNumber"));
        Assert.Equal("X", Prop(accepted[^1], "Player"));
        Assert.Equal(2, Total(host.GamesStarted));
    }
}
