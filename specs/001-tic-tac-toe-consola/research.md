# Research: Tic Tac Toe de consola

No quedaron puntos "NEEDS CLARIFICATION" en el Technical Context: el stack lo fijan la
constitución y la entrada de `/speckit-plan`. Este documento registra las decisiones técnicas
que la spec deja abiertas.

## R1. Separación dominio / consola

- **Decision**: `TicTacToe.Core` contiene dominio, parser de entrada y el bucle `GameSession`;
  la E/S pasa por `IGameIO { string? ReadLine(); void WriteLine(string line); }`.
  `TicTacToe.ConsoleApp` implementa `ConsoleGameIO` y compone el contenedor.
- **Rationale**: cumple el Principio VIII (la lógica no depende de la consola) y permite que
  los tests de aceptación ejecuten el flujo completo (incluido "jugar otra" y fin de entrada)
  con entrada guionada, sin consola real ni esperas.
- **Alternatives considered**: usar `TextReader`/`TextWriter` directamente (acopla el formato
  de línea y complica capturar la salida por líneas); dejar el bucle en el ejecutable (dejaría
  US4, EC4 y EC5 sin poder testearse desde la librería).

## R2. Modelo de dominio inmutable

- **Decision**: `Board` y `Game` son `record` inmutables. `Game.Play(int cell)` devuelve
  `PlayResult` con el nuevo `Game` o el motivo de rechazo. `Board` guarda las 9 casillas en un
  `ImmutableArray<Player?>` y conoce las 8 líneas ganadoras.
- **Rationale**: Principio IX (inmutabilidad) y Principio VII (sin excepciones para flujo
  esperado). Facilita razonar sobre "el tablero no cambia" ante un rechazo: se conserva la
  misma instancia.
- **Alternatives considered**: tablero mutable `Player?[,]` (más simple de escribir pero
  contradice IX); excepciones para jugadas inválidas (flujo esperado, no excepcional).

## R3. Parseo de la casilla ingresada

- **Decision**: `CellInputParser.Parse(string input)` implementa FR-008:
  1. Se recorta el espacio en blanco con `string.Trim()`, que incluye espacios y tabulaciones
     (EC3, EC13).
  2. Si el texto coincide con `^[+-]?[0-9]+$` (dígitos ASCII, no `\d`, que acepta dígitos
     Unicode) es un entero. Se quitan el signo "+" y los ceros a la izquierda ("+5", "05" →
     5; EC10, EC11). Si el valor está en 1–9 es una casilla; si no (cero, negativos y enteros
     de cualquier tamaño, comparando la cadena de dígitos sin convertirla a `int`) →
     `OutOfRange` (US3-AS2, EC6, EC12).
  3. Cualquier otra cosa (vacío, letras, "5x", "2.5", "2,5") → `InvalidFormat` (EC1, EC7).
  La casilla ocupada (`Occupied`) la detecta `Game.Play`, no el parser.
- **Rationale**: clasificar por forma del texto y no por `int.TryParse` evita que un entero
  enorme se reporte como "formato inválido" y evita depender de la cultura del sistema
  (separador decimal), lo que haría el test de "2,5" no determinístico entre máquinas.
- **Alternatives considered**: `int.TryParse` con cultura actual (resultado dependiente de la
  máquina); `double.TryParse` y luego validar entero (acepta "2,5" como 25 en algunas
  culturas).

## R4. Bucle de sesión y fin de entrada

- **Decision**: `GameSession.Run()` es sincrónico. `ReadLine()` devuelve `null` en fin de
  entrada: durante una partida, tenga jugadas o no → partida abandonada con su cantidad de
  jugadas aceptadas, que puede ser 0 (log Warning, sin auditoría), y `Run()` termina (EC5,
  EC9); en la pregunta "¿Jugar otra partida?" → `Run()` termina sin log de abandono, porque la
  partida ya había terminado y tiene su registro (EC8). En ningún caso se escribe la despedida
  (FR-011). El número de partida es un contador de instancia de la sesión que empieza en 1.
- **Rationale**: cubre FR-011 y EC5 de forma determinística; un `ScriptedGameIO` que se queda
  sin líneas reproduce exactamente el fin de entrada, así ningún test puede colgarse.
- **Alternatives considered**: `async`/`CancellationToken` (innecesario para E/S de consola
  local; agrega complejidad sin requisito).

## R5. Logs

- **Decision**: `ILogger<GameSession>` con métodos `[LoggerMessage]` (source generator) en
  `GameSessionLog`, con `EventId` fijos y mensajes estructurados (ver
  [contracts/observability.md](./contracts/observability.md)). Las propiedades `Result` y
  `Reason` reciben los valores exactos de la spec (`x`/`o`/`draw`,
  `occupied`/`out_of_range`/`invalid_format`) como `string` desde `ObservabilityValues` (R12).
  El método de log de rechazo no tiene parámetro para el texto ingresado, así que no hay forma
  de registrarlo por error. En la app, el proveedor de
  consola escribe a **stderr** (`LogToStandardErrorThreshold = Trace`) con nivel mínimo
  `Warning`, para no mezclar logs con el tablero en stdout.
- **Rationale**: los `EventId` y propiedades estructuradas permiten que los tests verifiquen
  cada evento con `FakeLogger` sin comparar textos libres; el source generator es la forma
  recomendada de loguear y evita los warnings de analizador CA1848/CA2254, que con
  `-warnaserror` romperían el build si se activan.
- **Alternatives considered**: `logger.LogInformation("...")` directo (genera warnings de
  analizador y obliga a comparar strings); sin proveedor en la app (los logs nunca serían
  visibles).

