# 📎 RNF 06 (Non-Functional): Gestión de Archivos y Formatos
## Directriz visual privada EP002

**Directriz de identidad visual EP002:** las vistas privadas de EP002, actuales y futuras, incluidos los placeholders, deben seguir el diseño vigente de la Home pública (`mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`) en colores, marca/logos, estilos y fuentes. Esta directriz no modifica los flujos funcionales definidos en este requisito.

## Estado de implementación — 2026-11-22

**Parcial.** El backend inspecciona el contenido real, limita los archivos a 10 MiB y guarda adjuntos en almacenamiento configurado. No se encontró carga/descarga ni visor Lightbox en la SPA; el flujo de usuario descrito por este RNF sigue incompleto.

## 📌 1. Visión General y Priorización (MoSCoW)

Este requisito regula el manejo de documentos y evidencias multimedia dentro de Mycroft. El objetivo es doble: garantizar una experiencia de usuario fluida mediante previsualizaciones rápidas y proteger la infraestructura de un consumo excesivo de almacenamiento o ataques mediante archivos maliciosos.

| Atributo | Prioridad | Justificación Negocio | Implicación Arquitectónica |
| :--- | :--- | :--- | :--- |
| **Formatos Restringidos** | **Must-Have** | Seguridad y control de compatibilidad. | C#: Validación de tipos MIME. |
| **Límite de 10 MiB** | **Must-Have** | Control de costes y rendimiento de red. | C#: Validación del archivo. |
| **Visor Lightbox** | **Should-Have** | UX: Revisión rápida sin salir de la tarea. | React: Componente de UI compartido. |
| **Almacenamiento Seguro** | **Must-Have** | Integridad y organización de archivos. | Docker: Volúmenes persistentes. |

---

## 📖 2. Historias de Usuario y Criterios de Aceptación (Gherkin)

### US-RNF-06.1: Control de Carga de Documentación
**Como** Colaborador,
**Quiero** adjuntar archivos PDF e imágenes a mis tareas y comentarios,
**Para** documentar mi trabajo sin comprometer la estabilidad del sistema.

**Criterios de Aceptación:**

* **CA 1.1: Restricción de formatos.**
  * **Dado** que el usuario intenta subir un archivo.
  * **Cuando** el formato no es **PDF, PNG o JPG**.
  * **Entonces** el sistema bloquea la subida y muestra un mensaje: *"Formato no permitido. Solo se aceptan PDF, PNG y JPG"*.
* **CA 1.2: Límite de tamaño.**
  * **Dado** que el usuario selecciona un archivo válido.
  * **Cuando** el tamaño excede los **10 MiB (10,485,760 bytes)**.
  * **Entonces** el sistema detiene la transferencia y avisa: *"El archivo supera el límite de 10 MiB"*. Cada petición contiene exactamente un archivo; el máximo es inclusivo por archivo y pueden enviarse varios adjuntos con peticiones separadas.
* **CA 1.3: Previsualización y Descarga.**
  * **Dado** que un archivo ya ha sido subido con éxito.
  * **Cuando** el usuario hace clic sobre él.
  * **Entonces** el sistema abre un componente **Lightbox** interno para visualizar el contenido (si es imagen o PDF).
  * **Y** ofrece un botón de "Descargar" para obtener el archivo original.

---

## 💻 3. Especificaciones Técnicas (Copilot Guidelines)

### 3.1. Frontend (React 19 / Componente Lightbox)
* **Librería recomendada:** Utilizar una librería ligera como `react-18-image-lightbox` o similar para manejar el zoom, la rotación y el cierre con la tecla `Esc`.
* **Validación en Cliente:** Implementar una validación previa del archivo antes de cada petición para evitar transferencias innecesarias. Una petición no agrupa varios archivos.

### 3.2. Backend (C# .NET 10 / File Handling)
* **Validación de Seguridad:** No confiar únicamente en la extensión del archivo. El backend debe validar el **Magic Number** o el **MIME Type** del stream de datos para asegurar que un archivo `.jpg` es realmente una imagen y no un ejecutable renombrado.
* **Estructura de Almacenamiento:** * Los archivos deben guardarse con un nombre único (GUID) en el servidor.
  * El nombre original del archivo y su relación con la tarea/comentario debe persistirse en la base de datos SQL Server.
* **Configuración de Kestrel:** Ajustar el límite de petición para permitir un archivo de hasta 10 MiB más el overhead multipart/metadata. El límite de negocio es por archivo; cada petición contiene uno y no hay límite agregado de negocio entre peticiones separadas.

### 3.3. Infraestructura (Docker)
* **Persistencia:** Los archivos deben residir en un **Docker Volume** externo al contenedor del API para asegurar que no se pierdan durante un despliegue (Zero Downtime).