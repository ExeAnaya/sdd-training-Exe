<!--
Sync Impact Report
- Version change: 1.0.0 → 1.1.0 (MINOR: principios nuevos y guía ampliada, sin eliminar
  ni contradecir reglas existentes)
- Principios modificados:
  - III. Escenarios de aceptación trazables y determinísticos
    → III. Escenarios y casos borde trazables y determinísticos
    (IDs EC<n>, sin esperas, estado limpio, verificación de observabilidad en cada test)
  - IV. Logs y auditoría especificados y verificados
    → IV. Observabilidad: logs, métricas y auditoría (agrega métricas)
  - V. Definición de Terminado (agrega definición de feature terminada)
- Principios agregados:
  - VI. Spec-Driven
  - VII. Simplicidad
  - VIII. Dependencias explícitas
  - IX. C# seguro
- Secciones modificadas: Restricciones Técnicas (nullable), Flujo de Desarrollo y Quality Gates
  (gate de /speckit-analyze), Governance (precedencia sobre CLAUDE.md y skills)
- Secciones eliminadas: ninguna
- Templates: no se modifican (leen la constitución en tiempo de ejecución)
- TODOs diferidos: ninguno
-->

# sdd-training-Exe Constitution

Proyecto de práctica de Spec-Driven Development (SDD) con Spec Kit.

## Core Principles

### I. Stack .NET 10 autocontenido

- La aplicación y sus tests MUST usar .NET 10 y xUnit como framework de testing.
- La solución MUST compilar, testear y ejecutarse usando únicamente el SDK de .NET
  (`dotnet build`, `dotnet test`, `dotnet run`), sin herramientas, servicios ni runtimes
  externos (bases de datos instaladas, Docker, Node, scripts de shell obligatorios, etc.).
- Las dependencias MUST resolverse con `dotnet restore` (paquetes NuGet).

**Rationale**: cualquier persona con el SDK de .NET 10 puede clonar el repo y validar todo el
trabajo sin configuración adicional.

### II. Test-First (NO NEGOCIABLE)

- Cada historia de usuario MUST tener sus tests escritos antes del código de producción que
  la implementa.
- Los tests nuevos MUST fallar (Red) antes de implementar; luego se implementa el mínimo
  para que pasen (Green) y se refactoriza (Refactor).
- En `tasks.md`, las tareas de test de una historia MUST preceder a sus tareas de
  implementación.

**Rationale**: los tests son la traducción ejecutable de la spec; escribirlos primero garantiza
que el código responde a la spec y no al revés.

### III. Escenarios y casos borde trazables y determinísticos

- Cada escenario de aceptación de una spec MUST tener un ID único con formato
  `US<n>-AS<m>` (por ejemplo `US1-AS2`).
- Cada caso borde de una spec MUST tener un ID único con formato `EC<n>` (por ejemplo `EC1`).
- Cada escenario y cada caso borde MUST tener al menos un test xUnit que lo verifique,
  decorado con los traits `[Trait("Feature", "NNN")]` (número de feature de tres dígitos,
  ej. `001`) y `[Trait("Scenario", "<ID>")]` (ej. `US1-AS2` o `EC1`).
- Una feature MUST poder validarse completa con `dotnet test --filter "Feature=NNN"`.
- Cada test MUST verificar el resultado esperado y también los logs, métricas y registros
  de auditoría que la spec declara para ese escenario o caso borde (Principio IV).
- Los tests MUST ser determinísticos:
  - sin aleatoriedad sin semilla: el azar MUST inyectarse y, en tests, ser fijo o sembrado;
  - sin esperas reales (`Thread.Sleep`, `Task.Delay` con tiempo real, polling);
  - sin dependencia del reloj real: el tiempo MUST inyectarse (por ejemplo `TimeProvider`);
  - sin dependencia del orden de ejecución ni de red;
  - siempre desde estado limpio: cada test crea su propio estado y MUST NOT compartir estado
    mutable con otros tests.

**Rationale**: la trazabilidad spec → escenario → test permite saber exactamente qué parte de la
spec está verificada, y el determinismo hace que un resultado verde sea confiable.

### IV. Observabilidad: logs, métricas y auditoría

- Cada spec MUST declarar qué eventos de log (nivel y contenido relevante), qué métricas
  (nombre, tipo y dimensiones) y qué registros de auditoría requiere la feature, o indicar
  explícitamente que no requiere ninguno.
- Cada log, métrica o registro de auditoría declarado MUST estar cubierto por un test que
  verifique que se emite con los datos esperados (por ejemplo, con un logger falso,
  `MetricCollector<T>` sobre `System.Diagnostics.Metrics` o un almacén de auditoría en
  memoria).
- Los logs, métricas y auditoría MUST NOT incluir datos sensibles (secretos, credenciales ni
  datos personales).

**Rationale**: la observabilidad es parte del comportamiento especificado, no un detalle de
implementación; si no se testea, no está garantizada.

### V. Definición de Terminado

Una **tarea** está terminada solo si pasan, sin excepciones, los tres comandos siguientes:

