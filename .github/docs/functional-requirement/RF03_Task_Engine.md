# 📝 RF 03 (Feature): Gestión de Tareas y Adjuntos Multimedia

## 📌 1. Visión General y Priorización (MoSCoW)

Este módulo pertenece al `CoreWorkspace`. Define la creación atómica de unidades de trabajo (Tareas) y su capacidad para almacenar contexto técnico mediante archivos adjuntos. Se prioriza la integridad de los datos de negocio y la validación estricta de archivos para proteger el servidor.

| Funcionalidad | Prioridad | Justificación Negocio | Implicación Arquitectónica |
| :--- | :--- | :--- | :--- |
| **Creación Estructurada (Metadata)** | **Must-Have** | Base del sistema. Sin tareas no hay Kanban ni imputación de horas. | C#: Entity Framework (`Task` Entity). |
| **Subida de Adjuntos (<10MB)** | **Must-Have** | Vital para documentar incidencias técnicas. | C#: IFormFile + Volume Local de Docker. |
| **Auditoría Automática (Creador / Cierre)** | **Must-Have** | Garantiza la trazabilidad sin depender del usuario. | C#: JWT Claims + Domain Logic. |
| **Visor Lightbox Integrado** | **Should-Have** | Mejora drásticamente la UX al evitar descargas innecesarias. | React: Modal Overlay. |

---

## 📖 2. Historias de Usuario y Criterios de Aceptación (Gherkin)

### US-TSK-01: Creación de Tareas y Auditoría Automática
> **Como** Colaborador (Usuario Autenticado),
> **Quiero** crear una nueva tarea estructurada,
> **Para** registrar un bloque de trabajo en un proyecto específico.

**Criterios de Aceptación:**

* **CA 1.1: Validación de campos obligatorios.**
  * **Dado** que estoy en el formulario de "Nueva Tarea"
  * **Cuando** intento guardar sin completar el Título, Descripción, Horas Estimadas o Proyecto
  * **Entonces** el sistema bloquea la acción y muestra errores de validación en los campos correspondientes.
* **CA 1.2: Asignación automática del "Solicitante".**
  * **Dado** que envío el formulario válido
  * **Cuando** el sistema procesa la petición
  * **Entonces** asigna automáticamente mi usuario (basado en mi sesión) como "Persona Solicitante" (creador)
  * **Y** este campo es inmutable (Caja Blanca / Regla de Dominio).

### US-TSK-02: Gestión Segura de Archivos Adjuntos
> **Como** Colaborador,
> **Quiero** adjuntar documentos e imágenes a mis tareas,
> **Para** centralizar la documentación técnica (capturas de error, especificaciones).

**Criterios de Aceptación:**

* **CA 2.1: Restricción de tamaño y formato.**
  * **Dado** que intento adjuntar un archivo
  * **Cuando** el archivo supera los 10MB O su extensión no es PDF, PNG o JPG
  * **Entonces** el frontend bloquea la subida inmediatamente
  * **Y** el backend rechaza la petición HTTP con código `400 Bad Request` si se intenta forzar por API.
* **CA 2.2: Almacenamiento seguro.**
  * **Dado** que adjunto un archivo válido
  * **Cuando** la tarea se guarda con éxito
  * **Entonces** el archivo se renombra con un identificador único (GUID) para evitar sobrescrituras
  * **Y** se guarda físicamente en el volumen del servidor.

### US-TSK-03: Ciclo de Vida y Transición a Cierre
> **Como** Usuario o Manager,
> **Quiero** que el sistema audite automáticamente cuándo se finaliza un trabajo,
> **Para** calcular métricas de rendimiento (Lead Time).

**Criterios de Aceptación:**

* **CA 3.1: Actualización automática de la fecha de cierre.**
  * **Dado** que una tarea está en curso
  * **Cuando** se transiciona su estado a `Done` (o equivalente cerrado)
  * **Entonces** el sistema registra la fecha y hora actual en la propiedad `closed_at` de forma automática.

---

## 💻 3. Especificaciones Técnicas de Implementación (Copilot Guidelines)

### 3.1. Frontend (React 18+ / Componentes)
* **Envío de Datos (FormData):** Dado que se envían textos y archivos simultáneamente, la mutación de React Query usará `Axios` para enviar un objeto `FormData` con el `Content-Type: multipart/form-data`.
* **Componente File Uploader:** Debe implementar validación del lado del cliente (React) leyendo las propiedades `file.size` y `file.type` antes de permitir añadirlo a la lista.
* **Componente Lightbox:** Implementar un modal en React que reciba la URL del archivo. Si es imagen (PNG/JPG), se usa un tag `<img>`. Si es PDF, se usa un tag `<iframe src="url_del_pdf">` o se fuerza la descarga si el navegador no lo soporta.

### 3.2. Backend (C# .NET 10 / CQRS / Domain Driven Design)
* **Endpoints y DTOs:** El `CreateTaskCommand` debe aceptar propiedades primitivas y una lista `List<IFormFile> Attachments`.
* **Seguridad y Auditoría:**
  * El ID del "Solicitante" (`CreatedById`) NO debe venir del Frontend. Se debe inyectar en el *Application Layer* usando el `ICurrentUserService` que lee el JWT.
* **Anti-Virus / Seguridad de Archivos (Fail-Fast):**
  * `FluentValidation` debe verificar que el tamaño total o individual de los `IFormFile` no exceda los 10MB.
  * Validar el *MIME Type* real (Magic Numbers), no solo la extensión del archivo, para evitar que suban un `.exe` camuflado de `.jpg`.
* **Lógica de Dominio (Entity `Task`):**
  * La entidad de dominio `Task` debe tener un método `CloseTask()`. Es en este método interno donde se cambia el *Smart Enum* a `Done` y se hace `this.ClosedAt = DateTime.UtcNow;`. Queda prohibido setear `ClosedAt` directamente desde un DTO o Command.