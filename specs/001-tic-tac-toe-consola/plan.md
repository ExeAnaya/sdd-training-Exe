# Implementation Plan: Tic Tac Toe de consola para dos jugadores

**Branch**: `001-tic-tac-toe-consola` | **Date**: 2026-12-14 | **Spec**: [spec.md](./spec.md)

**Note**: This template is filled in by the `/speckit-plan` command; its definition describes the execution workflow.

## Summary

Juego de Tic Tac Toe para dos jugadores en la misma consola: tablero 3x3 con casillas 1–9,
detección de las 8 líneas ganadoras y del empate, rechazo de jugadas inválidas sin cambiar el
turno (motivos `occupied`, `out_of_range`, `invalid_format`), opción de jugar otra partida,
fin de entrada en cualquier momento sin errores y un registro de auditoría en memoria (fecha
UTC) por partida terminada. Los textos y la secuencia de pantalla son los de la spec (sección
"Textos y secuencia de pantalla").

Enfoque técnico: solución .NET 10 con una librería `TicTacToe.Core` que contiene el dominio
inmutable (`Board`, `Game`), el parser de entrada y el bucle de la sesión (`GameSession`), y que
habla con el exterior solo a través de `IGameIO` (leer/escribir líneas). El proyecto
`TicTacToe.ConsoleApp` solo implementa `IGameIO` sobre `System.Console` y compone el contenedor
de DI. Logs con `ILogger<T>` (source generator `[LoggerMessage]`), métricas con
`System.Diagnostics.Metrics` vía `IMeterFactory`, auditoría con un almacén en memoria y la hora
con `TimeProvider`. Los tests de aceptación ejecutan `GameSession` completo con una entrada
guionada y verifican salida, logs (`FakeLogger`), métricas (`MetricCollector<T>`) y auditoría
(`FakeTimeProvider`). Detalle de decisiones en [research.md](./research.md).

## Technical Context

**Language/Version**: C# 14 / .NET 10 (SDK 10.0.405 instalado; `net10.0`)

**Primary Dependencies**: Microsoft.Extensions.DependencyInjection(.Abstractions),
Microsoft.Extensions.Logging(.Abstractions), Microsoft.Extensions.Logging.Console,
Microsoft.Extensions.Diagnostics (`AddMetrics`), System.Diagnostics.Metrics (in-box),
`TimeProvider` (in-box). Tests: xUnit, Microsoft.Extensions.Diagnostics.Testing (`FakeLogger`,
`MetricCollector<T>`), Microsoft.Extensions.TimeProvider.Testing (`FakeTimeProvider`).

**Storage**: N/A — el registro de resultados es una lista en memoria durante la sesión.

**Testing**: xUnit con traits `Feature=001` y `Scenario=<ID>`;
`dotnet test --filter "Feature=001"`.

**Target Platform**: cualquier SO con el SDK/runtime de .NET 10 (Windows, Linux, macOS), en
una terminal.

**Project Type**: aplicación de consola + librería de dominio.

**Performance Goals**: respuesta a cada jugada perceptiblemente inmediata (< 1 s, SC-005);
trivial para un tablero de 9 casillas.

**Constraints**: solo SDK de .NET (sin herramientas externas); dominio sin dependencia de
`System.Console`; tests determinísticos (sin reloj real, sin esperas, sin estado compartido);
salida en español con UTF-8.

