# ⚡ RNF 02 (Non-Functional): Rendimiento y Arquitectura CQRS
## Directriz visual privada EP002

**Directriz de identidad visual EP002:** las vistas privadas de EP002, actuales y futuras, incluidos los placeholders, deben seguir el diseño vigente de la Home pública (`mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`) en colores, marca/logos, estilos y fuentes. Esta directriz no modifica los flujos funcionales definidos en este requisito.

## Estado de implementación — 2026-11-22

**Parcial; objetivos no medidos.** Hay repositorios de lectura que usan Dapper y persistencia que usa EF Core. No se identifica MediatR ni una configuración de réplicas Maestro/Esclavo; los límites de 300/600 ms no cuentan con resultados de medición en este estado.

## 📌 1. Visión General y Priorización (MoSCoW)

Este requisito establece los estándares de velocidad y la segregación de responsabilidades en la capa de datos. Mycroft debe ser percibido como una herramienta instantánea. Para lograrlo, se implementa el patrón **CQRS (Command Query Responsibility Segregation)**, optimizando cada canal para su propósito específico: velocidad en lectura y robustez en escritura.

| Atributo | Prioridad | Justificación Negocio | Implicación Arquitectónica |
| :--- | :--- | :--- | :--- |
| **Baja Latencia Lectura** | **Must-Have** | Retención de usuarios y fluidez operativa. | Dapper + Réplicas de Lectura. |
| **Validación Robusta** | **Must-Have** | Integridad de datos en cambios críticos. | Entity Framework Core + Master Node. |
| **Consistencia Eventual**| **Must-Have** | Escalabilidad horizontal del sistema. | Replicación Asíncrona SQL Server. |
| **SLA de Respuesta** | **Must-Have** | Garantía de calidad de servicio (QoS). | Monitoreo de latencia en API. |

---

## 📖 2. Criterios de Aceptación (Gherkin)

### US-RNF-02.1: Segregación de Tráfico (CQRS)
**Criterios de Aceptación:**
* **CA 1.1: Canal de Lectura (Queries).**
  * **Dado** que un usuario solicita ver el Kanban o el Grid.
  * **Cuando** el sistema procesa la petición.
  * **Entonces** utiliza **Dapper** para ejecutar SQL crudo optimizado directamente contra una **réplica de lectura**.
  * **Y** el tiempo de respuesta (TTFB) debe ser **< 300ms**.
* **CA 1.2: Canal de Escritura (Commands).**
  * **Dado** que un usuario crea o modifica una tarea.
  * **Cuando** la petición llega al servidor.
  * **Entonces** utiliza **Entity Framework Core** para cargar el agregado de dominio y validar reglas de negocio contra el **nodo Maestro**.
  * **Y** el tiempo de respuesta total debe ser **< 600ms**.

### US-RNF-02.2: Consistencia Eventual y UX
**Criterios de Aceptación:**
* **CA 2.1: Tolerancia al retardo de replicación.**
  * **Dado** que el sistema opera con nodos Maestro/Esclavo.
  * **Cuando** se confirma una escritura y el usuario refresca el listado inmediatamente.
  * **Entonces** el sistema acepta un desfase de milisegundos (lag de replicación), informando al frontend si es necesario mediante avisos de estado "procesando" si la consistencia aún no se ha alcanzado.

---

## 💻 3. Especificaciones Técnicas (Copilot Guidelines)

### 3.1. Acceso a Datos (C# .NET 10)
* **Patrón Repository/Service:** Implementar servicios que inyecten tanto `IDbConnection` (para Dapper/Lectura) como el `DbContext` (para EF/Escritura).
* **Optimización Dapper:** Las consultas de lectura deben proyectar directamente a **DTOs planos** (Record types), evitando cualquier lógica de dominio o mapeos complejos que degraden el rendimiento.
* **Master/Slave Switching:** Configurar el `Connection Multiplexer` o middleware de base de datos para dirigir las peticiones con verbos `GET` a la cadena de conexión de lectura y `POST/PUT/PATCH/DELETE` a la de escritura.

### 3.2. Base de Datos (SQL Server)
* **Infraestructura:** El entorno debe contar con al menos un nodo Maestro (Escritura) y un nodo Esclavo (Lectura).
* **Índices:** Todas las consultas de Dapper que soporten los filtros del RF 08 deben tener índices compuestos equivalentes en la base de datos para evitar "Full Table Scans".

### 3.3. Frontend (React 19)
* **Optimistic Updates:** Para mitigar la percepción de la consistencia eventual, el frontend debe actualizar las tareas en el estado local (TanStack Query) antes de recibir la confirmación total del servidor en acciones de Drag & Drop (RF 10).