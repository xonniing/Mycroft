# 📂 Índice Maestro: Proyecto Mycroft

Este documento centraliza la definición de los requerimientos para el desarrollo de **Mycroft**, un sistema avanzado de gestión de tareas, control de tiempos e integración con Azure DevOps.

## 🏗️ Stack Tecnológico de Referencia
- **Backend:** C# .NET 10 con ASP.NET Core; EF Core y Dapper están en uso. MediatR no se identifica en el stack actual.
- **Frontend:** React 19, TypeScript y Vite; TanStack Query está en uso. Tailwind CSS no se identifica como dependencia actual.
- **Base de Datos:** SQL Server 2022; una arquitectura Maestro/Esclavo aparece como objetivo, no como topología de producción verificada.
- **Infraestructura local:** Docker y Docker Compose (API + SQL Server).
- **Producción:** web publicada en Azure Container Apps: [ca-mycroft-prod](https://ca-mycroft-prod.purplesmoke-87c569a4.francecentral.azurecontainerapps.io/). SQL Server permanece en pausa hasta que una solicitud requiere acceso a datos; la primera solicitud inicia su reanudación. El despliegue en Azure se eligió con foco en contener costes.
- **Integraciones previstas:** Azure DevOps y Grok AI; no se consideran entregadas mientras no estén implementadas y verificadas.

---

## 🛠️ 1. Requisitos Funcionales (RF)
*Definen las capacidades operativas y de negocio del sistema.*

| ID | Requisito | Descripción Breve | Estado observado al 2026-11-22 |
| :--- | :--- | :--- | :--- |
| **RF 01** | **Identidad y Acceso** | Registro personal y login con email/contraseña; sin verificación por correo en el MVP. | **Parcial:** hay páginas y endpoints de identidad; la implementación conserva pendientes de alineación con el flujo MVP aprobado. |
| **RF 02** | **Dashboard Principal** | Tareas, indicadores y actividad reciente. | **Parcial:** existe dashboard operativo; no se verifican todos los KPIs previstos, como días restantes de sprint. |
| **RF 03** | **Gestión de Tareas** | Tareas, metadatos, prioridades y adjuntos. | **Parcial:** gestión de tareas y backend de archivos disponibles; la SPA no tiene flujo de carga/visor de adjuntos. |
| **RF 04** | **IA con Grok** | Asistencia inteligente para tareas. | **No implementado:** no se encontró integración ni superficie funcional en la aplicación actual. |
| **RF 05** | **Borrado Lógico** | Papelera, restauración y purgado de tareas vencidas. | **Implementado:** existen papelera, recuperación y servicio de purgado programado. |
| **RF 06** | **Auditoría de Cambios** | Historial y registros de acciones. | **Parcial:** existen logs y actividad/historial de tareas; no se certifica aquí la cobertura append-only de cada acción del requisito. |
| **RF 07** | **Sincronización Azure DevOps** | Integración con Azure DevOps. | **No implementado:** no se encontró cliente de integración operativo. |
| **RF 08** | **Grid de Tareas Avanzado** | Vista tabular y filtros. | **Parcial:** grid y filtros disponibles; paginación completa, exportación y SLA de 300 ms no se dan por verificados. |
| **RF 09** | **Calendario de Tareas** | Consulta y reprogramación por fecha. | **Implementado en HU-04.1–HU-04.5:** calendario y reprogramación disponibles; navegación «Board» conserva `/calendar`. |
| **RF 10** | **Kanban Interactivo** | Columnas, transiciones y movimiento de tareas. | **Implementado en alcance principal:** tablero y reglas de estado disponibles; `ToDo` se presenta como «Pendiente». |
| **RF 11** | **Time Tracking** | Imputaciones, ausencias y cómputo de tiempo. | **Implementado en flujo principal:** captura, ausencias, cómputo diario y vista mensual; los tests SQL requieren conexión configurada. |
| **RF 12** | **Directorio de Usuarios** | Búsqueda privada y perfil propio. | **Parcial:** API de directorio y perfil propio existen; no hay página de búsqueda en las rutas actuales de la SPA. |
| **RF 13** | **Gestión básica de Proyectos** | Gestión de proyectos conforme al MVP aprobado. | **Implementado en alcance vigente:** gestión básica centrada en nombre; presupuesto, membresía y asociación de cliente están fuera del MVP. |
| **RF 14** | **Gestión de Releases** | Catálogo y ciclo de versiones. | **No implementado:** no se encontró flujo de API/UI operativo. |
| **RF 15** | **Archivado de Proyectos** | Archivado y protección de integridad. | **Parcial:** el backend protege escrituras en proyectos archivados; no se confirma el ciclo completo de administración de archivados. |
| **RF 16** | **Hilo de Colaboración** | Comentarios y evidencias en tareas. | **Parcial:** hay servicios/backend de comentarios y actividad; no se encontró hilo de comentarios integrado en la SPA. |
| **RF 17** | **Notificaciones Email (diferido)** | Capacidad futura de notificaciones. | **Diferido:** fuera del MVP; no enviar ni configurar correo. |

---

## ⚙️ 2. Requisitos No Funcionales (RNF)
*Definen los estándares de calidad, seguridad y rendimiento.*

| ID | Categoría | Objetivo Técnico | Estado observado al 2026-11-22 |
| :--- | :--- | :--- | :--- |
| **RNF 01** | **Disponibilidad** | Disponibilidad, backups y despliegues seguros. | **Parcial/no verificado:** web publicada en Azure; no se aportó evidencia de SLA 99.9%, retención de backups o zero-downtime. SQL está pausado hasta una solicitud de acceso. |
| **RNF 02** | **Rendimiento** | Separación de lecturas/escrituras y objetivos de latencia. | **Parcial:** Dapper está en varios repositorios de lectura y EF Core en persistencia; réplicas, CQRS/MediatR y SLA medidos no están verificados. |
| **RNF 03** | **Seguridad** | Protección de credenciales, consultas y logs. | **Parcial:** hay autenticación, aislamiento organizacional y consultas parametrizadas; no se afirma auditoría de seguridad completa ni cumplimiento de todos los controles del documento. |
| **RNF 04** | **Contenedorización** | Docker y orquestación reproducible. | **Parcial:** Dockerfile multi-stage y Compose API+SQL están disponibles; producción publica la web en Azure Container Apps. No corresponde al esquema objetivo de tres contenedores con Nginx. |
| **RNF 05** | **Robustez ADO** | Resiliencia de la integración con Azure DevOps. | **No aplicable aún:** la integración RF07 no está implementada. |
| **RNF 06** | **Gestión de Archivos** | Validación, almacenamiento y visualización de adjuntos. | **Parcial:** validación y almacenamiento existen en backend; carga y visor en cliente no están integrados. |

---

## 📈 Estado del Proyecto
- **Estado global:** MVP en desarrollo, con entregas parciales en seis épicas; que exista una página o endpoint no significa que todo el RF esté completo.
- **EP00 — Base de datos y persistencia:** identidad, workspace y estructuras de auditoría/control horario implementados en parte; autenticación y colaboración conservan tareas abiertas.
- **EP001 — Home pública, registro y acceso:** Home y superficies de acceso disponibles; flujo de identidad aún parcialmente alineado con el MVP.
- **EP002 — Dashboard privado y menú:** shell, dashboard, grid, Kanban, papelera y perfil disponibles en distintos grados; colaboración y algunos refinamientos siguen parciales.
- **EP003 — Ajustes y correcciones:** mejoras de tareas y gestión básica de proyectos implementadas en parte; el backlog mantiene tareas abiertas.
- **EP004 — Calendario:** HU-04.1 a HU-04.5 completadas; calendario, reprogramación y rótulos visibles disponibles.
- **EP05 — Control horario:** flujo principal de imputaciones, ausencias y consulta diaria/mensual disponible; la integración SQL se omite si no se configura `MYCROFT_TEST_SQLSERVER_CONNECTION_STRING`.

Los estados anteriores son una fotografía del código y de las validaciones disponibles a la fecha. Los objetivos originales de cada RF/RNF se conservan; las capacidades no verificadas no se presentan como conformes.