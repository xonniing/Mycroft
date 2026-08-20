# Arquitectura y Diseño Técnico: Mycroft

## 1. Visión General y Propósito del Sistema
**Mycroft** es una plataforma SaaS B2B "Enterprise-Grade" diseñada para la gestión integral de proyectos, incidencias y control horario. El sistema está construido bajo un modelo **Multi-Customer** (aislamiento estricto de datos por empresa cliente) y optimizado para entornos de alta concurrencia.

A diferencia de plantillas arquitectónicas genéricas o pasarelas de terceros, **Mycroft es soberano de sus propios datos**. Posee su propia base de datos relacional para garantizar la integridad de las reglas de negocio, y se sincroniza de forma asíncrona y resiliente con sistemas externos como Azure DevOps.

### Stack Tecnológico Principal:
- **Frontend:** React 19 - Single Page Application.
- **Backend API:** C# .NET 10.
- **Base de Datos:** SQL Server.
- **Documentación API:** Swagger / OpenAPI 3.0.
- **Orquestación Local:** Docker & Docker Compose.

---

## 2. Estilo Arquitectónico: Monolito Modular (Vertical Slicing)

Para evitar la sobre-ingeniería de los microservicios en la fase MVP, pero garantizando la escalabilidad futura, Mycroft utiliza un **Monolito Modular con Vertical Slicing**. El código no se organiza por capas técnicas globales, sino por **Dominios de Negocio (Módulos)** independientes.

### Capas dentro de cada Módulo (Clean Architecture):
Cada "rodaja vertical" respeta la regla de dependencia hacia el interior:
1. **Domain:** Entidades puras, *Value Objects*, *Smart Enums* y contratos (Interfaces). No tiene dependencias externas.
2. **Application:** Casos de uso (Orquestación CQRS), DTOs y validaciones. Depende solo de Domain.
3. **Infrastructure:** Implementación de acceso a datos (EF/Dapper), mappers y clientes de APIs externas. Depende de Application.
4. **Endpoints:** Controladores HTTP propios del módulo. Exponen la funcionalidad.

---

## 3. Frontend: Arquitectura y Comportamiento en React.js

El Frontend de Mycroft está físicamente desacoplado del Backend. No se renderiza en el servidor (como Razor Pages), sino que es una SPA altamente reactiva. Se estructura siguiendo el patrón **Feature-Driven Architecture**, creando un espejo de los módulos del backend.

### 3.1. Ecosistema y Herramientas React
- **Estado Asíncrono (Server State):** Se utiliza `TanStack Query` (React Query) para la comunicación con la API. Esto aporta caché automática, reintentos de petición y *Optimistic UI* (actualización instantánea visual mientras el servidor responde, crucial para el Kanban).
- **Estado Global Local:** `Zustand` o `Context API` para manejar datos estables como el `CustomerContext`, preferencias de usuario y tema oscuro/claro.
- **Peticiones de Red:** Cliente `Axios` configurado con **Interceptors**. Cada petición saliente inyecta automáticamente el token JWT (Bearer) para identificar al usuario y al `Customer`.
- **UI y Estilizado:** Componentes atómicos estilizados con **Tailwind CSS**. Soporte nativo para eventos Drag & Drop para el movimiento de tareas.

### 3.2. Gestión de Estado Asíncrono con TanStack Query (React Query)

Para la interacción con la API de Mycroft, se descarta el uso de `useEffect` manual o estados globales complejos para datos de servidor. En su lugar, se implementa **TanStack Query v5** para gestionar el "Server State".

#### A. Estrategias de Caché y Sincronización
* **Stale-While-Revalidate:** Las consultas (queries) se consideran frescas durante 1 minuto (`staleTime: 60000`). Esto permite navegación instantánea entre el Kanban y el detalle de tareas sin ver "loaders" constantes.
* **Auto-Refetch on Window Focus:** El sistema re-sincroniza los datos automáticamente cuando el usuario vuelve a la pestaña de Mycroft, asegurando que siempre vea el estado más reciente de la base de datos.

#### B. Mutaciones y Optimistic Updates
Para acciones críticas (como cambiar el estado de una tarea en el Kanban):
1.  **Mutación:** Se lanza la petición `PATCH` al backend.
2.  **Update Optimista:** La UI se actualiza inmediatamente (la tarjeta se mueve de columna) asumiendo éxito.
3.  **Rollback Automático:** Si la API devuelve un error (ej. error 403 o 409), TanStack Query revierte la UI al estado anterior de forma automática, notificando al usuario mediante un Toast.

