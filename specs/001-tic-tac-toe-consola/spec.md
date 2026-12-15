# Feature Specification: Tic Tac Toe de consola para dos jugadores

**Feature Branch**: `001-tic-tac-toe-consola` (directorio de la spec; no se creó rama de git)

**Created**: 2026-12-14

**Status**: Draft

**Input**: User description: "Un juego de Tic Tac Toe de consola para dos jugadores en la misma
computadora. Tablero de 3x3. Empieza X y los turnos se alternan. Gana quien complete una fila,
una columna o una diagonal. Si se llena el tablero sin ganador, es empate. Una jugada en una
casilla ocupada o fuera del tablero se rechaza con un mensaje claro, y el turno no cambia. Al
terminar la partida, se puede jugar otra. Se registra el resultado de cada partida (ganador o
empate)."

## Clarifications

### Session 2026-12-14

- Q: ¿El registro de resultados tiene que conservarse después de cerrar el programa, o alcanza
  con que exista en memoria mientras el programa está abierto? → A: Solo en memoria, durante la
  sesión; se pierde al cerrar el programa.
- Q: ¿Qué hace el juego cuando un jugador ingresa un número negativo o decimal como casilla?
  → A: Se rechaza con el mismo mensaje "La casilla debe ser un número del 1 al 9." y el turno
  no cambia; un negativo cuenta como motivo `out_of_range` y un decimal como `invalid_format`.

## User Scenarios & Testing *(mandatory)*

Dos personas comparten la misma computadora y se turnan el teclado. Cada casilla del tablero se
identifica con un número del 1 al 9 en orden de lectura (izquierda a derecha, arriba hacia
abajo):

```text
 1 | 2 | 3
---+---+---
 4 | 5 | 6
---+---+---
 7 | 8 | 9
```

En los escenarios, un tablero se escribe fila por fila separando las filas con `/`, y `_` indica
una casilla vacía. Por ejemplo, `X X _ / O O _ / _ _ _` tiene X en 1 y 2, y O en 4 y 5. Los
textos exactos y el orden de la pantalla están en "Textos y secuencia de pantalla".

### User Story 1 - Jugar una partida hasta que alguien gane (Priority: P1)

Dos jugadores juegan una partida en un tablero de 3x3. Empieza X, los turnos se alternan entre X
y O, y en cada turno el sistema muestra el tablero y a quién le toca. Cuando un jugador completa
una fila, una columna o una diagonal con su símbolo, el sistema muestra el tablero final, anuncia
al ganador y la partida termina.

**Why this priority**: es el núcleo del juego; sin esto no hay producto.

**Independent Test**: se puede probar jugando una secuencia de jugadas válidas que termine en
victoria y verificando el tablero, los turnos y el anuncio del ganador.

**Acceptance Scenarios**:

1. **US1-AS1** — **Given** se inicia una partida nueva, **When** se muestra el primer turno,
   **Then** el tablero está vacío (todas las casillas muestran su número) y se muestra
   "Turno de X".
2. **US1-AS2** — **Given** el tablero vacío y turno de X, **When** X juega en 5, **Then** la
   casilla 5 queda marcada con X y se muestra "Turno de O".
3. **US1-AS3** — **Given** el tablero `_ _ _ / _ X _ / _ _ _` y turno de O, **When** O juega en
   1, **Then** la casilla 1 queda marcada con O y se muestra "Turno de X".
4. **US1-AS4** — **Given** el tablero `X _ _ / _ O _ / _ _ _` y turno de X, **When** el sistema
   pide la jugada, **Then** muestra exactamente:

   ```text
    X | 2 | 3
   ---+---+---
    4 | O | 6
   ---+---+---
    7 | 8 | 9
   Turno de X
   ```

Escenarios de victoria: cubren las 8 líneas ganadoras. En todos, la jugada completa la línea, el
sistema muestra el tablero final, anuncia exactamente "Ganó X" o "Ganó O" y la partida termina.

