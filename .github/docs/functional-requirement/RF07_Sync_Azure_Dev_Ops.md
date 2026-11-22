# 🔄 RF 07 (Feature): Sincronización Unidireccional con Azure DevOps (ADO)
## Directriz visual privada EP002

**Directriz de identidad visual EP002:** las vistas privadas de EP002, actuales y futuras, incluidos los placeholders, deben seguir el diseño vigente de la Home pública (`mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`) en colores, marca/logos, estilos y fuentes. Esta directriz no modifica los flujos funcionales definidos en este requisito.

## Estado de implementación — 2026-11-22

**No implementado.** No se identificó un cliente o flujo operativo de sincronización con Azure DevOps. La integración y sus políticas de conflicto continúan siendo alcance previsto.

## 📌 1. Visión General y Priorización (MoSCoW)

Este módulo pertenece a la capa de `Integrations` (Anti-Corruption Layer). Establece a Mycroft como el origen de datos (Source of Truth) frente a Azure DevOps. Mycroft es responsable de crear, actualizar, transicionar estados y eliminar los Work Items en ADO para evitar la doble entrada de datos por parte del equipo técnico.

| Funcionalidad | Prioridad | Justificación Negocio | Implicación Arquitectónica |
| :--- | :--- | :--- | :--- |
| **Sincronización (POST/PATCH)** | **Must-Have** | Evita trabajo manual duplicado para los desarrolladores. | C#: HttpClient + ADO REST API. |
| **Mapeo Hardcodeado de Estados**| **Must-Have** | (MVP) Traducción directa de estados sin UI de configuración. | C#: `Dictionary` estático o `switch`. |
| **Propagación de Borrado** | **Must-Have** | Mantener los sistemas 100% espejados si algo se elimina. | C#: ADO HTTP DELETE endpoint. |
| **Resiliencia y Reintentos** | **Must-Have** | La red falla. El sistema debe tolerar caídas de Microsoft. | C#: Polly (Retry Policies). |

---

## 📖 2. Historias de Usuario y Criterios de Aceptación (Gherkin)

### US-ADO-01: Proyección de Tareas hacia ADO (Crear/Actualizar)
> **Como** Desarrollador,
> **Quiero** que mis tareas de Mycroft se sincronicen automáticamente hacia Azure DevOps,
> **Para** mantener ambos sistemas alineados sin esfuerzo manual.

**Criterios de Aceptación:**

* **CA 1.1: Creación de nuevo Work Item (POST).**
  * **Dado** que tengo una tarea en Mycroft con el campo `ExternalId` nulo
  * **Cuando** ejecuto la acción de sincronización
  * **Entonces** el sistema hace un POST a la API de ADO, inyectando la ruta del Board correspondiente
  * **Y** guarda el ID devuelto por ADO en el campo `ExternalId` de la tarea.
* **CA 1.2: Actualización de Work Item existente (PATCH).**
  * **Dado** que tengo una tarea que ya tiene un `ExternalId` válido
  * **Cuando** edito el título o la descripción y sincronizo
  * **Entonces** el sistema hace un PATCH a la API de ADO usando ese ID para actualizar los campos.

### US-ADO-02: Mapeo Estricto de Estados de Flujo (Workflow)
> **Como** Manager de Proyecto,
> **Quiero** que al mover una tarea en el Kanban de Mycroft se mueva en ADO,
> **Para** que los reportes externos reflejen el estado real del trabajo.

**Criterios de Aceptación:**

* **CA 2.1: Traducción estática de estados.**
  * **Dado** que una tarea cambia de estado en Mycroft
  * **Cuando** se envía la actualización a ADO
  * **Entonces** el sistema aplica la siguiente regla de traducción estricta:
    * `ToDo` ➔ `To Do`
    * `InProgress` ➔ `Active`
    * `InReview` ➔ `Resolved`
    * `Done` ➔ `Closed`

### US-ADO-03: Propagación de Eliminación (Delete Sync)
> **Como** Usuario,
> **Quiero** que si elimino una tarea en Mycroft también desaparezca de ADO,
> **Para** no dejar "tareas fantasma" en el repositorio de código.

**Criterios de Aceptación:**

* **CA 3.1: Borrado físico en el sistema externo.**
  * **Dado** que ejecuto la acción de "Borrar" (Borrado lógico en la Papelera de Mycroft - RF 05)
  * **Cuando** la tarea tiene un `ExternalId` vinculado
  * **Entonces** el sistema emite una petición HTTP DELETE a la API de ADO para destruir el Work Item permanentemente.

### US-ADO-04: Tolerancia a Fallos y Modo Asíncrono
**Criterios de Aceptación:**
* **CA 4.1:** Si la API de ADO falla (ej. 503 Service Unavailable), el sistema reintenta 3 veces. Si fracasa definitivamente, la tarea se marca en Mycroft como `SyncStatus: Pending` y muestra una advertencia visual.

---

## 💻 3. Especificaciones Técnicas (Copilot Guidelines)

### 3.1. Frontend (React 19 / UI Asíncrona)
* **Feedback Visual:** Al pulsar "Sincronizar", borrar o guardar la tarea, el `useMutation` mostrará un Toast ("Sincronizando con ADO..." o "Eliminando en ADO...") sin bloquear la navegación del usuario.
* **Estado Pendiente:** Si el backend devuelve `Pending`, la tarjeta en el Kanban renderizará un icono amarillo de advertencia (Sync Error).

### 3.2. Backend (C# .NET 10 / Integrations Module & Polly)
* **Mapeo Estático (Capa Anti-Corrupción):** * Crear un servicio `IAzureDevOpsClient` en `Integrations`.
  * Usar un `Dictionary<TaskStatus, string>` estático dentro del servicio para traducir los *Smart Enums* de Mycroft a los *strings* nativos de la plantilla Agile de ADO antes de armar el `JsonPatchDocument`.
* **Event-Driven Deletion:**
  * Al interceptar el borrado lógico en EF Core (RF 05), disparar un evento de dominio `TaskDeletedEvent`.
  * El handler de este evento en el módulo de `Integrations` debe invocar el endpoint `DELETE https://dev.azure.com/{organization}/{project}/_apis/wit/workitems/{id}?api-version=7.0`.
* **Resiliencia (Polly):** Registrar el `HttpClient` de ADO usando `AddStandardResilienceHandler()` con un *Exponential Backoff* de 3 reintentos.