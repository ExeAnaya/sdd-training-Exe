using TicTacToe.Core.Domain;
using TicTacToe.Tests.Support;

using static TicTacToe.Tests.Support.Assertions;

namespace TicTacToe.Tests.Feature001;

/// <summary>Casos borde EC1–EC13 de la feature 001.</summary>
public sealed class EdgeCaseTests
{
    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "EC2")]
    public void VictoriaEnLaNovenaJugada_AnunciaVictoriaYNoEmpate()
    {
        using var host = new TestHost([.. BoardScript.MovesFor("X O X / O X O / O X _"), "9"]);

        host.Run();

        ContainsSequence(host.Output, [.. Board("X O X / O X O / O X X"), "Ganó X"]);
        Assert.DoesNotContain("Empate", host.Output);
        var finished = SingleLog(host.Logs, GameFinishedEvent);
        Assert.Equal("x", Prop(finished, "Result"));
        Assert.Equal("9", Prop(finished, "MoveCount"));
        Assert.Equal(1, TotalWithTag(host.GamesFinished, "result", "x"));
        var record = Assert.Single(host.ResultLog.Records);
        Assert.Equal("x", record.Result);
        Assert.Equal(Player.X, record.Winner);
    }

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "EC5")]
    public void FinDeEntradaEnMedioDeLaPartida_TerminaSinErrorYPartidaAbandonada()
    {
        using var host = new TestHost("5", "1");

        host.Run();

        Assert.DoesNotContain("¡Hasta luego!", host.Output);
        var abandoned = SingleLog(host.Logs, GameAbandonedEvent);
        Assert.Equal("1", Prop(abandoned, "GameNumber"));
        Assert.Equal("2", Prop(abandoned, "MoveCount"));
        Assert.Empty(LogsWithEvent(host.Logs, GameFinishedEvent));
        Assert.Empty(host.ResultLog.Records);
    }

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "EC9")]
    public void FinDeEntradaSinJugadas_PartidaAbandonadaConCeroJugadas()
    {
        using var host = new TestHost();

        host.Run();

        Assert.DoesNotContain("¡Hasta luego!", host.Output);
        var abandoned = SingleLog(host.Logs, GameAbandonedEvent);
        Assert.Equal("0", Prop(abandoned, "MoveCount"));
        Assert.Empty(host.ResultLog.Records);
    }

    [Theory]
    [Trait("Feature", "001")]
    [Trait("Scenario", "EC1")]
    [InlineData("a")]
    [InlineData("")]
    [InlineData("5x")]
    public void EntradaNoNumericaOVacia_SeRechazaComoFormatoInvalido(string input) =>
        AssertRejected(input, "invalid_format");

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "EC6")]
    public void NumeroNegativo_SeRechazaComoFueraDeRango() =>
        AssertRejected("-3", "out_of_range");

    [Theory]
    [Trait("Feature", "001")]
    [Trait("Scenario", "EC7")]
    [InlineData("2.5")]
    [InlineData("2,5")]
    public void NumeroDecimal_SeRechazaComoFormatoInvalido(string input) =>
        AssertRejected(input, "invalid_format");

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "EC12")]
    public void EnteroEnorme_SeRechazaComoFueraDeRango() =>
        AssertRejected("99999999999", "out_of_range");

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "EC3")]
    public void EspaciosAlrededor_SeAceptaComoCasilla5() => AssertAcceptedAsCell5(" 5 ");

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "EC10")]
    public void SignoMas_SeAceptaComoCasilla5() => AssertAcceptedAsCell5("+5");

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "EC11")]
    public void CerosALaIzquierda_SeAceptaComoCasilla5() => AssertAcceptedAsCell5("05");

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "EC13")]
    public void TabulacionesAlrededor_SeAceptaComoCasilla5() => AssertAcceptedAsCell5("\t5\t");

    [Theory]
    [Trait("Feature", "001")]
    [Trait("Scenario", "EC4")]
    [InlineData("si", " S ")]
    [InlineData("", "S")]
    public void RespuestaInvalidaYLuegoS_RepiteLaPreguntaYEmpiezaOtra(string invalid, string yes)
    {
        using var host = new TestHost([.. XWinsInFive, invalid, yes]);

        host.Run();

        ContainsSequence(host.Output, ["¿Jugar otra partida? (s/n)", "¿Jugar otra partida? (s/n)", .. Board("_ _ _ / _ _ _ / _ _ _")]);
        Assert.Equal(2, Count(host.Output, "¿Jugar otra partida? (s/n)"));
        Assert.Equal(2, Total(host.GamesStarted));
    }

    [Theory]
    [Trait("Feature", "001")]
    [Trait("Scenario", "EC4")]
    [InlineData("x", " N ")]
    [InlineData("nop", "N")]
    public void RespuestaInvalidaYLuegoN_RepiteLaPreguntaYSeDespide(string invalid, string no)
    {
        using var host = new TestHost([.. XWinsInFive, invalid, no]);

        host.Run();

        EndsWith(host.Output, "¿Jugar otra partida? (s/n)", "¿Jugar otra partida? (s/n)", "¡Hasta luego!");
        Assert.Equal(1, Total(host.GamesStarted));
        Assert.Single(host.ResultLog.Records);
    }

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "EC8")]
    public void FinDeEntradaEnLaPreguntaDeJugarOtra_TerminaSinDespedidaYConservaElRegistro()
    {
        using var host = new TestHost(XWinsInFive);

        host.Run();

        EndsWith(host.Output, "Ganó X", "¿Jugar otra partida? (s/n)");
        Assert.DoesNotContain("¡Hasta luego!", host.Output);
        Assert.Empty(LogsWithEvent(host.Logs, GameAbandonedEvent));
        var record = Assert.Single(host.ResultLog.Records);
        Assert.Equal(1, record.GameNumber);
        Assert.Equal("x", record.Result);
    }

    /// <summary>Partida que termina con "Ganó X" en la quinta jugada.</summary>
    private static readonly string[] XWinsInFive = [.. BoardScript.MovesFor("X X _ / O O _ / _ _ _"), "3"];

    /// <summary>Rechazo en el primer turno: mensaje, tablero sin cambios, mismo turno, log y métrica con el motivo.</summary>
    private static void AssertRejected(string input, string reason)
    {
        using var host = new TestHost(input);

        host.Run();

        ContainsSequence(host.Output, ["La casilla debe ser un número del 1 al 9.", .. Board("_ _ _ / _ _ _ / _ _ _"), "Turno de X"]);
        Assert.Equal(reason, Prop(SingleLog(host.Logs, MoveRejectedEvent), "Reason"));
        if (input.Length > 0)
        {
            NoLogContains(host.Logs, input);
        }

        Assert.Equal(1, TotalWithTag(host.MovesRejected, "reason", reason));
        Assert.Empty(LogsWithEvent(host.Logs, MoveAcceptedEvent));
    }

    /// <summary>La entrada se acepta como la casilla 5: X queda en el centro y pasa el turno a O.</summary>
    private static void AssertAcceptedAsCell5(string input)
    {
        using var host = new TestHost(input);

        host.Run();

        ContainsSequence(host.Output, [.. Board("_ _ _ / _ X _ / _ _ _"), "Turno de O"]);
        Assert.Equal("5", Prop(SingleLog(host.Logs, MoveAcceptedEvent), "Cell"));
        Assert.Empty(LogsWithEvent(host.Logs, MoveRejectedEvent));
        Assert.Equal(0, Total(host.MovesRejected));
    }
}
