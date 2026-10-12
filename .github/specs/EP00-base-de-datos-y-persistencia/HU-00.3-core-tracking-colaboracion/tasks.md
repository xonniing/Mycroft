# Tareas — HU-00.3 Persistencia de imputaciones, comentarios y adjuntos

## Trazabilidad de criterios

| Criterio de la spec | Tareas |
|---|---|
| CA-1 | TASK-010, TASK-013, TASK-016 |
| CA-2 | TASK-011, TASK-014, TASK-016 |
| CA-3 | TASK-012, TASK-015, TASK-016 |
| CA-4 | TASK-013, TASK-015, TASK-016 |
| CA-5 | TASK-012, TASK-015, TASK-016 |
| CA-6 | TASK-012, TASK-016 |


> **Estado de planificación**: Borrador. La spec no está validada. No iniciar implementación hasta responder los bloqueantes y obtener clarifier-report.md sin bloqueantes.
>
> **Advertencia de contexto**: no existen `.github/context/database.md` ni `.github/context/dependency-injection.md`; sí está disponible `.github/context/database/DB_Module_Core_Tracking.md`. No se proponen servicios/repositorios, por lo que no aplica DI.

## TASK-010: Crear entidad TimeEntry

### Metadata

- **HU**: HU-00.3 — Persistencia de imputaciones, comentarios y adjuntos
- **Épica**: EP00 — Base de datos y persistencia
- **Capa**: Domain
- **Tipo Azure DevOps**: Task
- **Story Points**: 2
- **Estado**: 🔲 Pendiente

### Objetivo

> Crear la entidad TimeEntry con los campos de persistencia de la spec sin incorporar reglas de imputación aún no resueltas.

### Archivos a Crear

| Archivo | Capa | Descripción |
|---------|------|-------------|
| `Mycroft.Server/Domain/Entities/CoreTracking/TimeEntry.cs` | Domain | Propiedades persistentes de TimeEntries. |

### Archivos a Modificar

| Archivo | Cambio |
|---------|--------|
| Ninguno | Crear la entidad dentro de Domain. |

### Criterios de Aceptación

- [ ] CA-1: Las propiedades y tipos CLR reflejan la tabla TimeEntries en la spec.
- [ ] CA-2: La entidad no introduce redondeo, zona horaria o estrategia de concurrencia no decididos.
- [ ] CA-3: `dotnet build Mycroft.slnx` termina sin errores.

### Dependencias

- **Requiere completar antes**: TASK-009 y respuestas a las decisiones temporales de HU-00.3.
- **Bloquea**: TASK-013.

### Contexto Técnico Requerido

- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/spec.md`

### Notas de Implementación

> Mantener Domain independiente de EF Core. La entidad no debe resolver por sí sola la validación concurrente de solapamientos.

## TASK-011: Crear entidad Comment

### Metadata

- **HU**: HU-00.3 — Persistencia de imputaciones, comentarios y adjuntos
- **Épica**: EP00 — Base de datos y persistencia
- **Capa**: Domain
- **Tipo Azure DevOps**: Task
- **Story Points**: 2
- **Estado**: 🔲 Pendiente

### Objetivo

> Crear Comment con los campos de persistencia documentados para la conversación de tareas.

### Archivos a Crear

| Archivo | Capa | Descripción |
|---------|------|-------------|
| `Mycroft.Server/Domain/Entities/CoreTracking/Comment.cs` | Domain | Propiedades persistentes de Comments. |

### Archivos a Modificar

| Archivo | Cambio |
|---------|--------|
| Ninguno | Crear la entidad dentro de Domain. |

### Criterios de Aceptación

- [ ] CA-1: Las propiedades reflejan los campos y nulabilidad de Comments según la spec.
- [ ] CA-2: No se añaden reglas de autorización o campos de adjuntos ajenos al diccionario.
- [ ] CA-3: `dotnet build Mycroft.slnx` termina sin errores.

### Dependencias

- **Requiere completar antes**: TASK-009.
- **Bloquea**: TASK-014 y TASK-015.

### Contexto Técnico Requerido

- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/spec.md`

### Notas de Implementación

> Mantener Domain independiente de EF Core. Propiedad/autorización de edición no se implementa en esta tarea de esquema.

## TASK-012: Crear entidad Attachment y RelatedType

### Metadata

