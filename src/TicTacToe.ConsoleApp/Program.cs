using System.Text;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using TicTacToe.ConsoleApp;
using TicTacToe.Core;
using TicTacToe.Core.Session;

// UTF-8 para "Ganó", "¿", "¡" y "Elegí" (research.md R10).
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var services = new ServiceCollection();
services.AddTicTacToe();
services.AddLogging(logging => logging
    .AddConsole(options => options.LogToStandardErrorThreshold = LogLevel.Trace)
    .SetMinimumLevel(LogLevel.Warning));
services.AddSingleton<IGameIO, ConsoleGameIO>();

using var provider = services.BuildServiceProvider();
provider.GetRequiredService<GameSession>().Run();
