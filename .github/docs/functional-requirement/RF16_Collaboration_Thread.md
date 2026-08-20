# 💬 RF 16 (Feature): Hilo de Colaboración y Mensajería de Tareas

## 📌 1. Visión General y Priorización (MoSCoW)

Este módulo centraliza la comunicación del equipo dentro del contexto de cada tarea. Permite abandonar los canales de chat externos para documentar decisiones, dudas y evidencias técnicas directamente donde ocurre el trabajo. Implementa un sistema de hilos cronológicos con soporte para archivos multimedia y reglas estrictas de propiedad de mensajes.

| Funcionalidad | Prioridad | Justificación Negocio | Implicación Arquitectónica |
| :--- | :--- | :--- | :--- |
| **Hilo de Comentarios** | **Must-Have** | Centraliza la comunicación técnica. | C#: Entidad `Comment` vinculada a `Task`. |
| **Adjuntos en Comentarios**| **Must-Have** | Permite subir evidencias (bugs, capturas) en el hilo. | C#: Reutilización de lógica de RF 03. |
| **Propiedad Inmutable** | **Must-Have** | Evita la manipulación de historial por terceros. | C#: Validación de `OwnerId`. |
| **Visor Lightbox** | **Should-Have** | Mejora la UX al revisar imágenes sin descargar. | React: Componente compartido de RF 03. |

---

## 📖 2. Historias de Usuario y Criterios de Aceptación (Gherkin)

### US-COL-01: Hilo de Discusión Técnica
> **Como** Colaborador,
> **Quiero** escribir comentarios en las tareas,
> **Para** discutir detalles técnicos o reportar bloqueos con mis compañeros.

**Criterios de Aceptación:**

* **CA 1.1: Cronología de mensajes.**
  * **Dado** que accedo al detalle de una tarea
  * **Cuando** visualizo el hilo de colaboración
  * **Entonces** los comentarios aparecen ordenados cronológicamente (del más antiguo al más reciente).
* **CA 1.2: Seguridad de edición y borrado (Caja Blanca).**
  * **Dado** que visualizo un comentario en el hilo
  * **Cuando** el autor del comentario NO es el usuario actual
  * **Entonces** el sistema oculta los botones de "Editar" y "Borrar".
  * **Y** cualquier intento de manipulación vía API debe devolver un `403 Forbidden`.

### US-COL-02: Evidencias Multimedia en Comentarios
> **Como** Miembro del Equipo,
> **Quiero** adjuntar archivos específicos a un comentario,
> **Para** ilustrar un problema o aportar una solución sin ensuciar los adjuntos principales de la tarea.

**Criterios de Aceptación:**

* **CA 2.1: Soporte de archivos y previsualización.**
  * **Dado** que escribo un comentario
  * **Cuando** adjunto un archivo (**PDF, PNG o JPG** de hasta **10MB**)
  * **Entonces** el sistema lo procesa y muestra una miniatura en el hilo.
  * **Y** al hacer clic, se abre el visor **Lightbox** (compartido con RF 03) para su revisión.

---

## 💻 3. Especificaciones Técnicas (Copilot Guidelines)

### 3.1. Frontend (React 18+ / React Hook Form)
* **Componente de Hilo:** Crear un componente `CommentThread` que reciba el `TaskId`. Debe realizar un `useQuery` para listar y un `useMutation` para postear.
* **Integración Lightbox:** El visor de imágenes debe ser un componente global o compartido para que la lógica de visualización de RF 03 y RF 16 sea idéntica.
* **UX Optimista:** Al enviar un comentario, se recomienda actualizar la caché de TanStack Query inmediatamente para que el mensaje aparezca sin esperar la confirmación del servidor.

### 3.2. Backend (C# .NET 10 / CQRS)
* **Modelo de Datos:**
  * Entidad `Comment`: `Id`, `TaskId`, `UserId`, `Content`, `CreatedAt`.
  * Entidad `CommentAttachment`: `Id`, `CommentId`, `FileName`, `StoragePath`.
* **Seguridad y Validación:**
  * En el `DeleteCommentCommandHandler`, verificar: `if (comment.UserId != currentUserService.UserId) throw new UnauthorizedException()`.
* **Optimización de Lectura (Dapper):**
  * El listado de comentarios debe incluir el `FullName` y el `AvatarUrl` del usuario (mediante un `JOIN` con la tabla `Users`) para evitar peticiones múltiples en el frontend.
* **Almacenamiento:** Los archivos adjuntos a comentarios deben seguir la misma estructura de GUID y volumen de Docker que los adjuntos de tarea (RF 03), pero mapeados en su propia tabla de relación.