**Scale/Scope**: 1 feature, 5 historias, 22 escenarios de aceptación (US1: 12, US2: 1, US3: 3,
US4: 3, US5: 3) + 13 casos borde (EC1–EC13) = 35 IDs → 35 métodos de test de aceptación como
mínimo, uno por ID. Contando los `[Theory]` con varios ejemplos de la spec (US3-AS2: "0" y "10";
EC1: "a", "" y "5x"; EC7: "2.5" y "2,5") y EC4 cubierto con dos `[Theory]` de dos ejemplos cada
una (respuesta inválida y después "s", o después "n") son 42 casos de test. 3 proyectos.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principio | Cómo lo cumple el plan | Estado |
|-----------|------------------------|--------|
| I. Stack .NET 10 autocontenido | `net10.0`, xUnit, paquetes NuGet; `global.json` fija SDK 10. Se compila, testea y corre con `dotnet build/test/run`. | ✅ |
| II. Test-First | `tasks.md` ordena, por historia, los tests de aceptación antes de la implementación (Red → Green → Refactor). La fase Foundational crea tipos sin comportamiento observable antes de los tests; justificado en Complexity Tracking. | ✅ (justificado) |
| III. Escenarios y casos borde trazables | Un test por cada `USn-ASm` y `ECn` con `[Trait("Feature","001")]` y `[Trait("Scenario","<ID>")]`. Entrada guionada, `FakeTimeProvider`, contenedor DI nuevo por test → determinístico y desde estado limpio. Cada test verifica salida + observabilidad según la tabla de la spec. | ✅ |
| IV. Observabilidad | Logs, métricas y auditoría de la spec mapeados 1:1 en [contracts/observability.md](./contracts/observability.md), con los valores exactos `x`/`o`/`draw` y `occupied`/`out_of_range`/`invalid_format` en logs, métricas y auditoría, salidos de una sola tabla de valores (`ObservabilityValues`). Sin datos sensibles: el log de rechazo no recibe el texto ingresado, solo el motivo. | ✅ |
| V. Definición de Terminado | `Directory.Build.props` con `TreatWarningsAsErrors`; `.editorconfig` para `dotnet format`. Gates: `dotnet build -warnaserror`, `dotnet test`, `dotnet format --verify-no-changes`, `dotnet test --filter "Feature=001"`. | ✅ |
| VI. Spec-Driven | Todo el código saldrá de `tasks.md`; este plan solo refina la spec, no agrega comportamiento. | ✅ |
| VII. Simplicidad | 3 proyectos, sin capas extra. Patrones usados y su motivo: ver "Patrones de diseño" abajo. Sin interfaz para el almacén de auditoría; `BoardRenderer` y `ObservabilityValues` son clases estáticas sin estado (funciones puras), así que no se inyectan. | ✅ |
| VIII. Dependencias explícitas | Todo por constructor vía Microsoft.Extensions.DependencyInjection; sin estado estático mutable ni singletons a mano (la vida "singleton" del contenedor no es un singleton a mano). `TicTacToe.Core` no referencia `System.Console`. | ✅ |
| IX. C# seguro | `Nullable` y `TreatWarningsAsErrors` en `Directory.Build.props`; `Board`, `Game`, `GameResultRecord` y resultados son `record` inmutables. La única mutabilidad (lista del almacén y contador de partidas de la sesión) está justificada: es estado de la sesión. | ✅ |

**Patrones de diseño (Principio VII)**:

- **Puerto/adaptador para E/S (`IGameIO`)**: motivo concreto — el Principio VIII prohíbe que la
  lógica del juego dependa de la consola, y los tests de aceptación necesitan alimentar entrada
  guionada y capturar la salida sin consola real.
- **Resultado explícito en `Game.Play` (`PlayResult`) en lugar de excepciones**: motivo
  concreto — una jugada inválida es un flujo esperado de la spec (US3, EC1, EC6, EC7, EC12), no
  un error; devolver el motivo permite loguearlo y medirlo sin `try/catch`.

**Resultado del gate (pre-research)**: PASA, sin violaciones.
**Resultado del gate (post-design)**: PASA, sin violaciones; el diseño de Phase 1 no agregó
proyectos, patrones ni dependencias respecto de lo evaluado.

**Revisión 2026-12-14 (spec con EC8–EC13, US3-AS3, US4-AS3 y valores exactos)**: el gate se
reevaluó y PASA. Los cambios solo agregan `ObservabilityValues` (tabla de valores exactos, sin
patrón nuevo) y ajustan el tipo de `GameResultRecord.Result`; no agregan proyectos ni
dependencias.

**Revisión 2026-12-14 (tras `/speckit-analyze`)**: PASA con una desviación justificada del
Principio II (fase Foundational), registrada en Complexity Tracking. EC2 se testea en US1 para
que falle antes de implementar.

## Project Structure

### Documentation (this feature)

```text
specs/001-tic-tac-toe-consola/
├── plan.md              # Este archivo
├── research.md          # Phase 0: decisiones técnicas
├── data-model.md        # Phase 1: entidades, reglas y estados
├── quickstart.md        # Phase 1: cómo validar la feature
├── contracts/
│   ├── console-protocol.md   # Textos exactos de entrada/salida
│   └── observability.md      # Logs, métricas y auditoría (nombres, ids, tags)
├── checklists/
│   ├── requirements.md
│   └── review.md
└── tasks.md             # Phase 2 (/speckit-tasks; no lo crea este comando)
```

### Source Code (repository root)

