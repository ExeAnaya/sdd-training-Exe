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

## Pruebas de la feature 001

### Términos

| Término | Qué es | Ejemplo |
|---|---|---|
| **US** (*User Story*, historia de usuario) | Algo que el usuario quiere poder hacer | US3: que se rechacen las jugadas inválidas |
| **AS** (*Acceptance Scenario*, escenario de aceptación) | Un ejemplo concreto de una historia, escrito como "Dado… Cuando… Entonces…" | US3-AS1: con X en el centro, si O elige la 5, se muestra "La casilla 5 ya está ocupada. Elegí otra." |
| **EC** (*Edge Case*, caso borde) | Una situación rara o extrema que igual tiene que estar definida | EC12: el jugador escribe "99999999999" |
| **Checklist** | Lista de preguntas para revisar que la spec esté bien escrita, antes de programar. No prueba el juego, revisa el documento | "¿Está definido qué pasa si la entrada se cierra en la pregunta de jugar otra?" |

Las historias de la feature son:

| ID | Historia |
|---|---|
| US1 | Jugar una partida hasta que alguien gane |
| US2 | Terminar en empate si se llena el tablero |
| US3 | Rechazar las jugadas inválidas |
| US4 | Jugar otra partida al terminar |
| US5 | Registrar el resultado de cada partida |

### De dónde salen los números

- **35 IDs a probar:** 22 escenarios (US1: 12, US2: 1, US3: 3, US4: 3, US5: 3) + 13 casos borde
  (EC1–EC13). La constitución exige al menos un test por ID.
- **42 casos de test:** algunos IDs se prueban con varios ejemplos: US3-AS2 (2), EC1 (3),
  EC7 (2) y EC4 (4). Eso suma 7 casos a los 35.

### Niveles de prueba

| Nivel | Qué significa en este proyecto |
|---|---|
| Estática | Revisión de documentos (spec, plan, tareas) sin ejecutar nada |
| Aceptación automatizada | Tests xUnit que juegan partidas completas por la lógica real del juego, con la consola simulada (nivel componente/integración) |
| Regresión | Volver a correr toda la suite después de un cambio |
| Sistema/E2E | El juego compilado corriendo como programa real, con la entrada enviada por pipe |
| Usabilidad / rendimiento percibido | Personas reales jugando, con cronómetro |
| Gates | `build -warnaserror` y `format` revisan la calidad del código, no el comportamiento |

### A. Pruebas automatizadas (42)

Todas son de **aceptación automatizada**. Cada una verifica lo que se ve en pantalla y, según
el escenario, también el log, la métrica o el registro de auditoría que pide la spec. Los
valores esperados son literales de la spec, no constantes del código bajo prueba. Se corren
con `dotnet test --filter "Feature=001"`; no hay CI que las ejecute automáticamente.

#### US1: jugar hasta ganar

| # | ID | Qué prueba | Archivo |
|---|---|---|---|
| 1 | US1-AS1 | Partida nueva: tablero vacío y "Turno de X" | [US1_JugarHastaGanarTests.cs](tests/TicTacToe.Tests/Feature001/US1_JugarHastaGanarTests.cs) |
| 2 | US1-AS2 | X juega en 5: se marca y pasa el turno a O | ídem |
| 3 | US1-AS3 | O juega en 1: se marca y pasa el turno a X | ídem |
| 4 | US1-AS4 | Tablero y turno exactamente como dice la spec | ídem |
| 5 | US1-AS5 | Fila superior: gana X | ídem |
| 6 | US1-AS6 | Fila del medio: gana O | ídem |
| 7 | US1-AS7 | Fila inferior: gana X | ídem |
| 8 | US1-AS8 | Columna izquierda: gana O | ídem |
| 9 | US1-AS9 | Columna del medio: gana X | ídem |
| 10 | US1-AS10 | Columna derecha: gana O | ídem |
| 11 | US1-AS11 | Diagonal principal: gana X | ídem |
| 12 | US1-AS12 | Diagonal secundaria: gana O | ídem |
| 13 | EC2 | Victoria en la novena jugada: "Ganó X", no "Empate" (también US2) | [EdgeCaseTests.cs](tests/TicTacToe.Tests/Feature001/EdgeCaseTests.cs) |
| 14 | EC5 | La entrada se cierra a mitad de partida: termina sin error, partida abandonada | ídem |
| 15 | EC9 | La entrada se cierra sin jugadas: partida abandonada con 0 jugadas | ídem |

