# 📧 RF 17 (Feature): Sistema de Notificaciones por Email (Asíncrono)

## 📌 1. Visión General y Priorización (MoSCoW)

Este módulo garantiza que los usuarios estén al tanto de los cambios críticos en sus tareas sin necesidad de estar conectados a la plataforma. El sistema detecta eventos clave y dispara comunicaciones individuales. Para no penalizar el rendimiento de la aplicación, el proceso de envío se delega a un trabajador en segundo plano (Background Worker).

| Funcionalidad | Prioridad | Justificación Negocio | Implicación Arquitectónica |
| :--- | :--- | :--- | :--- |
| **Email por Evento** | **Must-Have** | Reacción inmediata ante bloqueos o cambios. | C#: Eventos de Dominio + SMTP. |
| **Procesamiento Asíncrono**| **Must-Have** | Evita latencia en la interfaz de usuario. | C#: Background Worker / Colas. |
| **Preferencias de Usuario** | **Must-Have** | Evita el spam; el usuario decide si quiere avisos. | C#: Propiedad `EmailNotificationsActive`. |
| **Plantillas HTML** | **Should-Have** | Imagen profesional y lectura clara de los cambios. | C#: Razor Templates o Liquid. |

---

## 📖 2. Historias de Usuario y Criterios de Aceptación (Gherkin)

### US-NOT-01: Notificación Individual por Acción
> **Como** Responsable de una tarea,
> **Quiero** recibir un correo electrónico cada vez que alguien comente o cambie el estado de mi tarea,
> **Para** poder reaccionar al instante sin tener que refrescar la aplicación.

**Criterios de Aceptación:**

* **CA 1.1: Disparo de notificación.**
  * **Dado** que tengo una tarea asignada y mi opción de "Notificaciones por Email" está activa.
  * **Cuando** otro usuario realiza un cambio (Comentario, Cambio de Estado, Cambio de Prioridad).
  * **Entonces** el sistema genera un aviso para ser enviado a mi correo profesional.

* **CA 1.2: Control de suscripción.**
  * **Dado** que tengo el check de notificaciones DESACTIVADO en mi perfil.
  * **Cuando** ocurre una acción en mi tarea.
  * **Entonces** el sistema NO debe generar ningún correo, respetando mi preferencia de privacidad y foco.

### US-NOT-02: Envío No Bloqueante (Caja Blanca)
> **Como** Usuario que realiza una acción,
> **Quiero** que el sistema procese mi cambio al instante,
> **Para** no tener que esperar a que el servidor termine de enviar correos a mis compañeros.

**Criterios de Aceptación:**

* **CA 2.1: Procesamiento en segundo plano.**
  * **Dado** que muevo una tarea en el Kanban.
  * **Cuando** suelto la tarea en la nueva columna.
  * **Entonces** la UI debe confirmarme el éxito del movimiento de forma inmediata.
  * **Y** el sistema debe encolar la tarea de envío de email para que un proceso independiente (Worker) la ejecute asíncronamente sin bloquear el hilo principal.

---

## 💻 3. Especificaciones Técnicas (Copilot Guidelines)

### 3.1. Frontend (React 18+ / Perfil de Usuario)
* **Ajustes de Notificación:** En la vista de "Mi Perfil" (RF 12), añadir un Toggle/Switch llamado "Recibir notificaciones por email". Este valor se persiste en la tabla `Users` mediante una mutación de TanStack Query.

### 3.2. Backend (C# .NET 10 / Background Services / MediatR Events)
* **Arquitectura de Eventos:**
  * Al realizar un cambio en una tarea, el Command Handler NO debe llamar al servicio de email directamente.
  * Debe publicar un **Domain Event** (ej. `TaskStatusChangedEvent`) usando **MediatR**.
* **Procesamiento Asíncrono (Worker):**
  * Implementar un `NotificationHandler` que escuche estos eventos.
  * Este handler debe utilizar un `BackgroundService` nativo de .NET o una librería de colas como **Hangfire** para procesar el envío fuera del ciclo de vida de la petición HTTP.
* **Servicio de Email:**
  * Crear un `IEmailService` que encapsule la lógica de SMTP o la integración con proveedores externos (SendGrid, Mailtrap, AWS SES, etc.).
  * Las credenciales (Host, Puerto, API Key) deben residir en variables de entorno seguras o en un Secret Manager.
* **Aislamiento Multi-tenant:**
  * El sistema solo debe buscar y notificar a usuarios dentro del mismo `CustomerId` para evitar cualquier fuga de información entre organizaciones distintas.