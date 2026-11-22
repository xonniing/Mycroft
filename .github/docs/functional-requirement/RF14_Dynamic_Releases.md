# 🚀 RF 14 (Feature): Gestión Dinámica y Autocreación de Releases
## Directriz visual privada EP002

**Directriz de identidad visual EP002:** las vistas privadas de EP002, actuales y futuras, incluidos los placeholders, deben seguir el diseño vigente de la Home pública (`mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`) en colores, marca/logos, estilos y fuentes. Esta directriz no modifica los flujos funcionales definidos en este requisito.

## Estado de implementación — 2026-11-22

**No implementado.** No se identificó un flujo de catálogo o administración de releases en los controladores ni en las rutas de la SPA.

## 📌 1. Visión General y Priorización (MoSCoW)

Este módulo gestiona el ciclo de vida de las entregas (Releases) de software. Introduce una lógica de "Diccionario Dinámico" donde las versiones pueden crearse automáticamente al ser mencionadas en una tarea, evitando cuellos de botella administrativos. El control jerárquico se mantiene mediante la rotación de estados, permitiendo al Manager marcar el progreso hacia producción.

| Funcionalidad | Prioridad | Justificación Negocio | Implicación Arquitectónica |
| :--- | :--- | :--- | :--- |
| **Autocreación On-the-fly** | **Must-Have** | Agilidad total: crea versiones sin salir de la tarea. | C#: Lógica de validación en el Command Handler. |
| **Ciclo de Vida (Estados)** | **Must-Have** | Control de calidad: Nueva -> Staging -> Producción. | C#: Smart Enum para `ReleaseStatus`. |
| **Catálogo por Proyecto** | **Must-Have** | Las versiones son locales a cada proyecto. | C#: Relación `Release` -> `Project`. |
| **Filtro de Seguridad (Rol)** | **Should-Have** | Solo Managers rotan estados críticos (Producción). | C#: Validación de Roles en el API. |

---

## 📖 2. Historias de Usuario y Criterios de Aceptación (Gherkin)

### US-REL-01: Registro Ágil de Versiones
> **Como** Colaborador o Manager,
> **Quiero** asignar una versión a una tarea simplemente escribiendo su nombre,
> **Para** que el catálogo de releases se alimente orgánicamente del trabajo real.

**Criterios de Aceptación:**

* **CA 1.1: Autocreación silenciosa (Caja Blanca).**
  * **Dado** que estoy editando el campo "Release" de una tarea en el Proyecto A
  * **Cuando** introduzco una etiqueta de versión que no existe (ej: `v1.5.0`)
  * **Entonces** el sistema busca en el catálogo del Proyecto A y, al no encontrarla, crea automáticamente una nueva entrada de Release.
  * **Y** la inicializa por defecto en estado `Nueva` vinculada a la organización del usuario (`CustomerId`).

* **CA 1.2: Asociación de versiones existentes.**
  * **Dado** que introduzco un nombre de versión que ya existe en el proyecto
  * **Cuando** guardo la tarea
  * **Entonces** el sistema vincula la tarea a la Release existente sin crear duplicados.

### US-REL-02: Control de Estados de Release
> **Como** Manager,
> **Quiero** cambiar el estado de una versión (de Nueva a Staging o Producción),
> **Para** comunicar al equipo y a los stakeholders el progreso de la entrega.

**Criterios de Aceptación:**

* **CA 2.1: Rotación de estados.**
  * **Dado** que visualizo el catálogo de Releases de mi proyecto
  * **Cuando** selecciono una Release
  * **Entonces** el sistema me permite rotar su estado entre: **Nueva**, **Staging** y **Producción**.

* **CA 2.2: Restricción de permisos.**
  * **Dado** que soy un usuario con rol "Colaborador"
  * **Cuando** intento cambiar el estado de una Release
  * **Entonces** el sistema bloquea la acción y muestra un mensaje de error: *"No tienes permisos para promover versiones"*.

---

## 💻 3. Especificaciones Técnicas (Copilot Guidelines)

### 3.1. Frontend (React 19 / Creatable Select)
* **Componente de Input:** Utilizar un componente tipo `CreatableSelect` (ej. de la librería `react-select`). Debe permitir seleccionar opciones existentes del catálogo o disparar un evento de creación si el usuario pulsa "Enter" sobre un texto nuevo.
* **Integración:** Al guardar la tarea, el frontend enviará el *String* de la versión. El backend decidirá de forma atómica si crearla o asociarla.

### 3.2. Backend (C# .NET 10 / DDD)
* **Modelo de Datos:**
  * **Entidad `Release`**: `Id`, `Name` (ej: "v1.5.0"), `ProjectId`, `Status` (Enum/Smart Enum), `CustomerId`.
* **Lógica de Persistencia (Upsert Pattern):**
  * En el `CreateTaskCommandHandler` o `UpdateTaskCommandHandler`, la lógica debe seguir este flujo:
    1. Buscar la Release por `Name` + `ProjectId` + `CustomerId`.
    2. Si existe: Usar su `Id`.
    3. Si NO existe: Instanciar una nueva `Release` con `Status.Nueva` y persistirla para obtener el nuevo `Id`.
* **Protección Multitenant:** Es vital asegurar que el chequeo de existencia de la versión esté estrictamente filtrado por `CustomerId`, permitiendo que diferentes organizaciones usen nomenclaturas iguales (ej: "v1.0") sin colisiones.
* **Smart Enums para Estados:** Implementar `ReleaseStatus` como un **Smart Enum** para centralizar las reglas de transición y evitar estados inconsistentes (ej. saltar de `Nueva` a `Producción` sin validación previa).