# Informe de Coherencia — HU-00.1

## Resumen Ejecutivo
- Estado general: ✅ Implementada; TASK-001 a TASK-004 figuran completadas en `tasks.md`. La migración no se ha aplicado a una base de datos.
- Bloqueantes encontrados: 0
- Advertencias encontradas: 3

## Validaciones ✅

### Spec ↔ Tasks
- ✅ Los siete criterios de la spec tienen tareas asociadas en la tabla de trazabilidad.
- ✅ Las tareas separan entidades, configuración Fluent API, contexto y migración.
- ✅ CA-4 queda asignada a TASK-002 (reglas de Domain), TASK-003 (CHECK constraint y mappings) y TASK-004 (migración).

### Arquitectura Backend
- ✅ No se propone acceso desde Controllers ni se crean servicios/repositorios.
- ✅ No hay registros DI pendientes porque esta HU solo contempla modelo y persistencia.
- ⚠️ El PO confirma mantener las capas como carpetas dentro de `Mycroft.Server`. Esta decisión no permite enforcement de dependencias en compilación; las reglas deberán mantenerse por namespaces y revisión de código.

### Arquitectura Frontend
- ✅ No aplica: esta HU no modifica frontend.

### Convenciones y Acceso a Datos
- ✅ Nombres de entidades, tipos y configuraciones siguen las convenciones descritas.
- ✅ EF Core se usa para configuración y migraciones; no hay consultas Dapper ni repositorios que evaluar.

### Entity Framework Core
- ✅ TASK-001 alinea el contexto actual con el único `MycroftDbContext` requerido.
- ✅ Hay tareas de configuración Fluent API y migración.
- ✅ Las migraciones se generan/revisan como artefactos y solo el pipeline de CI las aplica; no se autoaplican al iniciar la API.

### Validación, Mappers y Documentación
- ✅ No se crean DTOs, servicios públicos, endpoints ni frontend; validadores, mappers, Swagger/JSDoc y DI no aplican.
- ⚠️ Las tareas no incorporan tests dedicados a las invariantes de Domain; la suite backend existente no demuestra por sí sola cobertura específica de estas reglas.

## Advertencias ⚠️

- ⚠️ `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` y `.github/context/frontend-standards.md` no existen. Se revisaron `architecture.md`, `coding-standards.md` y los diccionarios bajo `context/database/`; frontend no aplica.
- ⚠️ La solución actual solo contiene `Mycroft.Server.csproj`; decidir si las capas serán proyectos separados o carpetas temporales antes de implementar para asegurar la dirección de dependencias.
- ⚠️ No hay proyecto de tests identificado; `dotnet build Mycroft.slnx` no verifica las reglas de dominio.

## Bloqueantes ❌

- Ninguno.

## Preguntas ❓

### Backend / PO
- No quedan preguntas bloqueantes abiertas para esta HU.

**Acción requerida**: no quedan tareas de implementación de HU-00.1 pendientes. Mantener la migración como artefacto revisado y no aplicado; las advertencias restantes no bloquean el cierre de esta HU.

## Addendum — Política de aplicación de migraciones (2026-10-18)

La validación anterior refleja la política vigente el 2026-10-12. Desde la aclaración PO del 2026-10-18, GitHub Actions aplica automáticamente migraciones al entorno de Azure SQL y el desarrollador puede aplicarlas manualmente a SQL Server local. Se mantiene la prohibición de auto-migración al iniciar la API y Copilot no aplica ni ejecuta migraciones.

## Verificación de implementación (2026-11-07)

- ✅ TASK-001 a TASK-004 están marcadas completadas y sus criterios de aceptación están marcados en `tasks.md`.
- ✅ `dotnet build Mycroft.slnx` pasó y la suite backend ejecutó 43/43 pruebas correctamente.
- ⚠️ La validación de build/tests no aplica ni verifica la migración contra SQL Server; se mantiene la política de aplicación por CI o acción manual local explícita.
- ⚠️ Existe un proyecto de pruebas backend; no se atribuye a esta HU cobertura específica de invariantes de Identity que no esté identificada en sus tareas.
