# 📜 RF 06 (Feature): Auditoría de Acciones y Logs de Usuario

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
  * **Entonces** debe contener obligatoriamente: `IdUser` (quién), `IdTask` (qué), `TaskTitle` (título original) y `TaskDescription` (contenido original).

---

## 💻 3. Especificaciones Técnicas (Copilot Guidelines)

### 3.1. Backend (C# .NET 10 / Entity Framework Interceptors)
* **Estructura de la Tabla `UserActionLogs`:**
  * `LogId` (Guid, PK)
  * `UserId` (Guid, FK a Users)
  * `TaskId` (Guid, Referencia)
  * `TaskTitle` (String)
  * `TaskDescription` (Text/LongString)
  * `ActionDate` (DateTime, Default GetUtcDate())
* **Implementación (Interceptors):**
  * Para asegurar que NADA se borre sin dejar rastro, se recomienda usar un **EF Core Interceptor** o un **Domain Event**.
  * Antes de que el `SaveChanges` complete el borrado lógico de una `Task`, el interceptor debe extraer el título y la descripción de la entidad que está en memoria y mapearlos al nuevo objeto `UserActionLog`.
* **Aislamiento Multi-Tenant:** La tabla de logs DEBE incluir también el `CustomerId` para que cada empresa solo pueda auditar sus propios logs.