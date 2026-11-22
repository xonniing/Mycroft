# 📋 RF 10 (Feature): Tablero Visual Kanban y Gestión de Estados
## Directriz visual privada EP002

**Directriz de identidad visual EP002:** las vistas privadas de EP002, actuales y futuras, incluidos los placeholders, deben seguir el diseño vigente de la Home pública (`mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`) en colores, marca/logos, estilos y fuentes. Esta directriz no modifica los flujos funcionales definidos en este requisito.

## Estado de implementación — 2026-11-22

**Implementado en el flujo principal.** El tablero y las transiciones permitidas están disponibles, incluido el motivo de bloqueo. La UI presenta `ToDo` como «Pendiente»; el identificador interno y los contratos conservan `ToDo`.

## 📌 1. Visión General y Priorización (MoSCoW)

El Tablero Kanban es el núcleo operativo de Mycroft para el seguimiento del flujo de trabajo. Permite a los equipos visualizar el progreso y cambiar el estado de las tareas mediante una interfaz fluida de arrastrar y soltar (Drag & Drop). Implementa reglas estrictas de transición de estados (Máquina de Estados) respaldadas por una actualización visual instantánea.

| Funcionalidad | Prioridad | Justificación Negocio | Implicación Arquitectónica |
| :--- | :--- | :--- | :--- |
| **Vista por Columnas (Status)** | **Must-Have** | Representación estándar de metodologías ágiles. | React: Columnas mapeadas por `TaskStatus`. |
| **Drag & Drop (D&D)** | **Must-Have** | Interacción principal del usuario. | React: Librería especializada (ej. `dnd-kit`). |
| **Actualización Optimista** | **Must-Have** | La UI no debe bloquearse esperando al servidor. | React: TanStack Query `onMutate`. |
| **Validación de Flujo (Reglas)**| **Must-Have** | Evita que una tarea salte estados de forma ilógica. | C#: Dominio (Smart Enums). |

---

## 📖 2. Historias de Usuario y Criterios de Aceptación (Gherkin)

### US-KB-01: Visualización y Movimiento de Tareas
> **Como** Usuario Colaborador,
> **Quiero** ver mis tareas en un tablero de columnas y moverlas arrastrándolas,
> **Para** actualizar su estado de forma rápida e intuitiva.

**Criterios de Aceptación:**

* **CA 1.1: Renderizado del Tablero.**
  * **Dado** que accedo a la vista de "Tablero Kanban"
  * **Cuando** el sistema carga
  * **Entonces** visualizo al menos 4 columnas fijas: `Pendiente` (`ToDo`), `En curso` (`InProgress`), `En revisión` (`InReview`) y `Completada` (`Done`).
* **CA 1.2: Transición exitosa (Drag & Drop).**
  * **Dado** que tengo una tarea en `Pendiente` (`ToDo`)
  * **Cuando** la arrastro y la suelto en la columna `En curso` (`InProgress`)
  * **Entonces** la tarjeta se queda visualmente en la nueva columna de forma instantánea
  * **Y** el sistema envía una petición asíncrona al backend para actualizar la base de datos.

### US-KB-02: Máquina de Estados y Prevención de Errores
> **Como** Mánager,
> **Quiero** que el sistema impida movimientos ilógicos o incompletos,
> **Para** garantizar la calidad de la información del proyecto.

**Criterios de Aceptación:**

* **CA 2.1: Reversión automática ante fallos (Rollback).**
  * **Dado** que muevo una tarea a otra columna
  * **Cuando** el servidor rechaza el cambio (ej. error de red o regla de negocio no cumplida)
  * **Entonces** la tarjeta regresa automáticamente y de forma animada a su columna original
  * **Y** se muestra un Toast de error explicando el motivo.
* **CA 2.2: Regla de Bloqueo (Caja Blanca).**
  * **Dado** que intento arrastrar una tarea a la columna `Bloqueada` (`Blocked`)
  * **Cuando** el sistema detecta la transición
  * **Entonces** se despliega un modal obligatorio solicitando el "Motivo del bloqueo" antes de confirmar el movimiento en BD.

---

## 💻 3. Especificaciones Técnicas (Copilot Guidelines)

### 3.1. Frontend (React 19 / dnd-kit / TanStack Query)
* **Librería de D&D:** Utilizar `@hello-pangea/dnd` (fork moderno de react-beautiful-dnd) o `@dnd-kit/core` para garantizar accesibilidad y rendimiento en listas grandes.
* **Optimistic UI:**
  * En la mutación `updateTaskStatus`, interceptar el evento con `onMutate`.
  * Cancelar consultas en vuelo: `queryClient.cancelQueries(['tasks'])`.
  * Guardar el estado previo de la caché y mover la tarea manualmente en el array de React Query.
  * Si la mutación falla (`onError`), restaurar el estado previo de la caché.
  * Al finalizar (`onSettled`), invalidar la caché para sincronizar con la BD real.

### 3.2. Backend (C# .NET 10 / Domain Driven Design)
* **Endpoint:** `PATCH /api/v1/tasks/{id}/status` recibiendo `{ newStatus: "InProgress", comment: null }`.
* **Smart Enums:** La entidad `Task` no debe tener un simple setter para el estado (`Task.Status = newStatus`). Debe tener un método de dominio `Task.TransitionTo(TaskStatus newStatus, string comment = null)`.
* **Validación:** Si se intenta pasar a `Blocked` y `comment` es nulo, el método de dominio lanzará una `DomainRuleException("Se requiere un motivo para bloquear la tarea")`. El Middleware global interceptará esto y devolverá un `409 Conflict`, lo que disparará el Rollback en React.