5. **US1-AS5** — Fila superior (1-2-3): **Given** `X X _ / O O _ / _ _ _` y turno de X,
   **When** X juega en 3, **Then** el sistema muestra el tablero `X X X / O O _ / _ _ _` y
   anuncia "Ganó X".
6. **US1-AS6** — Fila del medio (4-5-6): **Given** `X _ X / O O _ / X _ _` y turno de O,
   **When** O juega en 6, **Then** el sistema anuncia "Ganó O".
7. **US1-AS7** — Fila inferior (7-8-9): **Given** `O O _ / _ _ _ / X X _` y turno de X,
   **When** X juega en 9, **Then** el sistema anuncia "Ganó X".
8. **US1-AS8** — Columna izquierda (1-4-7): **Given** `O X X / O _ _ / _ X _` y turno de O,
   **When** O juega en 7, **Then** el sistema anuncia "Ganó O".
9. **US1-AS9** — Columna del medio (2-5-8): **Given** `O X _ / _ X _ / O _ _` y turno de X,
   **When** X juega en 8, **Then** el sistema anuncia "Ganó X".
10. **US1-AS10** — Columna derecha (3-6-9): **Given** `X X O / X _ O / _ _ _` y turno de O,
    **When** O juega en 9, **Then** el sistema anuncia "Ganó O".
11. **US1-AS11** — Diagonal principal (1-5-9): **Given** `X O _ / _ X _ / O _ _` y turno de X,
    **When** X juega en 9, **Then** el sistema anuncia "Ganó X".
12. **US1-AS12** — Diagonal secundaria (3-5-7): **Given** `X X O / X O _ / _ _ _` y turno de O,
    **When** O juega en 7, **Then** el sistema anuncia "Ganó O".

---

### User Story 2 - Terminar en empate (Priority: P1)

Si los jugadores llenan las nueve casillas sin que ninguno complete una línea, el sistema muestra
el tablero final, anuncia el empate y la partida termina.

**Why this priority**: sin detección de empate una partida puede quedar sin final; es parte del
mínimo jugable.

**Independent Test**: se puede probar con una secuencia de nueve jugadas válidas sin línea
completa, verificando que se anuncia el empate.

**Acceptance Scenarios**:

1. **US2-AS1** — **Given** el tablero `X O X / X O O / O X _` y turno de X, **When** X juega en
   9, **Then** el sistema muestra el tablero final `X O X / X O O / O X X` (sin ninguna línea
   completa), anuncia "Empate" y la partida termina.

---

### User Story 3 - Rechazar jugadas inválidas (Priority: P2)

Si un jugador elige una casilla ocupada o escribe algo que no es una casilla del 1 al 9, el
sistema rechaza la jugada con un mensaje que explica el motivo, vuelve a mostrar el tablero sin
cambios y el turno sigue siendo del mismo jugador.

**Why this priority**: protege la integridad de la partida; sin esto un error de tipeo arruina el
juego, pero el juego básico se puede demostrar sin él.

**Independent Test**: se puede probar intentando jugar en una casilla ocupada y con entradas
fuera de rango, verificando el mensaje, el tablero y el turno.

**Acceptance Scenarios**:

1. **US3-AS1** — **Given** el tablero `_ _ _ / _ X _ / _ _ _` y turno de O, **When** O elige la
   casilla 5, **Then** el sistema muestra "La casilla 5 ya está ocupada. Elegí otra.", vuelve a
   mostrar el tablero sin cambios y "Turno de O".
2. **US3-AS2** — **Given** el tablero vacío y turno de X, **When** X ingresa "0" o "10" (cada uno
   en su propio caso de prueba), **Then** el sistema muestra "La casilla debe ser un número del
   1 al 9.", vuelve a mostrar el tablero sin cambios y "Turno de X".
3. **US3-AS3** — **Given** el tablero `_ _ _ / _ X _ / _ _ _` y turno de O, **When** O ingresa
   "5" (rechazada por ocupada) y después "1", **Then** la casilla 1 queda marcada con O, se
   muestra "Turno de X" y la partida lleva 2 jugadas (el rechazo no cuenta).

