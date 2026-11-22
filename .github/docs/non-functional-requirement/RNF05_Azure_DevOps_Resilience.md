# 🔗 RNF 05 (Non-Functional): Robustez de Integración con Azure DevOps
## Directriz visual privada EP002

**Directriz de identidad visual EP002:** las vistas privadas de EP002, actuales y futuras, incluidos los placeholders, deben seguir el diseño vigente de la Home pública (`mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`) en colores, marca/logos, estilos y fuentes. Esta directriz no modifica los flujos funcionales definidos en este requisito.

## Estado de implementación — 2026-11-22

**No implementado; depende de RF07.** No se identificó un cliente operativo de Azure DevOps, por lo que tampoco se consideran entregados los timeouts, reintentos y registros específicos de esa integración.

## 📌 1. Visión General y Priorización (MoSCoW)

Este requisito define el comportamiento de Mycroft ante fallos en servicios externos. Dado que la sincronización con Azure DevOps (ADO) es una pieza clave, el sistema debe implementar mecanismos de defensa para evitar que problemas de red o caídas de la API de Microsoft degraden la experiencia de usuario o bloqueen el flujo de trabajo local.

| Atributo | Prioridad | Justificación Negocio | Implicación Arquitectónica |
| :--- | :--- | :--- | :--- |
| **Timeout de Conexión** | **Must-Have** | Evita hilos de ejecución "colgados" y latencia. | `HttpClient` con Timeout de 10s. |
| **Feedback de Error** | **Must-Have** | El usuario sabe por qué no se sincroniza su tarea. | React: Toast / Avisos amigables. |
| **Log de Sincronización** | **Must-Have** | Permite depurar errores de mapeo o red. | Tabla `SystemLogs` (Source: ADO). |
| **Estrategia de Reintento**| **Should-Have** | Resiliencia ante cortes de red momentáneos. | C#: Implementación de Polly (Retries). |

---

## 📖 2. Criterios de Aceptación (Gherkin)

### US-RNF-05.1: Gestión de Tiempos de Espera (Timeout)
**Criterios de Aceptación:**

* **CA 1.1: Límite de ejecución.**
  * **Dado** que el sistema intenta sincronizar una tarea con Azure DevOps
  * **Cuando** la API de Azure tarda más de **10 segundos** en responder
  * **Entonces** Mycroft debe abortar la petición automáticamente
  * **Y** liberar los recursos del servidor para seguir atendiendo a otros usuarios.

### US-RNF-05.2: Tolerancia a Fallos y Registro
**Criterios de Aceptación:**

* **CA 2.1: Notificación al usuario.**
  * **Dado** que ocurre un error de red o un Timeout con ADO
  * **Cuando** la acción se dispara desde la interfaz (ej: botón "Sincronizar")
  * **Entonces** el sistema muestra un mensaje amigable: *"No hemos podido conectar con Azure DevOps. Tu cambio se ha guardado localmente y se reintentará más tarde"*.

* **CA 2.2: Trazabilidad del incidente.**
  * **Dado** que una llamada a ADO falla (4xx, 5xx o Timeout)
  * **Cuando** el error es capturado por el servicio de integración
  * **Entonces** se registra una entrada en la tabla de logs interna con el código de error, el ID de la tarea afectada y el mensaje devuelto por Azure.

---

## 💻 3. Especificaciones Técnicas (Copilot Guidelines)

### 3.1. Implementación en Backend (C# .NET 10 / Polly)

* **HttpClient Factory**: Utilizar `IHttpClientFactory` para gestionar el ciclo de vida de las conexiones hacia Azure DevOps y evitar el agotamiento de sockets.
* **Políticas de Resiliencia**: Se recomienda usar la librería **Polly** para envolver las llamadas a ADO:

```csharp
// Ejemplo de configuración de resiliencia
var retryPolicy = HttpPolicyExtensions
    .HandleTransientHttpError()
    .Or<TimeoutRejectedException>()
    .WaitAndRetryAsync(2, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
	
* **Timeout Global**: Configurar el `HttpClient.Timeout` a **10 segundos estrictos** en la inyección de dependencias para asegurar que ninguna petición externa bloquee el hilo de ejecución indefinidamente.

### 3.2. Estrategia de Logging y UX

* **Contexto de Error**: Al registrar el error en la tabla de logs, el campo `Source` debe marcarse obligatoriamente como **"AzureDevOpsService"**. Esto facilitará el filtrado manual por parte del Administrador Técnico en las auditorías.
* **Estado de Sincronización**: En la tabla de `Tasks`, implementar un flag o campo de estado **`LastSyncStatus`**.
    * Este campo servirá para que el Frontend (React) muestre visualmente un indicador (ej: icono de alerta o badge de "Desincronizado") si la última comunicación con ADO falló.
    * Permite al usuario identificar rápidamente qué tareas requieren atención manual o una re-sincronización posterior.