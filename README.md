# Mycroft 🚀

[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![React 19](https://img.shields.io/badge/React-19.0-61DAFB?logo=react&logoColor=black)](https://react.dev/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-CC2927?logo=microsoft-sql-server&logoColor=white)](https://www.microsoft.com/sql-server)
[![Docker](https://img.shields.io/badge/Docker-Enabled-2496ED?logo=docker&logoColor=white)](https://www.docker.com/)

**Mycroft** es una plataforma SaaS para gestión de proyectos, seguimiento de trabajo y control horario. El repositorio está en desarrollo y las funciones descritas en los requisitos no deben interpretarse como todas disponibles. Para el MVP, el registro crea inmediatamente una cuenta activa en un workspace personal aislado; el email solo se valida sintácticamente, sin demostrar su titularidad. Tras crearla, el cliente inicia sesión mediante el endpoint existente y, si autentica, abre el dashboard con la sesión solo en memoria. El endpoint de registro no emite JWT. No hay OTP, MFA por correo, recuperación de contraseña ni dependencia de SMTP en el alcance aprobado. La implementación aún conserva partes del flujo anterior y debe alinearse con las HU actualizadas.

---

## Stack Tecnológico

| Componente | Tecnología | Uso |
| :--- | :--- | :--- |
| API | ASP.NET Core sobre .NET 10 | API REST y alojamiento de los archivos estáticos del cliente |
| Lenguaje backend | C# 12 | Código de API, dominio y persistencia |
| Persistencia | EF Core 10 y Dapper | EF Core para persistencia; Dapper en repositorios de lectura seleccionados |
| Base de datos | SQL Server 2022 | Persistencia relacional y servicio disponible en Docker Compose |
| Validación | FluentValidation 12 | Validación de solicitudes en Application |
| Autenticación | JWT Bearer | Login objetivo con email y contraseña; sin verificación por correo en el MVP |
| Cliente | React 19, TypeScript 6 y Vite 8 | SPA de autenticación, tareas, calendario y control horario |
| Pruebas | xUnit, Vitest y Testing Library | Pruebas unitarias de backend y cliente |
| Contenedores | Docker y Docker Compose | Construcción de API/cliente y servicio de SQL Server |

---

## Estado del Desarrollo

- **Identidad y organizaciones:** entidades y persistencia base implementadas.
- **Workspace:** entidades, configuraciones EF Core y migración generada; la verificación contra SQL Server/CI es independiente de la revisión estática.
- **Auditoría:** entidades, mappings y artefactos de migración para logs implementados. El enforcement operativo de permisos append-only se configura fuera de EF Core.
- **Autenticación:** el alcance aprobado es registro inmediato en un workspace personal aislado y login con email/contraseña, sin verificación de titularidad, OTP ni recuperación de contraseña. Tras un alta creada, la SPA invoca el login existente; solo ese endpoint emite el token y establece sesión en memoria. El duplicado permanece en el registro. La API y la SPA aún tienen partes pendientes de alineación con las HU; SMTP no forma parte del alcance objetivo y RF17 queda diferido.
- **Control horario (HU-05.1 a HU-05.3):** disponibles el registro de imputaciones y ausencias, el resumen diario y la consulta mensual agregada. La interfaz incluye grilla mensual, selección de fecha, fecha y hora en controles separados y formularios en modales independientes. La validación SQL integrada requiere `MYCROFT_TEST_SQLSERVER_CONNECTION_STRING` y no se ejecutó en la última validación.
- **Calendario:** disponible en la ruta `/calendar`; en la navegación privada aparece como **Board**. El cambio es solo de literal, no de ruta o funcionalidad.
- **Adjuntos y colaboración:** el backend implementa almacenamiento/validación de adjuntos y servicios de comentarios; la carga/visualización de archivos y el hilo de colaboración todavía no están integrados como flujo completo en la SPA.
- **Capacidades fuera del alcance entregado:** integración Azure DevOps, asistente IA, releases, presupuesto de proyectos y algunos flujos de identidad/comentarios permanecen pendientes o diferidos. El estado por requisito está en el [índice RF/RNF](.github/docs/Index_Mycroft.md).

Las migraciones EF Core se generan como artefactos y no se aplican automáticamente al iniciar la API.

## Entorno Publicado

- **Web:** [abrir Mycroft](https://ca-mycroft-prod.purplesmoke-87c569a4.francecentral.azurecontainerapps.io/), alojada en Azure Container Apps. El despliegue en Azure se mantiene con foco en contener los costes.
- **SQL Server:** permanece en pausa hasta que una solicitud requiere acceso a la base de datos; la primera solicitud inicia su reanudación.

## Estado por Épica

| Épica | Alcance entregado | Estado y límites conocidos |
| --- | --- | --- |
| [EP00 — Base de datos y persistencia](.github/specs/EP00-base-de-datos-y-persistencia/HU-00.5-autenticacion/spec.md) | Identidad, workspace, esquema de auditoría y fundamentos de control horario | Parcial; hay HU de autenticación y colaboración con trabajo pendiente. Las migraciones no se aplican al iniciar la API. |
| [EP001 — Home pública, registro y acceso](.github/specs/EP001-home-publica-registro-acceso/HU-01.8-feedback-carga-y-autoacceso/spec.md) | Home pública, pantallas de registro/login y sesión privada | Parcial; el flujo de identidad aún debe alinearse por completo con el MVP aprobado. Email verificado, MFA por correo y recuperación permanecen fuera del MVP. |
| [EP002 — Dashboard privado y menú](.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.6-kanban-estados/spec.md) | Shell autenticado, dashboard, perfil, tareas, grid, Kanban, papelera y creación rápida | Funcionalidad principal disponible; edición, auditoría y colaboración tienen alcance pendiente o parcial según RF. |
| [EP003 — Ajustes y correcciones](.github/specs/EP003-ajustes-y-correcciones/HU-03.9-ajustes-diseno-home-publica-y-navegacion-mvp/spec.md) | Edición y estados de tareas, gestión básica de proyectos y ajustes del flujo privado | Parcial; consultar el estado por RF y las HU abiertas antes de asumir cierre de la épica. |
| [EP004 — Calendario](.github/specs/EP004-calendario/HU-04.5-etiqueta-board/spec.md) | Calendario semanal/mensual, consulta y reprogramación, estados visibles «Pendiente» y navegación «Board» | HU-04.1 a HU-04.5 completadas; la ruta sigue siendo `/calendar`. |
| [EP05 — Control horario](.github/specs/EP05-task-time-control/HU-05.3-selector-fecha-hora-imputacion/spec.md) | Imputaciones, ausencias, resumen diario/mensual y formularios separados | Flujo principal disponible; las pruebas de integración SQL Server requieren la variable de conexión de test. |

## Arquitectura Actual

`Mycroft.Server` es un único proyecto ASP.NET Core. Las carpetas `Domain`, `Application` e `Infrastructure` organizan el código dentro de ese host; no son proyectos compilados independientes. EF Core se usa para persistencia y Dapper para varios repositorios de lectura. El cliente usa TanStack Query. MediatR, Tailwind CSS y Polly forman parte de requisitos o arquitectura de referencia, pero no se identifican como dependencias actuales. CQRS con réplicas y los SLA de rendimiento siguen siendo objetivos no verificados.

---

## 📂 Estructura del Repositorio

El espacio de trabajo está organizado de forma limpia separando el frontend del backend y toda la documentación técnica:

```text
Mycroft/
├── Dockerfile
├── docker-compose.yml                     # API y SQL Server
├── Mycroft.slnx
├── Mycroft.Server/                        # Host ASP.NET Core; capas como carpetas
│   ├── Application/
│   ├── Controllers/
│   ├── Domain/
│   └── Infrastructure/                    # EF Core, migraciones y seguridad
├── mycroft.client/                        # React, TypeScript, Vite y features del producto
├── tests/Unit/                             # Pruebas unitarias backend
└── .github/                               # Contexto, requisitos y specs de EP00
```

---

## 🚦 Primeros Pasos

### Prerrequisitos
- [.NET SDK 10](https://dotnet.microsoft.com/download).
- [Node.js](https://nodejs.org/) y npm (Node 20 se usa en la imagen de build).
- [Docker Desktop](https://www.docker.com/products/docker-desktop), si vas a usar Compose.

---

### Docker Compose

Desde la raíz, crea `.env` a partir de `.env.example` y define una contraseña segura para SQL Server. No guardes secretos en Git. El alcance objetivo requiere configuración de JWT y conexión a base de datos, no SMTP. Atención: la implementación actual todavía valida la configuración OTP/SMTP al arrancar, por lo que Compose no estará alineado con el alcance del MVP hasta que se retiren esas dependencias.

```bash
docker compose up --build
```

Compose inicia `sqlserver` y `mycroft-api`. El Dockerfile compila el cliente React y lo incluye en la imagen de la API; no hay un contenedor frontend separado.

- **Aplicación y API:** `http://localhost:8080`
- **SQL Server:** puerto `1433`
- **OpenAPI:** `/openapi/v1.json`, solo en entorno Development. No se configura Swagger UI.

---

### Opción B: Ejecución Manual en Desarrollo

#### 1. SQL Server

Levanta el servicio de base de datos definido en Compose:

```bash
docker compose up sqlserver -d
```

#### 2. API y cliente

Configura `ConnectionStrings:DefaultConnection` y `Authentication:Jwt` mediante User Secrets o variables de entorno. La implementación actual todavía requiere `Authentication:Otp` y `Authentication:Email` (SMTP) al arrancar; son dependencias heredadas que deben retirarse al implementar las HU actualizadas y no forman parte del alcance objetivo. Después, desde la raíz:

```bash
dotnet restore
dotnet run
```

El perfil de desarrollo de ASP.NET Core utiliza el proxy SPA de Vite. También puedes ejecutar el cliente por separado:

```bash
cd mycroft.client
npm install
npm run dev
```

Para validar el cliente, ejecuta `npm run build`, `npm run lint` y `npm run test` desde `mycroft.client`. Para las pruebas unitarias de backend, ejecuta `dotnet test Mycroft.slnx`.

---

## 📖 Centro de Documentación y Especificaciones

La carpeta `.github` contiene requisitos funcionales, decisiones de arquitectura, diccionarios de datos y especificaciones de historias de usuario. Los requisitos describen el alcance previsto; consulta el estado de desarrollo anterior para distinguirlo de lo que está implementado.

### 🧩 Arquitectura de Referencia
- **Visión técnica y objetivo arquitectónico**: [.github/context/architecture.md](.github/context/architecture.md).
- **Estilo Arquitectónico Global**: revisa [.github/docs/architecture/Arquitectura_Mycroft.md](.github/docs/architecture/Arquitectura_Mycroft.md).
- **Convenciones y Estándares de Código**: se detallan políticas estrictas de estilo en [.github/context/coding-standards.md](.github/context/coding-standards.md).

### 🗄️ Modelado de Datos (SQL Server)
- **Módulo de Identidad y Multi-tenant**: [.github/context/database/DB_Module_Identity.md](.github/context/database/DB_Module_Identity.md)
- **Módulo de Espacio de Trabajo (Kanban, Proyectos, Releases)**: [.github/context/database/DB_Module_Workspace.md](.github/context/database/DB_Module_Workspace.md)
- **Módulo de Control de Horas e Hilos de Colaboración**: [.github/context/database/DB_Module_Core_Tracking.md](.github/context/database/DB_Module_Core_Tracking.md)
- **Módulo de Trazabilidad e Historial Inmutable (Logs)**: [.github/context/database/DB_Module_CrossCutting.md](.github/context/database/DB_Module_CrossCutting.md)

### 📋 Índice de Especificaciones Funcionales (RF)
Accede directamente a la definición detallada de cada requerimiento funcional relevante para el desarrollo:
- [Índice Maestro de Proyecto](.github/docs/Index_Mycroft.md)
- **RF 01: Identidad y Acceso seguro** ➔ [.github/docs/functional-requirement/RF01_Identity_Access.md](.github/docs/functional-requirement/RF01_Identity_Access.md)
- **RF 02: Dashboard Principal** ➔ [.github/docs/functional-requirement/RF02_Dashboard_Home.md](.github/docs/functional-requirement/RF02_Dashboard_Home.md)
- **RF 03: Motor de Gestión de Tareas** ➔ [.github/docs/functional-requirement/RF03_Task_Engine.md](.github/docs/functional-requirement/RF03_Task_Engine.md)
- **RF 04: Asistente con IA Grok** ➔ [.github/docs/functional-requirement/RF04_AI_Assistant_Task.md](.github/docs/functional-requirement/RF04_AI_Assistant_Task.md)
- **RF 05: Sistema de Papelera y Borrado Lógico** ➔ [.github/docs/functional-requirement/RF05_Trash_Management.md](.github/docs/functional-requirement/RF05_Trash_Management.md)
- **RF 06: Auditoría de Acciones críticas** ➔ [.github/docs/functional-requirement/RF06_Audit_Logs.md](.github/docs/functional-requirement/RF06_Audit_Logs.md)
- **RF 07: Sincronización con Azure DevOps** ➔ [.github/docs/functional-requirement/RF07_Sync_Azure_Dev_Ops.md](.github/docs/functional-requirement/RF07_Sync_Azure_Dev_Ops.md)
- **RF 08: Grid de Tareas Complejo** ➔ [.github/docs/functional-requirement/RF08_Task_Grid_Filter.md](.github/docs/functional-requirement/RF08_Task_Grid_Filter.md)
- **RF 09: Planificador tipo Calendario** ➔ [.github/docs/functional-requirement/RF09_Calendar_Planning.md](.github/docs/functional-requirement/RF09_Calendar_Planning.md)
- **RF 10: Tablero Kanban Drag & Drop** ➔ [.github/docs/functional-requirement/RF10_Kanban.md](.github/docs/functional-requirement/RF10_Kanban.md)
- **RF 11: Control Horario (Time Tracking)** ➔ [.github/docs/functional-requirement/RF11_Time_Tracking.md](.github/docs/functional-requirement/RF11_Time_Tracking.md)
- **RF 12: Buscador y Directorio Corporativo de Usuarios** ➔ [.github/docs/functional-requirement/RF12_User_Directory.md](.github/docs/functional-requirement/RF12_User_Directory.md)
- **RF 13: Gestión Básica de Proyectos** ➔ [.github/docs/functional-requirement/RF13_Project_Administration.md](.github/docs/functional-requirement/RF13_Project_Administration.md)
- **RF 14: Gestión Dinámica de Versiones (Releases)** ➔ [.github/docs/functional-requirement/RF14_Dynamic_Releases.md](.github/docs/functional-requirement/RF14_Dynamic_Releases.md)
- **RF 15: Archivado Seguro de Proyectos** ➔ [.github/docs/functional-requirement/RF15_Project_Archiving.md](.github/docs/functional-requirement/RF15_Project_Archiving.md)
- **RF 16: Hilo Contextual de Colaboración** ➔ [.github/docs/functional-requirement/RF16_Collaboration_Thread.md](.github/docs/functional-requirement/RF16_Collaboration_Thread.md)
- **RF 17: Alertas y Notificaciones Asíncronas por Correo (diferido)** ➔ [.github/docs/functional-requirement/RF17_Email_Notification.md](.github/docs/functional-requirement/RF17_Email_Notification.md)

### 📈 Requisitos No Funcionales (RNF)
Conoce los estándares de ingeniería aplicados:
- **RNF 01: Plan de Backups y Disponibilidad** ➔ [.github/docs/non-functional-requirement/RNF01_Availability_Backups.md](.github/docs/non-functional-requirement/RNF01_Availability_Backups.md)
- **RNF 02: Rendimiento y Acuerdo de Nivel de Servicio (SLA)** ➔ [.github/docs/non-functional-requirement/RNF02_Performance_CQRS.md](.github/docs/non-functional-requirement/RNF02_Performance_CQRS.md)
- **RNF 03: Mitigaciones de Seguridad y Vulnerabilidades** ➔ [.github/docs/non-functional-requirement/RNF03_Secutiry_Auditing.md](.github/docs/non-functional-requirement/RNF03_Secutiry_Auditing.md)
- **RNF 04: Configuración de Orquestación Docker** ➔ [.github/docs/non-functional-requirement/RNF04_Docker.md](.github/docs/non-functional-requirement/RNF04_Docker.md)
- **RNF 05: Resiliencia del Cliente Azure DevOps** ➔ [.github/docs/non-functional-requirement/RNF05_Azure_DevOps_Resilience.md](.github/docs/non-functional-requirement/RNF05_Azure_DevOps_Resilience.md)
- **RNF 06: Motor y Validación de Archivos Adjuntos** ➔ [.github/docs/non-functional-requirement/RNF06_File_Management.md](.github/docs/non-functional-requirement/RNF06_File_Management.md)

---

## 🎯 Reglas de Oro del Proyecto
Para mantener la integridad estructural del código, cualquier contribución debe cumplir estrictamente estos puntos:
1. **Extender, nunca duplicar**: Reutiliza las entidades, servicios y repositorios existentes antes de añadir nuevas abstracciones.
2. **Dependencias Hacia Adentro**: Las capas internas jamás dependen de las externas. La lógica de negocio (`Domain` / `Application`) tiene que permanecer pura, aislada de drivers específicos de persistencia, bibliotecas gráficas o conexiones de red externas.
3. **Validación temprana**: valida las entradas antes de ejecutar operaciones de persistencia y conserva las reglas de dominio en sus capas correspondientes.
4. **Soberanía del dato**: el objetivo es mantener los datos de trabajo en Mycroft y aislar las futuras integraciones externas detrás de adaptadores.
