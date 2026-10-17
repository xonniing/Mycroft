# Informe de Coherencia — HU-00.2

**Revisión de coherencia:** 2026-10-12. **Auditoría de implementación:** 2026-10-17, branch `feature/master_add_entities_V5`.

## Resumen Ejecutivo
- Estado general: ⚠️ **Implementación del esquema verificada estáticamente; aplicación SQL Server/CI no verificada.**
- Hallazgos bloqueantes de HU-00.2: **0 funcionales**. La rama tiene una alerta de dependencia vulnerable fuera del alcance funcional de esta HU.
- Advertencias: **4**.
- Preguntas no bloqueantes: **1**, relativa a la integridad entre Task y Release del mismo Project.
- Los dos bloqueos del informe anterior quedan resueltos por decisiones PO explícitas y por su representación en spec y tasks. No se mantienen como hallazgos actuales.
- La implementación actual incluye entidades, configuraciones, migración `20261012114927_AddWorkspaceSchema`, Designer, snapshot acumulado y SQL generado. La revisión estática no certifica la aplicación de la migración en SQL Server ni su ejecución en CI.

## Validaciones ✅

### Spec ↔ Tasks y trazabilidad
- ✅ Los nueve criterios de aceptación de la spec tienen tareas asignadas; las ocho tareas tienen relación con criterios. No hay tareas huérfanas.
- ✅ CA-1: TASK-010, TASK-005, TASK-011, TASK-007 y TASK-009 cubren Client, Project, sus columnas y la integridad compuesta.
- ✅ CA-2: TASK-005, TASK-007 y TASK-009 cubren ProjectUser y sus dos FK.
- ✅ CA-3: TASK-006, TASK-008 y TASK-009 cubren Task, el enum 1–5, `StartDate`, `ExternalId` nullable y las cinco FK.
- ✅ CA-4: TASK-006, TASK-012 y TASK-009 cubren Release sin `Status` y sus dos FK.
- ✅ CA-5: TASK-008, TASK-012 y TASK-009 cubren los tres índices acordados y excluyen el índice de `ExternalId`.
- ✅ CA-6/CA-7: las tareas limitan campos y alcance conforme a las decisiones aprobadas; no incluyen gestión de Client, integración ADO ni enforcement funcional de archivado, borrado o aislamiento.
- ✅ CA-8: spec y TASK-008 identifican `TimeEntries.TaskId` como vínculo al historial y derivan Project mediante `Tasks.ProjectId`; no agregan `TimeEntries.ProjectId` ni modifican esa tabla.
- ✅ CA-9: configuración y migración enumeran las acciones `NO ACTION` para todas las FK de Workspace.

### Arquitectura, relaciones y dependencias
- ✅ El trabajo se limita a entidades Domain y persistencia/configuración Infrastructure. No crea servicios, repositorios, endpoints, DTOs ni frontend; DI, validadores, mappers, Dapper y documentación API no aplican.
- ✅ La secuencia de dependencias es acíclica: Client → Project/ProjectUser → Task/Release → configuraciones → migración. TASK-009 depende de las configuraciones Workspace y de la migración de Identity completada.
- ✅ La entidad Task no tiene `ClientId`; deriva el Client por `ProjectId → Projects.ClientId`, de acuerdo con la regla aprobada.
- ✅ Project mantiene su FK independiente a Organization y la FK compuesta a Client, por lo que la base garantiza que ambos pertenecen a la misma Organization.
- ✅ TASK-011 define en Clients la clave candidata/alternativa única `(Id, OrganizationId)`, además de PK `Id`. TASK-007 y TASK-009 referencian exactamente `(Projects.ClientId, Projects.OrganizationId) → (Clients.Id, Clients.OrganizationId)`, en el mismo orden. Es una representación válida de la clave principal compuesta requerida por la FK; no se añade unicidad por nombre.
- ✅ ProjectUser, Task y Release tienen las relaciones indicadas en CA-2, CA-3 y CA-4. Las cinco FK de Task incluyen `ProjectId`, `OrganizationId`, `CreatedById`, `AssigneeId` y `ReleaseId`; las dos últimas son nullable.
- ✅ Se identifican **12 FK/constraints de FK** Workspace: Client-Organization (1); Project-Organization y Project-Client compuesta (2); ProjectUser-Project/User (2); Task-Project/Organization/CreatedBy/Assignee/Release (5); Release-Project/Organization (2). TASK-011/007/008/012 especifican `DeleteBehavior.NoAction` para sus relaciones y TASK-009 enumera las doce, incluidas las nullable `AssigneeId` y `ReleaseId`.

### EF Core y migración
- ✅ El código actual contiene un único `MycroftDbContext`, en `Infrastructure/Persistence/`, y solo DbSets/configuración de Identity por ahora. La migración propuesta se genera contra ese contexto; no propone otro DbContext.
- ✅ TASK-009 exige crear la migración y su Designer, actualizar `MycroftDbContextModelSnapshot` acumulado y revisar `Up`, SQL generado y `Down`.
- ✅ TASK-009 exige que `Down` quite solo objetos Workspace y conserve Identity. El snapshot actual contiene Identity; su ampliación en la migración es coherente con el estado observado.
- ✅ La tarea declara aplicación exclusiva por CI y prohíbe autoaplicar. En `Program.cs` actual se registra el contexto, pero no se encontró `Database.Migrate()`, `MigrateAsync()` ni `EnsureCreated()`.
- ✅ Las restricciones de tabla, claves, defaults e índices solicitadas están incluidas en los criterios de migración. EF Core es adecuado para mapeos y migraciones; no hay lecturas que requieran Dapper.