1. `dotnet build -warnaserror`
2. `dotnet test`
3. `dotnet format --verify-no-changes`

Una tarea MUST NOT marcarse como completada (`[X]` en `tasks.md`) si alguno falla.

Una **feature** está terminada solo si, además de lo anterior:

- `dotnet test --filter "Feature=NNN"` pasa, y
- cada escenario (`US<n>-AS<m>`) y caso borde (`EC<n>`) de su spec tiene al menos un test
  con su trait `Scenario` y ese test pasa.

**Rationale**: un criterio objetivo y automatizable evita el "funciona en mi máquina" y mantiene
el repositorio siempre en estado verde, sin warnings y con formato consistente.

### VI. Spec-Driven

- Todo código, de producción o de test, MUST originarse en una tarea de `tasks.md`; MUST NOT
  escribirse código que no corresponda a una tarea.
- Toda tarea MUST derivarse de un `spec.md` y un `plan.md` aprobados.
- Si cambia un comportamiento, MUST actualizarse primero la spec (y luego plan y tareas)
  antes de tocar el código.

**Rationale**: la spec es la fuente de verdad; el código que no sale de ella no es trazable ni
verificable.

### VII. Simplicidad

- Se MUST construir solo lo que pide la spec: sin funcionalidad especulativa ni
  generalizaciones "por si acaso" (YAGNI).
- Un patrón de diseño MUST usarse solo si existe un motivo concreto, y ese motivo MUST
  quedar escrito en el `plan.md`.

**Rationale**: menos código significa menos superficie para errores y specs más fáciles de
verificar.

### VIII. Dependencias explícitas

- Las dependencias MUST pasarse por constructor mediante inyección de dependencias.
- MUST NOT existir estado estático mutable ni singletons implementados a mano (instancias
  estáticas globales, `Instance` estáticos, etc.).
- La lógica del juego (dominio) MUST NOT depender de la consola: no referencia `System.Console`
  ni lee/escribe E/S directamente; la consola es solo un adaptador de entrada/salida.

**Rationale**: las dependencias explícitas hacen el código testeable en aislamiento y permiten
tests determinísticos desde estado limpio.

### IX. C# seguro

- Todos los proyectos MUST tener `<Nullable>enable</Nullable>` y
  `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`.
- Se MUST preferir tipos inmutables (`record`, propiedades `init`, colecciones de solo
  lectura) siempre que el comportamiento lo permita; la mutabilidad MUST justificarse por la
  spec o el plan.

**Rationale**: el compilador detecta nulos y warnings antes que los tests, y la inmutabilidad
elimina clases enteras de errores de estado.

## Restricciones Técnicas

- Target framework: `net10.0` en todos los proyectos.
- Framework de tests: xUnit. Las bibliotecas auxiliares (asserts, fakes, colectores de
  métricas) son admisibles si se obtienen vía NuGet y no rompen el Principio I.
- Nullable activado y warnings tratados como errores en todos los proyectos (Principio IX);
  suprimir un warning MUST justificarse en el código con un comentario y en la revisión.
- El estilo de código lo define `dotnet format` (y `.editorconfig` si existe); no se aceptan
  diferencias de formato.

## Flujo de Desarrollo y Quality Gates

- Flujo SDD: `/speckit-specify` → (`/speckit-clarify`) → `/speckit-plan` → `/speckit-tasks`
  → `/speckit-analyze` → `/speckit-implement`.
- La spec MUST incluir: historias de usuario, escenarios de aceptación con ID `US<n>-AS<m>`,
  casos borde con ID `EC<n>`, y los requisitos de logs, métricas y auditoría (Principio IV).
- El plan MUST incluir un "Constitution Check" que confirme el cumplimiento de los Principios
  I–IX y registre los motivos de cada patrón de diseño usado (Principio VII).
- **Gate de análisis**: `/speckit-implement` MUST NOT ejecutarse si `/speckit-analyze` reporta
  algún hallazgo CRITICAL; primero se corrigen spec, plan o tareas y se vuelve a analizar.
- **Gate de cierre**: una feature se cierra solo cuando cumple la Definición de Terminado de
  feature (Principio V).

## Governance

- Precedencia: esta constitución prevalece sobre `CLAUDE.md`, las skills y cualquier otra
  práctica o convención del repositorio. Ante un conflicto, se aplica la constitución.
- Las enmiendas se hacen mediante `/speckit-constitution`, documentando el cambio en el Sync
  Impact Report y actualizando la versión.
- Versionado semántico: MAJOR para eliminar o redefinir principios de forma incompatible;
  MINOR para agregar principios o secciones o ampliar materialmente la guía; PATCH para
  aclaraciones y correcciones de redacción.
- Toda revisión (plan, tareas, PR) MUST verificar el cumplimiento de estos principios;
  cualquier desvío MUST justificarse explícitamente en el plan (tabla de complejidad).

**Version**: 1.1.0 | **Ratified**: 2026-12-13 | **Last Amended**: 2026-12-13
