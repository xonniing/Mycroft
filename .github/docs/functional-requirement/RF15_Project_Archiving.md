# 📦 RF 15 (Feature): Archivado de Proyectos y Bloqueo de Integridad
## Directriz visual privada EP002

**Directriz de identidad visual EP002:** las vistas privadas de EP002, actuales y futuras, incluidos los placeholders, deben seguir el diseño vigente de la Home pública (`mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`) en colores, marca/logos, estilos y fuentes. Esta directriz no modifica los flujos funcionales definidos en este requisito.

## Estado de implementación — 2026-11-22

**Parcial.** El backend reconoce proyectos archivados y bloquea operaciones de escritura sobre sus tareas. No se confirma el ciclo completo de administración/consulta de archivados descrito por el RF.

## 📌 1. Visión General y Priorización (MoSCoW)

Este módulo gestiona el "fin de vida" de los proyectos dentro de Mycroft. Introduce un estado de **Solo Lectura (ReadOnly)** para proyectos finalizados, asegurando que el histórico de tareas e imputaciones de horas permanezca intacto para futuras auditorías o reportes. Asimismo, actúa como guardia de seguridad impidiendo la destrucción física de datos que tengan dependencias activas.

| Funcionalidad | Prioridad | Justificación Negocio | Implicación Arquitectónica |
| :--- | :--- | :--- | :--- |
| **Estado de Archivado** | **Must-Have** | Limpieza visual del entorno de trabajo sin pérdida de datos. | C#: Propiedad `IsArchived` en `Project`. |
| **Bloqueo de Borrado** | **Must-Have** | Garantiza la integridad referencial y legal de los datos. | C#: Validación de dependencias en el Handler. |
| **Modo Solo Lectura** | **Must-Have** | Evita modificaciones accidentales en proyectos cerrados. | React/C#: Bloqueo de acciones de escritura. |
| **Filtro de Proyectos Archivados** | **Should-Have** | Acceso rápido al histórico cuando sea necesario. | React: Filtro adicional en el listado de RF 13. |

---

## 📖 2. Historias de Usuario y Criterios de Aceptación (Gherkin)

### US-PRJ-03: Archivado de Proyectos Finalizados
> **Como** Manager Global,
> **Quiero** marcar un proyecto como "Archivado",
> **Para** que deje de aparecer en mis listas activas pero pueda consultarlo en el futuro.

**Criterios de Aceptación:**

* **CA 1.1: Transición al estado Archivado.**
  * **Dado** que soy un Manager y elijo un proyecto activo.
  * **Cuando** ejecuto la acción "Archivar".
  * **Entonces** el sistema marca el registro con `is_archived = true`.
  * **Y** el proyecto desaparece automáticamente del Selector de Proyectos, del Kanban y del Dashboard de "Activos".

* **CA 1.2: Restricción de Solo Lectura.**
  * **Dado** que un proyecto está archivado.
  * **Cuando** un usuario intenta crear una tarea, imputar horas o editar un ítem existente en él.
  * **Entonces** el sistema bloquea la acción y muestra un aviso: *"Este proyecto está archivado y no admite modificaciones"*.

### US-PRJ-04: Protección de Integridad de Datos
> **Como** Administrador del Sistema,
> **Quiero** que el sistema me impida borrar físicamente proyectos que tengan historial,
> **Para** evitar la pérdida accidental de información vinculada a tareas o imputaciones legales.

**Criterios de Aceptación:**

* **CA 2.1: Bloqueo de borrado con dependencias.**
  * **Dado** que un proyecto tiene al menos una Tarea o una Imputación de Horas vinculada.
  * **Cuando** intento ejecutar un "Borrado Físico".
  * **Entonces** el sistema detiene la operación y muestra el error: *"Acción denegada: El proyecto contiene historial. Use la opción de Archivar"*.

---

## 💻 3. Especificaciones Técnicas (Copilot Guidelines)

### 3.1. Frontend (React 19 / Context & Guards)
* **UI de Solo Lectura:** Implementar un componente `ProjectGuard` o un Hook `useIsProjectArchived`. Si el proyecto está archivado, todos los botones de "Crear", "Editar", "Borrar" o "Imputar" deben renderizarse como `hidden` o `disabled`.
* **Visualización:** Los proyectos archivados solo se mostrarán en la vista de Administración (RF 13) si el usuario activa explícitamente el toggle de "Ver Archivados".

### 3.2. Backend (C# .NET 10 / Domain Logic)
* **Lógica de Bloqueo (Delete Handler):**
  * Antes de procesar una petición de borrado, el `DeleteProjectCommandHandler` debe realizar un conteo de dependencias:
  ```csharp
  var hasHistory = await _context.Tasks.AnyAsync(t => t.ProjectId == projectId) 
                || await _context.TimeEntries.AnyAsync(te => te.ProjectId == projectId);

  if (hasHistory) 
      throw new IntegrityViolationException("Acción denegada: El proyecto contiene historial. Use la opción de Archivar");