---

### User Story 4 - Jugar otra partida (Priority: P3)

Al terminar una partida (por victoria o empate), el sistema pregunta si se quiere jugar otra. Si
la respuesta es sí, empieza una partida nueva con el tablero vacío y turno de X; si es no, el
programa se despide con "¡Hasta luego!" y termina.

**Why this priority**: mejora la experiencia de uso, pero una sola partida ya entrega valor.

**Independent Test**: se puede probar terminando una partida y respondiendo sí o no a la
pregunta de jugar otra.

**Acceptance Scenarios**:

1. **US4-AS1** — **Given** una partida terminó, **When** el jugador responde "s" a "¿Jugar otra
   partida? (s/n)", **Then** comienza una partida nueva con el tablero vacío y "Turno de X".
2. **US4-AS2** — **Given** una partida terminó, **When** el jugador responde "n", **Then** el
   sistema muestra "¡Hasta luego!" y el programa termina.
3. **US4-AS3** — **Given** la primera partida terminó con "Ganó X" (X hizo la última jugada),
   **When** el jugador responde "s", **Then** la segunda partida empieza con el tablero vacío y
   "Turno de X" (no se continúa la alternancia de la partida anterior).

---

### User Story 5 - Registrar el resultado de cada partida (Priority: P3)

Cada vez que una partida termina, el sistema guarda un registro de auditoría con su resultado:
quién ganó o si fue empate.

**Why this priority**: es un requisito de trazabilidad, no afecta la jugabilidad inmediata.

**Independent Test**: se puede probar jugando partidas hasta su fin y verificando que existe un
registro por partida con el resultado correcto.

**Acceptance Scenarios**:

1. **US5-AS1** — **Given** la partida 1 con el tablero `X X _ / O O _ / _ _ _` y turno de X,
   **When** X juega en 3, **Then** se guarda un registro con número de partida 1, resultado `x`,
   ganador X, 5 jugadas y la fecha y hora UTC de finalización.
2. **US5-AS2** — **Given** la partida 1 con el tablero `X O X / X O O / O X _` y turno de X,
   **When** X juega en 9, **Then** se guarda un registro con resultado `draw`, sin ganador y 9
   jugadas.
3. **US5-AS3** — **Given** se juegan dos partidas seguidas en la misma sesión, **When** ambas
   terminan, **Then** existen dos registros, uno por partida, en el orden en que se jugaron y
   con números de partida 1 y 2.

---

### Edge Cases

- **EC1** — Entrada no numérica o vacía (por ejemplo "a", "" o "5x") en el turno de un jugador:
  se rechaza con "La casilla debe ser un número del 1 al 9." (motivo `invalid_format`); el
  tablero y el turno no cambian.
- **EC2** — Victoria en la novena jugada: **Given** `X O X / O X O / O X _` y turno de X,
  **When** X juega en 9 (llena el tablero y completa la diagonal 1-5-9), **Then** el sistema
  anuncia "Ganó X", no "Empate".
- **EC3** — Espacios alrededor de un número válido (por ejemplo " 5 "): se acepta como la
  casilla 5.
- **EC4** — Respuesta distinta de "s" o "n" a "¿Jugar otra partida? (s/n)": se vuelve a hacer
  la pregunta sin iniciar ni terminar nada. Se aceptan mayúsculas ("S", "N") y espacios
  alrededor.
- **EC5** — La entrada se cierra en medio de una partida (después de al menos una jugada): el
  programa termina sin errores y sin despedida, la partida se considera abandonada y no se
  guarda registro de resultado para ella.
- **EC6** — Número negativo (por ejemplo "-3"): se rechaza con "La casilla debe ser un número
  del 1 al 9." (motivo `out_of_range`); el tablero y el turno no cambian.
- **EC7** — Número decimal (por ejemplo "2.5" o "2,5"): se rechaza con "La casilla debe ser un
  número del 1 al 9." (motivo `invalid_format`); el tablero y el turno no cambian.