## R6. Métricas

- **Decision**: `GameMetrics` crea un `Meter("TicTacToe")` a partir de `IMeterFactory`
  (registrado con `services.AddMetrics()`) y expone tres `Counter<long>`:
  `tictactoe.games.started`, `tictactoe.games.finished` (tag `result`) y
  `tictactoe.moves.rejected` (tag `reason`).
- **Rationale**: con `IMeterFactory` cada contenedor tiene sus propios `Meter`, así un
  `MetricCollector<long>` creado sobre el `IMeterFactory` de un test solo ve las mediciones de
  ese test, aunque xUnit ejecute clases en paralelo (Principio III: estado limpio). Un `Meter`
  estático sería estado global compartido (prohibido por VIII).
- **Alternatives considered**: `static readonly Meter` (estado compartido entre tests
  paralelos); `MeterListener` manual en tests (más código que `MetricCollector<T>`).

## R7. Auditoría

- **Decision**: `InMemoryGameResultLog` (sin interfaz) con `Add(GameResultRecord)` y
  `IReadOnlyList<GameResultRecord> Records`; registrado con vida singleton del contenedor
  (una instancia por proceso/contenedor). `GameResultRecord` es un `record` inmutable;
  `Result` guarda el valor exacto de la spec (`x`, `o`, `draw`) y `FinishedAt` sale de
  `TimeProvider.GetUtcNow()`, que devuelve la hora en UTC (offset cero).
- **Rationale**: la spec pide registro solo en memoria (Clarifications). Una sola
  implementación no justifica una interfaz (Principio VII); el test resuelve la misma clase
  del contenedor del test.
- **Alternatives considered**: interfaz `IAuditLog` + implementación (abstracción sin segundo
  uso); persistencia en archivo (descartada en la clarificación).

## R8. Tiempo

- **Decision**: `TimeProvider` inyectado; en la app `TimeProvider.System`, en tests
  `FakeTimeProvider` con una fecha fija.
- **Rationale**: Principio III (sin reloj real); permite verificar `FinishedAt` exacto.
- **Alternatives considered**: `DateTimeOffset.UtcNow` directo (no determinístico).

## R9. Proyecto de tests y paquetes

- **Decision**: proyecto creado con la plantilla `dotnet new xunit` del SDK 10 (xUnit + VSTest,
  compatible con `dotnet test --filter "Feature=001"`). Paquetes de test:
  `Microsoft.Extensions.Diagnostics.Testing` (`FakeLogger`, `FakeLogCollector`,
  `MetricCollector<T>`) y `Microsoft.Extensions.TimeProvider.Testing` (`FakeTimeProvider`).
  Versiones: la última 10.x disponible al implementar.
  Cada test construye su propio `ServiceProvider` con `AddTicTacToe()` más los fakes
  (`AddFakeLogging()`, `FakeTimeProvider`, `ScriptedGameIO`).
- **Rationale**: plantilla oficial del SDK (Principio I); un contenedor por test garantiza
  estado limpio sin depender del orden (Principio III).
- **Alternatives considered**: fixture compartida por clase (estado compartido entre tests).

## R10. Nombres de proyectos y salida UTF-8

- **Decision**: proyectos `TicTacToe.Core` y `TicTacToe.ConsoleApp`. En `Program.cs` se fija
  `Console.OutputEncoding = Encoding.UTF8` (e `InputEncoding`).
- **Rationale**: un namespace `TicTacToe.Console` haría que `Console.WriteLine` dentro de él
  resuelva al namespace y no a `System.Console`. UTF-8 es necesario para "Ganó", "¿" y "Elegí"
  en la consola de Windows.
- **Alternatives considered**: `TicTacToe.Console` con `global::System.Console` en todos lados
  (frágil).

## R11. Configuración de build y formato

- **Decision**: `Directory.Build.props` en la raíz con `TargetFramework=net10.0`,
  `Nullable=enable`, `ImplicitUsings=enable`, `TreatWarningsAsErrors=true`; `global.json`
  con SDK `10.0.100` y `rollForward: latestFeature`; `.editorconfig` con las reglas de estilo
  por defecto de `dotnet new editorconfig`.
- **Rationale**: un solo lugar aplica el Principio IX a todos los proyectos; `.editorconfig`
  hace que `dotnet format --verify-no-changes` sea estable entre máquinas.
- **Alternatives considered**: repetir propiedades en cada `.csproj` (riesgo de olvidar uno);
  Central Package Management (innecesario para 3 proyectos).

## R12. Valores exactos de observabilidad

- **Decision**: una clase estática sin estado `ObservabilityValues` con constantes y dos
  funciones puras: `Result(GameStatus)` → `"x"`, `"o"`, `"draw"` y
  `Reason(MoveRejection)` → `"occupied"`, `"out_of_range"`, `"invalid_format"`. La usan los
  logs, los tags de métricas y el registro de auditoría. El dominio conserva sus `enum`.
- **Rationale**: la spec fija los valores exactos; tenerlos en un solo lugar garantiza que
  logs, métricas y auditoría no diverjan, y los tests comparan contra las mismas constantes
  de la spec. Funciones puras y constantes no son estado estático mutable (Principio VIII).
- **Alternatives considered**: loguear los `enum` (`XWon`, `Occupied`), que contradice la
  spec; nombrar los miembros del `enum` como los valores (`x`, `out_of_range`), que viola las
  convenciones de nombres de C# (IDE1006 si se activan reglas de nombres en `.editorconfig`).