### 3.2. Comportamiento Crítico del UI (El Kanban)
Cuando un usuario mueve una tarea en el tablero:
1. React actualiza la vista local al instante (Optimistic UI).
2. Se dispara el *Command* al Backend.
3. Si el Backend devuelve un `409 Conflict` (ej. "Falta un comentario para bloquear la tarea"), React Query revierte visualmente la tarea a su columna original y lanza un *Toast* de error.

### 3.3. Gestión de Concurrencia y Sincronización Híbrida (Mycroft vs. Azure DevOps)

Dada la naturaleza dual del sistema (Mycroft como gestor soberano de tiempos y Azure DevOps como repositorio de tareas), se implementa un modelo de **Control de Concurrencia Optimista (OCC)** para evitar la pérdida de datos o sobrescrituras accidentales ("Lost Updates").

#### A. Mecanismo de Control: RowVersion / Timestamp
Para cada entidad crítica (`Task`, `Project`, `WorkItem`), se integra una propiedad de control de versión:
* **Implementación en SQL Server:** Se utiliza una columna de tipo `ROWVERSION` (o `TIMESTAMP`) con actualización automática en cada `UPDATE`.
* **Mapeo en EF Core:** Se configura mediante la propiedad `.IsRowVersion()` en el `DbContext`.

#### B. Flujo de Resolución de Conflictos
1.  **Carga:** El cliente (React) descarga la tarea junto con su identificador de versión (`RowVersion`).
2.  **Petición de Cambio:** Al intentar actualizar (ej. cambiar estado), el cliente envía el `RowVersion` original en el cuerpo del `PUT`.
3.  **Validación en Backend:** El servidor compara la versión enviada con la actual en la base de datos:
    * **Si coinciden:** Se procesa el cambio y se genera una nueva versión.
    * **Si NO coinciden (Conflicto):** El servidor aborta la operación y devuelve un error **HTTP 409 Conflict**.
4.  **Resolución en UI:** El Frontend detecta el código 409 y activa un flujo de "Merge" o "Sobrescritura Forzada", permitiendo al usuario decidir si desea descartar sus cambios o aplicarlos sobre la versión actualizada de Azure DevOps.

#### C. Soberanía de Datos
Se establece una jerarquía de campos para mitigar conflictos automáticos:
* **Campos de Tiempo (Imputaciones):** Mycroft es el sistema de registro (SoR). No se sincronizan desde ADO; Mycroft siempre tiene la prioridad.
* **Campos de Estado (Workflow):** Sincronización bidireccional asíncrona mediante un *Background Worker* que utiliza el mecanismo de concurrencia descrito para validar cambios externos.
---

## 4. API, Contratos y Documentación (Swagger)

El proyecto `WebAPI` actúa como Host, pero la exposición de contratos se gestiona a través de **Swagger (OpenAPI 3.0)**. Esto garantiza que los equipos de Backend y Frontend hablen el mismo idioma.

- **Auto-generación de Contratos:** Cada Endpoint y DTO en la capa de `Application` se documenta automáticamente. 
- **Validación de Seguridad:** Swagger UI está configurado para requerir autenticación JWT, permitiendo probar la seguridad Multi-Customer desde la documentación.
- **Code Generation Preparado:** Al exponer esquemas fuertemente tipados (ej. `TaskDto`), el equipo de React puede utilizar herramientas como `Swagger-Codegen` o `Orval` para auto-generar las interfaces de TypeScript, evitando errores de tipeo o valores *undefined*.

### 4.1. Sincronización de Contratos: Single Source of Truth (SSoT)

Para eliminar la fricción entre el Backend (.NET) y el Frontend (React) y evitar errores de ejecución por tipos incompatibles, Mycroft implementa una estrategia de **Contratos Fuertemente Tipados** basada en OpenAPI.

#### A. Flujo de Generación de Tipos
1. **Source of Truth:** El código de C# (DTOs y Commands) define la estructura de los datos en la capa de `Application`.
2. **Exposición:** Swashbuckle genera automáticamente un archivo `swagger.json` que refleja fielmente estos esquemas.
3. **Consumo en Frontend:** Se utiliza una herramienta de generación de código (como `openapi-typescript` u `Orval`) que lee el JSON de Swagger y genera automáticamente las interfaces de **TypeScript** y los hooks de **TanStack Query**.

