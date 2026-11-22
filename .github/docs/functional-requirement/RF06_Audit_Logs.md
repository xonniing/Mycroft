# 📜 RF 06 (Feature): Auditoría de Acciones y Logs de Usuario
## Directriz visual privada EP002

**Directriz de identidad visual EP002:** las vistas privadas de EP002, actuales y futuras, incluidos los placeholders, deben seguir el diseño vigente de la Home pública (`mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`) en colores, marca/logos, estilos y fuentes. Esta directriz no modifica los flujos funcionales definidos en este requisito.

## Estado de implementación — 2026-11-22

**Parcial.** Hay persistencia de logs y vistas de actividad/historial de tareas. No se certifica que cada acción crítica del RF tenga cobertura inmutable ni que todos los permisos append-only estén aplicados en producción.

## 📌 1. Visión General y Priorización (MoSCoW)

Este módulo es el "Caja Negra" de Mycroft. Registra cada acción crítica realizada por los usuarios para garantizar la trazabilidad total, especialmente en operaciones de borrado o cambios de estado sensibles.

| Funcionalidad | Prioridad | Justificación Negocio |
| :--- | :--- | :--- |
| **Log de Borrado de Tareas** | **Must-Have** | Trazabilidad: Saber quién borró qué y cuándo. |
| **Persistencia de Metadata** | **Must-Have** | Permite reconstruir el contexto aunque la tarea sea purgada. |

---

## 📖 2. Historias de Usuario y Criterios de Aceptación (Gherkin)

### US-AU-01: Registro de Eliminación de Tareas
> **Como** Administrador de la Organización,
> **Quiero** que se guarde un registro inmutable cada vez que alguien borre una tarea,
> **Para** auditar posibles malas prácticas o errores humanos.

**Criterios de Aceptación:**

* **CA 1.1: Captura de datos en el borrado.**
  * **Dado** que un usuario ejecuta la acción de "Borrar Tarea"
  * **Cuando** el sistema procesa la petición de borrado lógico (RF 05)
  * **Entonces** el sistema debe insertar automáticamente un nuevo registro en la tabla de `UserActionLogs`.
* **CA 1.2: Integridad del Log.**
  * **Dado** que se genera el log
  * **Cuando** se guarda el registro
  * **Entonces** debe contener obligatoriamente `UserId` (quién), `TaskId` (qué), `OrganizationId` (tenant), `ActionType`, `TaskSnapshot` y `CreatedAt`. `TaskSnapshot` conserva el título, la descripción y los nombres de adjuntos originales conforme al diccionario Cross-Cutting.

---

## 💻 3. Especificaciones Técnicas (Copilot Guidelines)

### 3.1. Backend (C# .NET 10 / Entity Framework Interceptors)
* **Estructura de la Tabla `UserActionLogs`:**
  * `Id` (`UNIQUEIDENTIFIER`, PK)
  * `UserId` (`UNIQUEIDENTIFIER`, nullable, FK a Users)
  * `TaskId` (`UNIQUEIDENTIFIER`, requerido, sin FK estricta)
  * `OrganizationId` (`UNIQUEIDENTIFIER`, requerido, FK a Organizations)
  * `ActionType` (`NVARCHAR(50)`, requerido)
  * `TaskSnapshot` (`NVARCHAR(MAX)`, requerido)
  * `CreatedAt` (`DATETIME2`, requerido, default `SYSUTCDATETIME()`)
* **Contenido de `TaskSnapshot`:** Guardar JSON con `schemaVersion` igual a `1`, `title`, `description` (nullable) y `attachmentNames` (lista vacía si no hay adjuntos). `TaskId`, `OrganizationId`, `UserId`, `ActionType` y `CreatedAt` se guardan en sus columnas, no dentro del snapshot.
* **Registro del evento:** La inserción del log al procesar el borrado lógico pertenece a la HU que implemente RF05. El registro y el cambio de borrado lógico deben confirmarse en la misma transacción y el flujo debe evitar duplicar el evento.
* **Aislamiento Multi-Tenant:** La tabla de logs incluye `OrganizationId` para asociar cada registro con su organización, conforme al diccionario Cross-Cutting.
* **Permisos Append-Only:** La identidad SQL compartida por la aplicación runtime y las migraciones CI tiene permisos de lectura e inserción, pero no de `UPDATE` ni `DELETE` sobre `UserActionLogs` y `SystemLogs`. La provisión de permisos se gestiona fuera de la migración EF Core.