# Mycroft 🚀

[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![React 19](https://img.shields.io/badge/React-19.0-61DAFB?logo=react&logoColor=black)](https://react.dev/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-CC2927?logo=microsoft-sql-server&logoColor=white)](https://www.microsoft.com/sql-server)
[![Docker](https://img.shields.io/badge/Docker-Enabled-2496ED?logo=docker&logoColor=white)](https://www.docker.com/)

**Mycroft** es una plataforma SaaS B2B corporativa "Enterprise-Grade" de alto rendimiento para la gestión de proyectos, control de tiempos (Time Tracking) e integración bidireccional asíncrona con Azure DevOps. El sistema está diseñado sobre un modelo de multi-tenancy estricto que garantiza el aislamiento absoluto de los datos por empresa cliente (Organization/Tenant), operando con latencias óptimas mediante una arquitectura desacoplada y soberana.

---

## 🏗️ Stack Tecnológico Principal

| Componente | Tecnología | Versión | Uso clave |
| :--- | :--- | :--- | :--- |
| **Backend API** | .NET Core | 10.0 | API soberana, control de lógica y orquestación |
| **Lenguaje** | C# | 12 | Sintaxis moderna, tipado estricto, alto rendimiento |
| **Base de Datos** | SQL Server | 2022-latest | Base de datos relacional transaccional soberana |
| **ORM Escritura** | EF Core | 10.0 | Operaciones transaccionales y protección de dominio |
| **ORM Lectura** | Dapper | 2.x | Consultas de lectura directa ultrarrápidas |
| **Frontend** | React | 19.0 | SPA reactiva y desacoplada |
| **Gestión Estado** | TanStack Query | v5 | Sincronización automática de Server-State y UI Optimista |
| **Estilos UI** | Tailwind CSS | v4 | Utility-first CSS para diseño moderno y responsive |
| **Contenedores** | Docker | Compose v3 | Entorno local homogéneo y desplegable |

---

## 📐 Pilares de la Arquitectura

Mycroft no utiliza capas técnicas genéricas, sino una arquitectura adaptada a las necesidades reales de escalabilidad y mantenibilidad:

1. **Modular Monolith & Vertical Slicing**: El código se agrupa en torno a dominios de negocio (módulos independientes como Identity, Workspace, Tracking y Cross-Cutting) en lugar de capas puramente técnicas.
2. **Clean Architecture**: Dentro de cada "rodaja vertical", las dependencias fluyen estrictamente hacia el interior:
   `Domain ➔ Application ➔ Infrastructure ➔ API (Endpoints)`
3. **CQRS Híbrido**:
   - **Escrituras (Commands)**: Gestionadas por Entity Framework Core, validando reglas de dominio complejas mediante Smart Enums y value objects ($< 600\text{ms}$).
   - **Lecturas (Queries)**: Resueltas mediante Dapper, ejecutando SQL parametrizado de alto rendimiento proyectando directamente a Flat DTOs ($< 300\text{ms}$).
4. **Pipeline Automatizado con MediatR**: Las peticiones de negocio son interceptadas automáticamente por Behaviors transversales para logging de telemetría y validaciones pre-ejecución con FluentValidation.
5. **Anti-Corruption Layer (ACL) para Azure DevOps**: Un adaptador aislado gestiona la sincronización bidireccional asíncrona mediante políticas de resiliencia avanzadas (Polly retry + circuit breaker) para proteger el dominio soberano del proyecto.

---

## 📂 Estructura del Repositorio

El espacio de trabajo está organizado de forma limpia separando el frontend del backend y toda la documentación técnica:

```text
Mycroft/
├── Dockerfile                             # Multi-stage de producción
├── Mycroft.slnx                           # Solución moderna de .NET 10
├── Mycroft.Server/                        # Proyecto de Backend (ASP.NET Core Web API)
│   ├── Controllers/                       # Capa Endpoints
│   ├── Properties/                        # Configuraciones de lanzamiento local
│   ├── appsettings.json                   # Propiedades de configuración de la API
│   └── Program.cs                         # Punto de entrada y composición de DI
├── mycroft.client/                        # Proyecto de Frontend (React SPAs con Vite)
│   ├── public/                            # Recursos públicos estáticos
│   ├── src/                               # Código fuente TypeScript
│   └── package.json                       # Dependencias React 19 y scripts
└── .github/                               # Repositorio de especificaciones técnicas
    ├── context/                           # Políticas, estándares de código y base de datos
    └── docs/                              # Requisitos funcionales, no funcionales e índice
```

---

## 🚦 Primeros Pasos

### Prerrequisitos
- [.NET Core SDK 10](https://dotnet.microsoft.com/download) instalado localmente.
- [Node.js](https://nodejs.org/) (versión LTS recomendada).
- [Docker Desktop](https://www.docker.com/products/docker-desktop) instalado y en ejecución.

---

### Opción A: Despliegue Rápido (Docker Compose)
Desde la raíz del proyecto, ejecuta el siguiente comando para levantar la base de datos de SQL Server, la API y el cliente React:

```bash
docker-compose up --build
```
- **Aplicación Frontend**: accesible en `http://localhost:3000`
- **Documentación de API / Swagger**: accesible en `http://localhost:5000/swagger`
- **Base de Datos SQL Server**: accesible en el puerto local `1433`

---

### Opción B: Ejecución Manual en Desarrollo

#### 1. Base de Datos (SQL Server)
Levanta únicamente el contenedor de persistencia:
```bash
docker compose up mycroft-db -d
```

#### 2. Configuración y Ejecución del Backend
Navega al directorio del backend y configura las variables de conexión en `Mycroft.Server/appsettings.Development.json` o mediante User Secrets de .NET:

```bash
cd Mycroft.Server
dotnet restore
dotnet run
```

#### 3. Configuración y Ejecución del Frontend
Navega al directorio del cliente, instala las dependencias de Node.js y arranca el entorno de desarrollo con Vite:

```bash
cd mycroft.client
npm install
npm run dev
```

---

## 📖 Centro de Documentación y Especificaciones

Toda la lógica de negocio, arquitectura y modelos de datos están completamente autodocumentados dentro de la carpeta `.github`. Puedes examinar cada aspecto utilizando el siguiente índice estructurado:

### 🧩 Arquitectura de Referencia
- **Visión Técnica Detallada**: consulta [.github/context/architecture.md](.github/context/architecture.md) para comprender los patrones de CQRS, Behaviors y Single Source of Truth (SSoT) entre el cliente y el servidor.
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
- **RF 05: Sistema de Papelera y Borrado Lógico** ➔ [.github/docs/functional-requirement/RF05_Trash_System.md](.github/docs/functional-requirement/RF05_Trash_System.md)
- **RF 06: Auditoría de Acciones críticas** ➔ [.github/docs/functional-requirement/RF06_Action_Auditing.md](.github/docs/functional-requirement/RF06_Action_Auditing.md)
- **RF 07: Sincronización con Azure DevOps** ➔ [.github/docs/functional-requirement/RF07_Sync_Azure_Dev_Ops.md](.github/docs/functional-requirement/RF07_Sync_Azure_Dev_Ops.md)
- **RF 08: Grid de Tareas Complejo** ➔ [.github/docs/functional-requirement/RF08_Task_Grid_Filter.md](.github/docs/functional-requirement/RF08_Task_Grid_Filter.md)
- **RF 09: Planificador tipo Calendario** ➔ [.github/docs/functional-requirement/RF09_Calendar_Planning.md](.github/docs/functional-requirement/RF09_Calendar_Planning.md)
- **RF 10: Tablero Kanban Drag & Drop** ➔ [.github/docs/functional-requirement/RF10_Kanban.md](.github/docs/functional-requirement/RF10_Kanban.md)
- **RF 11: Control Horario (Time Tracking)** ➔ [.github/docs/functional-requirement/RF11_Time_Tracking.md](.github/docs/functional-requirement/RF11_Time_Tracking.md)
- **RF 12: Buscador y Directorio Corporativo de Usuarios** ➔ [.github/docs/functional-requirement/RF12_User_Directory.md](.github/docs/functional-requirement/RF12_User_Directory.md)
- **RF 13: Administración de Presupuestos de Proyectos** ➔ [.github/docs/functional-requirement/RF13_Project_Administration.md](.github/docs/functional-requirement/RF13_Project_Administration.md)
- **RF 14: Gestión Dinámica de Versiones (Releases)** ➔ [.github/docs/functional-requirement/RF14_Dynamic_Releases.md](.github/docs/functional-requirement/RF14_Dynamic_Releases.md)
- **RF 15: Archivado Seguro de Proyectos** ➔ [.github/docs/functional-requirement/RF15_Project_Archiving.md](.github/docs/functional-requirement/RF15_Project_Archiving.md)
- **RF 16: Hilo Contextual de Colaboración** ➔ [.github/docs/functional-requirement/RF16_Collaboration_Thread.md](.github/docs/functional-requirement/RF16_Collaboration_Thread.md)
- **RF 17: Alertas y Notificaciones Asíncronas por Correo** ➔ [.github/docs/functional-requirement/RF17_Email_Notification.md](.github/docs/functional-requirement/RF17_Email_Notification.md)

### 📈 Requisitos No Funcionales (RNF)
Conoce los estándares de ingeniería aplicados:
- **RNF 01: Plan de Backups y Disponibilidad** ➔ [.github/docs/non-functional-requirement/RNF01_Availability_Backups.md](.github/docs/non-functional-requirement/RNF01_Availability_Backups.md)
- **RNF 02: Rendimiento y Acuerdo de Nivel de Servicio (SLA)** ➔ [.github/docs/non-functional-requirement/RNF02_Performance_CQRS.md](.github/docs/non-functional-requirement/RNF02_Performance_CQRS.md)
- **RNF 03: Mitigaciones de Seguridad y Vulnerabilidades** ➔ [.github/docs/non-functional-requirement/RNF03_Secutiry_Auditing.md](.github/docs/non-functional-requirement/RNF03_Secutiry_Auditing.md)
- **RNF 04: Configuración de Orquestación Docker** ➔ [.github/docs/non-functional-requirement/RNF04_Docker.md](.github/docs/non-functional-requirement/RNF04_Docker.md)
- **RNF 05: Resiliencia del Cliente Azure DevOps** ➔ [.github/docs/non-functional-requirement/RNF05_Resilience_ADO.md](.github/docs/non-functional-requirement/RNF05_Resilience_ADO.md)
- **RNF 06: Motor y Validación de Archivos Adjuntos** ➔ [.github/docs/non-functional-requirement/RNF06_File_Management.md](.github/docs/non-functional-requirement/RNF06_File_Management.md)

---

## 🎯 Reglas de Oro del Proyecto
Para mantener la integridad estructural del código, cualquier contribución debe cumplir estrictamente estos puntos:
1. **Extender, Nunca Duplicar**: Antes de levantar servicios, lógica de mapeo o repositorios adicionales, valide si la abstracción genérica de la entidad ya está modelada en el módulo de infraestructura de dominio.
2. **Dependencias Hacia Adentro**: Las capas internas jamás dependen de las externas. La lógica de negocio (`Domain` / `Application`) tiene que permanecer pura, aislada de drivers específicos de persistencia, bibliotecas gráficas o conexiones de red externas.
3. **Validación Temprana**: Use el pipeline de MediatR para abortar peticiones estructuralmente defectuosas en la API antes de instanciar o solicitar recursos transaccionales a SQL Server.
4. **Soberanía Absoluta del Dato**: Mycroft persiste y rige sus tiempos y estructuras Kanban localmente. Las integraciones con Azure DevOps representan una sincronización externa de valor añadido, controlada preventivamente en resiliencia por el patrón *Anti-Corruption Layer*.
