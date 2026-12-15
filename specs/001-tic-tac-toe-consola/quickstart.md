# Quickstart: validar la feature 001

## Requisitos

- SDK de .NET 10 (`dotnet --list-sdks` muestra una versión 10.0.x). Nada más.

## Validación automática

Desde la raíz del repositorio:

```bash
dotnet build -warnaserror
dotnet test
dotnet format --verify-no-changes
dotnet test --filter "Feature=001"
```

Resultado esperado: los cuatro comandos terminan sin errores. El último ejecuta al menos un test
por cada uno de los 35 IDs de la [spec](./spec.md): 22 escenarios (`US1-AS1` … `US5-AS3`) y 13
casos borde (`EC1` … `EC13`); son 42 casos de test contando los ejemplos de US3-AS2, EC1, EC4 y
EC7.

Para ejecutar un solo escenario:

```bash
dotnet test --filter "Feature=001&Scenario=US3-AS3"
```

## Validación manual

```bash
dotnet run --project src/TicTacToe.ConsoleApp
```

| Probar | Entrada | Resultado esperado |
|--------|---------|--------------------|
| Inicio | (ninguna) | sin bienvenida: tablero vacío y `Turno de X` |
| Victoria en fila superior | `1`, `4`, `2`, `5`, `3` | tablero final y `Ganó X` |
| Empate | `1`, `2`, `3`, `5`, `4`, `6`, `8`, `7`, `9` | tablero final y `Empate` |
| Casilla ocupada y luego válida | `5`, `5`, `1` | `La casilla 5 ya está ocupada. Elegí otra.`, tablero sin cambios y `Turno de O`; luego O en 1 y `Turno de X` |
| Fuera de rango / formato | `0`, `-3`, `99999999999`, `2.5`, `a` | `La casilla debe ser un número del 1 al 9.` y el turno no cambia |
| Entradas aceptadas como 5 | ` 5 `, `+5`, `05`, tabulación + `5` | X (u O) en la casilla 5 |
| Jugar otra | terminar con `Ganó X` y responder `s` | tablero vacío y `Turno de X` |
| Salir | responder `n` | `¡Hasta luego!` |
| Fin de entrada | Ctrl+Z y Enter (Windows) o Ctrl+D (Linux/macOS) en cualquier momento | el programa termina sin error ni despedida |

Los textos exactos están en [contracts/console-protocol.md](./contracts/console-protocol.md).
Los logs de nivel Warning (jugadas rechazadas, partida abandonada) aparecen en stderr, sin el
texto ingresado; las métricas y la auditoría se verifican con los tests (ver
[contracts/observability.md](./contracts/observability.md)).

## Criterios que se validan manualmente

- **SC-001**: dos personas que no conocen el juego lo inician con `dotnet run` y juegan una
  partida completa sin ayuda; se mide con un cronómetro desde el primer tablero hasta el
  anuncio del resultado. Pasa si tarda menos de 2 minutos.
- **SC-005**: durante esa partida, se observa que después de cada Enter el tablero y el turno
  aparecen en menos de 1 segundo.
