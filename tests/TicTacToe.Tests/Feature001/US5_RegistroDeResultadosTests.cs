using TicTacToe.Core.Domain;
using TicTacToe.Tests.Support;

using static TicTacToe.Tests.Support.Assertions;

namespace TicTacToe.Tests.Feature001;

/// <summary>US5 — Registrar el resultado de cada partida.</summary>
public sealed class US5_RegistroDeResultadosTests
{
    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "US5-AS1")]
    public void Victoria_GuardaRegistroConGanadorJugadasYFechaUtc()
    {
        using var host = new TestHost([.. BoardScript.MovesFor("X X _ / O O _ / _ _ _"), "3"]);

        host.Run();

        var record = Assert.Single(host.ResultLog.Records);
        Assert.Equal(1, record.GameNumber);
        Assert.Equal("x", record.Result);
        Assert.Equal(Player.X, record.Winner);
        Assert.Equal(5, record.MoveCount);
        Assert.Equal(TestHost.StartTime, record.FinishedAt);
        Assert.Equal(TimeSpan.Zero, record.FinishedAt.Offset);
        Assert.Equal("x", Prop(SingleLog(host.Logs, GameFinishedEvent), "Result"));
        Assert.Equal(1, TotalWithTag(host.GamesFinished, "result", "x"));
    }

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "US5-AS2")]
    public void Empate_GuardaRegistroSinGanadorConNueveJugadas()
    {
        using var host = new TestHost([.. BoardScript.MovesFor("X O X / X O O / O X _"), "9"]);

        host.Run();

        var record = Assert.Single(host.ResultLog.Records);
        Assert.Equal("draw", record.Result);
        Assert.Null(record.Winner);
        Assert.Equal(9, record.MoveCount);
        Assert.Equal(TestHost.StartTime, record.FinishedAt);
        Assert.Equal(TimeSpan.Zero, record.FinishedAt.Offset);
        Assert.Equal(1, TotalWithTag(host.GamesFinished, "result", "draw"));
    }

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "US5-AS3")]
    public void DosPartidas_GuardanDosRegistrosEnOrden()
    {
        string[] xWins = [.. BoardScript.MovesFor("X X _ / O O _ / _ _ _"), "3"];
        string[] draw = [.. BoardScript.MovesFor("X O X / X O O / O X _"), "9"];
        using var host = new TestHost([.. xWins, "s", .. draw, "n"]);
        host.Time.AutoAdvanceAmount = TimeSpan.FromMinutes(1);

        host.Run();

        Assert.Collection(
            host.ResultLog.Records,
            first =>
            {
                Assert.Equal(1, first.GameNumber);
                Assert.Equal("x", first.Result);
                Assert.Equal(TestHost.StartTime, first.FinishedAt);
            },
            second =>
            {
                Assert.Equal(2, second.GameNumber);
                Assert.Equal("draw", second.Result);
                Assert.Equal(TestHost.StartTime.AddMinutes(1), second.FinishedAt);
            });
        Assert.Equal(2, LogsWithEvent(host.Logs, GameFinishedEvent).Count);
        Assert.Equal(2, Total(host.GamesFinished));
    }
}
