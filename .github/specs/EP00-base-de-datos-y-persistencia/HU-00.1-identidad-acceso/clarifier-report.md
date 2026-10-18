# Informe de Coherencia — HU-00.1

## Resumen Ejecutivo
- Estado general: ✅ Validada para implementación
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
- ⚠️ No se encontró un proyecto de tests; las tareas usan build como verificación disponible.

## Advertencias ⚠️

- ⚠️ `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` y `.github/context/frontend-standards.md` no existen. Se revisaron `architecture.md`, `coding-standards.md` y los diccionarios bajo `context/database/`; frontend no aplica.
- ⚠️ La solución actual solo contiene `Mycroft.Server.csproj`; decidir si las capas serán proyectos separados o carpetas temporales antes de implementar para asegurar la dirección de dependencias.
- ⚠️ No hay proyecto de tests identificado; `dotnet build Mycroft.slnx` no verifica las reglas de dominio.
- ⚠️ Los invariantes de Domain no tienen un proyecto de tests identificado; las tareas incluyen build, pero este no prueba las reglas de negocio.

## Bloqueantes ❌

- Ninguno.

## Preguntas ❓

### Backend / PO
- No quedan preguntas bloqueantes abiertas para esta HU.

**Acción requerida**: iniciar TASK-001 a TASK-004 en el orden establecido; las advertencias restantes no bloquean la implementación.

## Addendum — Política de aplicación de migraciones (2026-10-18)

La validación anterior refleja la política vigente el 2026-10-12. Desde la aclaración PO del 2026-10-18, GitHub Actions aplica automáticamente migraciones al entorno de Azure SQL y el desarrollador puede aplicarlas manualmente a SQL Server local. Se mantiene la prohibición de auto-migración al iniciar la API y Copilot no aplica ni ejecuta migraciones.