```text
TicTacToe.slnx
global.json
Directory.Build.props          # net10.0, Nullable, TreatWarningsAsErrors, ImplicitUsings
.editorconfig

src/
├── TicTacToe.Core/            # Librería: dominio + sesión; sin System.Console
│   ├── Domain/
│   │   ├── Player.cs          # enum X, O
│   │   ├── Board.cs           # record inmutable, 9 casillas, líneas ganadoras
│   │   ├── Game.cs            # record inmutable: tablero, turno, estado, jugadas
│   │   ├── PlayResult.cs      # resultado de una jugada (aceptada / rechazada + motivo)
│   │   ├── MoveRejection.cs   # enum Occupied, OutOfRange, InvalidFormat
│   │   └── GameStatus.cs      # enum InProgress, XWon, OWon, Draw
│   ├── Input/
│   │   └── CellInputParser.cs # texto → casilla o motivo de rechazo
│   ├── Session/
│   │   ├── IGameIO.cs         # puerto de E/S: ReadLine/WriteLine
│   │   ├── GameSession.cs     # bucle: partidas, jugar otra, observabilidad
│   │   ├── BoardRenderer.cs   # clase estática sin estado: tablero → 5 líneas (no se inyecta)
│   │   └── Messages.cs        # textos de la UI (constantes)
│   ├── Observability/
│   │   ├── ObservabilityValues.cs  # x/o/draw y occupied/out_of_range/invalid_format
│   │   ├── GameSessionLog.cs  # [LoggerMessage] con EventIds
│   │   ├── GameMetrics.cs     # Meter "TicTacToe" vía IMeterFactory
│   │   ├── GameResultRecord.cs
│   │   └── InMemoryGameResultLog.cs
│   └── TicTacToeServiceCollectionExtensions.cs  # AddTicTacToe()
└── TicTacToe.ConsoleApp/      # Ejecutable: solo E/S y composición
    ├── ConsoleGameIO.cs       # IGameIO sobre System.Console
    └── Program.cs             # DI, logging a stderr, UTF-8, Run()

tests/
└── TicTacToe.Tests/           # xUnit; referencia TicTacToe.Core
    ├── Support/
    │   ├── ScriptedGameIO.cs  # entrada en cola, salida capturada, null = fin de entrada
    │   ├── BoardScript.cs     # "X X _ / O O _ / _ _ _" → jugadas alternadas X/O
    │   └── TestHost.cs        # contenedor DI por test con fakes
    └── Feature001/
        ├── US1_JugarHastaGanarTests.cs
        ├── US2_EmpateTests.cs
        ├── US3_JugadasInvalidasTests.cs
        ├── US4_JugarOtraPartidaTests.cs
        ├── US5_RegistroDeResultadosTests.cs
        └── EdgeCaseTests.cs
```

**Structure Decision**: una solución en la raíz con dos proyectos en `src/` (librería
`TicTacToe.Core` y ejecutable `TicTacToe.ConsoleApp`) y un proyecto xUnit en `tests/`. El
ejecutable se llama `ConsoleApp` y no `Console` para evitar que el namespace `TicTacToe.Console`
tape a `System.Console` (ver research.md, R10). Los tests referencian solo `TicTacToe.Core`,
porque todo el comportamiento de la spec vive ahí; el ejecutable no contiene lógica testeable.

## Complexity Tracking

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| Fase Foundational de `tasks.md` (T009–T019) crea código de producción antes de los tests de aceptación (Principio II): `enum`s del dominio, `ObservabilityValues`, `GameMetrics`, `GameSessionLog`, `GameResultRecord`, `InMemoryGameResultLog`, `IGameIO`, `Messages`, el esqueleto de `GameSession` y `AddTicTacToe()` | Los tests de aceptación de todas las historias necesitan estos tipos y firmas para compilar y fallar por comportamiento (Red), no por falta de tipos. Ninguno tiene comportamiento observable propio: emitir logs y métricas, guardar registros y escribir textos ocurre recién en `GameSession` (T033, T041, T049, T054, T059), siempre después de los tests de su historia. `Run()` arranca lanzando `NotImplementedException`, así que todos los tests de US1 fallan primero. | Crear cada tipo en la primera historia que lo usa obligaría a mezclar en US1 la infraestructura de las cinco historias, y los tests de US1 no compilarían hasta implementar esa infraestructura dentro de la misma fase; el resultado es el mismo código antes de los tests, pero menos visible. |
