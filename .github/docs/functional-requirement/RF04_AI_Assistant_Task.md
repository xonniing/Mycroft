# 🤖 RF 04 (Feature): Asistente de IA para Redacción Técnica (Integración Grok)
## Directriz visual privada EP002

**Directriz de identidad visual EP002:** las vistas privadas de EP002, actuales y futuras, incluidos los placeholders, deben seguir el diseño vigente de la Home pública (`mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`) en colores, marca/logos, estilos y fuentes. Esta directriz no modifica los flujos funcionales definidos en este requisito.

## Estado de implementación — 2026-11-22

**No implementado.** No se identificó un servicio, endpoint o superficie de asistente IA en el código actual. El requisito sigue siendo alcance previsto, no una funcionalidad disponible.

## 📌 1. Visión General y Priorización (MoSCoW)

Este submódulo pertenece al dominio de `CoreWorkspace` o `Integrations`. Su objetivo es utilizar modelos de lenguaje (LLM) para acelerar la creación de tareas, transformando títulos breves en descripciones técnicas estructuradas. Se prioriza la seguridad de las credenciales de la API, el control de costes y la estandarización del formato de salida.

| Funcionalidad | Prioridad | Justificación Negocio | Implicación Arquitectónica |
| :--- | :--- | :--- | :--- |
| **Generación de Texto (Grok)** | **Should-Have** | Funcionalidad "Delighter". Reduce el tiempo de documentación. | C#: Endpoint Proxy + HttpClient. |
| **Estandarización de Formato**| **Must-Have** | Evita descripciones caóticas. Unifica cómo documenta la empresa. | C#: System Prompt Template. |
| **Protección del API Key** | **Must-Have** | Crítico. Evitar robo de credenciales de facturación. | C#: Secret Manager / Env Variables. |
| **Throttling (Límite de Uso)** | **Must-Have** | Previene abusos que disparen la factura de la API de xAI. | C#: Rate Limiting Middleware. |
| **Inyección en Formulario UI** | **Must-Have** | El usuario debe poder revisar y editar antes de guardar. | React: Mutación parcial del estado del form. |

---

## 📖 2. Historias de Usuario y Criterios de Aceptación (Gherkin)

### US-AI-01: Asistente de Redacción Condicional y Estructurada
> **Como** Creador de una tarea,
> **Quiero** que la IA genere un borrador estructurado basándose en mi título,
> **Para** ahorrar tiempo y mantener un estándar de calidad en la documentación técnica.

**Criterios de Aceptación:**

* **CA 1.1: Activación inteligente del botón.**
  * **Dado** que el campo "Título de la Tarea" está vacío o tiene menos de 5 caracteres
  * **Cuando** visualizo el formulario de creación
  * **Entonces** el botón "✨ Generar con IA" debe estar deshabilitado (Disabled).
* **CA 1.2: Volcado asíncrono y edición manual.**
  * **Dado** que he escrito un título válido
  * **Cuando** hago clic en "✨ Generar con IA"
  * **Entonces** el botón muestra un estado de carga (Spinner)
  * **Y** al recibir la respuesta, el texto se inyecta en el campo "Descripción" permitiéndome editarlo.
* **CA 1.3: Prevención de sobrescritura accidental.**
  * **Dado** que ya he escrito texto manualmente en la "Descripción"
  * **Cuando** hago clic en "Generar con IA"
  * **Entonces** el sistema debe mostrar una alerta: *"¿Deseas reemplazar la descripción actual?"* antes de proceder.
* **CA 1.4: Estructura obligatoria del resultado.**
  * **Dado** que el sistema procesa la respuesta de la IA
  * **Cuando** inyecta el texto en la interfaz
  * **Entonces** el contenido debe respetar obligatoriamente un formato Markdown de tres apartados: Objetivo, Contexto y Acciones.

### US-AI-02: Control de Errores y Resiliencia
> **Como** Usuario,
> **Quiero** saber si el servicio de IA está caído sin que esto bloquee mi trabajo,
> **Para** poder continuar creando mi tarea manualmente.

**Criterios de Aceptación:**

* **CA 2.1: Gestión de fallos de la API de Grok.**
  * **Dado** que he solicitado una generación
  * **Cuando** la API de Grok tarda más de 10 segundos (Timeout) o devuelve un error
  * **Entonces** el frontend cancela el estado de carga y muestra un Toast de error: *"El asistente de IA no está disponible"*.

---

## 💻 3. Especificaciones Técnicas de Implementación (Copilot Guidelines)

### 3.1. Frontend (React 19 / React Hook Form / TanStack Query)
* **Gestión del Formulario:** Asumiendo el uso de `react-hook-form`, se utilizará el método `setValue('description', generatedText)` para inyectar la respuesta directamente en el editor Markdown (ej. `react-mde` o componente similar) sin disparar un submit.
* **API Call:** Utilizar `useMutation` para llamar a un endpoint propio (ej. `POST /api/v1/ai/generate-task-description`). **Nunca** hacer fetch a la API de Grok desde el cliente.

### 3.2. Backend (C# .NET 10 / Proxy API & Prompt Engineering)
* **Arquitectura Proxy:** El backend actuará como intermediario. Recibirá el `Title` del DTO y formulará la petición a la API de xAI.
* **Estructura del System Prompt:** El backend DEBE inyectar el siguiente texto como mensaje de sistema (Rol: System) para forzar el formato de salida:
  ```text
  Eres un asistente técnico experto en metodologías ágiles.
  Tu tarea es expandir el título proporcionado por el usuario en una descripción de tarea altamente estructurada.
  
  REGLAS ESTRICTAS:
  1. No saludes ni des explicaciones. Devuelve SOLO el Markdown solicitado.
  2. Debes estructurar la respuesta EXACTAMENTE con estos tres encabezados (H3):
  
  ### 🎯 Objetivo Principal
  (Escribe 1 o 2 líneas resumiendo qué se quiere lograr con esta tarea)
  
  ### 🧩 Contexto y Dependencias
  (Escribe una breve justificación técnica o de negocio sobre por qué se necesita)
  
  ### 🛠️ Acciones Requeridas
  * (Añade de 3 a 5 bullet points con los pasos lógicos para completar la tarea)