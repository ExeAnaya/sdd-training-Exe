using System.Diagnostics.Metrics;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.Metrics.Testing;
using Microsoft.Extensions.Logging.Testing;
using Microsoft.Extensions.Time.Testing;

using TicTacToe.Core;
using TicTacToe.Core.Observability;
using TicTacToe.Core.Session;

namespace TicTacToe.Tests.Support;

/// <summary>
/// Contenedor nuevo por test (estado limpio): servicios reales del juego con entrada guionada,
/// logger falso, reloj falso y colectores de métricas.
/// </summary>
public sealed class TestHost : IDisposable
{
    /// <summary>Hora fija (UTC) del reloj falso al empezar cada test.</summary>
    public static readonly DateTimeOffset StartTime = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    private readonly ServiceProvider _provider;

    public TestHost(params string[] input)
        : this((IEnumerable<string>)input)
    {
    }

    public TestHost(IEnumerable<string> input)
    {
        IO = new ScriptedGameIO(input);
        Time = new FakeTimeProvider(StartTime);

        var services = new ServiceCollection();
        services.AddTicTacToe();
        services.AddFakeLogging();
        services.AddSingleton<TimeProvider>(Time);
        services.AddSingleton<IGameIO>(IO);
        _provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

        var meterFactory = _provider.GetRequiredService<IMeterFactory>();
        GamesStarted = new MetricCollector<long>(meterFactory, "TicTacToe", "tictactoe.games.started");
        GamesFinished = new MetricCollector<long>(meterFactory, "TicTacToe", "tictactoe.games.finished");
        MovesRejected = new MetricCollector<long>(meterFactory, "TicTacToe", "tictactoe.moves.rejected");

        Logs = _provider.GetFakeLogCollector();
        ResultLog = _provider.GetRequiredService<InMemoryGameResultLog>();
    }

    public ScriptedGameIO IO { get; }

    public IReadOnlyList<string> Output => IO.Output;

    public FakeTimeProvider Time { get; }

    public FakeLogCollector Logs { get; }

    public MetricCollector<long> GamesStarted { get; }

    public MetricCollector<long> GamesFinished { get; }

    public MetricCollector<long> MovesRejected { get; }

    public InMemoryGameResultLog ResultLog { get; }

    /// <summary>Ejecuta la sesión completa hasta que termina (por "n" o por fin de entrada).</summary>
    public void Run() => _provider.GetRequiredService<GameSession>().Run();

    public void Dispose()
    {
        GamesStarted.Dispose();
        GamesFinished.Dispose();
        MovesRejected.Dispose();
        _provider.Dispose();
    }
}