#### B. Beneficios de la Sincronización Estricta
* **Type-Safety de Extremo a Extremo:** Si se renombra un campo en una entidad de C#, el proceso de build del Frontend detectará el cambio y lanzará errores de compilación en React antes de que el código llegue a producción.
* **Eliminación del Tipo `any`:** El programador de React no tiene que "adivinar" qué devuelve la API; el cliente de Axios ya conoce la forma exacta de los `Flat DTOs` devueltos por Dapper.
* **Documentación Viva:** Swagger-UI no es solo un documento estático, sino la base técnica que dicta cómo se comportan los componentes de la interfaz.
---

## 5. Patrón CQRS Híbrido (Persistencia y Rendimiento)

Para cumplir con los estrictos Acuerdos de Nivel de Servicio (RNF 2), el sistema separa físicamente lectura y escritura.

| Operación | Tecnología | Justificación y Flujo | SLA |
| :--- | :--- | :--- | :--- |
| **Escritura (Commands)** | **Entity Framework Core** | Hidrata las Entidades de Dominio, aplica lógica de negocio (ej. restricciones de borrado) y asegura transacciones atómicas. | **< 600ms** |
| **Lectura (Queries)** | **Dapper** (Micro-ORM) | Ejecuta SQL directo. Se salta el Dominio y proyecta los datos directamente a **Flat DTOs** (Objetos planos). El Frontend recibe los datos listos para pintar. | **< 300ms** |

### Estrategia de Mapeo
Las fronteras de traducción ocurren en la capa donde se necesitan:
- En `Infrastructure`: De Tablas SQL Server → a Domain Entities.
- En `Application`: De Domain Entities → a Flat DTOs (para entregar a React vía Endpoints).

---

### 6. Seguridad, Privacidad y Escalabilidad

#### 6.1. Estrategia de Multi-tenancia (Data Isolation)
Mycroft utiliza un modelo de **Base de Datos Compartida con Esquema Compartido**. El aislamiento se garantiza mediante:
* **Tenant Discriminator:** Todas las tablas principales poseen una columna `OrganizationId`.
* **EF Core Global Filters:** Se ha implementado un filtro a nivel de `DbContext` que intercepta todas las consultas para asegurar que ningún usuario pueda acceder a datos fuera de su contexto organizacional, incluso en caso de error en la lógica de aplicación.

#### 6.1.1. Estrategia de Provisioning (Onboarding de Clientes)

Para garantizar que cada nuevo `Customer` (Empresa) tenga un entorno funcional desde el primer segundo, Mycroft implementa un proceso de **Auto-Provisioning** basado en eventos de dominio.

#### A. Disparador de Provisioning
Cuando el módulo de `Identity` confirma la creación de un nuevo registro corporativo, se emite un evento `CustomerRegisteredEvent`. Este evento es capturado de forma asíncrona para no bloquear el proceso de registro del usuario.

#### B. Acciones de Inicialización
El servicio de provisioning realiza las siguientes tareas automáticas bajo el `OrganizationId` del nuevo cliente:
* **Configuración de Workflow:** Se crean los estados base del Kanban (ToDo, In Progress, In Review, Done) vinculados al nuevo `CustomerId`.
* **Asignación de Roles:** El usuario que realizó el registro es elevado automáticamente al rol de `Admin` de esa organización.
* **Entorno de Integración:** Se inicializan los parámetros de configuración para Azure DevOps (en estado pendiente) para que el administrador solo tenga que introducir su PAT (Personal Access Token).

#### C. Integración con el Global Query Filter
Todo el rastro de datos generado durante el provisioning queda marcado con el identificador del nuevo cliente. Gracias a la **Regla 3 de Arquitectura**, estos datos iniciales son inmediatamente visibles para el usuario registrado, pero permanecen estrictamente invisibles para cualquier otro cliente del sistema.

#### 6.2. Gestión de Archivos (Blob Storage)
Para el cumplimiento del **RF 13 (Adjuntos)**, el sistema utiliza un patrón de abstracción de almacenamiento:
* **MVP:** Almacenamiento en sistema de archivos local mapeado mediante volúmenes de Docker para persistencia.
* **Seguridad:** Los archivos son renombrados con un `GUID` único para evitar ataques de enumeración y se sirven mediante un endpoint que valida permisos de lectura antes de la descarga.

