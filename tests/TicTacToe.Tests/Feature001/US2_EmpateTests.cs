using TicTacToe.Tests.Support;

using static TicTacToe.Tests.Support.Assertions;

namespace TicTacToe.Tests.Feature001;

/// <summary>US2 — Terminar en empate.</summary>
public sealed class US2_EmpateTests
{
    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "US2-AS1")]
    public void NovenaJugadaSinLinea_AnunciaEmpate()
    {
        using var host = new TestHost([.. BoardScript.MovesFor("X O X / X O O / O X _"), "9"]);

        host.Run();

        ContainsSequence(host.Output, [.. Board("X O X / X O O / O X X"), "Empate"]);
        var finished = SingleLog(host.Logs, GameFinishedEvent);
        Assert.Equal("draw", Prop(finished, "Result"));
        Assert.Equal("9", Prop(finished, "MoveCount"));
        Assert.Equal(1, TotalWithTag(host.GamesFinished, "result", "draw"));
        var record = Assert.Single(host.ResultLog.Records);
        Assert.Equal("draw", record.Result);
        Assert.Null(record.Winner);
        Assert.Equal(9, record.MoveCount);
    }
}
