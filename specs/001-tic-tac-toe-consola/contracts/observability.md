# Contract: observabilidad

Nombres e identificadores que los tests verifican. Implementa la sección "Observability
Requirements" de la [spec](../spec.md). No se registran datos sensibles: solo número de
partida, jugador (X/O), casilla, motivo, resultado y cantidad de jugadas.

## Logs — categoría `TicTacToe.Session.GameSession`

| EventId | Nombre | Nivel | Propiedades estructuradas | Plantilla |
|---------|--------|-------|---------------------------|-----------|
| 1 | `GameStarted` | Information | `GameNumber` | `Partida {GameNumber} iniciada` |
| 2 | `MoveAccepted` | Information | `GameNumber`, `Player`, `Cell` | `Partida {GameNumber}: {Player} jugó en {Cell}` |
| 3 | `MoveRejected` | Warning | `GameNumber`, `Player`, `Reason` | `Partida {GameNumber}: jugada de {Player} rechazada ({Reason})` |
| 4 | `GameFinished` | Information | `GameNumber`, `Result`, `MoveCount` | `Partida {GameNumber} terminada: {Result} en {MoveCount} jugadas` |
| 5 | `GameAbandoned` | Warning | `GameNumber`, `MoveCount` | `Partida {GameNumber} abandonada tras {MoveCount} jugadas` |

Valores: `Player` = `X`/`O`; `Reason` = `Occupied`/`OutOfRange`/`InvalidFormat`;
`Result` = `XWon`/`OWon`/`Draw`.

Los tests verifican `EventId`, `Level` y las propiedades estructuradas (no el texto).

## Métricas — Meter `TicTacToe`

| Instrumento | Tipo | Unidad | Tags |
|-------------|------|--------|------|
| `tictactoe.games.started` | `Counter<long>` | `{game}` | — |
| `tictactoe.games.finished` | `Counter<long>` | `{game}` | `result` = `x` \| `o` \| `draw` |
| `tictactoe.moves.rejected` | `Counter<long>` | `{move}` | `reason` = `occupied` \| `out_of_range` \| `invalid_format` |

Cada medición suma 1.

## Auditoría — `InMemoryGameResultLog`

Un `GameResultRecord` por partida terminada (victoria o empate), en orden; ninguno por
partida abandonada. Campos en [data-model.md](../data-model.md#gameresultrecord-auditoría).

## Correspondencia con la spec

| Spec | Log (EventId) | Métrica | Auditoría |
|------|---------------|---------|-----------|
| Partida iniciada | 1 | `games.started` +1 | — |
| Jugada aceptada | 2 | — | — |
| Jugada rechazada | 3 | `moves.rejected` +1 (`reason`) | — |
| Partida terminada | 4 | `games.finished` +1 (`result`) | 1 registro |
| Partida abandonada | 5 | — | ninguno |
