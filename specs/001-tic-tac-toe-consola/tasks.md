---

description: "Task list for feature 001 — Tic Tac Toe de consola"
---

# Tasks: Tic Tac Toe de consola para dos jugadores

**Input**: Design documents from `/specs/001-tic-tac-toe-consola/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/, quickstart.md

**Tests**: obligatorios por la constitución (Principios II y III): cada historia escribe sus tests
de aceptación primero, con `[Trait("Feature", "001")]` y `[Trait("Scenario", "<ID>")]`, y los
ve fallar antes de implementar. Cada test verifica la salida y lo que
[contracts/observability.md](./contracts/observability.md) ("Esperado por escenario") declara
para su ID.

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Include exact file paths in descriptions

## Path Conventions

- Librería: `src/TicTacToe.Core/`; ejecutable: `src/TicTacToe.ConsoleApp/`;
  tests: `tests/TicTacToe.Tests/` (estructura en [plan.md](./plan.md#source-code-repository-root)).
- "Gates" = `dotnet build -warnaserror`, `dotnet test`, `dotnet format --verify-no-changes`
  (Principio V). Una tarea solo se marca `[X]` si los tres pasan.

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: solución, proyectos y configuración de build (research.md R9, R11)

- [X] T001 Crear `global.json` en la raíz con SDK `10.0.100` y `rollForward: latestFeature`
- [X] T002 [P] Crear `Directory.Build.props` en la raíz con `TargetFramework=net10.0`, `Nullable=enable`, `ImplicitUsings=enable` y `TreatWarningsAsErrors=true`
- [X] T003 [P] Crear `.editorconfig` en la raíz con `dotnet new editorconfig`
- [X] T004 Crear la librería `src/TicTacToe.Core/TicTacToe.Core.csproj` con `dotnet new classlib`, borrar `Class1.cs`, quitar del `.csproj` las propiedades ya definidas en `Directory.Build.props` y agregar los paquetes `Microsoft.Extensions.DependencyInjection.Abstractions`, `Microsoft.Extensions.Logging.Abstractions` y `Microsoft.Extensions.Diagnostics` (última 10.x)
- [X] T005 Crear el ejecutable `src/TicTacToe.ConsoleApp/TicTacToe.ConsoleApp.csproj` con `dotnet new console`, quitar propiedades duplicadas, referenciar `TicTacToe.Core` y agregar `Microsoft.Extensions.DependencyInjection` y `Microsoft.Extensions.Logging.Console` (última 10.x)
- [X] T006 Crear `tests/TicTacToe.Tests/TicTacToe.Tests.csproj` con `dotnet new xunit`, borrar `UnitTest1.cs`, quitar propiedades duplicadas, referenciar `TicTacToe.Core` y agregar `Microsoft.Extensions.Diagnostics.Testing` y `Microsoft.Extensions.TimeProvider.Testing` (última 10.x)
- [X] T007 Crear la solución `TicTacToe.slnx` en la raíz con `dotnet new sln --name TicTacToe` y agregar los tres proyectos con `dotnet sln add`
- [X] T008 Ejecutar los gates sobre la solución vacía y corregir lo que falle (por ejemplo, formato del código generado por las plantillas)

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: tipos compartidos, puerto de E/S, observabilidad y soporte de tests que todas las
historias necesitan para compilar sus tests

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

**Nota (Principio II)**: esta fase solo crea tipos, firmas e infraestructura sin comportamiento
observable propio; lo que los tests de aceptación verifican (emitir logs y métricas, guardar
registros) se implementa en cada historia después de sus tests. Justificación en
[plan.md](./plan.md#complexity-tracking).

- [X] T009 [P] Crear `Player` (`X`, `O`) con la extensión `Other()` en `src/TicTacToe.Core/Domain/Player.cs` (data-model.md `Player`)
- [X] T010 [P] Crear el `enum GameStatus` en `src/TicTacToe.Core/Domain/GameStatus.cs` (data-model.md `GameStatus`)
- [X] T011 [P] Crear el `enum MoveRejection` en `src/TicTacToe.Core/Domain/MoveRejection.cs` (data-model.md `MoveRejection`)
- [X] T012 Crear `ObservabilityValues` (clase estática sin estado, constantes y funciones puras `Result(GameStatus)`, `Reason(MoveRejection)`, `Player(Player)`) en `src/TicTacToe.Core/Observability/ObservabilityValues.cs` (data-model.md `ObservabilityValues`; research.md R12)
- [X] T013 [P] Crear el puerto `IGameIO` (`string? ReadLine()`, `void WriteLine(string line)`) en `src/TicTacToe.Core/Session/IGameIO.cs` (research.md R1)
- [X] T014 [P] Crear `Messages` con los textos exactos de la tabla "Textos" de [contracts/console-protocol.md](./contracts/console-protocol.md) (incluido el formato de "casilla ocupada" con `{n}`) en `src/TicTacToe.Core/Session/Messages.cs`
- [X] T015 [P] Crear `GameMetrics` (recibe `IMeterFactory`, `Meter` `TicTacToe`, los tres `Counter<long>` con nombres, unidades y tags de "Métricas" en contracts/observability.md; métodos `GameStarted()`, `GameFinished(string result)`, `MoveRejected(string reason)`) en `src/TicTacToe.Core/Observability/GameMetrics.cs` (research.md R6)
- [X] T016 [P] Crear `GameSessionLog` con los cinco métodos `[LoggerMessage]` (EventId, nivel, propiedades y plantillas de "Logs" en contracts/observability.md; `MoveRejected` sin ningún parámetro para el texto ingresado) en `src/TicTacToe.Core/Observability/GameSessionLog.cs` (research.md R5)
- [X] T017 [P] Crear `GameResultRecord` con `GameResultRecord.GameNumber`, `GameResultRecord.Result`, `GameResultRecord.Winner` y `GameResultRecord.MoveCount` (data-model.md `GameResultRecord`; `FinishedAt` se agrega en US5, T058) en `src/TicTacToe.Core/Observability/GameResultRecord.cs`, y `InMemoryGameResultLog` (`Add`, `Records`) en `src/TicTacToe.Core/Observability/InMemoryGameResultLog.cs` (data-model.md `InMemoryGameResultLog`)
- [X] T018 Crear el esqueleto de `GameSession` (constructor con `IGameIO`, `ILogger<GameSession>`, `GameMetrics`, `InMemoryGameResultLog`; contador de partidas de instancia; `Run()` lanza `NotImplementedException`) en `src/TicTacToe.Core/Session/GameSession.cs` (data-model.md `GameSession — estado de instancia`)
- [X] T019 Crear `AddTicTacToe(this IServiceCollection)` que registra `AddMetrics()`, `GameMetrics` e `InMemoryGameResultLog` como singleton del contenedor y `GameSession` como transient, en `src/TicTacToe.Core/TicTacToeServiceCollectionExtensions.cs`
- [X] T020 [P] Crear `ScriptedGameIO` (cola de líneas de entrada; `ReadLine()` devuelve `null` al agotarse; salida capturada en una lista de líneas) en `tests/TicTacToe.Tests/Support/ScriptedGameIO.cs`
- [X] T021 [P] Crear `BoardScript` que convierte la notación de la spec (`"X X _ / O O _ / _ _ _"`) en la lista de jugadas alternadas X, O, X… (casillas de cada jugador en orden ascendente) y valida que la cantidad de X y O sea coherente con el turno, en `tests/TicTacToe.Tests/Support/BoardScript.cs`
- [X] T022 Crear `TestHost` (un `ServiceProvider` nuevo por test con `AddTicTacToe()`, `AddFakeLogging()`, un `FakeTimeProvider` registrado como `TimeProvider` con fecha fija UTC y `ScriptedGameIO` como `IGameIO`; crea `MetricCollector<long>` para los tres instrumentos antes de `Run()`; expone salida, `FakeLogCollector`, colectores, `InMemoryGameResultLog` y el `FakeTimeProvider`; `IDisposable`) en `tests/TicTacToe.Tests/Support/TestHost.cs` (research.md R6, R9)
- [X] T023 [P] Crear helpers de aserción: secuencia contigua de líneas en la salida, tablero esperado de 5 líneas a partir de la notación de la spec, y búsqueda de logs por `EventId` con lectura de propiedades estructuradas, en `tests/TicTacToe.Tests/Support/Assertions.cs`
- [X] T024 Ejecutar los gates (la solución compila, 0 tests)

**Checkpoint**: Foundation ready - user story implementation can now begin

---

## Phase 3: User Story 1 - Jugar una partida hasta que alguien gane (Priority: P1) 🎯 MVP

**Goal**: una partida completa: tablero, turnos alternados, las 8 líneas ganadoras, anuncio
"Ganó X/O", logs, métricas y registro de auditoría de la partida; fin de entrada sin errores.

**Independent Test**: `dotnet test --filter "Feature=001&(Scenario~US1|Scenario=EC2|Scenario=EC5|Scenario=EC9)"`
y una partida manual que termine en victoria (quickstart.md).

### Tests for User Story 1 ⚠️

> **NOTE: Write these tests FIRST, ensure they FAIL before implementation**

- [X] T025 [US1] Escribir los tests de US1-AS1, US1-AS2, US1-AS3 y US1-AS4 (salida exacta del tablero y "Turno de X/O"; logs EventId 1 y 2; métrica `games.started`) en `tests/TicTacToe.Tests/Feature001/US1_JugarHastaGanarTests.cs`
- [X] T026 [US1] Escribir los tests de US1-AS5 a US1-AS12, uno por línea ganadora (tablero final, "Ganó X/O", log EventId 4 con `Result` y `MoveCount`, métrica `games.finished` con `result`, un registro de auditoría con `GameNumber`, `Result`, `Winner` y `MoveCount`) en `tests/TicTacToe.Tests/Feature001/US1_JugarHastaGanarTests.cs`
- [X] T027 [P] [US1] Escribir los tests de EC5 (fin de entrada tras jugadas) y EC9 (fin de entrada con 0 jugadas): `Run()` termina sin excepción ni despedida, log EventId 5 con `MoveCount`, ningún registro de auditoría; y el de EC2 (victoria en la novena jugada: "Ganó X" y no "Empate"; log EventId 4 `Result=x`, `MoveCount=9`; métrica `result=x`; un registro `x`), en `tests/TicTacToe.Tests/Feature001/EdgeCaseTests.cs`. EC2 va en US1 porque la victoria la implementa US1, y así falla antes de T029–T033 (Principio II); protege FR-007 cuando US2 agregue el empate
- [X] T028 [US1] Ejecutar `dotnet test --filter "Feature=001"` y confirmar que los tests de T025–T027 fallan (Red)

### Implementation for User Story 1

- [X] T029 [P] [US1] Implementar `Board` con `Board.Cells`, `Board.Empty`, el indexador, `With` y `Winner` sobre las 8 líneas (data-model.md `Board`; `IsFull` se agrega en US2) en `src/TicTacToe.Core/Domain/Board.cs`
- [X] T030 [US1] Implementar `PlayResult` (`PlayResult.Game`, `PlayResult.Rejection`) en `src/TicTacToe.Core/Domain/PlayResult.cs` y `Game` con `Game.New()`, `Game.Board`, `Game.CurrentPlayer`, `Game.Status`, `Game.MoveCount` y `Play` para jugadas en casillas libres: victoria → `XWon`/`OWon`, si no cambia el turno (data-model.md `Game`, `PlayResult`; los rechazos se agregan en US3 y el empate en US2) en `src/TicTacToe.Core/Domain/Game.cs`
- [X] T031 [P] [US1] Implementar `CellInput` (`CellInput.Cell`, `CellInput.Rejection`) y `CellInputParser.Parse` mínimo: exactamente "1"–"9" → casilla; cualquier otra cosa → `InvalidFormat` (data-model.md `CellInput`; las reglas completas se agregan en US3) en `src/TicTacToe.Core/Input/CellInputParser.cs`
- [X] T032 [P] [US1] Implementar `BoardRenderer` como clase estática sin estado con una función pura `Render(Board)` (tablero → 5 líneas, formato de "Tablero" en contracts/console-protocol.md; no se inyecta ni se registra en el contenedor, igual que `ObservabilityValues`) en `src/TicTacToe.Core/Session/BoardRenderer.cs`
- [X] T033 [US1] Implementar `GameSession.Run()` para una partida, según "Secuencia" de contracts/console-protocol.md: log y métrica de partida iniciada (partida 1); tablero y turno antes de cada jugada; `null` → log `GameAbandoned` con `Game.MoveCount` y fin; entrada rechazada por el parser → volver a pedir sin mensaje (los mensajes se agregan en US3); jugada aceptada → log `MoveAccepted`; al terminar: tablero final, "Ganó X/O", log `GameFinished` y métrica con `ObservabilityValues`, y `InMemoryGameResultLog.Add` con `GameResultRecord.GameNumber`, `GameResultRecord.Result`, `GameResultRecord.Winner`, `GameResultRecord.MoveCount` (data-model.md); luego `Run()` termina, en `src/TicTacToe.Core/Session/GameSession.cs`
- [X] T034 [P] [US1] Implementar `ConsoleGameIO` (`IGameIO` sobre `System.Console`) en `src/TicTacToe.ConsoleApp/ConsoleGameIO.cs`
- [X] T035 [US1] Implementar `Program.cs`: `Console.OutputEncoding`/`InputEncoding` UTF-8, `ServiceCollection` con `AddTicTacToe()`, logging de consola a stderr (`LogToStandardErrorThreshold = Trace`, nivel mínimo `Warning`), `ConsoleGameIO` como `IGameIO`, y `GameSession.Run()` (research.md R5, R10) en `src/TicTacToe.ConsoleApp/Program.cs`
- [X] T036 [US1] Ejecutar los gates y el filtro de la Independent Test de US1 (todo en verde)

**Checkpoint**: US1 jugable y testeada por sí sola (MVP)

---

## Phase 4: User Story 2 - Terminar en empate (Priority: P1)

**Goal**: detectar el empate, con la victoria evaluada antes que el empate.

**Independent Test**: `dotnet test --filter "Feature=001&(Scenario=US2-AS1|Scenario=EC2)"` (EC2 se
escribe en US1, T027, y debe seguir en verde al agregar el empate)

### Tests for User Story 2 ⚠️

- [X] T037 [US2] Escribir el test de US2-AS1 (tablero final, "Empate", log EventId 4 `Result=draw` `MoveCount=9`, métrica `result=draw`, registro `draw` sin ganador) en `tests/TicTacToe.Tests/Feature001/US2_EmpateTests.cs`
- [X] T038 [US2] Ejecutar `dotnet test --filter "Feature=001"` y confirmar que US2-AS1 falla (Red)

### Implementation for User Story 2

- [X] T039 [US2] Agregar `Board.IsFull` (data-model.md `Board`) en `src/TicTacToe.Core/Domain/Board.cs`
- [X] T040 [US2] Agregar a `Game.Play` el empate (`Game.Status = Draw`) evaluado después del ganador (FR-007; data-model.md `Game`) en `src/TicTacToe.Core/Domain/Game.cs`
- [X] T041 [US2] Mostrar "Empate" y registrar `Result=draw` y `GameResultRecord.Winner = null` cuando la partida termina en `Draw` en `src/TicTacToe.Core/Session/GameSession.cs`
- [X] T042 [US2] Ejecutar los gates y el filtro de la Independent Test de US2

**Checkpoint**: US1 y US2 funcionan por separado

---

## Phase 5: User Story 3 - Rechazar jugadas inválidas (Priority: P2)

**Goal**: rechazar casillas ocupadas, fuera de rango y con formato inválido, con mensaje,
log y métrica, sin cambiar tablero, turno ni cantidad de jugadas; interpretar la entrada según
FR-008.

**Independent Test**: `dotnet test --filter "Feature=001&(Scenario~US3|Scenario=EC1|Scenario=EC3|Scenario=EC6|Scenario=EC7|Scenario=EC10|Scenario=EC11|Scenario=EC12|Scenario=EC13)"`

### Tests for User Story 3 ⚠️

- [X] T043 [US3] Escribir los tests de US3-AS1, US3-AS2 (`[Theory]` con "0" y "10") y US3-AS3 (mensaje, tablero sin cambios y mismo turno; log EventId 3 con `Reason` y sin el texto ingresado; métrica `moves.rejected` con `reason`; en AS3, `MoveCount` sin contar el rechazo) en `tests/TicTacToe.Tests/Feature001/US3_JugadasInvalidasTests.cs`
- [X] T044 [P] [US3] Escribir los tests de los rechazos EC1 (`[Theory]` "a", "", "5x"), EC6 ("-3"), EC7 (`[Theory]` "2.5", "2,5") y EC12 ("99999999999") con mensaje, motivo exacto y log sin el texto ingresado, en `tests/TicTacToe.Tests/Feature001/EdgeCaseTests.cs`
- [X] T045 [US3] Escribir los tests de las entradas aceptadas como casilla 5: EC3 (" 5 "), EC10 ("+5"), EC11 ("05") y EC13 ("\t5\t"), con log EventId 2 `Cell=5`, en `tests/TicTacToe.Tests/Feature001/EdgeCaseTests.cs`
- [X] T046 [US3] Ejecutar `dotnet test --filter "Feature=001"` y confirmar que los tests de T043–T045 fallan (Red)

### Implementation for User Story 3

- [X] T047 [P] [US3] Completar `CellInputParser.Parse` con las reglas de FR-008: `Trim()` (espacios y tabulaciones), `^[+-]?[0-9]+$` con dígitos ASCII, signo "+" y ceros a la izquierda, rango 1–9 sin convertir a `int` (`OutOfRange` para cualquier otro entero), `InvalidFormat` para el resto (data-model.md `CellInput`; research.md R3) en `src/TicTacToe.Core/Input/CellInputParser.cs`
- [X] T048 [P] [US3] Agregar a `Game.Play` los rechazos `OutOfRange` y `Occupied`, devolviendo la misma instancia de `Game` en `PlayResult.Game` y sin cambiar `Game.MoveCount` (data-model.md `Game`, `PlayResult`) en `src/TicTacToe.Core/Domain/Game.cs`
- [X] T049 [US3] Agregar a `GameSession` el flujo de rechazo: mensaje de `Messages` (casilla ocupada con el número o casilla inválida), log `MoveRejected` y métrica con `ObservabilityValues.Reason` (sin el texto ingresado), y volver a mostrar el tablero sin cambios con el mismo turno, en `src/TicTacToe.Core/Session/GameSession.cs`
- [X] T050 [US3] Ejecutar los gates y el filtro de la Independent Test de US3

**Checkpoint**: US1, US2 y US3 funcionan por separado

---

## Phase 6: User Story 4 - Jugar otra partida (Priority: P3)

**Goal**: preguntar "¿Jugar otra partida? (s/n)", empezar una partida nueva con X o despedirse;
fin de entrada en la pregunta sin abandono.

**Independent Test**: `dotnet test --filter "Feature=001&(Scenario~US4|Scenario=EC4|Scenario=EC8)"`

### Tests for User Story 4 ⚠️

- [X] T051 [US4] Escribir los tests de US4-AS1 ("s" → tablero vacío y "Turno de X"; log EventId 1 `GameNumber=2`; `games.started` total 2), US4-AS2 ("n" → "¡Hasta luego!" y fin) y US4-AS3 (tras "Ganó X", la segunda partida empieza con "Turno de X") en `tests/TicTacToe.Tests/Feature001/US4_JugarOtraPartidaTests.cs`
- [X] T052 [P] [US4] Escribir los tests de EC4 (respuesta inválida repite la pregunta; "S"/"N" y espacios aceptados) y EC8 (la salida contiene `¿Jugar otra partida? (s/n)` después del resultado y antes del fin de entrada; sin despedida, sin EventId 5, se conserva el registro de la partida 1; la aserción de la pregunta es la que hace fallar el test antes de T054) en `tests/TicTacToe.Tests/Feature001/EdgeCaseTests.cs`
- [X] T053 [US4] Ejecutar `dotnet test --filter "Feature=001"` y confirmar que los tests de T051–T052 fallan (Red)

### Implementation for User Story 4

- [X] T054 [US4] Agregar a `GameSession.Run()` el bucle de sesión: después de cada partida, la pregunta de `Messages` con respuesta recortada y sin distinguir mayúsculas; "s" → nueva partida con `Game.New()` y número de partida incrementado; "n" → "¡Hasta luego!" y fin; otra respuesta → repetir; `null` → fin sin despedida ni log de abandono (contracts/console-protocol.md "Secuencia"; research.md R4) en `src/TicTacToe.Core/Session/GameSession.cs`
- [X] T055 [US4] Ejecutar los gates y el filtro de la Independent Test de US4

**Checkpoint**: US1–US4 funcionan por separado

---

## Phase 7: User Story 5 - Registrar el resultado de cada partida (Priority: P3)

**Goal**: el registro de auditoría queda completo con la fecha y hora UTC de finalización
tomada de `TimeProvider`.

**Independent Test**: `dotnet test --filter "Feature=001&Scenario~US5"`

### Tests for User Story 5 ⚠️

- [X] T056 [US5] Escribir los tests de US5-AS1 (partida 1, `x`, ganador X, 5 jugadas, `FinishedAt` igual a la hora del `FakeTimeProvider` y con offset cero), US5-AS2 (`draw`, sin ganador, 9 jugadas, `FinishedAt`) y US5-AS3 (dos partidas → 2 registros en orden, partidas 1 y 2, cada uno con su `FinishedAt`; usar `FakeTimeProvider.AutoAdvanceAmount` para que las horas difieran de forma determinística) en `tests/TicTacToe.Tests/Feature001/US5_RegistroDeResultadosTests.cs`
- [X] T057 [US5] Ejecutar `dotnet test --filter "Feature=001"` y confirmar que los tests de T056 fallan (Red: `GameResultRecord.FinishedAt` todavía no existe)

### Implementation for User Story 5

- [X] T058 [US5] Agregar `GameResultRecord.FinishedAt` (data-model.md `GameResultRecord`) en `src/TicTacToe.Core/Observability/GameResultRecord.cs`
- [X] T059 [US5] Inyectar `TimeProvider` en `GameSession` y completar `GameResultRecord.FinishedAt` con `GetUtcNow()` al terminar cada partida en `src/TicTacToe.Core/Session/GameSession.cs`; registrar `TimeProvider.System` con `TryAddSingleton` en `src/TicTacToe.Core/TicTacToeServiceCollectionExtensions.cs` (research.md R8)
- [X] T060 [US5] Ejecutar los gates y el filtro de la Independent Test de US5

**Checkpoint**: todas las historias funcionan por separado

---

## Phase 8: Polish & Cross-Cutting Concerns

**Purpose**: trazabilidad completa, documentación y validación final

- [X] T061 [P] Verificar que cada uno de los 35 IDs de la spec (US1-AS1…US5-AS3, EC1…EC13) tiene al menos un test con `[Trait("Scenario", "<ID>")]` y `[Trait("Feature", "001")]`, buscando los traits en `tests/TicTacToe.Tests/Feature001/`; agregar los que falten
- [X] T062 [P] Agregar a `README.md` cómo compilar, testear (`dotnet test --filter "Feature=001"`) y jugar (`dotnet run --project src/TicTacToe.ConsoleApp`)
- [X] T063 Ejecutar la validación manual de [quickstart.md](./quickstart.md), incluidos SC-001 y SC-005, y anotar el resultado en el PR
- [X] T064 Ejecutar los gates finales y `dotnet test --filter "Feature=001"` (Definición de Terminado de feature, Principio V)

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: sin dependencias.
- **Foundational (Phase 2)**: depende de Setup; bloquea todas las historias.
- **US1 (Phase 3)**: depende de Foundational.
- **US2 (Phase 4)**, **US3 (Phase 5)**: dependen de US1 (amplían `Board`, `Game` y el bucle de
  `GameSession`).
- **US4 (Phase 6)**: depende de US1 (envuelve el bucle de una partida).
- **US5 (Phase 7)**: depende de US1 (registro) y de US4 (US5-AS3 juega dos partidas).
- **Polish (Phase 8)**: depende de todas las historias.

### User Story Dependencies

```text
Setup → Foundational → US1 ─┬─> US2
                            ├─> US3
                            └─> US4 ──> US5
