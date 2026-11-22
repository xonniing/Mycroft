# 🔍 RF 08 (Feature): Listado Analítico de Tareas (Grid Notion-Style) y Deep Linking
## Directriz visual privada EP002

**Directriz de identidad visual EP002:** las vistas privadas de EP002, actuales y futuras, incluidos los placeholders, deben seguir el diseño vigente de la Home pública (`mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`) en colores, marca/logos, estilos y fuentes. Esta directriz no modifica los flujos funcionales definidos en este requisito.

## Estado de implementación — 2026-11-22

**Parcial.** Hay listado tabular y filtros de tareas. No se dan por verificados todos los criterios de deep linking, paginación del servidor, exportación ni el SLA de latencia descritos en este RF.

## 📌 1. Visión General y Priorización (MoSCoW)

Este módulo dota a los usuarios de una vista en formato tabla de alta densidad (estilo Notion o Airtable). Sirve como el panel principal de búsqueda y auditoría. Utiliza la URL como fuente de verdad para el estado de los filtros, permitiendo compartir vistas exactas (*Deep Linking*) y soportando paginación estricta para garantizar el SLA de respuesta (<300ms).

| Funcionalidad | Prioridad | Justificación Negocio | Implicación Arquitectónica |
| :--- | :--- | :--- | :--- |
| **Data Grid (Vista Tabla)** | **Must-Have** | Máxima densidad de datos para auditoría visual. | React: Componente de tabla interactiva. |
| **Filtros Combinados (URL)** | **Must-Have** | Compartición de vistas ("Deep Linking"). | React: `useSearchParams`. |
| **Paginación del Servidor** | **Must-Have** | Obligatorio por rendimiento. Previene colapsos de memoria. | C#: Cláusulas `OFFSET/FETCH` en SQL Server. |
| **Ordenación de Columnas** | **Should-Have** | Facilita la priorización por fecha o estimación. | C#: `ORDER BY` dinámico en Dapper. |

---

## 📖 2. Historias de Usuario y Criterios de Aceptación (Gherkin)

### US-GRID-01: Visualización y Filtrado de Alta Densidad
> **Como** Usuario o Gestor,
> **Quiero** ver mis tareas en una vista de tabla personalizable y aplicar múltiples filtros,
> **Para** encontrar rápidamente información cruzada (ej. Tareas mías, Bloqueadas, de este mes).

**Criterios de Aceptación:**

* **CA 1.1: Renderizado por defecto.**
  * **Dado** que accedo a la sección "Lista de Tareas" sin parámetros en la URL
  * **Cuando** carga la vista
  * **Entonces** la tabla muestra por defecto las tareas "Activas" (Todo, InProgress, InReview) asignadas a mi usuario.
* **CA 1.2: Combinación de múltiples filtros y Deep Linking.**
  * **Dado** que aplico filtros de Estado, Usuario y Proyecto en la interfaz
  * **Cuando** el sistema procesa la vista
  * **Entonces** la URL se actualiza automáticamente con los parámetros (ej. `?status=Done&project=123`)
  * **Y** el sistema devuelve únicamente la intersección (AND) de esos filtros.

### US-GRID-02: Paginación y Rendimiento
**Criterios de Aceptación:**
* **CA 2.1:** El servidor nunca debe devolver más de 50 registros por petición. Si el filtro coincide con 500 resultados, se proveerán controles de paginación o un botón "Cargar más", garantizando una carga visual inferior a 300ms.

---

## 💻 3. Especificaciones Técnicas (Copilot Guidelines)

### 3.1. Frontend (React 19 / TanStack Table / React Router)
* **Componente Base:** Implementar `@tanstack/react-table` (Headless UI) para construir el Grid estilo Notion. Esto permite manejar estados de ordenación y filtrado de forma agnóstica al estilo visual (Tailwind).
* **Deep Linking:** Usar `useSearchParams` de `react-router-dom`. Los parámetros de la URL deben inyectarse directamente en el `queryKey` de TanStack Query para forzar la recarga automática y aprovechar la caché.

### 3.2. Backend (C# .NET 10 / CQRS con Dapper)
* **Construcción Dinámica de SQL:** Usar Dapper (`SqlBuilder` o `StringBuilder`) para construir el `WHERE` dinámicamente según el `TaskFilterRequest`. 
* **Prevención SQL Injection:** Todos los parámetros del Grid dinámico deben mapearse usando variables parametrizadas (ej. `@Status`), nunca concatenando strings directamente en la consulta.