- **EC8** — La entrada se cierra mientras se espera la respuesta a "¿Jugar otra partida? (s/n)":
  el programa termina sin errores y sin despedida; la partida anterior ya terminó, así que
  conserva su registro y no se considera abandonada.
- **EC9** — La entrada se cierra en el primer turno de una partida, sin ninguna jugada: el
  programa termina sin errores, la partida se considera abandonada con 0 jugadas y no se guarda
  registro de resultado.
- **EC10** — Número con signo "+" (por ejemplo "+5"): se acepta como la casilla 5.
- **EC11** — Número con ceros a la izquierda (por ejemplo "05"): se acepta como la casilla 5.
- **EC12** — Entero demasiado grande (por ejemplo "99999999999"): se rechaza con "La casilla
  debe ser un número del 1 al 9." (motivo `out_of_range`); el tablero y el turno no cambian.
- **EC13** — Tabulaciones alrededor de un número válido (por ejemplo "\t5\t"): se recortan y se
  acepta como la casilla 5.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: El sistema MUST ofrecer un tablero de 3x3 con casillas identificadas del 1 al 9
  en orden de lectura.
- **FR-002**: El sistema MUST iniciar cada partida con el tablero vacío y el turno de X,
  también las partidas siguientes de una misma sesión (US4-AS3).
- **FR-003**: El sistema MUST alternar el turno entre X y O después de cada jugada aceptada.
- **FR-004**: El sistema MUST mostrar el tablero y "Turno de X" o "Turno de O" antes de cada
  jugada, incluida la que sigue a un rechazo; las casillas ocupadas muestran su símbolo y las
  vacías su número.
- **FR-005**: El sistema MUST declarar ganador al jugador que complete cualquiera de las 8
  líneas (3 filas, 3 columnas, 2 diagonales), mostrar el tablero final, anunciar exactamente
  "Ganó X" o "Ganó O" y terminar la partida.
- **FR-006**: El sistema MUST declarar empate cuando las 9 casillas estén ocupadas sin ninguna
  línea completa, mostrar el tablero final, anunciar "Empate" y terminar la partida.
- **FR-007**: El sistema MUST evaluar la victoria antes que el empate en cada jugada (EC2).
- **FR-008**: El sistema MUST interpretar la entrada de una jugada así, después de recortar
  espacios y tabulaciones:
  - un entero (con signo "+" o "-" opcional y ceros a la izquierda permitidos) entre 1 y 9 es
    una casilla;
  - un entero fuera de 1–9, incluidos negativos y enteros de cualquier tamaño, se rechaza con
    motivo `out_of_range`;
  - cualquier otra entrada (vacía, letras, decimales) se rechaza con motivo `invalid_format`;
  - una casilla ya ocupada se rechaza con motivo `occupied`.
  Un rechazo MUST NOT modificar el tablero, el turno ni la cantidad de jugadas.
- **FR-009**: Al terminar una partida, el sistema MUST preguntar "¿Jugar otra partida? (s/n)" y
  actuar según la respuesta ("s" o "n", sin distinguir mayúsculas y recortando espacios),
  repitiendo la pregunta ante cualquier otra respuesta.
- **FR-010**: El sistema MUST guardar un registro de auditoría por cada partida terminada
  (victoria o empate), y MUST NOT guardarlo para partidas abandonadas.
- **FR-011**: El sistema MUST terminar sin errores y sin despedida si la entrada se cierra en
  cualquier momento (EC5, EC8, EC9).
- **FR-012**: El sistema MUST emitir los logs, métricas y registros de auditoría definidos en
  "Observability Requirements".
- **FR-013**: El sistema MUST NOT mostrar mensajes de bienvenida ni instrucciones: la primera
  salida del programa es el tablero vacío seguido de "Turno de X".

### Textos y secuencia de pantalla

Cada fila es una línea de salida; los textos son exactos.

