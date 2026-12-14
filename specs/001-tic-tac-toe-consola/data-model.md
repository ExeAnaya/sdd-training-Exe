# Data Model: Tic Tac Toe de consola

Todos los tipos viven en `TicTacToe.Core` y son inmutables salvo donde se indica.

## Player

`enum Player { X, O }`

- `Other()` (extensión o método): X ↔ O.

## Board

`record Board` — 9 casillas en orden de lectura (índice 1–9 para el dominio).

| Campo | Tipo | Regla |
|-------|------|-------|
| `Cells` | `ImmutableArray<Player?>` (longitud 9) | `null` = casilla vacía |

- `Board.Empty`: las 9 casillas vacías.
- `Player? this[int cell]`: casilla 1–9.
- `Board With(int cell, Player player)`: nuevo tablero con la casilla marcada (precondición:
  casilla vacía y en rango; la valida `Game`).
- `bool IsFull`: no quedan casillas vacías.
- `Player? Winner`: el jugador que ocupa por completo alguna de las 8 líneas, o `null`.

**Líneas ganadoras** (FR-005): filas `1-2-3`, `4-5-6`, `7-8-9`; columnas `1-4-7`, `2-5-8`,
`3-6-9`; diagonales `1-5-9`, `3-5-7`.

## GameStatus

`enum GameStatus { InProgress, XWon, OWon, Draw }`

## Game

`record Game` — una partida.

| Campo | Tipo | Regla |
|-------|------|-------|
| `Board` | `Board` | empieza en `Board.Empty` (FR-002) |
| `CurrentPlayer` | `Player` | empieza en `X` (FR-002) |
| `Status` | `GameStatus` | empieza en `InProgress` |
| `MoveCount` | `int` | 0–9; jugadas aceptadas |

- `Game.New()`: partida nueva.
- `PlayResult Play(int cell)`:
  - si `Status != InProgress` → precondición violada (no ocurre en el flujo de `GameSession`);
  - si `cell` no está en 1–9 → rechazo `OutOfRange`;
  - si la casilla está ocupada → rechazo `Occupied`;
  - si no: marca la casilla, `MoveCount + 1`, y evalúa en este orden (FR-007):
    1. hay ganador → `XWon`/`OWon`;
    2. tablero lleno → `Draw`;
    3. si no → `InProgress` y `CurrentPlayer = CurrentPlayer.Other()` (FR-003).
  - Al terminar la partida `CurrentPlayer` no cambia (queda el que hizo la última jugada).

### Transiciones de estado

```text
InProgress --jugada aceptada, sin línea, tablero no lleno--> InProgress (cambia turno)
InProgress --jugada aceptada que completa una línea-------> XWon | OWon
InProgress --jugada aceptada que llena sin línea----------> Draw
InProgress --jugada rechazada-----------------------------> InProgress (misma instancia)
```

"Abandonada" no es un estado de `Game`: es un evento de `GameSession` cuando la entrada se
cierra con la partida en `InProgress` (EC5).

## MoveRejection

`enum MoveRejection { Occupied, OutOfRange, InvalidFormat }`

## PlayResult

`record PlayResult(Game Game, MoveRejection? Rejection)`

- Aceptada: `Rejection == null`, `Game` es la partida nueva.
- Rechazada: `Rejection != null`, `Game` es la misma instancia recibida (tablero y turno sin
  cambios — FR-008).

## CellInput (resultado del parser)

`record CellInput(int? Cell, MoveRejection? Rejection)` — exactamente uno de los dos tiene
valor. Reglas en [research.md](./research.md) R3: entero en 1–9 → `Cell`; entero fuera de rango
(incluidos negativos) → `OutOfRange`; cualquier otra cosa → `InvalidFormat`.

## GameResultRecord (auditoría)

`record GameResultRecord`

| Campo | Tipo | Regla |
|-------|------|-------|
| `GameNumber` | `int` | número de partida en la sesión, empieza en 1, consecutivo |
| `Result` | `GameStatus` | `XWon`, `OWon` o `Draw` (nunca `InProgress`) |
| `Winner` | `Player?` | `X`, `O` o `null` si `Draw` |
| `MoveCount` | `int` | 5–9 |
| `FinishedAt` | `DateTimeOffset` | `TimeProvider.GetUtcNow()` al terminar |

## InMemoryGameResultLog (auditoría) — mutable

- `void Add(GameResultRecord record)`
- `IReadOnlyList<GameResultRecord> Records` — en orden de inserción.
- Mutabilidad justificada: es el almacén de la sesión (spec: registro en memoria).

## GameSession — estado de instancia

- Contador de partidas (`int`, empieza en 0 y se incrementa al iniciar cada partida).
- No guarda otro estado entre partidas; cada partida empieza con `Game.New()`.
