using TicTacToe.Core.Domain;
using TicTacToe.Tests.Support;

using static TicTacToe.Tests.Support.Assertions;

namespace TicTacToe.Tests.Feature001;

/// <summary>US3 — Rechazar jugadas inválidas.</summary>
public sealed class US3_JugadasInvalidasTests
{
    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "US3-AS1")]
    public void CasillaOcupada_SeRechazaYElTurnoNoCambia()
    {
        using var host = new TestHost("5", "5");

        host.Run();

        ContainsSequence(host.Output, ["La casilla 5 ya está ocupada. Elegí otra.", .. Board("_ _ _ / _ X _ / _ _ _"), "Turno de O"]);
        var rejected = SingleLog(host.Logs, MoveRejectedEvent);
        Assert.Equal("occupied", Prop(rejected, "Reason"));
        Assert.Equal("O", Prop(rejected, "Player"));
        Assert.Equal(1, TotalWithTag(host.MovesRejected, "reason", "occupied"));
        Assert.Single(LogsWithEvent(host.Logs, MoveAcceptedEvent));
    }

    [Theory]
    [Trait("Feature", "001")]
    [Trait("Scenario", "US3-AS2")]
    [InlineData("0")]
    [InlineData("10")]
    public void CasillaFueraDelTablero_SeRechazaYElTurnoNoCambia(string input)
    {
        using var host = new TestHost(input);

        host.Run();

        ContainsSequence(host.Output, ["La casilla debe ser un número del 1 al 9.", .. Board("_ _ _ / _ _ _ / _ _ _"), "Turno de X"]);
        var rejected = SingleLog(host.Logs, MoveRejectedEvent);
        Assert.Equal("out_of_range", Prop(rejected, "Reason"));
        NoLogContains(host.Logs, input);
        Assert.Equal(1, TotalWithTag(host.MovesRejected, "reason", "out_of_range"));
        Assert.Empty(LogsWithEvent(host.Logs, MoveAcceptedEvent));
    }

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "US3-AS3")]
    public void RechazoSeguidoDeJugadaValida_LaJugadaSeAceptaYElRechazoNoCuenta()
    {
        using var host = new TestHost("5", "5", "1");

        host.Run();

        ContainsInOrder(
            host.Output,
            ["La casilla 5 ya está ocupada. Elegí otra.", .. Board("_ _ _ / _ X _ / _ _ _"), "Turno de O"],
            [.. Board("O _ _ / _ X _ / _ _ _"), "Turno de X"]);
        Assert.Equal("occupied", Prop(SingleLog(host.Logs, MoveRejectedEvent), "Reason"));
        Assert.Equal(1, Total(host.MovesRejected));
        Assert.Equal(2, LogsWithEvent(host.Logs, MoveAcceptedEvent).Count);
        Assert.Equal("2", Prop(SingleLog(host.Logs, GameAbandonedEvent), "MoveCount"));
    }
}
