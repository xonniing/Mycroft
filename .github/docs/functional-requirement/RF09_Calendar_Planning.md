# 📅 RF 09 (Feature): Vista de Planificación (Calendario de Sprints)
## Directriz visual privada EP002

**Directriz de identidad visual EP002:** las vistas privadas de EP002, actuales y futuras, incluidos los placeholders, deben seguir el diseño vigente de la Home pública (`mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`) en colores, marca/logos, estilos y fuentes. Esta directriz no modifica los flujos funcionales definidos en este requisito.

## Estado de implementación — 2026-11-22

**Implementado en el alcance de HU-04.1 a HU-04.5.** El calendario consulta y reprograma tareas; la navegación visible usa «Board» y conserva `/calendar`. El literal de estado `ToDo` se muestra como «Pendiente» sin cambiar su valor interno.

## 📌 1. Visión General y Priorización (MoSCoW)

Una vista complementaria aislada en su propia pestaña del menú. Permite a los usuarios visualizar su carga de trabajo en una dimensión temporal (Semanas, Sprints o Releases) y re-planificar fechas mediante interacciones fluidas de arrastrar y soltar (Drag & Drop).

| Funcionalidad | Prioridad | Justificación Negocio | Implicación Arquitectónica |
| :--- | :--- | :--- | :--- |
| **Renderizado Temporal** | **Must-Have** | Visión clara de vencimientos y solapamientos. | React: Componente de Calendario/Timeline. |
| **Re-planificación (D&D)** | **Should-Have** | UX moderna y sin fricción operativa. | React: Mutación optimista. |
| **Filtro Rápido (Mi Semana)**| **Must-Have** | Foco absoluto en lo accionable a corto plazo. | C#: Filtro por fechas relativas. |

---

## 📖 2. Historias de Usuario y Criterios de Aceptación (Gherkin)

### US-CAL-01: Visualización del Calendario de Trabajo
> **Como** Usuario Colaborador,
> **Quiero** ver mis tareas distribuidas en un calendario semanal o mensual,
> **Para** entender qué días tengo mayor carga de trabajo y cuándo vencen mis entregables.

**Criterios de Aceptación:**

* **CA 1.1: Mapeo de fechas límite (`DueDate`).**
  * **Dado** que navego a la pestaña "Calendario"
  * **Cuando** el sistema carga la vista
  * **Entonces** se muestran tarjetas bloqueando los días correspondientes a la fecha estimada de cierre de cada tarea.
* **CA 1.2: Restricción de contexto.**
  * **Dado** que estoy en el Calendario
  * **Cuando** no hay filtros manuales aplicados
  * **Entonces** la vista solo muestra, por defecto, las tareas asignadas a mi usuario activo.

### US-CAL-02: Reprogramación Rápida
> **Como** Usuario,
> **Quiero** arrastrar una tarea de un día a otro en el calendario,
> **Para** cambiar su fecha de vencimiento sin tener que abrir el formulario de edición.

**Criterios de Aceptación:**

* **CA 2.1: Actualización mediante Drag & Drop.**
  * **Dado** que tengo una tarea asignada para el "Martes"
  * **Cuando** la arrastro y la suelto en el "Jueves"
  * **Entonces** la interfaz se actualiza al instante
  * **Y** el sistema envía una orden en segundo plano para actualizar el `DueDate` en la base de datos.

---

## 💻 3. Especificaciones Técnicas (Copilot Guidelines)

### 3.1. Frontend (React 19 / FullCalendar / TanStack Query)
* **Componente UI:** Utilizar librerías como `react-big-calendar` o `FullCalendar` adaptadas con Tailwind CSS.
* **Optimistic UI (Drag & Drop):** Cuando el evento `onEventDrop` se dispare, la mutación de React Query debe usar `onMutate` para actualizar la caché local inmediatamente (moviendo visualmente la tarjeta) y hacer un *rollback* si la API devuelve un error (ej. permisos insuficientes).

### 3.2. Backend (C# .NET 10 / Endpoints Ligeros)
* **Endpoint de Rango Temporal:** Crear un endpoint `GET /api/v1/calendar/tasks` que reciba `StartDate` y `EndDate`.
* **Seguridad y Dominio:** El comando que reciba el Drag & Drop (`PATCH /api/v1/tasks/{id}/due-date`) debe validar que el usuario que intenta cambiar la fecha es el asignado o tiene rol de Mánager.