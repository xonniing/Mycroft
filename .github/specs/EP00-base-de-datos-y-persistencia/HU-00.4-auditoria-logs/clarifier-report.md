# Informe de Coherencia — HU-00.4

## Resumen Ejecutivo
- Estado general: ❌ Bloqueada
- Bloqueantes encontrados: 8
- Advertencias encontradas: 4

## Validaciones ✅

### Spec ↔ Tasks
- ✅ Los cinco criterios de aceptación tienen tareas asociadas en la tabla de trazabilidad.
- ✅ Las tareas contemplan las entidades, configuraciones Fluent API y migración.
- ⚠️ CA-5 exige append-only y las tareas reconocen que la migración sola no lo cumple, pero no existe una tarea de enforcement ni está elegido el mecanismo.

### Arquitectura Backend
- ✅ No se proponen servicios/repositorios/Controllers; DI y acceso mediante repositorios no aplican al trabajo de esquema.
- ⚠️ Las carpetas Domain e Infrastructure quedarían dentro de un único proyecto, sin límite compilable de dependencias.

### Arquitectura Frontend
- ✅ No aplica: esta HU no modifica frontend.

### Convenciones y Acceso a Datos
- ✅ Las configuraciones usan Fluent API y EF Core; no hay lecturas Dapper ni endpoints.
- ✅ La tarea mantiene `TaskId` sin FK estricta conforme al objetivo de retener auditoría tras purga.

### Entity Framework Core
- ✅ Existe una tarea de migración dependiente de las configuraciones.
- ✅ Se usa el contexto único y la migración se aplica exclusivamente mediante CI.

### Validación, Mappers y Documentación
- ✅ No se crean DTOs, servicios, endpoints o frontend; validadores, mappers y anotaciones no aplican.
- ⚠️ No hay proyecto de tests identificado para verificar retención o append-only.

## Advertencias ⚠️

- ⚠️ `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` y `.github/context/frontend-standards.md` no existen; se revisó `DB_Module_CrossCutting.md`.
- ⚠️ Solo existe `Mycroft.Server.csproj`; decidir si las carpetas de capas serán transitorias o se crearán proyectos separados.
- ⚠️ La tarea de configuración combina ambas tablas; si la decisión sobre `SystemLogs.OrganizationId` necesita cambios distintos, puede ser necesario dividirla.
- ⚠️ No se propone acceso de lectura ni consultas de auditoría, lo cual queda fuera del alcance de esta HU de esquema.

## Bloqueantes ❌

### Especificación y modelo
- ❌ La spec está en estado **Borrador**.
- ❌ RF06 y el diccionario discrepan en estructura: `LogId`/`TaskTitle`/`TaskDescription`/`ActionDate` frente a `Id`/`TaskSnapshot`/`CreatedAt`. TASK-017 no puede fijar las propiedades antes de elegir el contrato canónico.
- ❌ `CustomerId` en RF06 contradice `OrganizationId` en el diccionario; confirmar nombre y FK del tenant.
- ❌ El índice maestro asigna RF06 a Time Tracking, mientras el documento RF06 y el diccionario lo usan para auditoría.
- ❌ El requisito append-only no tiene mecanismo elegido ni tarea que lo haga cumplir; permisos SQL, controles de aplicación y despliegue tienen alcances distintos.
- ❌ No está definido el formato del `TaskSnapshot` (campos, serialización y versión), aunque se exige conservar contenido específico.
- ❌ No se determina si `SystemLogs.OrganizationId` tiene FK a Organizations. La tarea actual deja esta decisión pendiente, por lo que la migración no puede aprobarse.

### Arquitectura
- ❌ Antes de implementar, decidir cómo se separan Domain e Infrastructure; las carpetas dentro del mismo proyecto no imponen el grafo de dependencias requerido.

## Preguntas ❓

### Backend / PO
- ❓ ¿Cuál es el esquema canónico de UserActionLogs y qué campos conserva?
- ❓ ¿Se usa `OrganizationId` o `CustomerId` para el tenant?
- ❓ ¿Cuál es la asignación correcta de RF06 en el índice maestro?
- ❓ ¿Cómo se implementa y despliega append-only para ambas tablas?
- ❓ ¿Qué estructura/versionado requiere `TaskSnapshot`?
- ❓ ¿SystemLogs.OrganizationId tiene FK a Organizations?
- ❓ ¿Se aprueban las capas en carpetas del proyecto actual o deben ser proyectos separados?

**Acción requerida**: resolver los bloqueantes, validar la spec y actualizar las tareas antes de implementar.
