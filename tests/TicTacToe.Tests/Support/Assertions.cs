using Microsoft.Extensions.Diagnostics.Metrics.Testing;
using Microsoft.Extensions.Logging.Testing;

namespace TicTacToe.Tests.Support;

/// <summary>Helpers de aserción compartidos por los tests de aceptación.</summary>
public static class Assertions
{
    public const int GameStartedEvent = 1;
    public const int MoveAcceptedEvent = 2;
    public const int MoveRejectedEvent = 3;
    public const int GameFinishedEvent = 4;
    public const int GameAbandonedEvent = 5;

    /// <summary>Las 5 líneas del tablero esperado para la notación de la spec.</summary>
    public static string[] Board(string notation)
    {
        var cells = BoardScript.Parse(notation);
        string Cell(int i) => cells[i] == '_' ? (i + 1).ToString(System.Globalization.CultureInfo.InvariantCulture) : cells[i].ToString();
        string Row(int r) => $" {Cell(r * 3)} | {Cell((r * 3) + 1)} | {Cell((r * 3) + 2)}";
        const string separator = "---+---+---";
        return [Row(0), separator, Row(1), separator, Row(2)];
    }

    /// <summary>Verifica que <paramref name="expected"/> aparece como bloque contiguo en la salida.</summary>
    public static void ContainsSequence(IReadOnlyList<string> output, params string[] expected)
    {
        Assert.True(IndexOfSequence(output, expected, 0) >= 0, Describe("No se encontró la secuencia", expected, output));
    }

    /// <summary>Verifica que <paramref name="expected"/> es el final exacto de la salida.</summary>
    public static void EndsWith(IReadOnlyList<string> output, params string[] expected)
    {
        var start = output.Count - expected.Length;
        Assert.True(start >= 0 && IndexOfSequence(output, expected, start) == start, Describe("La salida no termina con", expected, output));
    }

    /// <summary>Verifica que los bloques aparecen en ese orden (sin solaparse).</summary>
    public static void ContainsInOrder(IReadOnlyList<string> output, params string[][] blocks)
    {
        var from = 0;
        foreach (var block in blocks)
        {
            var index = IndexOfSequence(output, block, from);
            Assert.True(index >= 0, Describe("No se encontró en orden la secuencia", block, output));
            from = index + block.Length;
        }
    }

    public static int Count(IReadOnlyList<string> output, string line) => output.Count(l => l == line);

    public static IReadOnlyList<FakeLogRecord> LogsWithEvent(FakeLogCollector logs, int eventId) =>
        logs.GetSnapshot().Where(r => r.Id.Id == eventId).ToList();

    public static FakeLogRecord SingleLog(FakeLogCollector logs, int eventId)
    {
        var records = LogsWithEvent(logs, eventId);
        Assert.True(records.Count == 1, $"Se esperaba 1 log con EventId {eventId} y hubo {records.Count}.");
        return records[0];
    }

    public static string? Prop(FakeLogRecord record, string name) => record.GetStructuredStateValue(name);

    /// <summary>Propiedades que los logs pueden tener según contracts/observability.md.</summary>
    private static readonly HashSet<string> AllowedLogProperties =
        ["{OriginalFormat}", "GameNumber", "Player", "Cell", "Reason", "Result", "MoveCount"];

    /// <summary>Propiedades que son contadores del juego, no texto que venga del jugador.</summary>
    private static readonly HashSet<string> CounterProperties = ["{OriginalFormat}", "GameNumber", "MoveCount"];

    /// <summary>
    /// Verifica que ningún log guarda el texto ingresado: todos los logs tienen solo propiedades
    /// del contrato, y en los de jugada rechazada ninguna propiedad (salvo los contadores) tiene
    /// como valor el texto crudo. No se busca el texto como subcadena del mensaje, porque una
    /// entrada corta ("a", "0") aparece en textos legítimos como "invalid_format" o "0 jugadas".
    /// </summary>
    public static void NoLogContains(FakeLogCollector logs, string rawInput)
    {
        foreach (var record in logs.GetSnapshot())
        {
            foreach (var pair in record.StructuredState ?? [])
            {
                Assert.Contains(pair.Key, AllowedLogProperties);
                if (record.Id.Id == MoveRejectedEvent && !CounterProperties.Contains(pair.Key))
                {
                    Assert.NotEqual(rawInput, pair.Value);
                }
            }
        }
    }

    public static long Total(MetricCollector<long> collector) =>
        collector.GetMeasurementSnapshot().Sum(m => m.Value);

    public static long TotalWithTag(MetricCollector<long> collector, string tag, string value) =>
        collector.GetMeasurementSnapshot().Where(m => m.Tags.TryGetValue(tag, out var v) && Equals(v, value)).Sum(m => m.Value);

    private static int IndexOfSequence(IReadOnlyList<string> output, IReadOnlyList<string> expected, int from)
    {
        for (var i = from; i <= output.Count - expected.Count; i++)
        {
            var match = true;
            for (var j = 0; j < expected.Count; j++)
            {
                if (output[i + j] != expected[j])
                {
                    match = false;
                    break;
                }
            }

            if (match)
            {
                return i;
            }
        }

        return -1;
    }

    private static string Describe(string what, IEnumerable<string> expected, IEnumerable<string> output) =>
        $"{what}:\n{string.Join('\n', expected)}\n--- salida ---\n{string.Join('\n', output)}";
}