| Momento | Texto |
|---------|-------|
| Antes de cada jugada | tablero (5 líneas) y `Turno de X` / `Turno de O` |
| Casilla ocupada | `La casilla {n} ya está ocupada. Elegí otra.` |
| Fuera de rango o formato inválido | `La casilla debe ser un número del 1 al 9.` |
| Victoria | tablero final (5 líneas) y `Ganó X` / `Ganó O` |
| Empate | tablero final (5 líneas) y `Empate` |
| Fin de partida | `¿Jugar otra partida? (s/n)` |
| Respuesta "n" | `¡Hasta luego!` |

Formato del tablero: filas ` {a} | {b} | {c}` separadas por `---+---+---` (ver US1-AS4).

Secuencia de una sesión:

1. Tablero vacío y `Turno de X` (sin bienvenida).
2. Se lee una jugada:
   - rechazada → mensaje de rechazo, y de nuevo tablero sin cambios y el mismo turno;
   - aceptada y la partida sigue → tablero actualizado y el turno del otro jugador;
   - aceptada y la partida termina → tablero final y `Ganó X`, `Ganó O` o `Empate`.
3. `¿Jugar otra partida? (s/n)`: "s" vuelve al paso 1 con una partida nueva; "n" muestra
   `¡Hasta luego!` y termina; otra respuesta repite la pregunta.
4. Si la entrada se cierra en cualquier paso, el programa termina sin más salida.

### Observability Requirements

La feature no maneja datos sensibles: no se piden nombres ni datos personales de los jugadores.
Los logs MUST NOT registrar el texto crudo que ingresa el usuario; ante un rechazo solo se
registra el motivo. "Cantidad de jugadas" cuenta solo las jugadas aceptadas.

Valores exactos: resultado `x`, `o`, `draw`; motivo `occupied`, `out_of_range`,
`invalid_format`; jugador `X`, `O`.

**Logs**

| Evento | Nivel | Datos |
|--------|-------|-------|
| Partida iniciada | Information | número de partida |
| Jugada aceptada | Information | número de partida, jugador, casilla |
| Jugada rechazada | Warning | número de partida, jugador, motivo |
| Partida terminada | Information | número de partida, resultado, cantidad de jugadas |
| Partida abandonada | Warning | número de partida, cantidad de jugadas |

**Métricas**

| Métrica | Tipo | Dimensiones |
|---------|------|-------------|
| Partidas iniciadas | Contador | — |
| Partidas terminadas | Contador | resultado (`x`, `o`, `draw`) |
| Jugadas rechazadas | Contador | motivo (`occupied`, `out_of_range`, `invalid_format`) |

Las partidas abandonadas no tienen métrica propia de forma intencional: se distinguen como
partidas iniciadas que no terminaron y quedan en el log de partida abandonada.

**Auditoría**

Un registro de resultado por cada partida terminada, con: número de partida en la sesión,
resultado (`x`, `o`, `draw`), ganador (X, O o ninguno), cantidad de jugadas y fecha y hora de
finalización en UTC. Los registros se guardan solo en memoria durante la sesión y se pierden al
cerrar el programa.

**Observabilidad esperada por escenario**

