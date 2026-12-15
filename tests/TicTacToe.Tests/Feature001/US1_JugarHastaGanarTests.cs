using TicTacToe.Core.Domain;
using TicTacToe.Tests.Support;

using static TicTacToe.Tests.Support.Assertions;

namespace TicTacToe.Tests.Feature001;

/// <summary>US1 — Jugar una partida hasta que alguien gane.</summary>
public sealed class US1_JugarHastaGanarTests
{
    private const string Empty = "_ _ _ / _ _ _ / _ _ _";

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "US1-AS1")]
    public void NuevaPartida_MuestraTableroVacioYTurnoDeX()
    {
        using var host = new TestHost();

        host.Run();

        // FR-013: sin bienvenida, la primera salida es el tablero vacío.
        Assert.Equal([.. Board(Empty), "Turno de X"], host.Output.Take(6));
        Assert.Equal("1", Prop(SingleLog(host.Logs, GameStartedEvent), "GameNumber"));
        Assert.Equal(1, Total(host.GamesStarted));
    }

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "US1-AS2")]
    public void XJuegaEn5_MarcaLaCasillaYPasaElTurnoAO()
    {
        using var host = new TestHost("5");

        host.Run();

        ContainsSequence(host.Output, [.. Board("_ _ _ / _ X _ / _ _ _"), "Turno de O"]);
        var accepted = SingleLog(host.Logs, MoveAcceptedEvent);
        Assert.Equal("1", Prop(accepted, "GameNumber"));
        Assert.Equal("X", Prop(accepted, "Player"));
        Assert.Equal("5", Prop(accepted, "Cell"));
    }

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "US1-AS3")]
    public void OJuegaEn1_MarcaLaCasillaYPasaElTurnoAX()
    {
        using var host = new TestHost([.. BoardScript.MovesFor("_ _ _ / _ X _ / _ _ _"), "1"]);

        host.Run();

        ContainsSequence(host.Output, [.. Board("O _ _ / _ X _ / _ _ _"), "Turno de X"]);
        var accepted = LogsWithEvent(host.Logs, MoveAcceptedEvent);
        Assert.Equal(2, accepted.Count);
        Assert.Equal("O", Prop(accepted[1], "Player"));
        Assert.Equal("1", Prop(accepted[1], "Cell"));
    }

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "US1-AS4")]
    public void PideLaJugada_MuestraExactamenteTableroYTurno()
    {
        using var host = new TestHost(BoardScript.MovesFor("X _ _ / _ O _ / _ _ _"));

        host.Run();

        EndsWith(host.Output, " X | 2 | 3", "---+---+---", " 4 | O | 6", "---+---+---", " 7 | 8 | 9", "Turno de X");
    }

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "US1-AS5")]
    public void FilaSuperior_GanaX() => AssertWin("X X _ / O O _ / _ _ _", 3, Player.X);

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "US1-AS6")]
    public void FilaDelMedio_GanaO() => AssertWin("X _ X / O O _ / X _ _", 6, Player.O);

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "US1-AS7")]
    public void FilaInferior_GanaX() => AssertWin("O O _ / _ _ _ / X X _", 9, Player.X);

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "US1-AS8")]
    public void ColumnaIzquierda_GanaO() => AssertWin("O X X / O _ _ / _ X _", 7, Player.O);

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "US1-AS9")]
    public void ColumnaDelMedio_GanaX() => AssertWin("O X _ / _ X _ / O _ _", 8, Player.X);

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "US1-AS10")]
    public void ColumnaDerecha_GanaO() => AssertWin("X X O / X _ O / _ _ _", 9, Player.O);

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "US1-AS11")]
    public void DiagonalPrincipal_GanaX() => AssertWin("X O _ / _ X _ / O _ _", 9, Player.X);

    [Fact]
    [Trait("Feature", "001")]
    [Trait("Scenario", "US1-AS12")]
    public void DiagonalSecundaria_GanaO() => AssertWin("X X O / X O _ / _ _ _", 7, Player.O);

    /// <summary>
    /// Juega el tablero "Given", luego la jugada ganadora, y verifica salida, log, métrica y
    /// registro de auditoría (contracts/observability.md, "Esperado por escenario").
    /// </summary>
    private static void AssertWin(string given, int winningCell, Player winner)
    {
        var moves = BoardScript.MovesFor(given);
        using var host = new TestHost([.. moves, winningCell.ToString(System.Globalization.CultureInfo.InvariantCulture)]);
        var expectedMoves = moves.Count + 1;
        var result = winner == Player.X ? "x" : "o";

        host.Run();

        // Texto exacto de la spec, no la constante de producción.
        ContainsSequence(host.Output, [.. Board(WithMove(given, winningCell, winner)), winner == Player.X ? "Ganó X" : "Ganó O"]);
        Assert.DoesNotContain("Empate", host.Output);

        var finished = SingleLog(host.Logs, GameFinishedEvent);
        Assert.Equal("1", Prop(finished, "GameNumber"));
        Assert.Equal(result, Prop(finished, "Result"));
        Assert.Equal(expectedMoves.ToString(System.Globalization.CultureInfo.InvariantCulture), Prop(finished, "MoveCount"));

        Assert.Equal(1, Total(host.GamesFinished));
        Assert.Equal(1, TotalWithTag(host.GamesFinished, "result", result));

        var record = Assert.Single(host.ResultLog.Records);
        Assert.Equal(1, record.GameNumber);
        Assert.Equal(result, record.Result);
        Assert.Equal(winner, record.Winner);
        Assert.Equal(expectedMoves, record.MoveCount);
    }

    private static string WithMove(string notation, int cell, Player player)
    {
        var cells = BoardScript.Parse(notation);
        cells[cell - 1] = player == Player.X ? 'X' : 'O';
        return $"{cells[0]} {cells[1]} {cells[2]} / {cells[3]} {cells[4]} {cells[5]} / {cells[6]} {cells[7]} {cells[8]}";
    }
}