### Contextos y alcance
- ✅ Se consultaron `.github/agents/clarifier.md`, la spec y tasks completas, `.github/copilot-instructions.md`, `architecture.md`, `coding-standards.md` y los cuatro diccionarios disponibles (`DB_Module_Workspace`, `DB_Module_Identity`, `DB_Module_Core_Tracking`, `DB_Module_CrossCutting`). También se contrastaron RF13, RF14, RF07, RF15 y spec/tasks/reporte de HU-00.1.
- ✅ Los contextos separados `database.md`, `dependency-injection.md`, `frontend-architecture.md` y `frontend-standards.md` no existen en el repositorio. No impiden validar este alcance Domain/Infrastructure.

## Advertencias ⚠️

1. **Fuentes funcionales y diccionario desactualizados — CA-1, CA-3, CA-4, CA-5; TASK-010/005/006/011/007/008/012/009.** `DB_Module_Workspace.md`, RF13, RF14 y RF07 conservan nombres/modelos previos (por ejemplo `ExternalClient`/`CustomerId`, estados y autocreación de Release, e índice ADO). La spec y tasks actuales aplican las decisiones PO posteriores: `Clients`, `OrganizationId`, `BudgetHours`, Release sin Status y sin integración/índice ADO en esta HU. La implementación está especificada, pero las fuentes antiguas pueden confundir tareas futuras; armonizarlas en sus respectivos ámbitos.
2. **Ejemplo histórico desactualizado — CA-8 / RF15.** El ejemplo de RF15 consulta `TimeEntries.ProjectId`, mientras el diccionario Core Tracking y la spec vigente establecen `TimeEntries.TaskId` y derivación por `Tasks.ProjectId`. La HU y TASK-008 preservan correctamente el segundo modelo. Alinear RF15 antes de implementar su comportamiento funcional; no añadir `ProjectId` a TimeEntries en esta HU.
3. **La pertenencia de Release al mismo Project no queda garantizada por las FK enumeradas — TASK-008, CA-3/CA-4.** `Tasks.ReleaseId → Releases.Id` valida que la Release exista, y `Releases.ProjectId → Projects.Id` valida su Project, pero no impide que una Task de un Project apunte a una Release de otro. RF14 describe el catálogo como local al Project. Esta HU no define una FK compuesta ni enforcement funcional para esa igualdad; confirmar el mecanismo en el alcance de RF14. No bloquea el esquema expresamente aprobado de HU-00.2.
4. **Verificación del historial corresponde a la HU que persista TimeEntries — flujo principal 7 / CA-8 / TASK-009.** El `MycroftDbContext`, snapshot y migraciones actuales todavía no contienen `TimeEntries`; TASK-008 excluye modificarla. Por tanto, esta migración puede preservar el camino de modelo documentado (`TimeEntries.TaskId → Tasks.Id → Tasks.ProjectId`), pero no verificar una FK física de TimeEntries que aún no existe. Incluir su validación cuando se implemente la persistencia de Core Tracking.

## Bloqueantes ❌

- Ninguno. El esquema aprobado de Client y la FK compuesta están definidos en las tareas; también están especificadas las acciones `NO ACTION` para todas las FK Workspace.

## Preguntas ❓

- **No hay preguntas bloqueantes para HU-00.2.** Pregunta no bloqueante para RF14: ¿la consistencia `Tasks.ProjectId = Releases.ProjectId` será validada funcionalmente allí, o se requiere además una constraint relacional compuesta? La spec de esta HU no la exige ni la decisión PO indicada la define.

---

## Auditoría de implementación (2026-10-17)

- ✅ Se contrastaron TASK-010, TASK-005, TASK-006, TASK-011, TASK-007, TASK-012, TASK-008 y TASK-009 con las entidades, configuraciones Fluent API, migración, snapshot y SQL generado. No se encontraron incumplimientos funcionales de CA-1 a CA-9.
- ✅ `dotnet build Mycroft.slnx`, `npm run build --prefix mycroft.client`, `npm run lint --prefix mycroft.client` y `dotnet ef migrations has-pending-model-changes` finalizaron correctamente en el branch auditado.
- ⚠️ El build reportó `System.Security.Cryptography.Pkcs` 9.0.11 con advisories de severidad alta y moderada. Es un hallazgo de seguridad de la rama, no una discrepancia funcional de HU-00.2; debe resolverse antes de aprobar la rama.
- ⚠️ No hay proyectos de tests detectados. No se ejecutaron tests ni se verificó la migración contra SQL Server, el servidor objetivo o CI.
- ⚠️ No existen `.github/context/database.md`, `dependency-injection.md`, `frontend-architecture.md` ni `frontend-standards.md`; se usaron los contextos locales disponibles y aplicables.

**Acción requerida:** mantener las tareas de implementación marcadas conforme a la evidencia del branch; conservar explícita la validación pendiente de SQL Server/CI. Resolver el advisory de dependencia antes de aprobar la rama. Las advertencias funcionales documentales de este informe permanecen asignadas a sus respectivos alcances futuros.
