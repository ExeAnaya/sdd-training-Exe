# Contract: protocolo de consola

Contrato de texto entre `GameSession` y el jugador, a través de `IGameIO`. Cada fila de las
tablas es una llamada a `WriteLine` (una línea, sin salto final propio). La entrada se lee de a
una línea con `ReadLine`; `null` significa fin de entrada. Los tests de aceptación comparan
contra estos textos exactos.

## Textos

| Clave | Texto exacto | Origen |
|-------|--------------|--------|
| Turno | `Turno de X` / `Turno de O` | FR-004, US1-AS4 |
| Casilla ocupada | `La casilla {n} ya está ocupada. Elegí otra.` | US3-AS1 |
| Casilla inválida | `La casilla debe ser un número del 1 al 9.` | US3-AS2, EC1, EC6, EC7 |
| Victoria | `Ganó X` / `Ganó O` | FR-005 |
| Empate | `Empate` | FR-006 |
| Jugar otra | `¿Jugar otra partida? (s/n)` | FR-009 |
| Despedida | `¡Hasta luego!` | US4-AS2 |

## Tablero

Cinco líneas; las casillas ocupadas muestran `X`/`O` y las vacías su número (FR-004):

```text
 X | 2 | 3
---+---+---
 4 | O | 6
---+---+---
 7 | 8 | 9
```

Formato de fila: ` {a} | {b} | {c}`; separador: `---+---+---`.

## Secuencia

```text
por cada partida:
  repetir:
    escribir tablero (5 líneas)
    escribir "Turno de {jugador}"
    leer línea
      null            -> partida abandonada; fin del programa (sin despedida)
      inválida        -> escribir mensaje de rechazo; volver a "repetir"
      aceptada, sigue -> volver a "repetir"
      aceptada, fin   -> salir del bucle
  escribir tablero final (5 líneas)
  escribir "Ganó X" | "Ganó O" | "Empate"
  repetir:
    escribir "¿Jugar otra partida? (s/n)"
    leer línea (se recorta espacio y no distingue mayúsculas)
      null -> fin del programa (sin despedida)
      "s"  -> nueva partida
      "n"  -> escribir "¡Hasta luego!"; fin del programa
      otra -> volver a preguntar (EC4)
```

## Ejemplo (US1-AS5, fila superior)

Entrada: `1`, `4`, `2`, `5`, `3`, `n`. Últimas líneas de salida:

```text
 X | X | X
---+---+---
 O | O | 6
---+---+---
 7 | 8 | 9
Ganó X
¿Jugar otra partida? (s/n)
¡Hasta luego!
```
