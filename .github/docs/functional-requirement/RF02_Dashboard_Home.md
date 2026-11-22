# 📊 RF 02 (Feature): Home Operativa (Dashboard de Tareas)
## Directriz visual privada EP002

**Directriz de identidad visual EP002:** las vistas privadas de EP002, actuales y futuras, incluidos los placeholders, deben seguir el diseño vigente de la Home pública (`mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`) en colores, marca/logos, estilos y fuentes. Esta directriz no modifica los flujos funcionales definidos en este requisito.

## Estado de implementación — 2026-11-22

**Parcial.** La ruta `/dashboard` presenta indicadores, tareas y actividad. No se da por implementado todo el contenido aspiracional del RF, incluidos indicadores que dependen de sprint o hito.

## 📌 1. Visión General y Priorización (MoSCoW)

La Home es la "zona de aterrizaje" (Landing) tras el login. Su objetivo ha evolucionado de ser un panel de métricas a ser una **vista operativa de alta densidad (Grid)**. Por defecto, presenta al usuario sus tareas activas para que pueda empezar a trabajar sin clics adicionales.

| Funcionalidad | Prioridad | Justificación Negocio | Implicación Arquitectónica |
| :--- | :--- | :--- | :--- |
| **Grid de Tareas Activas** | **Must-Have** | Foco inmediato. El usuario ve "lo que tiene que hacer hoy". | React: Reutilización del Grid de RF 08. |
| **Filtro por Defecto (Mi Trabajo)**| **Must-Have** | Personalización automática del espacio de trabajo. | React: URL params predefinidos. |
| **Botón de Acceso Rápido (FAB)** | **Must-Have** | Creación de tareas sin fricción desde cualquier sitio. | React: Componente global (Zustand). |
| **KPIs de Resumen (Cifras)** | **Should-Have** | Consciencia rápida del estado del proyecto/equipo. | C#: Dapper Aggregation Query. |

---

## 📖 2. Historias de Usuario y Criterios de Aceptación (Gherkin)

### US-DB-01: Aterrizaje Operativo (Vista Home)
> **Como** Usuario autenticado,
> **Quiero** que al entrar en la aplicación se me muestre mi listado de tareas activas en formato Grid,
> **Para** empezar a trabajar inmediatamente sin realizar búsquedas manuales.

**Criterios de Aceptación:**

* **CA 1.1: Configuración de vista por defecto.**
  * **Dado** que accedo a la ruta `/dashboard` (Home)
  * **Cuando** el sistema carga la interfaz
  * **Entonces** se activa automáticamente el Grid de tareas con los filtros: `Assignee = Me` y `Status = Active (ToDo, InProgress, InReview)`.
  * **Y** la URL refleja estos parámetros para permitir el filtrado posterior.

* **CA 1.2: Resumen de KPIs (Opcional).**
  * **Dado** que estoy en la Home
  * **Cuando** visualizo la parte superior del Grid
  * **Entonces** veo contadores rápidos de: "Mis Tareas Pendientes", "Tareas Bloqueadas" y "Días restantes del Sprint/Hito".

### US-DB-02: Creación Rápida Persistente (Quick Access)
> **Como** Usuario,
> **Quiero** tener un botón de "Nueva Tarea" siempre visible,
> **Para** registrar ideas o incidencias en el momento en que surgen.

**Criterios de Aceptación:**

* **CA 2.1: Persistencia del Botón de Acción.**
  * **Dado** que estoy navegando por cualquier sección (Home, Calendario o Proyectos)
  * **Cuando** necesito crear una tarea
  * **Entonces** dispongo de un botón de "Acceso Rápido" (FAB o en el Header) que abre el modal de creación (RF 03).

---

## 💻 3. Especificaciones Técnicas de Implementación (Copilot Guidelines)

### 3.1. Frontend (React 19 / React Router / Zustand)
* **Lógica de Landing:** Al cargar la ruta `/dashboard`, un componente `HomeContainer` debe comprobar si existen parámetros en la URL. Si no existen, debe redirigir o setear mediante `searchParams` los filtros por defecto (`?assignee=me&view=active`).
* **Reutilización de Componentes:** La Home debe instanciar el componente `TaskDataGrid` definido en el **RF 08**. No se debe programar un grid diferente para la Home.
* **Estado Global (Zustand):** El store `useAppUIStore` gestionará el estado `isCreateTaskModalOpen`. Cualquier botón de la app podrá disparar este estado para mostrar el formulario de creación.

### 3.2. Backend (C# .NET 10 / CQRS con Dapper)
* **Endpoint Consolidado:** Aunque el Grid pide sus datos, la Home puede requerir un endpoint adicional `GET /api/v1/dashboard/stats` para los contadores superiores.
* **Optimización Dapper:** La consulta de estadísticas debe usar `QuerySingleAsync` para obtener los conteos de tareas (`COUNT`) en una sola pasada a la base de datos, filtrando siempre por `CustomerId` del JWT.
* **Aislamiento Multitenant:** Al igual que en el listado, el backend forzará que la "vista por defecto" solo devuelva datos de la organización del usuario autenticado.