#### US2: empate

| # | ID | Qué prueba | Archivo |
|---|---|---|---|
| 16 | US2-AS1 | Tablero lleno sin línea: "Empate" | [US2_EmpateTests.cs](tests/TicTacToe.Tests/Feature001/US2_EmpateTests.cs) |

#### US3: jugadas inválidas

| # | ID | Qué prueba (entrada) | Archivo |
|---|---|---|---|
| 17 | US3-AS1 | Casilla ocupada ("5" dos veces): rechazo, el turno no cambia | [US3_JugadasInvalidasTests.cs](tests/TicTacToe.Tests/Feature001/US3_JugadasInvalidasTests.cs) |
| 18 | US3-AS2 | "0": fuera de rango | ídem |
| 19 | US3-AS2 | "10": fuera de rango | ídem |
| 20 | US3-AS3 | Rechazo seguido de una jugada válida: el rechazo no cuenta | ídem |
| 21 | EC1 | "a": formato inválido | [EdgeCaseTests.cs](tests/TicTacToe.Tests/Feature001/EdgeCaseTests.cs) |
| 22 | EC1 | "" (vacío): formato inválido | ídem |
| 23 | EC1 | "5x": formato inválido | ídem |
| 24 | EC6 | "-3": fuera de rango | ídem |
| 25 | EC7 | "2.5": formato inválido | ídem |
| 26 | EC7 | "2,5": formato inválido | ídem |
| 27 | EC12 | "99999999999": fuera de rango | ídem |
| 28 | EC3 | " 5 " (con espacios): se acepta como 5 | ídem |
| 29 | EC10 | "+5": se acepta como 5 | ídem |
| 30 | EC11 | "05": se acepta como 5 | ídem |
| 31 | EC13 | Tabulación + "5": se acepta como 5 | ídem |

#### US4: jugar otra partida

| # | ID | Qué prueba | Archivo |
|---|---|---|---|
| 32 | US4-AS1 | Responder "s": partida nueva con tablero vacío | [US4_JugarOtraPartidaTests.cs](tests/TicTacToe.Tests/Feature001/US4_JugarOtraPartidaTests.cs) |
| 33 | US4-AS2 | Responder "n": "¡Hasta luego!" y fin | ídem |
| 34 | US4-AS3 | Después de "Ganó X", la segunda partida empieza con X | ídem |
| 35 | EC4 | "si" y después " S ": repite la pregunta y empieza otra | [EdgeCaseTests.cs](tests/TicTacToe.Tests/Feature001/EdgeCaseTests.cs) |
| 36 | EC4 | "" y después "S": repite la pregunta y empieza otra | ídem |
| 37 | EC4 | "x" y después " N ": repite la pregunta y se despide | ídem |
| 38 | EC4 | "nop" y después "N": repite la pregunta y se despide | ídem |
| 39 | EC8 | La entrada se cierra en la pregunta: sin despedida, se conserva el registro | ídem |

#### US5: registro de resultados

| # | ID | Qué prueba | Archivo |
|---|---|---|---|
| 40 | US5-AS1 | Victoria: registro con ganador, 5 jugadas y fecha UTC | [US5_RegistroDeResultadosTests.cs](tests/TicTacToe.Tests/Feature001/US5_RegistroDeResultadosTests.cs) |
| 41 | US5-AS2 | Empate: registro sin ganador, 9 jugadas | ídem |
| 42 | US5-AS3 | Dos partidas: dos registros, en orden | ídem |

### B. Otras pruebas y revisiones