#### 6.3. Seguridad de Integraciones (Secrets Management)
Los tokens de acceso (PAT) para la sincronización con Azure DevOps se gestionan bajo estándares de seguridad:
* **Encryption at Rest:** Los tokens se cifran antes de ser persistidos en SQL Server utilizando el proveedor de protección de datos de .NET.
* **Identity Claims:** El `OrganizationURL` de Azure se vincula directamente al perfil de la organización, impidiendo configuraciones cruzadas entre clientes.

---

## 7. Modelado de Entidades Core (DDD)

El sistema modela el negocio protegiendo la integridad del dato a nivel de Dominio.

### Agregados Principales:
- **`Customer` (Empresa):** Raíz de seguridad. Valida dominios corporativos (RegEx) para auto-registro (RF 1).
- **`User` (Usuario):** Identidad corporativa. Soporta roles (Admin, Manager, Empleado).
- **`Project` (Proyecto):** Contenedor lógico. Aplica restricción: **No se puede borrar si contiene historial**, obligando a usar el estado lógico `Archived` (RF 12).
- **`Task` (Tarea):** Unidad atómica de trabajo.
- **`TimeEntry` (Imputación):** Registro inmutable vinculado a usuario y tarea.

### Máquina de Estados Complejos (Kanban)
El estado de una `Task` se modela usando el patrón **Smart Enum** (`TaskStatus`), que impide transiciones inválidas:
- Flujo permitido: `ToDo` → `InProgress` → `InReview` → `Done`.
- **Regla Crítica:** Para transicionar al estado `Blocked`, el Dominio exige un parámetro obligatorio de texto (Motivo del bloqueo). Intentar saltar esta regla lanza una excepción de negocio.

---

## 8. Componentes Transversales (Building Blocks)

### 8.1. Seguridad Multi-Customer y Borrado Lógico
Se garantiza que los datos de un cliente (Customer) nunca se mezclen:
- El `CustomerId` se extrae del JWT vía Middleware.
- EF Core y Dapper tienen configurado un **Global Query Filter** que inyecta `WHERE CustomerId = X AND IsDeleted = false` en cada consulta.

### 8.2. Validación (Fail-Fast)
- **FluentValidation** intercepta los datos en el pipeline de MediatR.
- Si una petición incumple reglas básicas (ej. Adjunto > 10MB - RNF 6), se bloquea antes de instanciar entidades o tocar SQL Server.

### 8.2.1. Refinamiento: MediatR Pipeline Behaviors (Cross-Cutting Concerns)
Para garantizar el cumplimiento de la **Regla 2 (Pureza de CQRS)** y la **Regla 3 (Aislamiento de Módulos)**, el sistema no invoca las validaciones de forma manual dentro de los Handlers. En su lugar, utiliza el patrón **Pipeline Behavior** de MediatR para interceptar cada petición antes de que llegue a la lógica de negocio.

- **Validación Automática:** Se implementa un `ValidationBehavior` que escanea automáticamente todos los validadores de `FluentValidation` asociados al `Command` o `Query` en ejecución.
- **Desacoplamiento:** El Handler solo recibe datos que ya han sido validados estructural y lógicamente. Si una regla falla, el pipeline aborta la ejecución y lanza una `ValidationException`, que el Middleware de Errores traduce automáticamente en un `400 Bad Request` bajo el estándar **RFC 7807**.
- **Consistencia de Auditoría:** Este mismo patrón se extiende para el `LoggingBehavior`, asegurando que cada acción iniciada por un usuario sea registrada con su `TraceId` correspondiente sin necesidad de ensuciar el código del caso de uso.

### 8.3. Manejo Global de Errores (RFC 7807)
Un Middleware estandariza las excepciones devueltas a React:
- `400 Bad Request`: Fallos de FluentValidation.
- `401 / 403`: Problemas de JWT o Permisos de rol.
- `404 Not Found`: Recurso inexistente o perteneciente a otro Customer.
- `409 Conflict`: `DomainRuleException` (Rotura de regla de negocio, ej. "Tarea ya cerrada").
- `500 Internal Error`: Fallo no controlado. Devuelve un `TraceId` de Serilog, ocultando el Stack Trace.