- **HU**: HU-00.3 — Persistencia de imputaciones, comentarios y adjuntos
- **Épica**: EP00 — Base de datos y persistencia
- **Capa**: Domain
- **Tipo Azure DevOps**: Task
- **Story Points**: 2
- **Estado**: 🔲 Pendiente

### Objetivo

> Crear Attachment y sus valores documentados de RelatedType, manteniendo pendiente el mecanismo referencial polimórfico.

### Archivos a Crear

| Archivo | Capa | Descripción |
|---------|------|-------------|
| `Mycroft.Server/Domain/Entities/CoreTracking/Attachment.cs` | Domain | Propiedades persistentes de Attachments. |
| `Mycroft.Server/Domain/Entities/CoreTracking/AttachmentRelatedType.cs` | Domain | Valores Task=1 y Comment=2. |

### Archivos a Modificar

| Archivo | Cambio |
|---------|--------|
| Ninguno | Crear las definiciones Domain. |

### Criterios de Aceptación

- [ ] CA-1: Las propiedades coinciden con la tabla Attachments de la spec.
- [ ] CA-2: `RelatedType` conserva los valores numéricos documentados.
- [ ] CA-3: No se afirma integridad referencial hasta que se decida cómo modelar el padre polimórfico.
- [ ] CA-4: `dotnet build Mycroft.slnx` termina sin errores.

### Dependencias

- **Requiere completar antes**: TASK-009 y respuesta a la pregunta de integridad polimórfica.
- **Bloquea**: TASK-015.

### Contexto Técnico Requerido

- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/spec.md`

### Notas de Implementación

> No añadir `CommentAttachment` ni campos `StoragePath`/`FileName` del RF16 hasta que se resuelva el gap entre el RF y el diccionario.

## TASK-013: Configurar persistencia de TimeEntries

### Metadata

- **HU**: HU-00.3 — Persistencia de imputaciones, comentarios y adjuntos
- **Épica**: EP00 — Base de datos y persistencia
- **Capa**: Infrastructure
- **Tipo Azure DevOps**: Task
- **Story Points**: 2
- **Estado**: 🔲 Pendiente

### Objetivo

> Mapear TimeEntries con Fluent API, FK e índice compuesto documentados.

### Archivos a Crear

| Archivo | Capa | Descripción |
|---------|------|-------------|
| `Mycroft.Server/Infrastructure/Persistence/Configurations/CoreTracking/TimeEntryConfiguration.cs` | Infrastructure | Configuración de columnas, relaciones e índice de TimeEntries. |

### Archivos a Modificar

| Archivo | Cambio |
|---------|--------|
| `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs` | Añadir DbSet de TimeEntry. |

### Criterios de Aceptación

- [ ] CA-1: Se mapean tabla, tipos, nulabilidad, defaults y FK conforme a la spec aprobada.
- [ ] CA-2: Se crea `IDX_TimeEntries_Overlap` sobre `(UserId, StartTime, EndTime)`.
- [ ] CA-3: No se presenta el índice como garantía de ausencia de solapamientos concurrentes.
- [ ] CA-4: `dotnet build Mycroft.slnx` termina sin errores.

### Dependencias

- **Requiere completar antes**: TASK-001, TASK-010 y TASK-009.
- **Bloquea**: TASK-016.

### Contexto Técnico Requerido

- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/spec.md`

### Notas de Implementación

> El comportamiento de borrado de cada FK requiere resolución; no aceptar cascadas implícitas de EF Core como decisión funcional.

## TASK-014: Configurar persistencia de Comments

### Metadata

- **HU**: HU-00.3 — Persistencia de imputaciones, comentarios y adjuntos
- **Épica**: EP00 — Base de datos y persistencia
- **Capa**: Infrastructure
- **Tipo Azure DevOps**: Task
- **Story Points**: 2
- **Estado**: 🔲 Pendiente

### Objetivo

> Mapear Comments con Fluent API y relaciones indicadas por el diccionario.

### Archivos a Crear

| Archivo | Capa | Descripción |
|---------|------|-------------|
| `Mycroft.Server/Infrastructure/Persistence/Configurations/CoreTracking/CommentConfiguration.cs` | Infrastructure | Configuración de Comments. |

### Archivos a Modificar

| Archivo | Cambio |
|---------|--------|
| `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs` | Añadir DbSet de Comment. |

### Criterios de Aceptación