| # | Prueba | Tipo y nivel | ¿Automatizada? | HU | Evidencia |
|---|---|---|---|---|---|
| 43 | Checklist de calidad de la spec (16 ítems) | Estática: revisión de requisitos | No | Todas | [requirements.md](specs/001-tic-tac-toe-consola/checklists/requirements.md) |
| 44 | Checklist de revisión (40 ítems), aprobado por el revisor | Estática: revisión de requisitos | No | Todas | [review.md](specs/001-tic-tac-toe-consola/checklists/review.md) |
| 45 | `/speckit-analyze`, 1.ª pasada (1 problema CRITICAL) | Estática: consistencia entre spec, plan y tareas | No | US1, US2 | No registrada en el repositorio; la corrección está en [tasks.md](specs/001-tic-tac-toe-consola/tasks.md) (T027) |
| 46 | `/speckit-analyze`, 2.ª pasada (0 CRITICAL) | Estática: consistencia | No | Todas | No registrada en el repositorio |
| 47 | `dotnet build -warnaserror` en cada historia | Gate: calidad de código | Comando, sin CI | Todas | No registrada en el repositorio |
| 48 | `dotnet format --verify-no-changes` en cada historia | Gate: formato | Comando, sin CI | Todas | No registrada en el repositorio |
| 49 | Fases rojas: los tests fallan antes de programar cada historia | Verificación de que los tests sirven | Los tests sí; el registro no | US1–US5 | No registrada en el repositorio; tareas marcadas en `tasks.md` |
| 50 | Cada uno de los 35 IDs tiene test (T061) | Trazabilidad | No | Todas | No registrada en el repositorio |
| 51 | Partida de prueba por consola al terminar US1 | Sistema/E2E (smoke) | No; verificación visual | US1 | No registrada en el repositorio |
| 52 | Sesión de prueba por consola al terminar Polish | Sistema/E2E (smoke) | No; verificación visual | US1, US3, US4 | No registrada en el repositorio |
| 53 | Quickstart: inicio y fin de entrada | Sistema/E2E | No; visual | US1 (EC9) | Tabla en [quickstart.md](specs/001-tic-tac-toe-consola/quickstart.md); resultado no registrado |
| 54 | Quickstart: victoria en la fila superior | Sistema/E2E | No; visual | US1 | ídem |
| 55 | Quickstart: empate | Sistema/E2E | No; visual | US2 | ídem |
| 56 | Quickstart: casilla ocupada y luego una válida | Sistema/E2E | No; visual | US3 | ídem |
| 57 | Quickstart: "0", "-3", "99999999999", "2.5", "a" | Sistema/E2E | No; visual | US3 | ídem |
| 58 | Quickstart: " 5 ", "+5", "05", tabulación + 5 | Sistema/E2E | No; visual | US3 | ídem |
| 59 | Quickstart: jugar otra ("s") | Sistema/E2E | No; visual | US4 | ídem |
| 60 | Quickstart: respuesta inválida y después "N" | Sistema/E2E | No; visual | US4 | ídem |
| 61 | Quickstart: fin de entrada en la pregunta | Sistema/E2E | No; visual | US4 (EC8) | ídem |
| 62 | Texto del log de partida abandonada | Sistema (verificación puntual) | No; visual | US1 (EC5, EC9) | No registrada en el repositorio |
| 63 | SC-001: dos personas juegan sin ayuda en menos de 2 minutos | Usabilidad | No; manual | US1, US2 | Tiempos no registrados |
| 64 | SC-005: el tablero responde en menos de 1 segundo | Rendimiento percibido | No; manual | US1, US2 | No registrada |

### Estado de la evidencia

| Grupo | Cantidad | ¿Se puede repetir? | ¿Resultado registrado en el repositorio? |
|---|---|---|---|
| Pruebas automatizadas (1–42) | 42 | Sí, con `dotnet test --filter "Feature=001"` | El código del test sí; la salida de las corridas no |
| Revisiones de requisitos (43–46) | 4 | Los checklists sí; los análisis no | Los checklists sí; los análisis no |
| Gates y verificaciones técnicas (47–50) | 4 | Sí, con los comandos | No |
| Pruebas de sistema por consola (51–62) | 12 | Sí, con la tabla del quickstart | No |
| Pruebas con personas (63–64) | 2 | Manualmente | No |

**Pendiente:** registrar en el repositorio los resultados de las corridas, los informes de
`/speckit-analyze` y los tiempos de SC-001 y SC-005.
