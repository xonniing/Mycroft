# Informe de Coherencia — HU-00.2

## Resumen Ejecutivo
- Estado general: ❌ Bloqueada
- Bloqueantes encontrados: 9
- Advertencias encontradas: 4

## Validaciones ✅

### Spec ↔ Tasks
- ✅ Los siete criterios de aceptación tienen tareas asociadas en la tabla de trazabilidad.
- ✅ Las tareas separan entidades, configuraciones Fluent API y migración.
- ⚠️ CA-7 menciona reglas de archivado y protección de borrado, pero las tareas se limitan al esquema y no implementan ni verifican esas reglas.

### Arquitectura Backend
- ✅ No se proponen Controllers, acceso directo a DbContext desde Controllers, servicios o repositorios.
- ✅ No hay registros DI pendientes para los elementos incluidos.
- ⚠️ Las rutas `Mycroft.Server/Domain/...` y `Infrastructure/...` viven en el mismo proyecto; no garantizan límites de dependencia entre capas.

### Arquitectura Frontend
- ✅ No aplica: esta HU no modifica frontend.

### Convenciones y Acceso a Datos
- ✅ La tarea advierte sobre la colisión del nombre de entidad `Task` con `System.Threading.Tasks.Task`.
- ✅ EF Core se usa para persistencia y migraciones; Dapper no aplica a estas tareas de esquema.

### Entity Framework Core
- ✅ Las entidades tienen tareas de configuración Fluent API.
- ✅ TASK-009 genera migración y depende de las configuraciones.
- ✅ La migración se declara manual y usa el único contexto canónico.

### Validación, Mappers y Documentación
- ✅ No se crean DTOs, servicios, endpoints ni frontend; validadores, mappers, Swagger/JSDoc y DI no aplican.
- ⚠️ No se encontró proyecto de tests; la verificación propuesta es build.

## Advertencias ⚠️

- ⚠️ `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` y `.github/context/frontend-standards.md` no existen. Se usó el diccionario disponible `DB_Module_Workspace.md`.
- ⚠️ Solo existe `Mycroft.Server.csproj`; confirmar si la separación Domain/Infrastructure será por proyectos o carpetas temporales.
- ⚠️ La migración depende de Identity y Workspace por FK; conservar la secuencia de generación para que el snapshot sea acumulativo.
- ⚠️ No hay tests de integración/modelo identificados para comprobar FK, índices filtrados o comportamiento `ON DELETE`.

## Bloqueantes ❌

### Especificación y modelo
- ❌ La spec está en estado **Borrador** y no está lista para implementación.
- ❌ RF13 menciona `EstimatedHours`, Cliente y Fecha de Inicio, mientras el diccionario especifica `BudgetHours` y no define Cliente/FechaInicio ni su tabla. Resolver alcance antes de crear Project.
- ❌ RF13/RF14 usan `CustomerId` frente a `OrganizationId` en el diccionario. Debe confirmarse el campo/contrato canónico de tenant.
- ❌ No están definidos los valores numéricos persistidos de `Tasks.Status` y `Releases.Status`; TASK-006/008 no pueden fijar sus enums/convertidores.
- ❌ El índice de `Tasks.ExternalId` no define columnas exactas, unicidad ni filtro; TASK-008 y la migración quedan bloqueadas para ese índice.
- ❌ No se definen reglas `ON DELETE` para FK ni cómo la base impide hard delete de Projects que tengan Tasks o TimeEntries.
- ❌ No se especifica cómo se garantiza que User, Project, Task y Release comparten el mismo tenant; FK independientes no prueban coherencia entre organizaciones.
- ❌ CA-7 no está cubierta por tareas verificables: el bloqueo de escrituras sobre proyectos archivados y la protección de hard delete requieren reglas fuera del esquema candidato o constraints adicionales aprobadas.

### Arquitectura
- ❌ Antes de codificar, decidir cómo se separa Domain de Infrastructure/API; ubicarlos dentro de `Mycroft.Server.csproj` no impone la dirección de dependencias descrita por Clean Architecture.

## Preguntas ❓

### Backend / PO
- ❓ ¿El presupuesto se llama `BudgetHours` o `EstimatedHours`? ¿Projects necesita Cliente y Fecha de Inicio?
- ❓ ¿El tenant canónico es `OrganizationId` o `CustomerId`?
- ❓ ¿Cuáles son los valores enteros de cada estado de Task y Release?
- ❓ ¿Cómo se define el índice ExternalId (columna, unicidad, filtro)?
- ❓ ¿Qué `ON DELETE` aplica a cada FK y cómo se protege el histórico legal de horas?
- ❓ ¿Qué mecanismo verifica el tenant común entre las entidades relacionadas?
- ❓ ¿Cómo se impide modificar Tasks de un Project archivado y eliminar Projects con historial?
- ❓ ¿Se aprueban capas en carpetas del proyecto actual o proyectos separados?

**Acción requerida**: responder los bloqueantes, validar la spec y actualizar las tareas antes de implementar.
