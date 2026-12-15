# sdd-training-Exe
sdd-training para entender Spec Kit

## Tic Tac Toe de consola (feature 001)

Juego de Tic Tac Toe para dos jugadores en la misma computadora. La especificación está en
[specs/001-tic-tac-toe-consola/spec.md](specs/001-tic-tac-toe-consola/spec.md).

Solo hace falta el SDK de .NET 10.

### Compilar

```sh
dotnet build -warnaserror
```

### Testear

```sh
# Todos los tests
dotnet test

# Solo los escenarios de aceptación de la feature 001
dotnet test --filter "Feature=001"

# Un escenario puntual
dotnet test --filter "Scenario=US1-AS1"
```

Antes de dar una tarea por terminada también tiene que pasar:

```sh
dotnet format --verify-no-changes
```

### Jugar

```sh
dotnet run --project src/TicTacToe.ConsoleApp
```

Las casillas se eligen con un número del 1 al 9, en orden de lectura. Al terminar una partida,
el juego pregunta si se quiere jugar otra (`s`/`n`).