### 8.3.1. Estrategia Dual de Trazabilidad: Logs Técnicos vs. Auditoría de Negocio

Para cumplir con el **RNF03**, Mycroft separa físicamente la telemetría del sistema de la trazabilidad de negocio, garantizando que los datos operativos no se mezclen con la información de auditoría consultable por el cliente.

#### A. Logs de Sistema (SystemLogs)
* **Propósito:** Diagnóstico técnico y resolución de incidentes.
* **Contenido:** Stack traces, excepciones de base de datos, fallos de red con Azure DevOps y errores 500.
* **Visibilidad:** Exclusiva para el Administrador Técnico (Backend) vía base de datos o herramientas de log.
* **Implementación:** Gestionado por **Serilog**, capturando el `TraceId` de cada petición para correlacionar errores entre React y .NET.

#### B. Registro de Auditoría (AuditTrail)
* **Propósito:** Transparencia operativa y rendición de cuentas para el cliente.
* **Contenido:** Cambios en campos críticos (ej: "Usuario X cambió el presupuesto del Proyecto Y de 10k a 15k").
* **Visibilidad:** Usuarios con rol `Admin` de la empresa cliente a través de la interfaz de Mycroft.
* **Implementación:** * Se utiliza una tabla `AuditLogs` con aislamiento estricto por `CustomerId`.
    * Almacena: Fecha (UTC), Usuario, Acción (Create/Update/Delete), Entidad, Valor Anterior y Valor Nuevo.
    * **Automatización:** Se integra en el `SaveChangesAsync` de Entity Framework para detectar cambios en las entidades de forma automática antes de persistir.

---

## 9. Integración Asíncrona (Azure DevOps)

Para garantizar la estabilidad del sistema si los servicios de Microsoft fallan (RNF 5):
1. **Domain Events:** Una tarea guardada con éxito en Mycroft emite un evento asíncrono (`TaskCreatedEvent`).
2. **Resiliencia:** El módulo de `Integrations` lo procesa usando **Polly**. Si la API de Azure no responde, se aplica un Timeout de 10 segundos, se responde al Frontend que "Todo está bien en Mycroft", y se encola un reintento en segundo plano.

---

## 10. Topología de Despliegue (Docker) y Archivos

El sistema asegura entornos idénticos (Desarrollo y Producción) mediante `docker-compose.yml`, orquestando:
1. `mycroft-db`: Base de datos SQL Server.
2. `mycroft-api`: Backend .NET.
3. `mycroft-ui`: Frontend React servido mediante Nginx.

---

## 11. Reglas de Oro de Arquitectura y Desarrollo

Estas reglas constituyen el núcleo innegociable del diseño de Mycroft. Su objetivo es garantizar que el sistema permanezca mantenible, seguro y escalable a largo plazo.


### 11.1. Aislamiento Estricto de Módulos (Vertical Slicing)

**Regla 1: Un Módulo no puede acceder directamente a la base de datos de otro Módulo.**

* **Justificación**: Evita el acoplamiento fuerte entre dominios (ej: `TimeTracking` no debe instanciar el `DbContext` de `CoreWorkspace`). Esto permite que, en el futuro, cualquier módulo pueda extraerse a un microservicio independiente sin rediseñar la base de datos.
* **Implementación C#**: La comunicación entre módulos se realiza exclusivamente mediante **Eventos de Dominio (MediatR)** o interfaces definidas en la capa de **Contratos Compartidos** (`Shared.Contracts`).

### 11.2. Pureza del Patrón CQRS

**Regla 2: Prohibido usar Entity Framework para consultas puras de lectura en el Dashboard.**

* **Justificación**: Entity Framework añade sobrecarga de procesamiento (*tracking*) innecesaria para listados masivos. Para cumplir el SLA de **< 300ms (RNF 2)**, las lecturas deben ser lo más directas posible.
* **Implementación C#**:
    * **Escritura (Commands)**: Uso exclusivo de **Entity Framework Core** para asegurar la integridad de las reglas de negocio y transacciones atómicas.
    * **Lectura (Queries)**: Uso exclusivo de **Dapper**. Retorna *Records* o *DTOs* planos directamente desde SQL. Prohibido realizar mutaciones de datos en una Query.

### 11.3. Soberanía del Tenant (Multi-Tenancy)