| ID | Log | Métrica | Auditoría |
|----|-----|---------|-----------|
| US1-AS1 | Partida iniciada | Partidas iniciadas +1 | — |
| US1-AS2, US1-AS3 | Jugada aceptada | — | — |
| US1-AS4 | — | — | — |
| US1-AS5 a US1-AS12 | Partida terminada (`x`/`o`) | Partidas terminadas +1 (`x`/`o`) | Registro con ganador |
| US2-AS1 | Partida terminada (`draw`) | Partidas terminadas +1 (`draw`) | Registro de empate |
| US3-AS1 | Jugada rechazada (`occupied`) | Jugadas rechazadas +1 (`occupied`) | — |
| US3-AS2 | Jugada rechazada (`out_of_range`) | Jugadas rechazadas +1 (`out_of_range`) | — |
| US3-AS3 | Jugada rechazada (`occupied`) y jugada aceptada | Jugadas rechazadas +1 (`occupied`) | — |
| US4-AS1, US4-AS3 | Partida iniciada (partida 2) | Partidas iniciadas +1 | — |
| US4-AS2 | — | — | — |
| US5-AS1 | Partida terminada (`x`, 5 jugadas) | Partidas terminadas +1 (`x`) | Registro: partida 1, `x`, ganador X, 5 jugadas, fecha UTC |
| US5-AS2 | Partida terminada (`draw`, 9 jugadas) | Partidas terminadas +1 (`draw`) | Registro: `draw`, sin ganador, 9 jugadas |
| US5-AS3 | Partida terminada ×2 | Partidas terminadas +2 | 2 registros, partidas 1 y 2 |
| EC1, EC7 | Jugada rechazada (`invalid_format`) | Jugadas rechazadas +1 (`invalid_format`) | — |
| EC2 | Partida terminada (`x`, 9 jugadas) | Partidas terminadas +1 (`x`) | Registro con ganador X |
| EC3, EC10, EC11, EC13 | Jugada aceptada (casilla 5) | — | — |
| EC4 | — | — | — |
| EC5 | Partida abandonada | — | Ningún registro |
| EC6, EC12 | Jugada rechazada (`out_of_range`) | Jugadas rechazadas +1 (`out_of_range`) | — |
| EC8 | Ninguna partida abandonada | — | Se conserva el registro de la partida anterior |
| EC9 | Partida abandonada (0 jugadas) | — | Ningún registro |

En todos los rechazos, el log no contiene el texto ingresado.

### Key Entities *(include if feature involves data)*

- **Tablero**: 9 casillas en una grilla de 3x3; cada casilla está vacía o tiene X u O.
- **Jugador**: X u O; no tiene nombre ni otros datos.
- **Partida**: un tablero, el jugador en turno, la cantidad de jugadas aceptadas y un estado (en
  curso, ganada por X, ganada por O, empate). Tiene un número correlativo dentro de la sesión
  que empieza en 1. Si la entrada se cierra con la partida en curso, se considera abandonada.
- **Jugada**: un jugador y una casilla (1–9).
- **Registro de resultado**: el registro de auditoría de una partida terminada (ver
  Observability Requirements).

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Dos personas que nunca usaron el juego completan su primera partida en menos de
  2 minutos, sin instrucciones externas. Se valida manualmente.
- **SC-002**: El 100% de las 8 líneas ganadoras posibles se detectan como victoria, para ambos
  jugadores.
- **SC-003**: El 100% de las jugadas inválidas (casilla ocupada, fuera de rango o formato
  inválido) se rechazan con un mensaje que indica el motivo, sin cambiar el tablero ni el turno.
- **SC-004**: Cada partida terminada produce exactamente un registro de resultado, y las
  partidas abandonadas producen cero.
- **SC-005**: Después de cada jugada, el tablero actualizado y el siguiente turno se muestran
  en menos de 1 segundo desde que el jugador confirma la entrada. Se valida manualmente.

## Assumptions

- Los jugadores eligen casillas con un número del 1 al 9 en orden de lectura; se descarta el
  formato fila/columna.
- X empieza todas las partidas, también las siguientes de una misma sesión.
- Los jugadores no tienen nombre; se identifican solo como X y O.
- El registro de resultados vive solo en memoria durante la sesión; conservarlo entre
  ejecuciones queda fuera de alcance. La numeración de partidas empieza en 1 en cada sesión.
- No se muestra un marcador ni un historial de resultados a los jugadores; el registro es solo
  de auditoría y lo consultan los tests.
- Fuera de alcance: jugar contra la computadora, juego en red, tableros de otro tamaño, deshacer
  jugadas, abandonar una partida con un comando explícito, el manejo de la interrupción del
  programa por el usuario (Ctrl+C) y requisitos de accesibilidad.
- Los textos se muestran en español y la terminal muestra correctamente acentos y signos de
  apertura ("Ganó", "¿", "Elegí", "¡").
