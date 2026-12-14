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

Resultado esperado: los cuatro comandos terminan sin errores, y el último ejecuta al menos un
test por cada escenario (`US1-AS1` … `US5-AS3`) y caso borde (`EC1` … `EC7`) de la
[spec](./spec.md).

Para ejecutar un solo escenario:

```bash
dotnet test --filter "Feature=001&Scenario=US1-AS5"
```

## Validación manual

```bash
dotnet run --project src/TicTacToe.ConsoleApp
```

| Probar | Entrada | Resultado esperado |
|--------|---------|--------------------|
| Victoria en fila superior | `1`, `4`, `2`, `5`, `3` | `Ganó X` |
| Empate | `1`, `2`, `3`, `5`, `4`, `6`, `8`, `7`, `9` | `Empate` |
| Casilla ocupada | `5`, `5` | `La casilla 5 ya está ocupada. Elegí otra.` y sigue `Turno de O` |
| Fuera de rango / formato | `0`, `-3`, `2.5`, `a` | `La casilla debe ser un número del 1 al 9.` y el turno no cambia |
| Jugar otra | terminar una partida y responder `s` | tablero vacío y `Turno de X` |
| Salir | responder `n` | `¡Hasta luego!` |

Los textos exactos están en [contracts/console-protocol.md](./contracts/console-protocol.md).
Los logs de nivel Warning (jugadas rechazadas, partida abandonada) aparecen en stderr; las
métricas y la auditoría se verifican con los tests (ver
[contracts/observability.md](./contracts/observability.md)).
