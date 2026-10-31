# 📂 Índice Maestro: Proyecto Mycroft

Este documento centraliza la definición de los requerimientos para el desarrollo de **Mycroft**, un sistema avanzado de gestión de tareas, control de tiempos e integración con Azure DevOps.

## 🏗️ Stack Tecnológico de Referencia
- **Backend:** C# .NET 10 (CQRS con Dapper y Entity Framework Core).
- **Frontend:** React 19 (TanStack Query, Tailwind CSS).
- **Base de Datos:** SQL Server (Arquitectura Maestro-Esclavo).
- **Infraestructura:** Docker & Docker Compose.
- **Integraciones:** Azure DevOps API & Grok AI.

---

## 🛠️ 1. Requisitos Funcionales (RF)
*Definen las capacidades operativas y de negocio del sistema.*

| ID | Requisito | Descripción Breve |
| :--- | :--- | :--- |
| **RF 01** | **Identidad y Acceso** | Registro personal con workspace aislado y login con email/contraseña; sin verificación por correo en el MVP. |
| **RF 02** | **Dashboard Principal** | Resumen visual de KPIs, tareas pendientes y actividad reciente. |
| **RF 03** | **Gestión de Tareas** | CRUD completo de tareas con metadatos, prioridades y adjuntos. |
| **RF 04** | **IA con Grok** | Análisis de tareas y asistencia inteligente en descripciones. |
| **RF 05** | **Borrado Lógico** | Sistema de papelera para recuperación de ítems eliminados. |
| **RF 06** | **Auditoría de Cambios** | Historial detallado de modificaciones (quién, qué y cuándo). |
| **RF 07** | **Sincronización Azure DevOps** | Integración unidireccional y resiliente con Azure DevOps. |
| **RF 08** | **Grid de Tareas Avanzado** | Vista de tabla con filtros complejos, ordenación y exportación. |
| **RF 09** | **Calendario de Tareas** | Planificación temporal visual basada en fechas de vencimiento. |
| **RF 10** | **Kanban Interactivo** | Flujo de trabajo visual con estados y soporte Drag & Drop. |
| **RF 11** | **Time Tracking** | Registro manual de horas trabajadas por tarea y usuario, prevención de solapamientos y ausencias. |
| **RF 12** | **Directorio de Usuarios** | Buscador privado de colaboradores con filtros de privacidad (GDPR). |
| **RF 13** | **Admin. de Proyectos** | Creación de proyectos, gestión de presupuestos y equipos. |
| **RF 14** | **Gestión de Releases** | Autocreación y control del ciclo de vida de versiones de software. |
| **RF 15** | **Archivado de Proyectos** | Cierre de proyectos en modo solo lectura y bloqueo de integridad. |
| **RF 16** | **Hilo de Colaboración** | Comunicación contextual en tareas con soporte para evidencias multimedia. |
| **RF 17** | **Notificaciones Email (diferido)** | Capacidad futura; fuera del MVP y sin envío/configuración de correo actualmente. |

---

## ⚙️ 2. Requisitos No Funcionales (RNF)
*Definen los estándares de calidad, seguridad y rendimiento.*

| ID | Categoría | Objetivo Técnico |
| :--- | :--- | :--- |
| **RNF 01** | **Disponibilidad** | Uptime del 99.9%, Backups diarios y Zero Downtime Deployment. |
| **RNF 02** | **Rendimiento** | Arquitectura CQRS para latencias <300ms (Lectura) y <600ms (Escritura). |
| **RNF 03** | **Seguridad** | Cifrado BCrypt, mitigación de SQL Injection y Logging interno. |
| **RNF 04** | **Contenedorización** | Imágenes Multi-stage Docker y orquestación con Docker Compose. |
| **RNF 05** | **Robustez ADO** | Resiliencia y manejo de timeouts en la integración con Azure DevOps. |
| **RNF 06** | **Gestión de Archivos** | Límites de 10MB, formatos PDF/JPG/PNG y visor Lightbox. |

---

## 📈 Estado del Proyecto
- **Fase de Requisitos:** ✅ Completada
- **Fase de Diseño de BD:** ⏳ Pendiente
- **Fase de Desarrollo:** ⏳ Pendiente