```

US2, US3 y US4 son independientes entre sí, pero todas tocan `GameSession.cs` y
`EdgeCaseTests.cs`: si se trabajan en paralelo, hay que integrar esos dos archivos con cuidado.

### Within Each User Story

- Tests primero, y confirmar que fallan (Red) antes de implementar (Principio II).
- Dominio (`Board`, `Game`, parser) antes de `GameSession`.
- Cada tarea termina con los gates en verde (Principio V).

### Parallel Opportunities

- Setup: T002 y T003.
- Foundational: T009–T011; luego T013–T017 entre sí; T020, T021 y T023 entre sí.
- US1: T027 en paralelo con T025/T026; T029, T031 y T032 entre sí; T034 en paralelo con el
  dominio.
- US3: T044 en paralelo con T043; T047 y T048 entre sí.
- US4: T052 en paralelo con T051.
- Polish: T061 y T062.

---

## Parallel Example: User Story 1

```bash
# Tests de US1 (archivos distintos):
Task: "Tests de US1-AS1..AS4 y US1-AS5..AS12 en tests/TicTacToe.Tests/Feature001/US1_JugarHastaGanarTests.cs"
Task: "Tests de EC2, EC5 y EC9 en tests/TicTacToe.Tests/Feature001/EdgeCaseTests.cs"