**Regla 3: El Frontend no es confiable. El aislamiento de clientes se fuerza en la infraestructura.**

* **Justificación**: Un error en React no puede permitir que la "Empresa A" visualice datos de la "Empresa B" (*Data Leak*).
* **Implementación C#**: Se utiliza un **Global Query Filter** en el `DbContext`. El `TenantId` se extrae del **Token JWT** en el servidor y se inyecta automáticamente en cada consulta SQL, garantizando el aislamiento sin intervención manual del desarrollador.

### 11.4. Delegación de Estados en Frontend

**Regla 4: Separación estricta entre "Estado del Cliente" e "Estado del Servidor".**

* **Justificación**: Evita sobrecargar el backend con peticiones redundantes y mejora la fluidez de la interfaz ante alta concurrencia.
* **Implementación React**:
    * **Estado del Cliente (Zustand)**: Maneja exclusivamente lógica visual (modales, temas, navegación local).
    * **Estado del Servidor (TanStack Query)**: Responsable único de las peticiones API, gestión de caché, invalidación de datos y reintentos automáticos.

### 11.5. Fronteras de Integración (Anti-Corruption Layer)

**Regla 5: El vocabulario de Azure DevOps (ADO) no debe contaminar el Dominio de Mycroft.**

* **Justificación**: Protege al sistema de cambios imprevistos en la API de Microsoft. Si ADO cambia sus esquemas, solo se modifica el traductor, no el núcleo del negocio.
* **Implementación C#**: El módulo `Integrations` actúa como una **Capa Anticorrupción (ACL)**. Mapea los JSON externos a objetos de dominio nativos de Mycroft antes de que la información llegue al núcleo del sistema.

---

### Estructura de Directorios (Completa)
```text
Mycroft.sln
├── 📁 docker/
│   ├── 🐳 docker-compose.yml
│   └── 🐳 Dockerfiles (API & React)
│
├── 📁 src/ (Backend - C# .NET 10)
│   ├── 📁 BuildingBlocks/           # Kernel transversal
│   │   ├── 📁 Core/                 # EntityBase, Interfaces compartidas
│   │   ├── 📁 Security/             # Contexto Multi-Customer, JWT Auth
│   │   └── 📁 Exceptions/           # Middleware RFC 7807
│   │
│   ├── 📁 Modules/                  # Rodajas Verticales de Negocio
│   │   ├── 📁 Identity/             # RF 1: Login, Dominios, Customers
│   │   │   ├── 📁 Domain/
│   │   │   ├── 📁 Application/
│   │   │   ├── 📁 Infrastructure/
│   │   │   └── 📁 Endpoints/        # AuthController
│   │   │
│   │   ├── 📁 CoreWorkspace/        # RF 2, 12: Kanban, Tareas, Proyectos
│   │   │   ├── 📁 Domain/           # Smart Enum: TaskStatus
│   │   │   ├── 📁 Application/      # CQRS: EF Commands & Dapper Queries
│   │   │   ├── 📁 Infrastructure/   # Repositories & DbContext configurations
│   │   │   └── 📁 Endpoints/        # TasksController, ProjectsController
│   │   │
│   │   ├── 📁 TimeTracking/         # RF 10: Imputación y cálculo de horas
│   │   ├── 📁 Integrations/         # RNF 5: Anti-Corruption Layer (Azure DevOps)
│   │   └── 📁 Communications/       # RNF 6: Almacenamiento de Adjuntos (<10MB)
│   │
│   └── 📁 WebAPI/                   # Lanzador (Host)
│       ├── Program.cs               # Configuración de Swagger, DI y Middlewares
│       └── appsettings.json
│
└── 📁 frontend/ (React.js)
    ├── 📁 public/
    └── 📁 src/
        ├── 📁 api/                  # Axios Config, Interceptors y Swagger-Gen
        ├── 📁 components/           # UI Compartida (Botones, Modales, Tailwind)
        ├── 📁 features/             # Feature-Driven (Espejo de Backend)
        │   ├── 📁 auth/             # Login, Verificación de Customer
        │   └── 📁 kanban/           # Tablero, Drag&Drop, Tarjetas
        │       ├── 📁 hooks/        # React Query (Mutations, Queries)
        │       └── 📁 store/        # Zustand (Filtros locales)
        └── App.js                   # Rutas y Provider Wrappers