- [ ] CA-1: Se mapean columnas, tipos, nulabilidad, default e índices definidos en la spec.
- [ ] CA-2: Las FK a Task, User y Organization usan el comportamiento de borrado aprobado explícitamente.
- [ ] CA-3: `dotnet build Mycroft.slnx` termina sin errores.

### Dependencias

- **Requiere completar antes**: TASK-001, TASK-011 y TASK-009.
- **Bloquea**: TASK-015 y TASK-016.

### Contexto Técnico Requerido

- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/spec.md`

### Notas de Implementación

> No introducir tablas de relación para adjuntos dentro de esta configuración.

## TASK-015: Configurar persistencia de Attachments

### Metadata

- **HU**: HU-00.3 — Persistencia de imputaciones, comentarios y adjuntos
- **Épica**: EP00 — Base de datos y persistencia
- **Capa**: Infrastructure
- **Tipo Azure DevOps**: Task
- **Story Points**: 3
- **Estado**: 🔲 Pendiente

### Objetivo

> Mapear Attachments, el índice polimórfico y la estrategia de referencia aprobada para su entidad padre.

### Archivos a Crear

| Archivo | Capa | Descripción |
|---------|------|-------------|
| `Mycroft.Server/Infrastructure/Persistence/Configurations/CoreTracking/AttachmentConfiguration.cs` | Infrastructure | Configuración de columnas e índice de Attachments. |

### Archivos a Modificar

| Archivo | Cambio |
|---------|--------|
| `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs` | Añadir DbSet de Attachment. |

### Criterios de Aceptación

- [ ] CA-1: Se mapean las columnas y `IDX_Attachments_Polymorphic` según la spec aprobada.
- [ ] CA-2: Se implementa solo la estrategia referencial Tasks/Comments que apruebe el PO; no se declara una FK imposible de satisfacer a dos tablas.
- [ ] CA-3: La configuración conserva la unicidad de `GuidName`.
- [ ] CA-4: `dotnet build Mycroft.slnx` termina sin errores.

### Dependencias

- **Requiere completar antes**: TASK-001, TASK-012 y resolución de los gaps RF16/attachments.
- **Bloquea**: TASK-016.

### Contexto Técnico Requerido

- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/spec.md`

### Notas de Implementación

> Esta tarea queda bloqueada hasta definir la integridad polimórfica. No escoger una tabla puente ni un FK alternativo sin aprobación.

## TASK-016: Generar migración Core & Tracking

### Metadata

- **HU**: HU-00.3 — Persistencia de imputaciones, comentarios y adjuntos
- **Épica**: EP00 — Base de datos y persistencia
- **Capa**: Infrastructure
- **Tipo Azure DevOps**: Task
- **Story Points**: 2
- **Estado**: 🔲 Pendiente

### Objetivo

> Generar la migración manual del esquema aprobado de TimeEntries, Comments y Attachments.

### Archivos a Crear

| Archivo | Capa | Descripción |
|---------|------|-------------|
| `Mycroft.Server/Infrastructure/Persistence/Migrations/<timestamp>_AddCoreTrackingSchema.cs` | Infrastructure | Operaciones Up/Down de Core & Tracking. |
| `Mycroft.Server/Infrastructure/Persistence/Migrations/<timestamp>_AddCoreTrackingSchema.Designer.cs` | Infrastructure | Metadatos generados. |

### Archivos a Modificar

| Archivo | Cambio |
|---------|--------|
| `Mycroft.Server/Infrastructure/Persistence/Migrations/MycroftDbContextModelSnapshot.cs` | Reflejar el esquema acumulado aprobado. |

### Criterios de Aceptación

- [ ] CA-1: La migración añade solo tablas, relaciones e índices aprobados.
- [ ] CA-2: `Down` revierte el esquema de esta HU sin eliminar Identity ni Workspace.
- [ ] CA-3: La integridad de Attachment no se representa de forma ficticia; requiere respuesta del PO antes de generar.
- [ ] CA-4: No se ejecuta automáticamente al iniciar la API y `dotnet build Mycroft.slnx` termina sin errores.

### Dependencias

- **Requiere completar antes**: TASK-013, TASK-014, TASK-015, TASK-009 y resolución de bloqueantes HU-00.3.
- **Bloquea**: TASK-019, TASK-020, TASK-021.

### Contexto Técnico Requerido

- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/spec.md`

### Notas de Implementación

> Generar contra el único `MycroftDbContext`; aplicación de migraciones siempre manual.