# Dominio y renderer de US1 (archivos distintos):
Task: "Board en src/TicTacToe.Core/Domain/Board.cs"
Task: "CellInputParser mínimo en src/TicTacToe.Core/Input/CellInputParser.cs"
Task: "BoardRenderer en src/TicTacToe.Core/Session/BoardRenderer.cs"
Task: "ConsoleGameIO en src/TicTacToe.ConsoleApp/ConsoleGameIO.cs"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Phase 1: Setup.
2. Phase 2: Foundational.
3. Phase 3: US1 (tests en rojo → implementación → verde).
4. **STOP and VALIDATE**: filtro de US1 y una partida manual con victoria.

### Incremental Delivery

1. Setup + Foundational.
2. US1 → MVP jugable (victorias).
3. US2 → empates.
4. US3 → entradas inválidas y FR-008 completo.
5. US4 → varias partidas por sesión.
6. US5 → auditoría con fecha UTC.
7. Polish → trazabilidad de los 35 IDs y validación manual.

---

## Notes

- [P] tasks = different files, no dependencies
- [Story] label maps task to specific user story for traceability
- Los tests de una historia no dependen de textos de pantalla de historias posteriores:
  verifican secuencias de líneas, no la última línea de la salida.
- Los IDs de escenario y la observabilidad esperada están en spec.md y en
  contracts/observability.md; las tareas los citan en lugar de copiarlos.
- Verify tests fail before implementing
- Commit after each task or logical group
- Stop at any checkpoint to validate story independently
