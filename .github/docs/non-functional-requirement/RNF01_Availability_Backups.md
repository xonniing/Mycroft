# 🏗️ RNF 01 (Non-Functional): Disponibilidad, Resiliencia y Backup
## Directriz visual privada EP002

**Directriz de identidad visual EP002:** las vistas privadas de EP002, actuales y futuras, incluidos los placeholders, deben seguir el diseño vigente de la Home pública (`mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`) en colores, marca/logos, estilos y fuentes. Esta directriz no modifica los flujos funcionales definidos en este requisito.

## Estado de implementación — 2026-11-22

**Parcial y no certificado.** La web está publicada en Azure Container Apps por decisión de coste; SQL Server permanece en pausa hasta que una solicitud requiere datos y la primera solicitud inicia su reanudación. No se aporta evidencia de uptime 99.9%, backups diarios con retención de 30 días, recuperación ante desastre ni zero-downtime.

## 📌 1. Visión General y Priorización (MoSCoW)

Este requisito define la robustez operativa de Mycroft. Dado que el sistema gestiona datos legales (imputación de horas) y operativos (Kanban), la plataforma debe comportarse como un servicio "Always On". La infraestructura debe ser capaz de auto-repararse y desplegar nuevas versiones sin afectar a la experiencia del usuario.

| Atributo | Prioridad | Justificación Negocio | Implicación Arquitectónica |
| :--- | :--- | :--- | :--- |
| **Uptime 99.9%** | **Must-Have** | Evita pérdidas de datos y frustración del usuario. | Load Balancer + Health Checks. |
| **Zero Downtime** | **Must-Have** | Permite iterar el producto sin interrumpir el trabajo. | Docker Orchestration (Rolling Updates). |
| **Backup Diario** | **Must-Have** | Garantía ante desastres o corrupción de datos. | SQL Server Backup + Almacenamiento Cifrado. |
| **Misma Región** | **Must-Have** | Cumplimiento estricto de GDPR/RGPD. | Configuración de Región en Cloud/VPS. |

---

## 📖 2. Criterios de Aceptación (Gherkin)

### US-RNF-01.1: Alta Disponibilidad (Uptime)
**Criterios de Aceptación:**
* **CA 1.1:** El sistema debe estar disponible un **99.9%** del tiempo (permitiendo un máximo de 8.77 horas de inactividad anual no programada).
* **CA 1.2:** Se deben implementar **Health Checks** en el Backend (.NET) que el orquestador consultará cada 30 segundos. Si una instancia falla, el sistema debe levantar una nueva automáticamente.

### US-RNF-01.2: Copias de Seguridad (Backup)
**Criterios de Aceptación:**
* **CA 2.1: Periodicidad y Retención.**
  * **Dado** que el sistema está en producción.
  * **Cuando** llega la ventana de mantenimiento (ej: 03:00 AM).
  * **Entonces** se genera un backup completo de la base de datos SQL Server.
  * **Y** se almacena con un histórico de los últimos 30 días.
* **CA 2.2: Localización y Soberanía.**
  * **Dado** que los datos pertenecen a una organización europea.
  * **Cuando** se almacena el backup.
  * **Entonces** el sistema garantiza que los archivos permanecen en la **misma región geográfica** que el servidor principal para cumplir con la protección de datos.

### US-RNF-01.3: Despliegue sin Caída (Zero Downtime)
**Criterios de Aceptación:**
* **CA 3.1: Estrategia de Rolling Update.**
  * **Dado** que se va a desplegar una nueva versión de Mycroft.
  * **Cuando** el orquestador inicia la actualización.
  * **Entonces** se levanta la nueva versión en paralelo, y el tráfico