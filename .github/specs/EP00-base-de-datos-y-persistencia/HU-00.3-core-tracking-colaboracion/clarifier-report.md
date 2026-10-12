# Informe de Coherencia — HU-00.3

## Resumen Ejecutivo
- Estado general: ❌ Bloqueada
- Bloqueantes encontrados: 9
- Advertencias encontradas: 4

## Validaciones ✅

### Spec ↔ Tasks
- ✅ Los seis criterios de aceptación tienen tareas asociadas en la tabla de trazabilidad.
- ✅ Hay tareas separadas para entidades, configuraciones Fluent API y migración.
- ⚠️ CA-5 declara reglas de dominio de solapamiento y existencia de padre, pero las tareas solo modelan el índice/relación candidata; no implementan la validación de negocio ni su comportamiento concurrente.

### Arquitectura Backend
- ✅ No hay Controllers, servicios, repositorios ni acceso directo a datos desde API propuestos; DI no aplica al alcance de persistencia.
- ⚠️ Las rutas Domain e Infrastructure quedan en el mismo `Mycroft.Server.csproj`, por lo que no existe enforcement físico de dependencias.

### Arquitectura Frontend
- ✅ No aplica: esta HU no modifica frontend.

### Convenciones y Acceso a Datos
- ✅ EF Core cubre el mapeo y las migraciones; no se propone Dapper ni consultas de lectura.
- ✅ Nombres de entidades/configuraciones siguen las convenciones técnicas.

### Entity Framework Core
- ✅ Hay configuraciones para TimeEntries, Comments y Attachments y una tarea de migración.
- ✅ La secuencia depende de Workspace e Identity.
- ✅ El plan mantiene migraciones manuales y un solo contexto.

### Validación, Mappers y Documentación
- ✅ No se crean DTOs, servicios, endpoints o frontend; DI, validadores, mappers y anotaciones no aplican.
- ⚠️ No existe proyecto de tests identificado para probar solapamiento o integridad polimórfica.

## Advertencias ⚠️

- ⚠️ `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` y `.github/context/frontend-standards.md` no existen; se usó `DB_Module_Core_Tracking.md`.
- ⚠️ El índice `(UserId, StartTime, EndTime)` acelera la búsqueda, pero no garantiza por sí mismo ausencia de solapamientos.
- ⚠️ La estrategia de almacenamiento de archivos/volumen Docker no forma parte del esquema de metadatos definido en esta HU.
- ⚠️ Solo existe `Mycroft.Server.csproj`; confirmar separación física o aprobar expresamente carpetas transitorias por capa.

## Bloqueantes ❌

### Especificación y modelo
- ❌ La spec sigue en estado **Borrador**.
- ❌ `Attachments.RelatedId` se describe como FK a Tasks o Comments según `RelatedType`; una FK SQL no puede apuntar condicionalmente a dos tablas. TASK-015 no puede completar la integridad hasta que se elija y apruebe un modelo.
- ❌ RF11 requiere `UserAbsence`, entidad ausente del diccionario y de las tareas; el equipo debe decidir si entra en alcance y definir su esquema.
- ❌ RF16 describe `CommentAttachment` con `CommentId`, `FileName` y `StoragePath`, mientras el diccionario define Attachments genérico. Resolver cuál contrato es canónico.
- ❌ Hay conflicto de identificadores funcionales: índice maestro asigna RF06 a Time Tracking, el diccionario referencia RF11 y el archivo RF11 es Time Tracking.
- ❌ No están definidas la zona horaria/precisión de `StartTime`, `EndTime` y `DurationMinutes`, necesarias para un esquema verificable.
- ❌ Se describe TimeEntries como inmutable y se exige impedir solapamientos, pero no se define mecanismo de enforcement ni concurrencia. TASK-013/016 solo cubren el índice, no garantizan la regla.
- ❌ La cobertura de CA-5 es parcial: no hay tarea para la comprobación del padre ni para el algoritmo de solapamiento/rechazo ante concurrencia; aclarar si se amplía esta HU o se separa en otra.

### Arquitectura
- ❌ Antes de implementar, decidir separación de Domain e Infrastructure; hoy las carpetas nuevas estarían dentro del mismo proyecto y no harían cumplir la dirección de dependencias.

## Preguntas ❓

### Backend / PO
- ❓ ¿Qué estructura referencial aprobada sustituye la FK polimórfica de Attachment?
- ❓ ¿Se incorpora UserAbsence? En caso afirmativo, ¿qué columnas/tipos/reglas tiene?
- ❓ ¿Se conserva Attachments genérico o se crea CommentAttachment? ¿Cómo se integra con RF03?
- ❓ ¿Cuál es el mapeo correcto entre RF06 y RF11?
- ❓ ¿En qué zona horaria se almacenan las fechas y cómo se redondea DurationMinutes?
- ❓ ¿Cómo se hacen cumplir la inmutabilidad y la prevención concurrente de solapamientos?
- ❓ ¿La implementación de reglas de dominio forma parte de esta HU o debe descomponerse en una HU adicional?
- ❓ ¿Se aprueban carpetas Domain/Infrastructure dentro del host actual o se crean proyectos separados?

**Acción requerida**: resolver las decisiones, completar la spec/tareas y repetir el clarifier antes de implementar.
