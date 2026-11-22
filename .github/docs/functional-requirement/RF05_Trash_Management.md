# 🗑️ RF 05 (Feature): Papelera de Reciclaje y Purgado Automático
## Directriz visual privada EP002

**Directriz de identidad visual EP002:** las vistas privadas de EP002, actuales y futuras, incluidos los placeholders, deben seguir el diseño vigente de la Home pública (`mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`) en colores, marca/logos, estilos y fuentes. Esta directriz no modifica los flujos funcionales definidos en este requisito.

## Estado de implementación — 2026-11-22

**Implementado.** La aplicación dispone de papelera, recuperación de tareas y purgado automático programado de elementos cuyo periodo de recuperación venció.

## 📌 1. Visión General y Priorización (MoSCoW)

Garantiza que ninguna entidad crítica sea eliminada físicamente de forma accidental. Implementa un patrón de **Borrado Lógico** inicial y un **Purgado Físico** (Hard Delete) automatizado tras 30 días para optimizar el almacenamiento.

| Funcionalidad | Prioridad | Justificación Negocio |
| :--- | :--- | :--- |
| **Borrado Lógico (Soft Delete)** | **Must-Have** | Previene pérdida accidental de datos. |
| **Vista de Papelera** | **Must-Have** | Permite al usuario recuperar su trabajo. |
| **Purgado Automático (30 días)** | **Must-Have** | (V1) Optimiza costes de almacenamiento y salud de la BD. |

---

## 📖 2. Historias de Usuario y Criterios de Aceptación (Gherkin)

### US-TR-01: Eliminación y Purgado Automático
> **Como** Administrador del Sistema,
> **Quiero** que los elementos borrados se eliminen permanentemente tras 30 días,
> **Para** no pagar por almacenamiento de datos que ya no son útiles.

**Criterios de Aceptación:**

* **CA 1.1: Marcado de tiempo para purga.**
  * **Dado** que un usuario borra una tarea
  * **Cuando** el sistema realiza el borrado lógico
  * **Entonces** debe registrar obligatoriamente la fecha exacta en `deleted_at`.
* **CA 1.2: Ejecución del Hard Delete.**
  * **Dado** que un registro en la papelera tiene una `deleted_at` superior a 30 días
  * **Cuando** se ejecuta el proceso de limpieza nocturno
  * **Entonces** el sistema elimina físicamente el registro y sus adjuntos del servidor.

---

## 💻 3. Especificaciones Técnicas (Copilot Guidelines)

### 3.1. Backend (C# .NET 10 / Background Tasks)
* **Worker Service:** Implementar un `BackgroundService` nativo de .NET o una tarea programada que se ejecute cada 24 horas.
* **Lógica de Limpieza:** El worker debe consultar la base de datos buscando registros donde `IsDeleted == true` y `DeletedAt < DateTime.UtcNow.AddDays(-30)`.
* **Borrado de Archivos:** El proceso debe identificar los GUIDs de los archivos adjuntos vinculados y eliminarlos del volumen de Docker antes de borrar el registro de la base de datos.