# Contract: observabilidad

Nombres, identificadores y valores que los tests verifican. Implementa la sección "Observability
Requirements" de la [spec](../spec.md).

Reglas:

- Valores exactos en logs, métricas y auditoría: resultado `x` | `o` | `draw`; motivo
  `occupied` | `out_of_range` | `invalid_format`; jugador `X` | `O`. Salen de
  `ObservabilityValues` ([data-model.md](../data-model.md#observabilityvalues)).
- "Cantidad de jugadas" (`MoveCount`) cuenta solo jugadas aceptadas.
- Sin datos sensibles: ningún log contiene el texto crudo que ingresó el usuario; ante un
  rechazo solo se registra el motivo.

## Logs — categoría `TicTacToe.Session.GameSession`

| EventId | Nombre | Nivel | Propiedades estructuradas | Plantilla |
|---------|--------|-------|---------------------------|-----------|
| 1 | `GameStarted` | Information | `GameNumber` | `Partida {GameNumber} iniciada` |
| 2 | `MoveAccepted` | Information | `GameNumber`, `Player`, `Cell` | `Partida {GameNumber}: {Player} jugó en {Cell}` |
| 3 | `MoveRejected` | Warning | `GameNumber`, `Player`, `Reason` | `Partida {GameNumber}: jugada de {Player} rechazada ({Reason})` |
| 4 | `GameFinished` | Information | `GameNumber`, `Result`, `MoveCount` | `Partida {GameNumber} terminada: {Result} en {MoveCount} jugadas` |
| 5 | `GameAbandoned` | Warning | `GameNumber`, `MoveCount` | `Partida {GameNumber} abandonada; jugadas aceptadas: {MoveCount}` |

Tipos de las propiedades: `GameNumber`, `Cell` y `MoveCount` son enteros; `Player`, `Reason` y
`Result` son `string` con los valores exactos de arriba.

Los tests verifican `EventId`, `Level` y las propiedades estructuradas (no el texto). En los
rechazos, verifican además que ninguna propiedad ni el mensaje contengan el texto ingresado.

## Métricas — Meter `TicTacToe`

| Instrumento | Tipo | Unidad | Tags |
|-------------|------|--------|------|
| `tictactoe.games.started` | `Counter<long>` | `{game}` | — |
| `tictactoe.games.finished` | `Counter<long>` | `{game}` | `result` = `x` \| `o` \| `draw` |
| `tictactoe.moves.rejected` | `Counter<long>` | `{move}` | `reason` = `occupied` \| `out_of_range` \| `invalid_format` |

Cada medición suma 1. Las partidas abandonadas no tienen métrica (decisión de la spec).

## Auditoría — `InMemoryGameResultLog`

Un `GameResultRecord` por partida terminada (victoria o empate), en orden; ninguno por
partida abandonada. `Result` = `x` | `o` | `draw`; `FinishedAt` en UTC. Campos en
[data-model.md](../data-model.md#gameresultrecord-auditoría).

## Esperado por escenario

| ID | Logs (EventId: propiedades clave) | Métricas | Auditoría |
|----|-----------------------------------|----------|-----------|
| US1-AS1 | 1 | `games.started` +1 | — |
| US1-AS2, US1-AS3 | 2 | — | — |
| US1-AS4 | — | — | — |
| US1-AS5, AS7, AS9, AS11 | 4: `Result=x` | `games.finished` +1 `result=x` | 1 registro `x` |
| US1-AS6, AS8, AS10, AS12 | 4: `Result=o` | `games.finished` +1 `result=o` | 1 registro `o` |
| US2-AS1 | 4: `Result=draw` | `games.finished` +1 `result=draw` | 1 registro `draw` |
| US3-AS1 | 3: `Reason=occupied` | `moves.rejected` +1 `reason=occupied` | — |
| US3-AS2 | 3: `Reason=out_of_range` | `moves.rejected` +1 `reason=out_of_range` | — |
| US3-AS3 | 3: `Reason=occupied`; 2: `Cell=1` | `moves.rejected` +1 `reason=occupied` | — |
| US4-AS1, US4-AS3 | 1: `GameNumber=2` | `games.started` total 2 | — |
| US4-AS2 | — | — | — |
| US5-AS1 | 4: `Result=x`, `MoveCount=5` | `games.finished` +1 `result=x` | partida 1, `x`, ganador X, 5 jugadas, `FinishedAt` = hora del `FakeTimeProvider` (UTC) |
| US5-AS2 | 4: `Result=draw`, `MoveCount=9` | `games.finished` +1 `result=draw` | `draw`, sin ganador, 9 jugadas |
| US5-AS3 | 4 ×2 | `games.finished` total 2 | 2 registros, partidas 1 y 2 |
| EC1, EC7 | 3: `Reason=invalid_format` | `moves.rejected` +1 `reason=invalid_format` | — |
| EC2 | 4: `Result=x`, `MoveCount=9` | `games.finished` +1 `result=x` | 1 registro `x` |
| EC3, EC10, EC11, EC13 | 2: `Cell=5` | — | — |
| EC4 | — | — | — |
| EC5 | 5: `MoveCount` = jugadas hechas | — | ningún registro |
| EC6, EC12 | 3: `Reason=out_of_range` | `moves.rejected` +1 `reason=out_of_range` | — |
| EC8 | sin EventId 5 | — | se conserva el registro de la partida 1 |
| EC9 | 5: `MoveCount=0` | — | ningún registro |
