# 📧 RF 17 (Feature): Sistema de Notificaciones por Email (Diferido)
## Directriz visual privada EP002

**Directriz de identidad visual EP002:** las vistas privadas de EP002, actuales y futuras, incluidos los placeholders, deben seguir el diseño vigente de la Home pública (`mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`) en colores, marca/logos, estilos y fuentes. Esta directriz no modifica los flujos funcionales definidos en este requisito.

## Estado de implementación — 2026-11-22

**Diferido.** RF17 permanece fuera del MVP. No se configuran SMTP, proveedor de correo ni envío de notificaciones.

## 📌 1. Visión General y Priorización (MoSCoW)

Este requisito describe una capacidad futura para notificar cambios críticos en tareas mediante procesamiento asíncrono. **Está diferido y fuera del MVP actual**: Mycroft no envía correo, no requiere dominio propio ni configura SMTP o un proveedor de email. Su implementación requiere una decisión y aprobación posterior del PO.

| Funcionalidad | Prioridad | Justificación Negocio | Implicación Arquitectónica |
| :--- | :--- | :--- | :--- |
| **Email por Evento** | **Diferido** | Reacción futura ante bloqueos o cambios. | Pendiente de decisión de canal/proveedor. |
| **Procesamiento Asíncrono**| **Diferido** | Evita latencia cuando se habilite el envío. | Diseño pendiente. |
| **Preferencias de Usuario** | **Diferido** | Permite controlar avisos cuando exista el servicio. | Diseño pendiente. |
| **Plantillas HTML** | **Diferido** | Presentación de notificaciones si se aprueba el canal. | Diseño pendiente. |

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

> Esta guía técnica no autoriza implementar ni configurar correo en el MVP. Solo aplica si el PO reactiva y prioriza RF17 en una HU futura.

### 3.1. Frontend (React 19 / Perfil de Usuario)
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