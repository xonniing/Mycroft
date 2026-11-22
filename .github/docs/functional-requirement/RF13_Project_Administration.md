# 🏗️ RF 13 (Feature): Gestión básica de Proyectos
## Directriz visual privada EP002

**Directriz de identidad visual EP002:** las vistas privadas de EP002, actuales y futuras, incluidos los placeholders, deben seguir el diseño vigente de la Home pública (`mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`) en colores, marca/logos, estilos y fuentes. Esta directriz no modifica los flujos funcionales definidos en este requisito.

## Estado de implementación — 2026-11-22

**Implementado en el alcance vigente del MVP.** La gestión básica de proyectos se centra en el nombre y respeta organización y permisos. Presupuestos, miembros y asociación de cliente están explícitamente fuera del MVP actual.

## 📌 1. Visión General y Priorización (MoSCoW)

En el alcance vigente del MVP, esta funcionalidad permite a usuarios **Administrador** o **Project Manager** consultar, crear, renombrar y eliminar lógicamente proyectos de su organización. El único dato de negocio que se captura o edita para un proyecto es su nombre. Las vistas y operaciones respetan el aislamiento por `OrganizationId`.

El presupuesto de horas, la asociación de cliente y la asignación de miembros a proyectos quedan fuera del alcance vigente del MVP. No se debe inferir ni solicitar esos datos en la pantalla de gestión.

| Funcionalidad | Prioridad | Justificación Negocio | Implicación Arquitectónica |
| :--- | :--- | :--- | :--- |
| **Gestión básica de proyectos** | **Must-Have** | Crear, consultar, renombrar y eliminar lógicamente proyectos con nombre. | C#: Entidad `Project`, aislada por `OrganizationId`. |
| **Presupuesto de horas** | **Fuera del MVP vigente** | Control de rentabilidad y alertas de desviación. | No se captura ni edita en esta funcionalidad. |
| **Gestión de miembros del proyecto** | **Fuera del MVP vigente** | Asignación de acceso individual a proyectos. | No se aplica autorización por membresía de proyecto en el MVP. |
| **Asociación de cliente** | **Fuera del MVP vigente** | Facturación y reportes por cliente externo. | No se captura ni edita en esta funcionalidad. |

---

## 📖 2. Historias de Usuario y Criterios de Aceptación (Gherkin)

### US-PRJ-01: Gestión básica de proyectos
> **Como** Administrador o Project Manager,
> **Quiero** consultar, crear, renombrar y eliminar proyectos usando únicamente su nombre,
> **Para** organizar las tareas de mi organización.

**Criterios de Aceptación:**

* **CA 1.1: Nombre del proyecto.**
  * **Dado** que estoy en la pantalla de gestión de proyectos
  * **Cuando** creo o renombro un proyecto
  * **Entonces** el único dato de negocio que introduzco es su nombre.
* **CA 1.2: Aislamiento organizacional.**
  * **Dado** que gestiono proyectos desde mi sesión autenticada
  * **Cuando** consulto o modifico proyectos
  * **Entonces** solo puedo consultar o modificar proyectos vinculados a mi `OrganizationId`.
* **CA 1.3: Borrado lógico.**
  * **Dado** que solicito eliminar un proyecto
  * **Cuando** confirmo la operación
  * **Entonces** el sistema marca el proyecto como eliminado lógicamente, sin borrado físico, y preserva tareas, imputaciones e historial asociados.
* **CA 1.4: Disponibilidad para tareas.**
  * **Dado** que un proyecto está eliminado lógicamente
  * **Cuando** el cliente consulta proyectos para crear una tarea
  * **Entonces** el proyecto no se ofrece como opción nueva.
* **CA 1.5: Permisos de gestión.**
  * **Dado** que intento abrir o usar la gestión de proyectos
  * **Cuando** mi rol no es Administrador ni Project Manager
  * **Entonces** no puedo ejecutar operaciones de gestión.
* **CA 1.6: Identificador de proyecto.**
  * **Dado** que se crea un proyecto
  * **Cuando** se persiste en SQL Server
  * **Entonces** el servidor genera internamente un GUID para `Projects.Id`; el formulario no solicita ni muestra el identificador.
  * **Y** las FK `Tasks.ProjectId`, `Releases.ProjectId` y `ProjectUser.ProjectId` conservan GUID.

### US-PRJ-02: Control de accesos por membresía (diferido)

La asignación de miembros (`ProjectUser`) y la autorización por membresía de proyecto quedan diferidas fuera del MVP vigente. En este MVP, el acceso a proyectos y tareas sigue la decisión aprobada en HU-02.3: usuarios autenticados acceden a los proyectos de su organización, con aislamiento explícito por `OrganizationId`.

---

## 💻 3. Especificaciones Técnicas (Copilot Guidelines)

### 3.1. Frontend (React 19)
* **Pantalla independiente:** La gestión se presenta en una pantalla privada independiente, accesible desde el menú desplegable «Tareas» antes de «Papelera».
* **Campos:** Los flujos de alta y edición capturan únicamente `Name` como dato de negocio.
* **Permisos:** Solo Administrador y Project Manager acceden a la pantalla y a las acciones de gestión; la protección debe aplicarse también en servidor.

### 3.2. Backend (C# .NET 10 / Entity Framework Core)
* **Aislamiento:** Cada lectura y escritura aplica explícitamente `OrganizationId` derivado de la sesión autenticada; el cliente no envía ni controla ese valor.
* **Borrado:** La eliminación usa `IsDeleted` y preserva filas relacionadas e historial; no se realiza borrado físico.
* **Identificadores:** `Project.Id` conserva su GUID y se genera internamente en el servidor; no se expone como campo de formulario. Las FK de proyecto y los contratos actuales conservan GUID.
* **Cliente opcional:** `Project.ClientId` es nullable. La gestión básica no solicita cliente; los proyectos existentes conservan su asociación al cliente durante la migración y los nuevos proyectos pueden no tenerla.
* **Límite del contrato:** El usuario proporciona únicamente `Name`; no se requieren campos de presupuesto, cliente o miembros del proyecto.

### 3.3. Migración de `ClientId` a nullable

La entidad, configuración EF y esquema actuales requieren `Project.ClientId`, aunque el alcance aprobado de esta RF solo captura el nombre y la asociación de cliente queda fuera del MVP. Por decisión del PO del 2026-11-13, `ClientId` pasa a nullable. La migración preserva los valores existentes y permite `NULL` para nuevos proyectos; no se asigna un cliente predeterminado.

No se cambia el tipo de la clave primaria ni de las FK del proyecto. La configuración EF actual declara `Project.Id` con `ValueGeneratedNever`; al implementar la creación, el servidor debe asignar un GUID antes de persistirlo. El formulario no muestra este valor.

### 3.4. Cambios del alcance

> Actualización aprobada por el PO el 2026-11-13 para EP003-HU-03.4: la gestión vigente del MVP se limita al nombre; presupuesto y membresía de proyecto quedan fuera y `ClientId` es opcional, preservando sus valores existentes. `Project.Id` conserva un único GUID generado internamente por el servidor y no visible al usuario. Se conserva el acceso por organización, los roles Administrador/Project Manager y el borrado lógico. Esta actualización reemplaza los criterios anteriores de presupuestación y membresía como requisitos del MVP.