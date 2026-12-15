using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using TicTacToe.Core.Observability;
using TicTacToe.Core.Session;

namespace TicTacToe.Core;

/// <summary>Registro de los servicios del juego en el contenedor.</summary>
public static class TicTacToeServiceCollectionExtensions
{
    public static IServiceCollection AddTicTacToe(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.AddMetrics();
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<GameMetrics>();
        services.AddSingleton<InMemoryGameResultLog>();
        services.AddTransient<GameSession>();
        return services;
    }
}
